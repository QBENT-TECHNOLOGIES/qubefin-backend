using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportPhone
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportId { get; set; }

    public int? SequenceNo { get; set; }

    public string? PhoneType { get; set; }

    public string? PhoneNumber { get; set; }

    public DateOnly? ReportedDate { get; set; }

    public virtual TblCreditBureauReport CreditBureauReport { get; set; } = null!;
}
