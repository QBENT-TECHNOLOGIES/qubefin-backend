using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Persistence.Repositories;

public interface IIncomeExpenseRepository
{
    // The application's current income & expense row (tracked, so it can be updated)
    Task<TblLoanIncomeExpance?> GetForUpdateAsync(Guid applicationId, CancellationToken cancellationToken = default);
    // The member's latest income & expense with the calculated values (stored procedure [Loan].[USP_GetIncomeExpense])
    Task<IncomeExpenseResult?> GetLatestAsync(Guid memberId, CancellationToken cancellationToken = default);
    Task AddAsync(TblLoanIncomeExpance row, CancellationToken cancellationToken = default);
    Task<decimal?> GetMaxFoirPercentAsync(Guid productId, CancellationToken cancellationToken = default);
    // The monthly instalments the credit report shows (null when there is no report)
    Task<decimal?> GetReportMonthlyInstalmentAsync(Guid creditDataId, CancellationToken cancellationToken = default);
}

public class IncomeExpenseRepository(QubeFinDataContext context) : IIncomeExpenseRepository
{
    public Task<TblLoanIncomeExpance?> GetForUpdateAsync(Guid applicationId, CancellationToken cancellationToken = default) =>
        context.TblLoanIncomeExpances.Where(x => x.LoanApplicationId == applicationId && x.IsActive).OrderByDescending(x => x.CreatedOn).FirstOrDefaultAsync(cancellationToken);

    public Task<IncomeExpenseResult?> GetLatestAsync(Guid memberId, CancellationToken cancellationToken = default) =>
        context.SP_GetIncomeExpense(memberId, cancellationToken);

    public async Task AddAsync(TblLoanIncomeExpance row, CancellationToken cancellationToken = default) =>
        await context.TblLoanIncomeExpances.AddAsync(row, cancellationToken);

    public Task<decimal?> GetMaxFoirPercentAsync(Guid productId, CancellationToken cancellationToken = default) =>
        context.TblLoanProducts.AsNoTracking().Where(p => p.Id == productId).Select(p => p.MaxFoirPercent).FirstOrDefaultAsync(cancellationToken);

    public Task<decimal?> GetReportMonthlyInstalmentAsync(Guid creditDataId, CancellationToken cancellationToken = default) =>
        context.TblCreditBureauReports.AsNoTracking().Where(r => r.Id == creditDataId).Select(r => r.TotalMonthlyInstallmentAmount).FirstOrDefaultAsync(cancellationToken);
}
