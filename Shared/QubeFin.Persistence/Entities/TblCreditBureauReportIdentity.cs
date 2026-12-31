using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportIdentity
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportId { get; set; }

    public DateOnly? ReportedDate { get; set; }

    public string? IdentityType { get; set; }

    public string? IdentityNumber { get; set; }

    public virtual TblCreditBureauReport CreditBureauReport { get; set; } = null!;
}
