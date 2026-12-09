using System.Text.Json;

namespace QubeFin.External.Application.Verifications;

// How an account is verified: Instant = Bank Account Verification Sync (the answer comes back at once),
// UpiLink = Reverse Penny Drop (the account holder pays Rs 1 through a UPI link; the result is read later).
public enum BankVerificationMode
{
    Instant,
    UpiLink
}

public record VoterIdVerifyRequest(string? EpicNumber, string? Name, string? LinkedType, Guid? LinkedId);

// Instant needs BankAccount, Ifsc and Name (Phone optional). UpiLink needs Name (RedirectUrl optional).
public record BankAccountVerifyRequest(
    BankVerificationMode Mode,
    string? BankAccount,
    string? Ifsc,
    string? Name,
    string? Phone,
    string? RedirectUrl,
    string? LinkedType,
    Guid? LinkedId);

// One verification. Status: Pending, Valid, Invalid or Failed. Result is the provider's own answer
// (for a UPI link it holds the links and QR code until the payment is done).
public record VerificationResponse(
    Guid Id,
    string Provider,
    string VerificationType,
    string VerificationId,
    string? ProviderReferenceId,
    string Status,
    string? ProviderStatus,
    string? InputIdentifier,
    string? InputName,
    string? ResultName,
    string? ErrorMessage,
    JsonElement? Result,
    string? LinkedType,
    Guid? LinkedId,
    DateTime CreatedOn,
    DateTime? CompletedOn);

public static class VerificationLinks
{
    // The records a verification can be linked to (optional)
    public static readonly string[] Types = ["Member", "LoanApplication"];

    public static string Message => $"LinkedType ({string.Join(", ", Types)}) and LinkedId must be sent together.";

    // Both empty, or an allowed type together with an id
    public static bool IsValid(string? type, Guid? id) =>
        string.IsNullOrWhiteSpace(type) ? id is null : id is not null && Types.Contains(type.Trim(), StringComparer.OrdinalIgnoreCase);

    // The stored spelling ("member" becomes "Member"); null when nothing was sent
    public static string? Canonical(string? type) =>
        string.IsNullOrWhiteSpace(type) ? null : Types.FirstOrDefault(t => t.Equals(type.Trim(), StringComparison.OrdinalIgnoreCase)) ?? type.Trim();
}
