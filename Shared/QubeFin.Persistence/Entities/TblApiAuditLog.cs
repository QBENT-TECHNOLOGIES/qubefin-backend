using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblApiAuditLog
{
    public Guid Id { get; set; }

    public Guid? TransactionId { get; set; }

    public string Provider { get; set; } = null!;

    public string Operation { get; set; } = null!;

    public string? HttpMethod { get; set; }

    public string? Url { get; set; }

    public string? RequestJson { get; set; }

    public string? ResponseJson { get; set; }

    public int? HttpStatus { get; set; }

    public bool IsSuccess { get; set; }

    public string? ErrorMessage { get; set; }

    public int? DurationMs { get; set; }

    public Guid? CalledBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public virtual TblVerificationTransaction? Transaction { get; set; }
}
