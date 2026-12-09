namespace QubeFin.External.Application.Cashfree;

// Configuration section "Cashfree": BaseUrl (sandbox: https://sandbox.cashfree.com, live: https://api.cashfree.com),
// ClientId and ClientSecret. The values live in the host's appsettings; they are never stored in the audit log.
public class CashfreeSettings
{
    public string? BaseUrl { get; set; }
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(BaseUrl) && !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);
}
