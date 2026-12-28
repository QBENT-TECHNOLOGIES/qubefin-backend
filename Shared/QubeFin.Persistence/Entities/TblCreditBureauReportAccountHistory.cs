using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportAccountHistory
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportAccountId { get; set; }

    public DateOnly HistoryMonthDate { get; set; }

    public string? PaymentStatus { get; set; }

    public int? DaysPastDue { get; set; }

    public string? AssetClassificationStatus { get; set; }

    public string? SuitFiledStatus { get; set; }

    public virtual TblCreditBureauReportAccount CreditBureauReportAccount { get; set; } = null!;
}
