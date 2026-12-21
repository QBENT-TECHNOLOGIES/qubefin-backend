namespace QubeFin.Global.Application.Members.Aadhaar;

// Aadhaar eKYC (OTP based). The real provider (Protean / UIDAI) is not wired yet: MockAadhaarEkycProvider answers for now.
public interface IAadhaarEkycProvider
{
    // true while the answers are made up (no call to UIDAI)
    bool IsMock { get; }
    Task<AadhaarOtpResult> SendOtpAsync(string aadhaarNumber, CancellationToken cancellationToken = default);
    Task<AadhaarEkycResult> VerifyOtpAsync(string referenceId, string aadhaarNumber, string otp, AadhaarMemberHint hint, CancellationToken cancellationToken = default);
}

public record AadhaarOtpResult(bool Sent, string? ReferenceId, string? MaskedMobile, int ExpiresInSeconds, string? Message);

public record AadhaarEkycResult(bool Verified, string? Message, AadhaarEkycDetails? Details);

public record AadhaarEkycDetails(
    string Name,
    DateOnly? DateOfBirth,
    string? Gender,
    string? CareOf,
    string? Address,
    string? PinCode,
    string MaskedAadhaar,
    string? MobileLinked,
    string? Photo);

// What the mock uses to build its answer (the member's own record)
public record AadhaarMemberHint(string FullName, DateOnly? DateOfBirth, string? Gender, string? GuardianName, string? MobileNo);

// Mock: any 12-digit number gets an OTP, the OTP 123456 is accepted, and the member's own name, birth date and gender come back.
internal sealed class MockAadhaarEkycProvider : IAadhaarEkycProvider
{
    public const string MockOtp = "123456";
    private const int OtpValidSeconds = 600;

    public bool IsMock => true;

    public Task<AadhaarOtpResult> SendOtpAsync(string aadhaarNumber, CancellationToken cancellationToken = default) =>
        Task.FromResult(new AadhaarOtpResult(true, $"MOCK-{Guid.NewGuid():N}", "XXXXXXX" + aadhaarNumber[^3..], OtpValidSeconds,
            $"Mock eKYC: use OTP {MockOtp}."));

    public Task<AadhaarEkycResult> VerifyOtpAsync(string referenceId, string aadhaarNumber, string otp, AadhaarMemberHint hint, CancellationToken cancellationToken = default)
    {
        if (!referenceId.StartsWith("MOCK-", StringComparison.Ordinal))
            return Task.FromResult(new AadhaarEkycResult(false, "The OTP request was not found. Send the OTP again.", null));
        if (otp != MockOtp)
            return Task.FromResult(new AadhaarEkycResult(false, "The OTP is not correct.", null));

        var details = new AadhaarEkycDetails(
            hint.FullName,
            hint.DateOfBirth,
            hint.Gender,
            hint.GuardianName,
            null,               // the mock has no address: the member's address is not changed
            null,
            AadhaarText.Mask(aadhaarNumber),
            hint.MobileNo is { Length: >= 3 } m ? "XXXXXXX" + m[^3..] : null,
            null);
        return Task.FromResult(new AadhaarEkycResult(true, "Mock eKYC: details are taken from the member record.", details));
    }
}

public static class AadhaarText
{
    public static string Digits(string? value) => new((value ?? string.Empty).Where(char.IsDigit).ToArray());

    public static string Mask(string aadhaarNumber) => "XXXX XXXX " + aadhaarNumber[^4..];

    // The database keeps the full number; an API that is only for viewing returns it masked (XXXX XXXX 1234).
    public static string? MaskForView(string? aadhaarNumber)
    {
        var digits = Digits(aadhaarNumber);
        return digits.Length >= 4 ? Mask(digits) : null;
    }
}
