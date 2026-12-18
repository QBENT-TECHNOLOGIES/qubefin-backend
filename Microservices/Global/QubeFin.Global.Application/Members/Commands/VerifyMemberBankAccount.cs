using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.External.Application.Verifications;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members.Commands;

#region --- COMMAND ---
// Instant penny drop: the member's disbursal account is checked with Cashfree (Bank Account Verification Sync, Rs 1 credited).
// When the account is Valid it becomes the member's active bank account; the previous active account is deactivated.
public record VerifyMemberBankAccountCommand(
    Guid UserId,
    Guid MemberId,
    string? AccountNumber,
    string? Ifsc,
    string? AccountHolderName,
    string? AccountType,
    string? Phone) : IRequest<Result<MemberBankVerifyResponse>>;
#endregion

#region --- RESPONSE ---
public record MemberBankVerifyResponse(
    VerificationResponse Verification,
    decimal? NameMatchScore,
    bool NameMatches,
    bool Saved,
    MemberBankAccountResponse? BankAccount);
#endregion

#region --- VALIDATOR ---
public class VerifyMemberBankAccountCommandValidator : AbstractValidator<VerifyMemberBankAccountCommand>
{
    public VerifyMemberBankAccountCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.AccountNumber).NotEmpty().WithMessage("Bank account number is required.")
            .Matches("^[0-9]{9,18}$").WithMessage("Bank account number must be 9 to 18 digits.");
        RuleFor(v => v.Ifsc).NotEmpty().WithMessage("IFSC is required.")
            .Matches("^[A-Za-z]{4}0[A-Za-z0-9]{6}$").WithMessage("IFSC is not valid.");
        RuleFor(v => v.AccountHolderName).NotEmpty().WithMessage("Account holder name is required.")
            .MaximumLength(200).WithMessage("Account holder name can be at most 200 characters.");
        RuleFor(v => v.AccountType).Must(t => MemberBankAccounts.AccountTypes.Contains(t!, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Account type must be Savings or Current.")
            .When(v => !string.IsNullOrWhiteSpace(v.AccountType));
        RuleFor(v => v.Phone).Matches("^[0-9]{10}$").WithMessage("Phone must be 10 digits.")
            .When(v => !string.IsNullOrWhiteSpace(v.Phone));
    }
}
#endregion

#region --- HANDLER ---
internal sealed class VerifyMemberBankAccountCommandHandler(
    IMemberRepository memberRepository,
    IUnitOfWork unitOfWork,
    IVerificationService verificationService)
    : IRequestHandler<VerifyMemberBankAccountCommand, Result<MemberBankVerifyResponse>>
{
    public async Task<Result<MemberBankVerifyResponse>> Handle(VerifyMemberBankAccountCommand command, CancellationToken cancellationToken)
    {
        if (await memberRepository.IsApplicationFormLockedAsync(command.MemberId, MemberApplicationForm.KycDocumentName, cancellationToken))
            return new ValidationError("Upload the signed Member Application Form first.");

        var member = await memberRepository.GetMemberEntityNoTrackingAsync(command.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");

        var account = command.AccountNumber!.Trim();
        var ifsc = command.Ifsc!.Trim().ToUpperInvariant();
        var holder = command.AccountHolderName!.Trim();
        var phone = string.IsNullOrWhiteSpace(command.Phone) ? member.MobileNo : command.Phone.Trim();

        var verified = await verificationService.VerifyBankAccountAsync(
            new BankAccountVerifyRequest(BankVerificationMode.Instant, account, ifsc, holder, phone, null, "Member", command.MemberId),
            command.UserId, cancellationToken);
        if (verified.IsFailed) return Result.Fail<MemberBankVerifyResponse>(verified.Errors);

        var verification = verified.Value;
        var result = verification.Result;
        var score = MemberBankAccountSaver.Decimal(result, "name_match_score");
        var matchResult = MemberBankAccountSaver.Str(result, "name_match_result");
        var nameMatches = MemberBankAccountSaver.NameMatches(score, matchResult);

        if (verification.Status != "Valid")
            return Result.Ok(new MemberBankVerifyResponse(verification, score, nameMatches, false, null));

        var bank = await MemberBankAccountSaver.SaveAsync(memberRepository, unitOfWork, new VerifiedBankAccount(
            command.MemberId, command.UserId, account, ifsc, command.AccountType, holder,
            verification.ResultName, score, matchResult,
            MemberBankAccountSaver.Str(result, "bank_name"), MemberBankAccountSaver.Str(result, "branch"),
            MemberBankAccountSaver.Str(result, "city"), MemberBankAccountSaver.Str(result, "utr"),
            verification.Id, verification.CompletedOn), cancellationToken);

        return Result.Ok(new MemberBankVerifyResponse(verification, score, nameMatches, true, MemberBankAccounts.Map(bank, verification.VerificationId)));
    }
}
#endregion
