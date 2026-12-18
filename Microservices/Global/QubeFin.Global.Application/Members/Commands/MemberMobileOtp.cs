using System.Security.Cryptography;
using System.Text;
using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.External.Application.Sms;
using QubeFin.Global.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Global.Application.Members.Commands;

// Mobile verification of a member: the OTP goes by SMS to the member's MobileNo and, when it is entered right,
// IsMobileVerified is set. At most two members can have the same mobile number.
public static class MemberMobileOtp
{
    public const int MaxMembersPerMobile = 2;
    public const int ValidMinutes = 10;
    public const int MaxAttempts = 5;
    public const int ResendAfterSeconds = 30;

    public static string Hash(Guid id, string otp) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{id:N}:{otp}")));

    public static string Mask(string mobile) => mobile.Length <= 4 ? mobile : new string('X', mobile.Length - 4) + mobile[^4..];
}

#region --- SEND OTP ---
// MobileNo: when the member's mobile was corrected on the consent step, it is saved (and stays unverified) once the SMS is accepted.
public record SendMemberMobileOtpCommand(Guid UserId, Guid MemberId, string? MobileNo = null) : IRequest<Result<MemberMobileOtpResponse>>;

public record MemberMobileOtpResponse(string MaskedMobile, int ExpiresInSeconds);

public class SendMemberMobileOtpCommandValidator : AbstractValidator<SendMemberMobileOtpCommand>
{
    public SendMemberMobileOtpCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.MobileNo).Matches("^[6-9][0-9]{9}$").WithMessage("Mobile number must be 10 digits.")
            .When(v => !string.IsNullOrWhiteSpace(v.MobileNo));
    }
}

internal sealed class SendMemberMobileOtpCommandHandler(
    IMemberRepository memberRepository,
    IMobileOtpRepository otpRepository,
    IUnitOfWork unitOfWork,
    ISmsService smsService) : IRequestHandler<SendMemberMobileOtpCommand, Result<MemberMobileOtpResponse>>
{
    public async Task<Result<MemberMobileOtpResponse>> Handle(SendMemberMobileOtpCommand command, CancellationToken cancellationToken)
    {
        var member = await memberRepository.GetMemberEntityAsync(command.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");
        if (member.IsMobileVerified) return new ValidationError("The mobile number is already verified.");

        var mobile = member.MobileNo.Trim();
        var corrected = command.MobileNo?.Trim();
        if (!string.IsNullOrEmpty(corrected) && corrected != mobile)
        {
            mobile = corrected;
        }

        if (await otpRepository.CountOtherMembersWithMobileAsync(member.Id, mobile, cancellationToken) >= MemberMobileOtp.MaxMembersPerMobile)
            return new ValidationError($"This mobile number is already used by {MemberMobileOtp.MaxMembersPerMobile} members. Use a different mobile number.");

        var latest = await otpRepository.GetLatestPendingAsync(member.Id, mobile, cancellationToken);
        if (latest is not null && (DateTime.Now - latest.GenerationDateTime).TotalSeconds < MemberMobileOtp.ResendAfterSeconds)
            return new ValidationError($"Wait {MemberMobileOtp.ResendAfterSeconds} seconds before asking for a new OTP.");

        var otp = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        if (!await smsService.SendOtpAsync(mobile, otp, cancellationToken))
            return new ValidationError("The OTP could not be sent. Please try again.");

        if (member.MobileNo.Trim() != mobile)
        {
            member.MobileNo = mobile;
            member.LastModifiedBy = command.UserId;
            member.LastModifiedOn = DateTime.Now;
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var id = Guid.NewGuid();
        var now = DateTime.Now;
        await otpRepository.AddAsync(id, member.Id, mobile, MemberMobileOtp.Hash(id, otp), now, now.AddMinutes(MemberMobileOtp.ValidMinutes), cancellationToken);
        return Result.Ok(new MemberMobileOtpResponse(MemberMobileOtp.Mask(mobile), MemberMobileOtp.ValidMinutes * 60));
    }
}
#endregion

#region --- VERIFY OTP ---
public record VerifyMemberMobileOtpCommand(Guid UserId, Guid MemberId, string? Otp) : IRequest<Result<string>>;

public class VerifyMemberMobileOtpCommandValidator : AbstractValidator<VerifyMemberMobileOtpCommand>
{
    public VerifyMemberMobileOtpCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
        RuleFor(v => v.Otp).NotEmpty().WithMessage("OTP is required.")
            .Matches("^[0-9]{6}$").WithMessage("OTP must be 6 digits.");
    }
}

internal sealed class VerifyMemberMobileOtpCommandHandler(
    IMemberRepository memberRepository,
    IMobileOtpRepository otpRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<VerifyMemberMobileOtpCommand, Result<string>>
{
    public async Task<Result<string>> Handle(VerifyMemberMobileOtpCommand command, CancellationToken cancellationToken)
    {
        var member = await memberRepository.GetMemberEntityAsync(command.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found");
        if (member.IsMobileVerified) return Result.Ok("The mobile number is already verified.");

        var otp = await otpRepository.GetLatestPendingAsync(member.Id, member.MobileNo.Trim(), cancellationToken);
        if (otp is null) return new ValidationError("Send the OTP first.");
        if (otp.ExpirationDateTime < DateTime.Now) return new ValidationError("The OTP has expired. Send a new one.");
        if (otp.AttemptCount >= MemberMobileOtp.MaxAttempts) return new ValidationError("Too many wrong attempts. Send a new OTP.");

        var expected = MemberMobileOtp.Hash(otp.Id, command.Otp!);
        if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(otp.OtpHash)))
        {
            await otpRepository.AddAttemptAsync(otp.Id, cancellationToken);
            return new ValidationError("The OTP is not correct.");
        }

        await otpRepository.MarkVerifiedAsync(otp.Id, cancellationToken);
        member.IsMobileVerified = true;
        member.LastModifiedBy = command.UserId;
        member.LastModifiedOn = DateTime.Now;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok("Mobile number verified.");
    }
}
#endregion
