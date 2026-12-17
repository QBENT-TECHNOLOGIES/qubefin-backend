using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.Loan;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Persistence.Repositories;

public interface ILoanProductRepository
{
    Task<LoanProduct?> GetByIdAsync(Guid id);
    Task<IEnumerable<LoanProduct>> GetAllAsync();
    Task AddAsync(LoanProduct product);
    Task UpdateBasicAsync(LoanProduct product);
    Task AddLoanTypeAsync(LoanType loanType);
    Task<bool> ExistsByProductCodeAsync(Guid? id, string productCode);
    Task<bool> ExistsByNameAsync(Guid? id, string name);
    Task<bool> ExistsAnyLoanTypeAsync(string name, string alias);
}

public class LoanProductRepository(QubeFinDataContext context) : ILoanProductRepository
{
    public async Task<LoanProduct?> GetByIdAsync(Guid id)
    {
        var entity = await context.TblLoanProducts
            .Include(x => x.LoanType)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return entity?.ToDomain();
    }
    public async Task<IEnumerable<LoanProduct>> GetAllAsync()
    {
        var entities = await context.TblLoanProducts
            .Include(x => x.LoanType)
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync();
        return entities.Select(x => x.ToDomain());
    }
    public async Task AddAsync(LoanProduct product)
    {
        await context.TblLoanProducts.AddAsync(product.ToEntity());
    }

    public async Task UpdateBasicAsync(LoanProduct product)
    {
        var existing = await context.TblLoanProducts
            .FirstOrDefaultAsync(x => x.Id == product.Id);

        if (existing is null) return;

        existing.Name = product.Name;
        existing.Alias = product.Alias;
        existing.ProductCode = product.ProductCode;
        existing.RepaymentFrequency = product.RepaymentFrequency;
        existing.HolidayAdjustmentType = product.HolidayAdjustmentType;
        existing.LoanTypeId = product.LoanTypeId;
        existing.IsActive = product.IsActive;
        existing.LastModifiedBy = product.LastModifiedBy;
        existing.LastModifiedOn = product.LastModifiedOn;
    }
    public async Task AddLoanTypeAsync(LoanType loanType)
    {
        await context.TblLoanTypes.AddAsync(loanType.ToEntity());
    }
    public Task<bool> ExistsAnyLoanTypeAsync(string name, string alias)
    {
        return context.TblLoanTypes.AsNoTracking().AnyAsync(t => t.Name.ToLower() == name.ToLower() || t.Alias.ToLower() == alias.ToLower());
    }
    public async Task<bool> ExistsByProductCodeAsync(Guid? id, string productCode)
    {
        var code = productCode.Trim().ToLower();
        return await context.TblLoanProducts
            .AsNoTracking()
            .AnyAsync(x =>
                x.ProductCode.Trim().ToLower() == code &&
                (id == null || id == Guid.Empty || x.Id != id));
    }

    public async Task<bool> ExistsByNameAsync(Guid? id, string name)
    {
        var normalized = name.Trim().ToLower();
        return await context.TblLoanProducts
            .AsNoTracking()
            .AnyAsync(x =>
                x.Name.Trim().ToLower() == normalized &&
                (id == null || id == Guid.Empty || x.Id != id));
    }
}
