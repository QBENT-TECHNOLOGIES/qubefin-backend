namespace QubeFin.Global.Api.Requests
{
    public record MemberUpiLinkBody(string? AccountHolderName);

    public record VoterIdVerifyBody(string? EpicNumber);

    public record MobileOtpSendBody(string? MobileNo);

    public record MobileOtpVerifyBody(string? Otp);

    public record AadhaarOtpBody(string? AadhaarNumber, string? MobileNo, bool Consent);

    public record AadhaarVerifyBody(string? ReferenceId, string? AadhaarNumber, string? Otp);

    public record MemberBankVerifyBody(string? AccountNumber, string? Ifsc, string? AccountHolderName, string? AccountType, string? Phone);
}
