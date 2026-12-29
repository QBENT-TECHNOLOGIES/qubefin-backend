namespace QubeFin.Persistence.Models.Loan;

// One row of [Loan].[USP_GetIncomeExpense]: the member's saved income & expense with the calculated values.
public class IncomeExpenseResult
{
    public Guid Id { get; set; }
    public Guid? LoanApplicationId { get; set; }
    public Guid MemberId { get; set; }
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
    public bool IsLocked { get; set; }   // the application is submitted
}
