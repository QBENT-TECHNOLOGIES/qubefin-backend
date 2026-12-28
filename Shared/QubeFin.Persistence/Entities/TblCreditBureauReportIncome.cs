using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportIncome
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportId { get; set; }

    public DateOnly? ReportedDate { get; set; }

    public string? Occupation { get; set; }

    public decimal? MonthlyIncomeAmount { get; set; }

    public decimal? MonthlyExpenseAmount { get; set; }

    public virtual TblCreditBureauReport CreditBureauReport { get; set; } = null!;
}
