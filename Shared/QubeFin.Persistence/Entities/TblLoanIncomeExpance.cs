using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanIncomeExpance
{
    public Guid Id { get; set; }

    public Guid MemberId { get; set; }

    public Guid? LoanApplicationId { get; set; }

    public Guid? CreditDataId { get; set; }

    public decimal? IncomeAgriculture { get; set; }

    public decimal? IncomeAlliedActivity { get; set; }

    public decimal? IncomeBusinessTrade { get; set; }

    public decimal? IncomeManufacturing { get; set; }

    public decimal? IncomeService { get; set; }

    public decimal? IncomeWages { get; set; }

    public decimal? IncomeRemittance { get; set; }

    public decimal? IncomeRentLease { get; set; }

    public decimal? IncomePension { get; set; }

    public decimal? IncomeGovtTransfer { get; set; }

    public decimal? IncomeScholarship { get; set; }

    public decimal? IncomeOthers { get; set; }

    public decimal? ExpenseFood { get; set; }

    public decimal? ExpenseUtility { get; set; }

    public decimal? ExpenseTransport { get; set; }

    public decimal? ExpenseHouseShopRent { get; set; }

    public decimal? ExpenseClothing { get; set; }

    public decimal? ExpenseMedicalCosts { get; set; }

    public decimal? ExpenseSchoolCollegeFee { get; set; }

    public decimal? IrregularMedicalExpenses { get; set; }

    public decimal? IrregularEducationalExpenses { get; set; }

    public decimal? IrregularHouseRenovation { get; set; }

    public decimal? IrregularHouseholdGoods { get; set; }

    public decimal? IrregularFunctions { get; set; }

    public decimal? TotalYearlyIncome { get; set; }

    public decimal? TotalYearlyExpenditure { get; set; }

    public decimal? YearlySurplus { get; set; }

    public decimal? MonthlySurplus { get; set; }

    public decimal? ExistingMonthlyObligation { get; set; }

    public decimal? ProposedMonthlyInstalment { get; set; }

    public decimal? NetMonthlySurplus { get; set; }

    public decimal? FoirPercent { get; set; }

    public decimal? EligibleLoanAmount { get; set; }

    public string? NatureOfHouseholdIncome { get; set; }

    public byte? NatureOfHouseholdIncomeScore { get; set; }

    public string? IncomeSupportingEvidence { get; set; }

    public byte? IncomeSupportingEvidenceScore { get; set; }

    public bool? CicReportExtract { get; set; }

    public bool? BorrowingFromMoneylenders { get; set; }

    public byte? BorrowingFromMoneylendersScore { get; set; }

    public bool? BorrowingFromInformalSources { get; set; }

    public byte? BorrowingFromInformalSourcesScore { get; set; }

    public bool? OtherLoanApplicationsInProcess { get; set; }

    public byte? OtherLoanApplicationsInProcessScore { get; set; }

    public string? IncomeDecreasedLastSixMonths { get; set; }

    public byte? IncomeDecreasedLastSixMonthsScore { get; set; }

    public string? DifficultyMeetingExpenses { get; set; }

    public byte? DifficultyMeetingExpensesScore { get; set; }

    public string? DifficultyArrangingInstalments { get; set; }

    public byte? DifficultyArrangingInstalmentsScore { get; set; }

    public bool? RecentLossOfIncome { get; set; }

    public byte? RecentLossOfIncomeScore { get; set; }

    public string? OverallFinancialStress { get; set; }

    public byte? OverallFinancialStressScore { get; set; }

    public short? TotalScore { get; set; }

    public bool IsHardStop { get; set; }

    public string? HardStopReason { get; set; }

    public string? Remarks { get; set; }

    public bool IsActive { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public virtual TblCreditBureauReport? CreditData { get; set; }

    public virtual TblLoanApplication? LoanApplication { get; set; }

    public virtual TblMember Member { get; set; } = null!;
}
