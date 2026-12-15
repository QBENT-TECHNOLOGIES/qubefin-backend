using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Global.Application.Members.Aadhaar;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Application.Members.Commands;

#region --- SEND OTP ---
// Step 1 + 2 of the Aadhaar eKYC: the member has heard the consent, the OTP goes to the Aadhaar-linked mobile.
public record SendMemberAadhaarOtpCommand(Guid UserId, Guid MemberId, string? AadhaarNumber, string? MobileNo, bool Consent)
    : IRequest<Result<MemberAadhaarOtpResponse>>;

public record MemberAadhaarOtpResponse(string ReferenceId, string? MaskedMobile, int ExpiresInSeconds, bool IsMock, string? Message);

public class SendMemberAadhaarOtpCommandValidator : AbstractValidator<SendMemberAadhaarOtpCommand>
{
    public SendMemberAadhaarOtpCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.Consent).Equal(true).WithMessage("The member's consent is required.");
        RuleFor(v => AadhaarText.Digits(v.AadhaarNumber)).Matches("^[2-9][0-9]{11}$").WithMessage("Aadhaar number must be 12 digits.");
        RuleFor(v => v.MobileNo).Matches("^[6-9][0-9]{9}$").WithMessage("Mobile number must be 10 digits.")
            .When(v => !string.IsNullOrWhiteSpace(v.MobileNo));
    }
}

internal sealed class SendMemberAadhaarOtpCommandHandler(QubeFinDataContext context, IAadhaarEkycProvider provider)
    : IRequestHandler<SendMemberAadhaarOtpCommand, Result<MemberAadhaarOtpResponse>>
{
    public async Task<Result<MemberAadhaarOtpResponse>> Handle(SendMemberAadhaarOtpCommand command, CancellationToken cancellationToken)
    {
        if (await MemberApplicationForm.IsLockedAsync(context, command.MemberId, cancellationToken))
            return new ValidationError("Upload the signed Member Application Form first.");

        var member = await context.TblMembers.AsNoTracking().FirstOrDefaultAsync(m => m.Id == command.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");

        var aadhaar = AadhaarText.Digits(command.AadhaarNumber);
        if (MemberAadhaar.Conflicts(member.AadharNo, aadhaar))
            return new ValidationError("The Aadhaar number does not match the one on the member's record.");

        var sent = await provider.SendOtpAsync(aadhaar, cancellationToken);
        if (!sent.Sent || string.IsNullOrWhiteSpace(sent.ReferenceId))
            return new ValidationError(sent.Message ?? "The OTP could not be sent.");

        return Result.Ok(new MemberAadhaarOtpResponse(sent.ReferenceId, sent.MaskedMobile, sent.ExpiresInSeconds, provider.IsMock, sent.Message));
    }
}
#endregion

#region --- VERIFY OTP ---
// Step 3: the OTP is checked and the eKYC details come back. When verified, the Aadhaar document is saved on the member
// as verified (number masked) and the member is marked Aadhaar verified.
public record VerifyMemberAadhaarOtpCommand(Guid UserId, Guid MemberId, string? ReferenceId, string? AadhaarNumber, string? Otp)
    : IRequest<Result<MemberAadhaarVerifyResponse>>;

public record MemberAadhaarVerifyResponse(bool Verified, bool IsMock, string? Message, AadhaarEkycDetails? Details, bool DocumentSaved);

public class VerifyMemberAadhaarOtpCommandValidator : AbstractValidator<VerifyMemberAadhaarOtpCommand>
{
    public VerifyMemberAadhaarOtpCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.ReferenceId).NotEmpty().WithMessage("Reference Id is required.");
        RuleFor(v => AadhaarText.Digits(v.AadhaarNumber)).Matches("^[2-9][0-9]{11}$").WithMessage("Aadhaar number must be 12 digits.");
        RuleFor(v => v.Otp).NotEmpty().WithMessage("OTP is required.")
            .Matches("^[0-9]{6}$").WithMessage("OTP must be 6 digits.");
    }
}

internal sealed class VerifyMemberAadhaarOtpCommandHandler(QubeFinDataContext context, IUnitOfWork unitOfWork, IAadhaarEkycProvider provider)
    : IRequestHandler<VerifyMemberAadhaarOtpCommand, Result<MemberAadhaarVerifyResponse>>
{
    public async Task<Result<MemberAadhaarVerifyResponse>> Handle(VerifyMemberAadhaarOtpCommand command, CancellationToken cancellationToken)
    {
        if (await MemberApplicationForm.IsLockedAsync(context, command.MemberId, cancellationToken))
            return new ValidationError("Upload the signed Member Application Form first.");

        var member = await context.TblMembers.FirstOrDefaultAsync(m => m.Id == command.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");

        var aadhaar = AadhaarText.Digits(command.AadhaarNumber);
        if (MemberAadhaar.Conflicts(member.AadharNo, aadhaar))
            return new ValidationError("The Aadhaar number does not match the one on the member's record.");

        var aadhaarType = await MemberAadhaar.DocumentTypeAsync(context, cancellationToken);
        if (aadhaarType.IsFailed) return Result.Fail<MemberAadhaarVerifyResponse>(aadhaarType.Errors);

        var hint = new AadhaarMemberHint(member.FullName, member.DateOfBirth, member.Gender, member.GuardianName ?? member.SpouseName, member.MobileNo);
        var ekyc = await provider.VerifyOtpAsync(command.ReferenceId!, aadhaar, command.Otp!, hint, cancellationToken);
        if (!ekyc.Verified || ekyc.Details is null)
            return Result.Ok(new MemberAadhaarVerifyResponse(false, provider.IsMock, ekyc.Message, null, false));

        var now = DateTime.Now;
        var document = await context.TblMemberDocuments
            .FirstOrDefaultAsync(d => d.MemberId == command.MemberId && d.CoBorrowerId == null && d.KycDocumentId == aadhaarType.Value.Id, cancellationToken);
        if (document is null)
        {
            document = new TblMemberDocument
            {
                Id = Guid.NewGuid(),
                MemberId = command.MemberId,
                KycDocumentId = aadhaarType.Value.Id,
                CreatedBy = command.UserId,
                CreatedOn = now
            };
            context.TblMemberDocuments.Add(document);
        }
        else
        {
            document.LastModifiedBy = command.UserId;
            document.LastModifiedOn = now;
        }
        // only the last 4 digits are kept
        document.DocumentNo = ekyc.Details.MaskedAadhaar.Replace(" ", string.Empty);
        document.IsVerify = true;
        document.Remarks = provider.IsMock
            ? $"Mock Aadhaar eKYC on {now:dd-MMM-yyyy HH:mm} (not checked with UIDAI)"
            : $"Aadhaar eKYC (ref {command.ReferenceId}) on {now:dd-MMM-yyyy HH:mm}";

        member.IsAadharVerified = true;
        member.LastModifiedBy = command.UserId;
        member.LastModifiedOn = now;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(new MemberAadhaarVerifyResponse(true, provider.IsMock, ekyc.Message, ekyc.Details, true));
    }
}
#endregion

internal static class MemberAadhaar
{
    // The member's stored number may be full, masked or empty: only a different full number (or different last 4) is a conflict.
    public static bool Conflicts(string? stored, string entered)
    {
        var digits = AadhaarText.Digits(stored);
        if (digits.Length == 12) return digits != entered;
        if (digits.Length == 4 && (stored ?? string.Empty).Contains('X', StringComparison.OrdinalIgnoreCase)) return !entered.EndsWith(digits, StringComparison.Ordinal);
        return false;
    }

    // The Aadhaar document type (found by name, as the KYC screen does)
    public static async Task<Result<TblKycDocument>> DocumentTypeAsync(QubeFinDataContext context, CancellationToken cancellationToken)
    {
        var types = await context.TblKycDocuments.AsNoTracking()
            .Where(k => k.Name.ToLower().Contains("aadhar") || k.Name.ToLower().Contains("aadhaar"))
            .ToListAsync(cancellationToken);
        if (types.Count == 0) return new ValidationError("The Aadhaar document type is not set up.");
        if (types.Count > 1) return new ValidationError("More than one Aadhaar document type exists.");
        return types[0];
    }
}
