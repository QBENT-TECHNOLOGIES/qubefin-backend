using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReport
{
    public Guid Id { get; set; }

    public Guid? MemberId { get; set; }

    public Guid? CoBorrowerId { get; set; }

    public Guid CreditOrganizationId { get; set; }

    public string? ConsumerFullName { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public string? Gender { get; set; }

    public int? CreditScore { get; set; }

    public int? MicrofinanceScore { get; set; }

    public int? NoOfActiveAccounts { get; set; }

    public int? NoOfPastDueAccounts { get; set; }

    public decimal? TotalOutstandingBalanceAmount { get; set; }

    public decimal? TotalMonthlyInstallmentAmount { get; set; }

    public string? ReportOrderNumber { get; set; }

    public string? ReportPdfFileName { get; set; }

    public int? AgeInYears { get; set; }

    public string? AliasName { get; set; }

    public string? MaritalStatus { get; set; }

    public string? Occupation { get; set; }

    public decimal? MonthlyFamilyIncomeAmount { get; set; }

    public DateOnly? FamilyIncomeReportedDate { get; set; }

    public string? CreditScoreVersion { get; set; }

    public string? MicrofinanceScoreVersion { get; set; }

    public int? NoOfDelinquentAccounts { get; set; }

    public decimal? TotalOutstandingDelinquentAmount { get; set; }

    public decimal? TotalOutstandingUnsecuredAmount { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public virtual TblCoBorrower? CoBorrower { get; set; }

    public virtual TblCreditOrganization CreditOrganization { get; set; } = null!;

    public virtual TblMember? Member { get; set; }

    public virtual ICollection<TblCreditBureauReportAccount> TblCreditBureauReportAccounts { get; set; } = new List<TblCreditBureauReportAccount>();

    public virtual ICollection<TblCreditBureauReportAddress> TblCreditBureauReportAddresses { get; set; } = new List<TblCreditBureauReportAddress>();

    public virtual ICollection<TblCreditBureauReportIdentity> TblCreditBureauReportIdentities { get; set; } = new List<TblCreditBureauReportIdentity>();

    public virtual ICollection<TblCreditBureauReportIncome> TblCreditBureauReportIncomes { get; set; } = new List<TblCreditBureauReportIncome>();

    public virtual ICollection<TblCreditBureauReportPhone> TblCreditBureauReportPhones { get; set; } = new List<TblCreditBureauReportPhone>();

    public virtual ICollection<TblCreditBureauReportScoreFactor> TblCreditBureauReportScoreFactors { get; set; } = new List<TblCreditBureauReportScoreFactor>();

    public virtual ICollection<TblCreditBureauReportSummary> TblCreditBureauReportSummaries { get; set; } = new List<TblCreditBureauReportSummary>();

    public virtual ICollection<TblLoanApplication> TblLoanApplicationBorrowerCreditData { get; set; } = new List<TblLoanApplication>();

    public virtual ICollection<TblLoanApplication> TblLoanApplicationCoBorrowerCreditData { get; set; } = new List<TblLoanApplication>();

    public virtual ICollection<TblLoanIncomeExpance> TblLoanIncomeExpances { get; set; } = new List<TblLoanIncomeExpance>();
}
