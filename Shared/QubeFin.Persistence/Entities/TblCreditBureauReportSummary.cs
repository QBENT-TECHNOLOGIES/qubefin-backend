using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportSummary
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportId { get; set; }

    public string AccountSegment { get; set; } = null!;

    public int? NoOfAccounts { get; set; }

    public int? NoOfActiveAccounts { get; set; }

    public int? NoOfPastDueAccounts { get; set; }

    public int? NoOfDelinquentAccounts { get; set; }

    public int? NoOfWrittenOffAccounts { get; set; }

    public int? NoOfZeroBalanceAccounts { get; set; }

    public int? NoOfActiveLenders { get; set; }

    public int? NoOfDelinquentAccountsExceedingLimit { get; set; }

    public int? NoOfLoansWithReportedEmi { get; set; }

    public decimal? TotalSanctionAmount { get; set; }

    public decimal? TotalHighCreditAmount { get; set; }

    public decimal? TotalCreditLimitAmount { get; set; }

    public decimal? TotalOutstandingBalanceAmount { get; set; }

    public decimal? TotalPastDueAmount { get; set; }

    public decimal? TotalMonthlyPaymentAmount { get; set; }

    public decimal? TotalWrittenOffAmount { get; set; }

    public decimal? TotalOutstandingDelinquentAmount { get; set; }

    public decimal? TotalOutstandingUnsecuredAmount { get; set; }

    public decimal? AverageOpenBalanceAmount { get; set; }

    public decimal? SingleHighestCreditAmount { get; set; }

    public decimal? SingleHighestSanctionAmount { get; set; }

    public decimal? SingleHighestBalanceAmount { get; set; }

    public int? MaxDaysPastDue { get; set; }

    public DateOnly? RecentAccountDate { get; set; }

    public DateOnly? OldestAccountDate { get; set; }

    public virtual TblCreditBureauReport CreditBureauReport { get; set; } = null!;
}
