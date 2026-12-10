using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.Loan;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Persistence.Repositories;

public interface ILoanProductRepository
{
    Task<IEnumerable<LoanProduct>> GetAllAsync();
    Task AddLoanTypeAsync(LoanType loanType);
    Task<bool> ExistsAnyLoanTypeAsync(string name, string alias);
}

public class LoanProductRepository(QubeFinDataContext context) : ILoanProductRepository
{
    public async Task<IEnumerable<LoanProduct>> GetAllAsync()
    {
        var entities = await context.TblLoanProducts
            .Include(x => x.LoanType)
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
        return entities.Select(x => x.ToDomain());
    }

    public async Task AddLoanTypeAsync(LoanType loanType)
    {
        await context.TblLoanTypes.AddAsync(loanType.ToEntity());
    }
    public Task<bool> ExistsAnyLoanTypeAsync(string name, string alias)
    {
        return context.TblLoanTypes.AsNoTracking().AnyAsync(t => t.Name.ToLower() == name.ToLower() || t.Alias.ToLower() == alias.ToLower());
    }
}
