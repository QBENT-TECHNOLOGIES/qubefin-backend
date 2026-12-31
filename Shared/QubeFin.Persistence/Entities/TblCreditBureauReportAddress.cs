using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportAddress
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportId { get; set; }

    public DateOnly? ReportedDate { get; set; }

    public string? FullAddress { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public virtual TblCreditBureauReport CreditBureauReport { get; set; } = null!;
}
