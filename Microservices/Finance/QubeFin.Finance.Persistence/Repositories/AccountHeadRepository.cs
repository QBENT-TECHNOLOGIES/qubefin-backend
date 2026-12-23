// Jodi tomar already IAccountHeadRepository thake, ei method gulo shekhane merge koro
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Persistence.Repositories;

public interface IAccountHeadRepository
{
    Task<List<AccountHeadResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TblAccountHead?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, Guid? exceptId, CancellationToken cancellationToken = default);
    Task AddAsync(TblAccountHead head, CancellationToken cancellationToken = default);
}

public class AccountHeadRepository(QubeFinDataContext context) : IAccountHeadRepository
{
    public Task<List<AccountHeadResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        => context.TblAccountHeads
            .AsNoTracking()
            .OrderBy(h => h.CreatedOn)
            .ThenBy(h => h.Name)
            .ThenBy(h => h.Id)
            .Select(h => new AccountHeadResponse
            {
                Id = h.Id,
                Name = h.Name,
                IsSystemDefined = h.IsSystemDefined,
                GroupCount = h.TblAccountGroups.Count
            })
            .ToListAsync(cancellationToken);

    public Task<TblAccountHead?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        => context.TblAccountHeads.FirstOrDefaultAsync(h => h.Id == id, cancellationToken);

    public Task<bool> NameExistsAsync(string name, Guid? exceptId, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLower();
        return context.TblAccountHeads
            .AsNoTracking()
            .AnyAsync(h => h.Name.ToLower() == normalized && (exceptId == null || h.Id != exceptId.Value), cancellationToken);
    }

    public async Task AddAsync(TblAccountHead head, CancellationToken cancellationToken = default)
        => await context.TblAccountHeads.AddAsync(head, cancellationToken);
}
