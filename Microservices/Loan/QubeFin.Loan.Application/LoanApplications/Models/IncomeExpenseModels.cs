namespace QubeFin.Loan.Application.LoanApplications.Models;

// Monthly amounts
public record IncomeHeads(
    decimal? Agriculture, decimal? AlliedActivity, decimal? BusinessTrade, decimal? Manufacturing, decimal? Service, decimal? Wages,
    decimal? Remittance, decimal? RentLease, decimal? Pension, decimal? GovtTransfer, decimal? Scholarship, decimal? Others);

// Monthly amounts
public record ExpenseHeads(
    decimal? Food, decimal? Utility, decimal? Transport, decimal? HouseShopRent, decimal? Clothing, decimal? MedicalCosts, decimal? SchoolCollegeFee);

// Yearly amounts
public record IrregularHeads(
    decimal? MedicalExpenses, decimal? EducationalExpenses, decimal? HouseRenovation, decimal? HouseholdGoods, decimal? Functions);

// ExistingMonthlyObligation is optional: when it is not sent, the instalments shown by the member's credit report are used (0 without a report).
public record IncomeExpenseRequest(Guid MemberId, IncomeHeads Income, ExpenseHeads Expense, IrregularHeads Irregular, decimal? ExistingMonthlyObligation);

// What was saved plus what the server calculated.
public record IncomeExpenseResponse(
    Guid Id,
    Guid LoanApplicationId,
    Guid MemberId,
    IncomeHeads Income,
    ExpenseHeads Expense,
    IrregularHeads Irregular,
    decimal TotalYearlyIncome,
    decimal TotalYearlyExpenditure,
    decimal YearlySurplus,
    decimal MonthlySurplus,
    decimal ExistingMonthlyObligation,
    decimal ProposedMonthlyInstalment,
    decimal NetMonthlySurplus,
    decimal? FoirPercent,
    decimal? EligibleLoanAmount,
    bool IsLocked);
