namespace QubeFin.Persistence.Models.External;

// External.USP_GetVerificationTransaction: one verification transaction (keyless).
public class VerificationTransactionResult
{
    public Guid Id { get; set; }
    public string Provider { get; set; } = null!;
    public string VerificationType { get; set; } = null!;
    public string VerificationId { get; set; } = null!;
    public string? ProviderReferenceId { get; set; }
    public string Status { get; set; } = null!;
    public string? ProviderStatus { get; set; }
    public string? InputIdentifier { get; set; }
    public string? InputName { get; set; }
    public string? ResultName { get; set; }
    public string? ResultJson { get; set; }
    public string? ErrorMessage { get; set; }
    public string? LinkedType { get; set; }
    public Guid? LinkedId { get; set; }
    public Guid? RequestedBy { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime? LastModifiedOn { get; set; }
    public DateTime? CompletedOn { get; set; }
}
