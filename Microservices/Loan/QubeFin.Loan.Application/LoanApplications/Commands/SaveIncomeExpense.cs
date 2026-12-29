using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Application.LoanApplications.Commands;

#region --- COMMAND ---
// Step 5 of Business Sourcing. The member's loan application (step 4) must exist. The first save adds the row, later saves
// change it until the application is submitted. Totals, surplus, FOIR and the eligible amount are calculated here, never taken from the caller.
public record SaveIncomeExpenseCommand(Guid UserId, IncomeExpenseRequest Request) : IRequest<Result<IncomeExpenseResponse>>;
#endregion

#region --- VALIDATION ---
public class SaveIncomeExpenseCommandValidator : AbstractValidator<SaveIncomeExpenseCommand>
{
    public SaveIncomeExpenseCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request).NotNull().WithMessage("Request is required.");
        When(v => v.Request is not null, () =>
        {
            RuleFor(v => v.Request.MemberId).NotEmpty().WithMessage("Member Id is required.");
            RuleFor(v => v.Request.Income).NotNull().WithMessage("Income is required.");
            RuleFor(v => v.Request.Expense).NotNull().WithMessage("Expense is required.");
            RuleFor(v => v.Request.Irregular).NotNull().WithMessage("Irregular expenses are required.");
            RuleFor(v => v.Request).Must(r => r.Income is null || r.Expense is null || r.Irregular is null || IncomeExpenseMapper.Amounts(r).All(a => a is null or >= 0))
                .WithMessage("Amounts cannot be negative.");
        });
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveIncomeExpenseCommandHandler(
    ILoanApplicationRepository applications,
    IIncomeExpenseRepository repository,
    IUnitOfWork unitOfWork) : IRequestHandler<SaveIncomeExpenseCommand, Result<IncomeExpenseResponse>>
{
    public async Task<Result<IncomeExpenseResponse>> Handle(SaveIncomeExpenseCommand command, CancellationToken cancellationToken)
    {
        var r = command.Request;

        var application = await applications.GetLatestForUpdateAsync(r.MemberId, cancellationToken);
        if (application is null) return new ValidationError("Save the loan requirement (step 4) first.");
        if (await applications.IsSubmittedAsync(application.Id, cancellationToken))
            return new ValidationError("The application is submitted and cannot be changed.");

        var row = await repository.GetForUpdateAsync(application.Id, cancellationToken);
        var now = DateTime.Now;
        if (row is null)
        {
            row = new TblLoanIncomeExpance
            {
                Id = Guid.NewGuid(),
                MemberId = r.MemberId,
                LoanApplicationId = application.Id,
                IsActive = true,
                CreatedBy = command.UserId,
                CreatedOn = now
            };
            await repository.AddAsync(row, cancellationToken);
        }
        else
        {
            row.LastModifiedBy = command.UserId;
            row.LastModifiedOn = now;
        }

        IncomeExpenseMapper.Apply(row, r);
        row.CreditDataId = application.BorrowerCreditDataId;

        // calculated values
        var monthlyIncome = Sum(r.Income.Agriculture, r.Income.AlliedActivity, r.Income.BusinessTrade, r.Income.Manufacturing, r.Income.Service, r.Income.Wages,
            r.Income.Remittance, r.Income.RentLease, r.Income.Pension, r.Income.GovtTransfer, r.Income.Scholarship, r.Income.Others);
        var regularExpense = Sum(r.Expense.Food, r.Expense.Utility, r.Expense.Transport, r.Expense.HouseShopRent, r.Expense.Clothing, r.Expense.MedicalCosts, r.Expense.SchoolCollegeFee);
        var yearlyIrregular = Sum(r.Irregular.MedicalExpenses, r.Irregular.EducationalExpenses, r.Irregular.HouseRenovation, r.Irregular.HouseholdGoods, r.Irregular.Functions);
        var monthlyExpense = regularExpense + yearlyIrregular / 12;

        var existing = r.ExistingMonthlyObligation
            ?? (application.BorrowerCreditDataId is { } creditId ? await repository.GetReportMonthlyInstalmentAsync(creditId, cancellationToken) : null)
            ?? 0;
        var proposed = application.ProposedEmi ?? 0;
        var monthlySurplus = monthlyIncome - monthlyExpense;

        row.TotalYearlyIncome = Round(monthlyIncome * 12);
        row.TotalYearlyExpenditure = Round(regularExpense * 12 + yearlyIrregular);
        row.YearlySurplus = row.TotalYearlyIncome - row.TotalYearlyExpenditure;
        row.MonthlySurplus = Round(monthlySurplus);
        row.ExistingMonthlyObligation = Round(existing);
        row.ProposedMonthlyInstalment = Round(proposed);
        row.NetMonthlySurplus = Round(monthlySurplus - existing - proposed);
        row.FoirPercent = monthlyIncome > 0 ? Round((existing + proposed) / monthlyIncome * 100) : null;

        // eligible amount: the instalment the product's maximum FOIR allows, turned back into a loan amount at the requirement's rate and tenure
        row.EligibleLoanAmount = null;
        var maxFoir = await repository.GetMaxFoirPercentAsync(application.LoanProductId, cancellationToken);
        if (maxFoir is not null && application.ApprovedInterestRate is { } rate && application.ApprovedInstallmentPeriod is > 0 and var months)
        {
            var allowedEmi = monthlyIncome * maxFoir.Value / 100 - existing;
            row.EligibleLoanAmount = allowedEmi <= 0 ? 0 : Round(Principal(allowedEmi, rate, months));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok(IncomeExpenseMapper.Map(row, isLocked: false));
    }

    private static decimal Sum(params decimal?[] values) => values.Sum(v => v ?? 0);
    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    // The loan amount whose reducing-balance monthly instalment is emi
    private static decimal Principal(decimal emi, decimal annualRate, int months)
    {
        var rate = annualRate / 12 / 100;
        if (rate == 0) return emi * months;
        var factor = (decimal)Math.Pow(1 + (double)rate, months);
        return emi * (factor - 1) / (rate * factor);
    }
}

internal static class IncomeExpenseMapper
{
    public static IEnumerable<decimal?> Amounts(IncomeExpenseRequest r) =>
    [
        r.ExistingMonthlyObligation,
        r.Income.Agriculture, r.Income.AlliedActivity, r.Income.BusinessTrade, r.Income.Manufacturing, r.Income.Service, r.Income.Wages,
        r.Income.Remittance, r.Income.RentLease, r.Income.Pension, r.Income.GovtTransfer, r.Income.Scholarship, r.Income.Others,
        r.Expense.Food, r.Expense.Utility, r.Expense.Transport, r.Expense.HouseShopRent, r.Expense.Clothing, r.Expense.MedicalCosts, r.Expense.SchoolCollegeFee,
        r.Irregular.MedicalExpenses, r.Irregular.EducationalExpenses, r.Irregular.HouseRenovation, r.Irregular.HouseholdGoods, r.Irregular.Functions
    ];

    public static void Apply(TblLoanIncomeExpance row, IncomeExpenseRequest r)
    {
        row.IncomeAgriculture = r.Income.Agriculture;
        row.IncomeAlliedActivity = r.Income.AlliedActivity;
        row.IncomeBusinessTrade = r.Income.BusinessTrade;
        row.IncomeManufacturing = r.Income.Manufacturing;
        row.IncomeService = r.Income.Service;
        row.IncomeWages = r.Income.Wages;
        row.IncomeRemittance = r.Income.Remittance;
        row.IncomeRentLease = r.Income.RentLease;
        row.IncomePension = r.Income.Pension;
        row.IncomeGovtTransfer = r.Income.GovtTransfer;
        row.IncomeScholarship = r.Income.Scholarship;
        row.IncomeOthers = r.Income.Others;
        row.ExpenseFood = r.Expense.Food;
        row.ExpenseUtility = r.Expense.Utility;
        row.ExpenseTransport = r.Expense.Transport;
        row.ExpenseHouseShopRent = r.Expense.HouseShopRent;
        row.ExpenseClothing = r.Expense.Clothing;
        row.ExpenseMedicalCosts = r.Expense.MedicalCosts;
        row.ExpenseSchoolCollegeFee = r.Expense.SchoolCollegeFee;
        row.IrregularMedicalExpenses = r.Irregular.MedicalExpenses;
        row.IrregularEducationalExpenses = r.Irregular.EducationalExpenses;
        row.IrregularHouseRenovation = r.Irregular.HouseRenovation;
        row.IrregularHouseholdGoods = r.Irregular.HouseholdGoods;
        row.IrregularFunctions = r.Irregular.Functions;
    }

    // From the stored procedure row
    public static IncomeExpenseResponse Map(IncomeExpenseResult x) => new(
        x.Id, x.LoanApplicationId ?? Guid.Empty, x.MemberId,
        new IncomeHeads(x.IncomeAgriculture, x.IncomeAlliedActivity, x.IncomeBusinessTrade, x.IncomeManufacturing, x.IncomeService, x.IncomeWages,
            x.IncomeRemittance, x.IncomeRentLease, x.IncomePension, x.IncomeGovtTransfer, x.IncomeScholarship, x.IncomeOthers),
        new ExpenseHeads(x.ExpenseFood, x.ExpenseUtility, x.ExpenseTransport, x.ExpenseHouseShopRent, x.ExpenseClothing, x.ExpenseMedicalCosts, x.ExpenseSchoolCollegeFee),
        new IrregularHeads(x.IrregularMedicalExpenses, x.IrregularEducationalExpenses, x.IrregularHouseRenovation, x.IrregularHouseholdGoods, x.IrregularFunctions),
        x.TotalYearlyIncome ?? 0, x.TotalYearlyExpenditure ?? 0, x.YearlySurplus ?? 0, x.MonthlySurplus ?? 0, x.ExistingMonthlyObligation ?? 0,
        x.ProposedMonthlyInstalment ?? 0, x.NetMonthlySurplus ?? 0, x.FoirPercent, x.EligibleLoanAmount, x.IsLocked);

    public static IncomeExpenseResponse Map(TblLoanIncomeExpance x, bool isLocked) => new(
        x.Id, x.LoanApplicationId ?? Guid.Empty, x.MemberId,
        new IncomeHeads(x.IncomeAgriculture, x.IncomeAlliedActivity, x.IncomeBusinessTrade, x.IncomeManufacturing, x.IncomeService, x.IncomeWages,
            x.IncomeRemittance, x.IncomeRentLease, x.IncomePension, x.IncomeGovtTransfer, x.IncomeScholarship, x.IncomeOthers),
        new ExpenseHeads(x.ExpenseFood, x.ExpenseUtility, x.ExpenseTransport, x.ExpenseHouseShopRent, x.ExpenseClothing, x.ExpenseMedicalCosts, x.ExpenseSchoolCollegeFee),
        new IrregularHeads(x.IrregularMedicalExpenses, x.IrregularEducationalExpenses, x.IrregularHouseRenovation, x.IrregularHouseholdGoods, x.IrregularFunctions),
        x.TotalYearlyIncome ?? 0, x.TotalYearlyExpenditure ?? 0, x.YearlySurplus ?? 0, x.MonthlySurplus ?? 0, x.ExistingMonthlyObligation ?? 0,
        x.ProposedMonthlyInstalment ?? 0, x.NetMonthlySurplus ?? 0, x.FoirPercent, x.EligibleLoanAmount, isLocked);
}
#endregion
