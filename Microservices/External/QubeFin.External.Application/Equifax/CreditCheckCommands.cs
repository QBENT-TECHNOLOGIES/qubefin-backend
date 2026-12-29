using System.Text.Json;
using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Options;
using QubeFin.Core.Results;
using QubeFin.External.Persistence.Repositories;

namespace QubeFin.External.Application.Equifax;

// What the mobile app gets back after a credit check (the full report is stored in the TblCreditBureauReport tables).
public record CreditCheckResponse(
    Guid ReportId,
    string? ConsumerFullName,
    int? CreditScore,
    string? CreditScoreVersion,
    int? MicrofinanceScore,
    int? NoOfActiveAccounts,
    int? NoOfPastDueAccounts,
    decimal? TotalOutstandingBalanceAmount,
    decimal? TotalMonthlyInstallmentAmount,
    string? ReportOrderNumber,
    bool HasReportPdf,
    DateTime CheckedOn);

#region COMMAND

// Runs the Equifax credit check of a member and stores the report. LoanApplicationId is optional: without it the report is
// linked to the member's latest loan application.
public record RunCreditCheckCommand(Guid UserId, Guid MemberId, Guid? LoanApplicationId) : IRequest<Result<CreditCheckResponse>>;

#endregion

#region VALIDATION

public class RunCreditCheckCommandValidator : AbstractValidator<RunCreditCheckCommand>
{
    public RunCreditCheckCommandValidator()
    {
        RuleFor(x => x.MemberId).NotEmpty().WithMessage("Member is required.");
    }
}

#endregion

#region HANDLER

internal sealed class RunCreditCheckCommandHandler(
    IEquifaxClient equifax,
    ICreditBureauRepository repository,
    IVerificationRepository auditRepository,
    IOptions<EquifaxSettings> options) : IRequestHandler<RunCreditCheckCommand, Result<CreditCheckResponse>>
{
    private const string Provider = "Equifax";
    private readonly EquifaxSettings _settings = options.Value;

    // Equifax wants the state as a two letter code
    private static readonly Dictionary<string, string> StateCodes = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Andaman and Nicobar Islands"] = "AN", ["Andhra Pradesh"] = "AP", ["Arunachal Pradesh"] = "AR", ["Assam"] = "AS", ["Bihar"] = "BR",
        ["Chandigarh"] = "CH", ["Chhattisgarh"] = "CG", ["Dadra and Nagar Haveli and Daman and Diu"] = "DN", ["Delhi"] = "DL", ["Goa"] = "GA",
        ["Gujarat"] = "GJ", ["Haryana"] = "HR", ["Himachal Pradesh"] = "HP", ["Jammu and Kashmir"] = "JK", ["Jharkhand"] = "JH", ["Karnataka"] = "KA",
        ["Kerala"] = "KL", ["Ladakh"] = "LA", ["Lakshadweep"] = "LD", ["Madhya Pradesh"] = "MP", ["Maharashtra"] = "MH", ["Manipur"] = "MN",
        ["Meghalaya"] = "ML", ["Mizoram"] = "MZ", ["Nagaland"] = "NL", ["Odisha"] = "OR", ["Puducherry"] = "PY", ["Punjab"] = "PB",
        ["Rajasthan"] = "RJ", ["Sikkim"] = "SK", ["Tamil Nadu"] = "TN", ["Telangana"] = "TS", ["Tripura"] = "TR", ["Uttar Pradesh"] = "UP",
        ["Uttarakhand"] = "UK", ["West Bengal"] = "WB"
    };

    public async Task<Result<CreditCheckResponse>> Handle(RunCreditCheckCommand command, CancellationToken cancellationToken)
    {
        var member = await repository.GetMemberInputAsync(command.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");

        // what Equifax needs to find the person
        var missing = new List<string>();
        if (member.DateOfBirth is null) missing.Add("date of birth");
        if (string.IsNullOrWhiteSpace(member.MobileNo)) missing.Add("mobile number");
        if (string.IsNullOrWhiteSpace(member.AddressLine)) missing.Add("address");
        if (string.IsNullOrWhiteSpace(member.PinCode)) missing.Add("PIN code");
        var stateCode = member.StateName is not null && StateCodes.TryGetValue(member.StateName.Trim(), out var code) ? code : null;
        if (stateCode is null) missing.Add("state of the permanent address");
        if (missing.Count > 0) return new ValidationError($"Credit check needs the member's {string.Join(", ", missing)}.");

        var header = new Dictionary<string, object?>
        {
            ["CustomerId"] = _settings.CustomerId,
            ["UserId"] = _settings.UserId,
            ["Password"] = _settings.Password,
            ["MemberNumber"] = _settings.MemberNumber,
            ["SecurityCode"] = _settings.SecurityCode,
            ["ProductVersion"] = _settings.ProductVersion,
            ["CustRefField"] = member.Code,
            ["ProductCode"] = new[] { _settings.ProductCode }
        };
        object BuildRequest(Dictionary<string, object?> requestHeader) => new Dictionary<string, object?>
        {
            ["RequestHeader"] = requestHeader,
            ["RequestBody"] = BuildBody(member, stateCode!),
            ["Score"] = new[] { new { Type = _settings.ScoreType, Version = _settings.ScoreVersion } }
        };

        var response = await equifax.GetReportAsync(BuildRequest(header), cancellationToken);

        // the audit log never keeps the credentials, and keeps the answer only when the call failed (it is large)
        var logged = new Dictionary<string, object?>(header) { ["Password"] = "***", ["SecurityCode"] = "***" };
        await auditRepository.AddAuditAsync(new ApiAuditEntry(null, Provider, "Cir360Report", "POST", response.Url,
            JsonSerializer.Serialize(BuildRequest(logged)), response.IsSuccess ? null : Truncate(response.Body), response.HttpStatus, response.IsSuccess,
            response.IsSuccess ? null : response.Error ?? $"Equifax returned HTTP {response.HttpStatus}.", response.DurationMs, command.UserId), cancellationToken);

        if (!response.IsSuccess || string.IsNullOrWhiteSpace(response.Body))
            return Result.Fail(new Error(response.Error ?? $"The credit check failed (Equifax returned HTTP {response.HttpStatus})."));

        var organizationId = await repository.GetOrCreateOrganizationAsync(Provider, command.UserId, cancellationToken);
        MappedReport? mapped;
        try { mapped = EquifaxReportMapper.Map(response.Body, organizationId, member.MemberId, command.UserId); }
        catch (JsonException) { return Result.Fail(new Error("Equifax sent a report that could not be read.")); }
        if (mapped is null) return new RecordNotFoundError("Equifax has no credit record for this member.");

        await repository.SaveReportAsync(mapped.Report, mapped.Pdf, command.LoanApplicationId, cancellationToken);

        var r = mapped.Report;
        return new CreditCheckResponse(r.Id, r.ConsumerFullName, r.CreditScore, r.CreditScoreVersion, r.MicrofinanceScore, r.NoOfActiveAccounts,
            r.NoOfPastDueAccounts, r.TotalOutstandingBalanceAmount, r.TotalMonthlyInstallmentAmount, r.ReportOrderNumber, r.ReportPdfFileName is not null, r.CreatedOn);
    }

    private object BuildBody(MemberCreditInput m, string stateCode)
    {
        var body = new Dictionary<string, object?>
        {
            ["InquiryPurpose"] = _settings.InquiryPurpose,
            ["FirstName"] = m.FirstName.Trim(),
            ["MiddleName"] = m.MiddleName?.Trim() ?? string.Empty,
            ["LastName"] = m.LastName?.Trim() ?? string.Empty,
            ["DOB"] = m.DateOfBirth!.Value.ToString("yyyy-MM-dd"),
            ["InquiryAddresses"] = new[] { new { seq = "1", AddressType = new[] { "H" }, AddressLine1 = m.AddressLine, State = stateCode, Postal = m.PinCode!.Trim() } },
            ["InquiryPhones"] = new[] { new { seq = "1", Number = m.MobileNo!.Trim(), PhoneType = new[] { "M" } } },
            ["IDDetails"] = string.IsNullOrWhiteSpace(m.PanNo)
                ? Array.Empty<object>()
                : new object[] { new { seq = "1", IDType = "T", IDValue = m.PanNo.Trim().ToUpperInvariant(), Source = "Inquiry" } },
            // asks Equifax to send the report as a PDF too
            ["CustomFields"] = new[] { new { key = "EmbeddedPdf", value = "Y" } }
        };
        if (!string.IsNullOrWhiteSpace(m.FamilyMemberName))
            body["MFIDetails"] = new { FamilyDetails = new[] { new { seq = "1", AdditionalNameType = "K01", AdditionalName = m.FamilyMemberName.Trim() } } };
        return body;
    }

    private static string? Truncate(string? text) => text is { Length: > 4000 } ? text[..4000] : text;
}

#endregion
