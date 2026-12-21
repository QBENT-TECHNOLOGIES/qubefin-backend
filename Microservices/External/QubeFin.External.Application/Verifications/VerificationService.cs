using System.Text.Json;
using System.Text.RegularExpressions;
using FluentResults;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.External;
using QubeFin.External.Application.Cashfree;
using QubeFin.External.Persistence.Repositories;

namespace QubeFin.External.Application.Verifications;

public interface IVerificationService
{
    Task<Result<VerificationResponse>> VerifyVoterIdAsync(VoterIdVerifyRequest request, Guid? userId, CancellationToken cancellationToken = default);
    Task<Result<VerificationResponse>> VerifyBankAccountAsync(BankAccountVerifyRequest request, Guid? userId, CancellationToken cancellationToken = default);
    // One stored verification. A UPI-link (reverse penny drop) that is still Pending is refreshed from Cashfree first.
    Task<Result<VerificationResponse>> GetAsync(Guid id, Guid? userId, CancellationToken cancellationToken = default);
    // The latest Valid verification of a type for a linked record (e.g. the member's Voter ID), or null.
    Task<VerificationResponse?> GetLatestValidLinkedAsync(string linkedType, Guid linkedId, string verificationType, CancellationToken cancellationToken = default);
    // Cashfree's callback: kept in the audit log for now (the webhook read/write methods come with Cashfree's webhook details).
    Task RecordWebhookAsync(string body, CancellationToken cancellationToken = default);
}

// Every call to Cashfree: a Pending transaction is written, Cashfree is called, the call is written to the audit log
// and the transaction gets the result. Provider failures are not errors of ours: they come back as Status Invalid / Failed.
public partial class VerificationService(ICashfreeClient cashfree, IVerificationRepository repository) : IVerificationService
{
    private const string Provider = "Cashfree";
    private const string VoterId = "VoterId";
    private const string BankAccount = "BankAccount";
    private const string ReversePennyDrop = "ReversePennyDrop";

    [GeneratedRegex("^[A-Z]{3}[0-9]{7}$")] private static partial Regex EpicPattern();

    public async Task<Result<VerificationResponse>> VerifyVoterIdAsync(VoterIdVerifyRequest request, Guid? userId, CancellationToken cancellationToken = default)
    {
        var epic = (request.EpicNumber ?? string.Empty).Trim().ToUpperInvariant();
        if (!EpicPattern().IsMatch(epic)) return new ValidationError("Voter ID (EPIC) number is not valid.");

        var verificationId = NewVerificationId();
        var body = new Dictionary<string, object?> { ["verification_id"] = verificationId, ["epic_number"] = epic };
        if (!string.IsNullOrWhiteSpace(request.Name)) body["name"] = request.Name.Trim();

        var txn = new NewVerificationTransaction(Guid.NewGuid(), Provider, VoterId, verificationId, epic, request.Name?.Trim(), VerificationLinks.Canonical(request.LinkedType), request.LinkedId, userId);
        return await RunAsync(txn, "VoterIdVerify", HttpMethod.Post, "verification/voter-id", body, body, (root, text) =>
        {
            var valid = string.Equals(Str(root, "status"), "VALID", StringComparison.OrdinalIgnoreCase);
            return new VerificationUpdate(valid ? "Valid" : "Invalid", Str(root, "status"), Raw(root, "reference_id"), Str(root, "name"), text,
                valid ? null : "The voter ID could not be verified.");
        }, cancellationToken);
    }

    public async Task<Result<VerificationResponse>> VerifyBankAccountAsync(BankAccountVerifyRequest request, Guid? userId, CancellationToken cancellationToken = default)
    {
        var verificationId = NewVerificationId();
        var name = request.Name?.Trim();

        if (request.Mode == BankVerificationMode.Instant)
        {
            // Bank Account Verification Sync: answered at once
            var account = (request.BankAccount ?? string.Empty).Trim();
            var ifsc = (request.Ifsc ?? string.Empty).Trim().ToUpperInvariant();
            var body = new Dictionary<string, object?> { ["bank_account"] = account, ["ifsc"] = ifsc, ["name"] = name };
            if (!string.IsNullOrWhiteSpace(request.Phone)) body["phone"] = request.Phone.Trim();
            // the audit log never keeps the full account or phone number
            var logged = new Dictionary<string, object?>(body) { ["bank_account"] = MaskTail(account, 4) };
            if (body.ContainsKey("phone")) logged["phone"] = MaskTail(request.Phone!.Trim(), 3);

            var txn = new NewVerificationTransaction(Guid.NewGuid(), Provider, BankAccount, verificationId, MaskTail(account, 4), name, VerificationLinks.Canonical(request.LinkedType), request.LinkedId, userId);
            return await RunAsync(txn, "BankAccountSync", HttpMethod.Post, "verification/bank-account/sync", body, logged, (root, text) =>
            {
                var valid = string.Equals(Str(root, "account_status"), "VALID", StringComparison.OrdinalIgnoreCase);
                return new VerificationUpdate(valid ? "Valid" : "Invalid", Str(root, "account_status_code") ?? Str(root, "account_status"), Raw(root, "reference_id"),
                    Str(root, "name_at_bank"), text, valid ? null : "The bank account could not be verified.");
            }, cancellationToken);
        }
        else
        {
            // Reverse Penny Drop: a UPI link is created, the account holder pays, the result is read later (GetAsync)
            var body = new Dictionary<string, object?> { ["verification_id"] = verificationId, ["name"] = name };
            if (!string.IsNullOrWhiteSpace(request.RedirectUrl)) body["redirect_url"] = request.RedirectUrl.Trim();

            var txn = new NewVerificationTransaction(Guid.NewGuid(), Provider, ReversePennyDrop, verificationId, null, name, VerificationLinks.Canonical(request.LinkedType), request.LinkedId, userId);
            return await RunAsync(txn, "ReversePennyDropCreate", HttpMethod.Post, "verification/reverse-penny-drop", body, body, (root, text) =>
                new VerificationUpdate("Pending", "CREATED", Raw(root, "ref_id"), null, text, null), cancellationToken);
        }
    }

    public async Task<Result<VerificationResponse>> GetAsync(Guid id, Guid? userId, CancellationToken cancellationToken = default)
    {
        var txn = await repository.GetByIdAsync(id, cancellationToken);
        if (txn is null) return new RecordNotFoundError("Verification not found");

        if (txn.VerificationType == ReversePennyDrop && txn.Status == "Pending")
        {
            var path = $"verification/remitter/status?verification_id={Uri.EscapeDataString(txn.VerificationId)}";
            var response = await cashfree.SendAsync(HttpMethod.Get, path, null, cancellationToken);

            VerificationUpdate? update = null;
            if (response.IsSuccess && TryParse(response.Body, out var root))
            {
                // Cashfree: CREATED = not paid yet, SUCCESS = paid (remitter account in the body), FAILURE, EXPIRED (10 minutes)
                var status = Str(root, "status");
                if (string.Equals(status, "SUCCESS", StringComparison.OrdinalIgnoreCase))
                    update = new VerificationUpdate("Valid", status, Raw(root, "ref_id"), Str(root, "name_at_bank"), response.Body, null);
                else if (string.Equals(status, "CREATED", StringComparison.OrdinalIgnoreCase) || string.Equals(status, "PENDING", StringComparison.OrdinalIgnoreCase))
                    update = new VerificationUpdate("Pending", status, null, null, null, null);   // keeps the UPI link stored at creation
                else if (string.Equals(status, "EXPIRED", StringComparison.OrdinalIgnoreCase))
                    update = new VerificationUpdate("Failed", status, Raw(root, "ref_id"), null, response.Body, "The UPI link expired before the payment was made.");
                else if (!string.IsNullOrWhiteSpace(status))
                    update = new VerificationUpdate("Failed", status, Raw(root, "ref_id"), Str(root, "name_at_bank"), response.Body, "The payment was not completed.");
                // no status in the body: leave it Pending and read again later
            }
            // a failed status call changes nothing: the verification is still Pending on our side

            await repository.AddAuditAsync(new ApiAuditEntry(txn.Id, Provider, "ReversePennyDropStatus", "GET", response.Url, null, response.Body,
                response.HttpStatus, response.IsSuccess, response.ErrorMessage, response.DurationMs, userId), cancellationToken);
            if (update is not null)
            {
                await repository.UpdateTransactionAsync(txn.Id, update, cancellationToken);
                txn = await repository.GetByIdAsync(id, cancellationToken) ?? txn;
            }
        }
        return Map(txn);
    }

    public async Task<VerificationResponse?> GetLatestValidLinkedAsync(string linkedType, Guid linkedId, string verificationType, CancellationToken cancellationToken = default)
    {
        var rows = await repository.GetLinkedAsync(VerificationLinks.Canonical(linkedType) ?? linkedType, linkedId, cancellationToken);
        var latest = rows.Where(r => r.VerificationType == verificationType && r.Status == "Valid").OrderByDescending(r => r.CreatedOn).FirstOrDefault();
        return latest is null ? null : Map(latest);
    }

    public async Task RecordWebhookAsync(string body, CancellationToken cancellationToken = default)
    {
        Guid? transactionId = null;
        if (TryParse(body, out var root))
        {
            var verificationId = Str(root, "verification_id")
                ?? (root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Object ? Str(data, "verification_id") : null);
            if (verificationId is not null)
                transactionId = (await repository.GetByVerificationIdAsync(Provider, ReversePennyDrop, verificationId, cancellationToken))?.Id;
        }
        await repository.AddAuditAsync(new ApiAuditEntry(transactionId, Provider, "Webhook", "POST", null, body, null, 200, true, null, null, null), cancellationToken);
    }

    // ---- helpers ----
    private async Task<Result<VerificationResponse>> RunAsync(
        NewVerificationTransaction txn, string operation, HttpMethod method, string path, object body, object auditBody,
        Func<JsonElement, string, VerificationUpdate> onSuccess, CancellationToken cancellationToken)
    {
        await repository.AddTransactionAsync(txn, cancellationToken);
        var response = await cashfree.SendAsync(method, path, body, cancellationToken);

        var update = response.IsSuccess && TryParse(response.Body, out var root)
            ? onSuccess(root, response.Body!)
            : new VerificationUpdate(
                response.HttpStatus is 400 or 404 or 422 ? "Invalid" : "Failed",
                response.HttpStatus?.ToString(), null, null, null, response.ErrorMessage ?? "Cashfree did not return a result.");

        await repository.AddAuditAsync(new ApiAuditEntry(txn.Id, Provider, operation, method.Method, response.Url,
            JsonSerializer.Serialize(auditBody), response.Body, response.HttpStatus, response.IsSuccess,
            update.ErrorMessage, response.DurationMs, txn.RequestedBy), cancellationToken);
        await repository.UpdateTransactionAsync(txn.Id, update, cancellationToken);

        var saved = await repository.GetByIdAsync(txn.Id, cancellationToken);
        if (saved is null) return new RecordNotFoundError("Verification not found");
        return Map(saved);
    }

    internal static VerificationResponse Map(VerificationTransactionResult t)
    {
        JsonElement? result = null;
        if (TryParse(t.ResultJson, out var root)) result = root;
        return new VerificationResponse(t.Id, t.Provider, t.VerificationType, t.VerificationId, t.ProviderReferenceId, t.Status,
            t.ProviderStatus, t.InputIdentifier, t.InputName, t.ResultName, t.ErrorMessage, result, t.LinkedType, t.LinkedId,
            t.CreatedOn, t.CompletedOn);
    }

    private static string NewVerificationId() => Guid.NewGuid().ToString("N");

    private static string MaskTail(string value, int keep) =>
        value.Length <= keep ? value : new string('X', value.Length - keep) + value[^keep..];

    private static bool TryParse(string? json, out JsonElement root)
    {
        root = default;
        if (string.IsNullOrWhiteSpace(json)) return false;
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return false;
            root = doc.RootElement.Clone();
            return true;
        }
        catch (JsonException) { return false; }
    }

    private static string? Str(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    // a number or a string, as text (Cashfree's reference ids are numbers in some answers and strings in others)
    private static string? Raw(JsonElement e, string name)
    {
        if (!e.TryGetProperty(name, out var v)) return null;
        return v.ValueKind switch
        {
            JsonValueKind.String => v.GetString(),
            JsonValueKind.Number => v.GetRawText(),
            _ => null
        };
    }
}
