using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblVerificationTransaction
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

    public virtual ICollection<TblApiAuditLog> TblApiAuditLogs { get; set; } = new List<TblApiAuditLog>();

    public virtual ICollection<TblApplicationBankAccount> TblApplicationBankAccounts { get; set; } = new List<TblApplicationBankAccount>();
}
