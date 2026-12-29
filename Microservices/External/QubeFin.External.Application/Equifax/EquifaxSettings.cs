namespace QubeFin.External.Application.Equifax;

// Bound to the "Equifax" configuration section. Every value is set in appsettings of the External API (never in code).
public class EquifaxSettings
{
    public string? TokenUrl { get; set; }          // OAuth token endpoint
    public string? ReportUrl { get; set; }         // cir360Report endpoint
    public string? ClientId { get; set; }          // OAuth client id (Basic auth)
    public string? ClientSecret { get; set; }      // OAuth client secret (Basic auth)
    public string? Scope { get; set; }             // OAuth scope
    public string? CustomerId { get; set; }
    public string? UserId { get; set; }
    public string? Password { get; set; }
    public string? MemberNumber { get; set; }
    public string? SecurityCode { get; set; }
    public string ProductVersion { get; set; } = "4.8";
    public string ProductCode { get; set; } = "CCR";
    public string InquiryPurpose { get; set; } = "00";
    public string ScoreType { get; set; } = "ERS";
    public string ScoreVersion { get; set; } = "4.0";

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(TokenUrl) && !string.IsNullOrWhiteSpace(ReportUrl) &&
        !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret) &&
        !string.IsNullOrWhiteSpace(Scope) && !string.IsNullOrWhiteSpace(CustomerId) &&
        !string.IsNullOrWhiteSpace(UserId) && !string.IsNullOrWhiteSpace(Password) &&
        !string.IsNullOrWhiteSpace(MemberNumber) && !string.IsNullOrWhiteSpace(SecurityCode);
}
