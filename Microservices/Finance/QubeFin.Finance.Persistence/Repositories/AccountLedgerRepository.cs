using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.Finance;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Persistence.Repositories;

#region --- READ RECORDS ---
public record AccountLedgerRow(
    Guid Id,
    int CodeSequence,
    string Code,
    string Description,
    string Alias,
    Guid AccGroupId,
    string AccGroupName,
    string AccGroupCode,
    decimal? OpeningBalance,
    DateOnly? OpeningDate,
    bool IsSystemDefined,
    Guid CreatedBy,
    string CreatedByName,
    DateTime CreatedOn,
    Guid? LastModifiedBy,
    string? LastModifiedByName,
    DateTime? LastModifiedOn);
#endregion

public interface IAccountLedgerRepository
{
    #region --- QUERIES ---
    Task<IEnumerable<AccountLedger>> GetAllAsync(
        string? searchText = null,
        Guid? accGroupId = null,
        int? limit = null,
        CancellationToken cancellationToken = default);

    Task<AccountLedger?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<AccountLedgerRow?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<(List<AccountLedgerRow> Results, int TotalRecords)> SearchAsync(
        string? searchText,
        Guid? accGroupId,
        string? sortOn,
        string? sortDirection,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default);
    #endregion

    #region --- COMMANDS ---
    Task<string?> GetAccountGroupCodeAsync(Guid accGroupId, CancellationToken cancellationToken = default);
    Task<int> GetNextCodeSequenceAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByDescriptionAsync(string description, Guid? exceptId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByAliasAsync(string alias, Guid? exceptId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByCodeAsync(string code, Guid? exceptId, CancellationToken cancellationToken = default);
    Task AddAsync(AccountLedger ledger, CancellationToken cancellationToken = default);
    Task UpdateAsync(AccountLedger ledger, CancellationToken cancellationToken = default);
    #endregion
}

public class AccountLedgerRepository(QubeFinDataContext context) : IAccountLedgerRepository
{
    #region --- QUERIES ---
    public async Task<IEnumerable<AccountLedger>> GetAllAsync(
        string? searchText = null,
        Guid? accGroupId = null,
        int? limit = null,
        CancellationToken cancellationToken = default)
    {
        var query = context.TblAccountLedgers.AsNoTracking().AsQueryable();

        if (accGroupId.HasValue && accGroupId.Value != Guid.Empty)
        {
            query = query.Where(l => l.AccGroupId == accGroupId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim();
            query = query.Where(l =>
                l.Description.Contains(term) ||
                l.Code.Contains(term) ||
                l.Alias.Contains(term));
        }

        query = query.OrderBy(l => l.CodeSequence).ThenBy(l => l.Description);

        if (limit.HasValue && limit.Value > 0)
        {
            query = query.Take(limit.Value);
        }

        var entities = await query.ToListAsync(cancellationToken);
        return entities.ToDomain();
    }

    public async Task<AccountLedger?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await context.TblAccountLedgers
            .AsNoTracking()
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        return entity?.ToDomain();
    }

    public Task<AccountLedgerRow?> GetDetailByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return (
            from l in context.TblAccountLedgers.AsNoTracking()
            join g in context.TblAccountGroups.AsNoTracking() on l.AccGroupId equals g.Id
            where l.Id == id
            select new AccountLedgerRow(
                l.Id,
                l.CodeSequence,
                l.Code,
                l.Description,
                l.Alias,
                l.AccGroupId,
                g.Name,
                g.Code,
                l.OpeningBalance,
                l.OpeningDate,
                l.IsSystemDefined,
                l.CreatedBy,
                context.TblUsers
                    .Where(u => u.Id == l.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault() ?? string.Empty,
                l.CreatedOn,
                l.LastModifiedBy,
                l.LastModifiedBy.HasValue
                    ? context.TblUsers
                        .Where(u => u.Id == l.LastModifiedBy.Value)
                        .Select(u => u.UserName)
                        .FirstOrDefault()
                    : null,
                l.LastModifiedOn)
        ).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<(List<AccountLedgerRow> Results, int TotalRecords)> SearchAsync(
        string? searchText,
        Guid? accGroupId,
        string? sortOn,
        string? sortDirection,
        int pageIndex,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query =
            from l in context.TblAccountLedgers.AsNoTracking()
            join g in context.TblAccountGroups.AsNoTracking() on l.AccGroupId equals g.Id
            select new { l, g };

        if (accGroupId.HasValue && accGroupId.Value != Guid.Empty)
        {
            query = query.Where(x => x.l.AccGroupId == accGroupId.Value);
        }

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim();
            query = query.Where(x =>
                x.l.Description.Contains(term) ||
                x.l.Code.Contains(term) ||
                x.l.Alias.Contains(term) ||
                x.g.Name.Contains(term));
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var isDesc = string.Equals(sortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        query = (sortOn?.Trim().ToLowerInvariant()) switch
        {
            "description" => isDesc ? query.OrderByDescending(x => x.l.Description) : query.OrderBy(x => x.l.Description),
            "code" => isDesc ? query.OrderByDescending(x => x.l.Code) : query.OrderBy(x => x.l.Code),
            "alias" => isDesc ? query.OrderByDescending(x => x.l.Alias) : query.OrderBy(x => x.l.Alias),
            "accgroupname" => isDesc ? query.OrderByDescending(x => x.g.Name) : query.OrderBy(x => x.g.Name),
            "openingbalance" => isDesc ? query.OrderByDescending(x => x.l.OpeningBalance) : query.OrderBy(x => x.l.OpeningBalance),
            "openingdate" => isDesc ? query.OrderByDescending(x => x.l.OpeningDate) : query.OrderBy(x => x.l.OpeningDate),
            "createdon" => isDesc ? query.OrderByDescending(x => x.l.CreatedOn) : query.OrderBy(x => x.l.CreatedOn),
            _ => isDesc ? query.OrderByDescending(x => x.l.CodeSequence) : query.OrderBy(x => x.l.CodeSequence)
        };

        var results = await query
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .Select(x => new AccountLedgerRow(
                x.l.Id,
                x.l.CodeSequence,
                x.l.Code,
                x.l.Description,
                x.l.Alias,
                x.l.AccGroupId,
                x.g.Name,
                x.g.Code,
                x.l.OpeningBalance,
                x.l.OpeningDate,
                x.l.IsSystemDefined,
                x.l.CreatedBy,
                context.TblUsers
                    .Where(u => u.Id == x.l.CreatedBy)
                    .Select(u => u.UserName)
                    .FirstOrDefault() ?? string.Empty,
                x.l.CreatedOn,
                x.l.LastModifiedBy,
                x.l.LastModifiedBy.HasValue
                    ? context.TblUsers
                        .Where(u => u.Id == x.l.LastModifiedBy.Value)
                        .Select(u => u.UserName)
                        .FirstOrDefault()
                    : null,
                x.l.LastModifiedOn))
            .ToListAsync(cancellationToken);

        return (results, totalRecords);
    }
    #endregion

    #region --- COMMANDS ---
    public Task<string?> GetAccountGroupCodeAsync(Guid accGroupId, CancellationToken cancellationToken = default)
        => context.TblAccountGroups
            .AsNoTracking()
            .Where(g => g.Id == accGroupId)
            .Select(g => g.Code)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<int> GetNextCodeSequenceAsync(CancellationToken cancellationToken = default)
    {
        var maxSeq = await context.TblAccountLedgers
            .AsNoTracking()
            .MaxAsync(l => (int?)l.CodeSequence, cancellationToken) ?? 0;

        return maxSeq + 1;
    }

    public Task<bool> ExistsByDescriptionAsync(string description, Guid? exceptId, CancellationToken cancellationToken = default)
    {
        var normalized = description.Trim().ToLower();
        return context.TblAccountLedgers
            .AsNoTracking()
            .AnyAsync(l =>
                l.Description.ToLower() == normalized &&
                (exceptId == null || l.Id != exceptId.Value),
                cancellationToken);
    }

    public Task<bool> ExistsByAliasAsync(string alias, Guid? exceptId, CancellationToken cancellationToken = default)
    {
        var normalized = alias.Trim().ToLower();
        return context.TblAccountLedgers
            .AsNoTracking()
            .AnyAsync(l =>
                l.Alias.ToLower() == normalized &&
                (exceptId == null || l.Id != exceptId.Value),
                cancellationToken);
    }

    public Task<bool> ExistsByCodeAsync(string code, Guid? exceptId, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToLower();
        return context.TblAccountLedgers
            .AsNoTracking()
            .AnyAsync(l =>
                l.Code.ToLower() == normalized &&
                (exceptId == null || l.Id != exceptId.Value),
                cancellationToken);
    }

    public async Task AddAsync(AccountLedger ledger, CancellationToken cancellationToken = default)
        => await context.TblAccountLedgers.AddAsync(ledger.ToEntity(), cancellationToken);

    public async Task UpdateAsync(AccountLedger ledger, CancellationToken cancellationToken = default)
    {
        var existing = await context.TblAccountLedgers
            .FirstOrDefaultAsync(l => l.Id == ledger.Id, cancellationToken);

        if (existing is null)
        {
            return;
        }

        existing.Code = ledger.Code;
        existing.Description = ledger.Description;
        existing.Alias = ledger.Alias;
        existing.AccGroupId = ledger.AccGroupId;
        existing.OpeningBalance = ledger.OpeningBalance;
        existing.OpeningDate = ledger.OpeningDate;
        existing.IsSystemDefined = ledger.IsSystemDefined;
        existing.LastModifiedBy = ledger.LastModifiedBy;
        existing.LastModifiedOn = ledger.LastModifiedOn;
    }
    #endregion
}
