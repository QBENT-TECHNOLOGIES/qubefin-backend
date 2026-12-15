using System.Globalization;
using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.External.Application.Verifications;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members.Commands;

// Reverse penny drop (Cashfree "UPI link"): no account number is typed. A UPI link / QR code is created, the member
// pays Rs 1 from their own bank app within 10 minutes, and Cashfree reports the account the money came from.
// That account then becomes the member's active bank account, the same as with the instant penny drop.

#region --- COMMANDS ---
public record CreateMemberBankUpiLinkCommand(Guid UserId, Guid MemberId, string? AccountHolderName)
    : IRequest<Result<MemberUpiLinkResponse>>;

// Reads the payment status from Cashfree; when it is paid, saves the account (once).
public record CheckMemberBankUpiLinkCommand(Guid UserId, Guid MemberId, Guid VerificationId)
    : IRequest<Result<MemberBankVerifyResponse>>;
#endregion

#region --- RESPONSE ---
// QrCode is a base64 PNG (no data: prefix). ExpiresInSeconds counts from now (Cashfree: 10 minutes from creation).
public record MemberUpiLinkResponse(
    VerificationResponse Verification,
    string? UpiLink,
    string? Gpay,
    string? PhonePe,
    string? Paytm,
    string? Bhim,
    string? QrCode,
    string? PaymentPageUrl,
    int ExpiresInSeconds);
#endregion

#region --- VALIDATORS ---
public class CreateMemberBankUpiLinkCommandValidator : AbstractValidator<CreateMemberBankUpiLinkCommand>
{
    public CreateMemberBankUpiLinkCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.AccountHolderName).MaximumLength(200).WithMessage("Account holder name can be at most 200 characters.");
    }
}

public class CheckMemberBankUpiLinkCommandValidator : AbstractValidator<CheckMemberBankUpiLinkCommand>
{
    public CheckMemberBankUpiLinkCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.VerificationId).NotEmpty().WithMessage("Verification Id is required.");
    }
}
#endregion

#region --- HANDLERS ---
internal sealed class CreateMemberBankUpiLinkCommandHandler(
    QubeFinDataContext context,
    IVerificationService verificationService)
    : IRequestHandler<CreateMemberBankUpiLinkCommand, Result<MemberUpiLinkResponse>>
{
    private const int LinkLifetimeSeconds = 600;

    public async Task<Result<MemberUpiLinkResponse>> Handle(CreateMemberBankUpiLinkCommand command, CancellationToken cancellationToken)
    {
        if (await MemberApplicationForm.IsLockedAsync(context, command.MemberId, cancellationToken))
            return new ValidationError("Upload the signed Member Application Form first.");

        var member = await context.TblMembers.AsNoTracking()
            .Where(m => m.Id == command.MemberId)
            .Select(m => new { m.FullName })
            .FirstOrDefaultAsync(cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");

        // The name Cashfree matches the payer's name at the bank against
        var name = string.IsNullOrWhiteSpace(command.AccountHolderName) ? member.FullName?.Trim() : command.AccountHolderName.Trim();

        var created = await verificationService.VerifyBankAccountAsync(
            new BankAccountVerifyRequest(BankVerificationMode.UpiLink, null, null, name, null, null, "Member", command.MemberId),
            command.UserId, cancellationToken);
        if (created.IsFailed) return Result.Fail<MemberUpiLinkResponse>(created.Errors);

        var v = created.Value;
        var r = v.Result;
        return Result.Ok(new MemberUpiLinkResponse(
            v,
            MemberBankAccountSaver.Str(r, "upi_link"),
            MemberBankAccountSaver.Str(r, "gpay"),
            MemberBankAccountSaver.Str(r, "phonepe"),
            MemberBankAccountSaver.Str(r, "paytm"),
            MemberBankAccountSaver.Str(r, "bhim"),
            MemberBankAccountSaver.Str(r, "qr_code"),
            MemberBankAccountSaver.Str(r, "url"),
            v.Status == "Pending" ? ExpiresIn(MemberBankAccountSaver.Str(r, "valid_upto")) : 0));
    }

    // valid_upto comes as ISO ("2024-02-13T13:01:44.000Z") or as "2023-11-08 09:32:52" (India time)
    private static int ExpiresIn(string? validUpto)
    {
        DateTimeOffset? until = null;
        if (!string.IsNullOrWhiteSpace(validUpto))
        {
            if (DateTime.TryParseExact(validUpto, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
                until = new DateTimeOffset(local, TimeSpan.FromHours(5.5));
            else if (DateTimeOffset.TryParse(validUpto, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var iso))
                until = iso;
        }
        var seconds = until is null ? LinkLifetimeSeconds : (int)Math.Ceiling((until.Value - DateTimeOffset.UtcNow).TotalSeconds);
        return Math.Clamp(seconds, 0, LinkLifetimeSeconds * 2);
    }
}

internal sealed class CheckMemberBankUpiLinkCommandHandler(
    QubeFinDataContext context,
    IUnitOfWork unitOfWork,
    IVerificationService verificationService)
    : IRequestHandler<CheckMemberBankUpiLinkCommand, Result<MemberBankVerifyResponse>>
{
    public async Task<Result<MemberBankVerifyResponse>> Handle(CheckMemberBankUpiLinkCommand command, CancellationToken cancellationToken)
    {
        var read = await verificationService.GetAsync(command.VerificationId, command.UserId, cancellationToken);
        if (read.IsFailed) return Result.Fail<MemberBankVerifyResponse>(read.Errors);

        var verification = read.Value;
        // Only this member's UPI-link verifications
        if (verification.VerificationType != "ReversePennyDrop"
            || !string.Equals(verification.LinkedType, "Member", StringComparison.OrdinalIgnoreCase)
            || verification.LinkedId != command.MemberId)
            return new RecordNotFoundError("Verification not found");

        var r = verification.Result;
        var score = MemberBankAccountSaver.Decimal(r, "name_match_score");
        var matchResult = MemberBankAccountSaver.Str(r, "name_match_result");
        var nameMatches = MemberBankAccountSaver.NameMatches(score, matchResult);

        if (verification.Status != "Valid")
            return Result.Ok(new MemberBankVerifyResponse(verification, score, nameMatches, false, null));

        // Already saved by an earlier check
        var existing = await context.TblMemberBankAccounts.AsNoTracking()
            .FirstOrDefaultAsync(b => b.VerificationTransactionId == verification.Id, cancellationToken);
        if (existing is not null)
            return Result.Ok(new MemberBankVerifyResponse(verification, score, nameMatches, true, MemberBankAccounts.Map(existing, verification.VerificationId)));

        var account = MemberBankAccountSaver.Str(r, "bank_account");
        var ifsc = MemberBankAccountSaver.Str(r, "ifsc");
        if (account is null || ifsc is null)
            return Result.Ok(new MemberBankVerifyResponse(
                verification with { ErrorMessage = "The payment was received, but Cashfree did not send the account number and IFSC." },
                score, nameMatches, false, null));

        var holder = verification.InputName
            ?? verification.ResultName
            ?? await context.TblMembers.Where(m => m.Id == command.MemberId).Select(m => m.FullName).FirstOrDefaultAsync(cancellationToken)
            ?? string.Empty;

        var bank = await MemberBankAccountSaver.SaveAsync(context, unitOfWork, new VerifiedBankAccount(
            command.MemberId, command.UserId, account, ifsc, MemberBankAccountSaver.Str(r, "account_type"), holder,
            verification.ResultName, score, matchResult, null, null, null,
            MemberBankAccountSaver.Str(r, "utr"), verification.Id, verification.CompletedOn), cancellationToken);

        return Result.Ok(new MemberBankVerifyResponse(verification, score, nameMatches, true, MemberBankAccounts.Map(bank, verification.VerificationId)));
    }
}
#endregion
