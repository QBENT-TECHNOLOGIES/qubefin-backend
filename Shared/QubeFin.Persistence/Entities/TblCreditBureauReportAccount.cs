using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportAccount
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportId { get; set; }

    public string? Institution { get; set; }

    public string? AccountNumber { get; set; }

    public string? LoanCategory { get; set; }

    public string? LoanPurpose { get; set; }

    public string? AccountStatus { get; set; }

    public string? LoanCycleId { get; set; }

    public string? RepaymentFrequency { get; set; }

    public decimal? SanctionAmount { get; set; }

    public decimal? DisbursedAmount { get; set; }

    public decimal? CurrentBalanceAmount { get; set; }

    public decimal? PastDueAmount { get; set; }

    public DateOnly? SanctionedDate { get; set; }

    public DateOnly? ReportedDate { get; set; }

    public DateOnly? AccountOpenedDate { get; set; }

    public DateOnly? AccountClosedDate { get; set; }

    public DateOnly? LastPaymentDate { get; set; }

    public int? NoOfInstallments { get; set; }

    public decimal? InstallmentAmount { get; set; }

    public string? KeyPersonName { get; set; }

    public string? KeyPersonRelation { get; set; }

    public string? ClosureReason { get; set; }

    public string? AccountSegment { get; set; }

    public int? SequenceNo { get; set; }

    public string? AccountType { get; set; }

    public string? OwnershipType { get; set; }

    public bool? IsAccountOpen { get; set; }

    public decimal? InterestRatePercent { get; set; }

    public int? RepaymentTenureMonths { get; set; }

    public decimal? CreditLimitAmount { get; set; }

    public string? AssetClassification { get; set; }

    public int? DaysPastDue { get; set; }

    public int? MaxDaysPastDue { get; set; }

    public string? DataSource { get; set; }

    public string? LoanSecurityType { get; set; }

    public string? InstitutionType { get; set; }

    public string? MfiBranchId { get; set; }

    public string? MfiKendraId { get; set; }

    public DateOnly? LoanApplicationDate { get; set; }

    public decimal? LoanAppliedAmount { get; set; }

    public string? KeyPersonAssociation { get; set; }

    public string? InsuranceType { get; set; }

    public decimal? InsurancePolicyAmount { get; set; }

    public int? NoOfMeetingsMissed { get; set; }

    public string? MfiMemberId { get; set; }

    public string? MfiClientName { get; set; }

    public virtual TblCreditBureauReport CreditBureauReport { get; set; } = null!;

    public virtual ICollection<TblCreditBureauReportAccountHistory> TblCreditBureauReportAccountHistories { get; set; } = new List<TblCreditBureauReportAccountHistory>();
}
