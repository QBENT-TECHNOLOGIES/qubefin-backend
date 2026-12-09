using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.Loan;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Persistence.Repositories;

public interface ILoanProductRepository
{
    Task<IEnumerable<LoanProduct>> GetAllAsync();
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
}
