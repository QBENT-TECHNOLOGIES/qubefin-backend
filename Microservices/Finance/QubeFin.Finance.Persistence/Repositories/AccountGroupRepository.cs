using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.Finance;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Persistence.Repositories
{
    public interface IAccountGroupRepository
    {
        Task<IEnumerable<AccountGroupResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<AccountGroupResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<(IReadOnlyList<AccountGroupResponse> Results, int TotalRecords)> SearchAsync(AccountGroupSearchParam searchParam, CancellationToken cancellationToken = default);
        Task<AccountGroup?> GetDomainByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<int> GetNextCodeSequenceAsync(CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken cancellationToken = default);
        Task<bool> AccountHeadExistsAsync(Guid accHeadId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(AccountGroup accountGroup, CancellationToken cancellationToken = default);
        Task UpdateAsync(AccountGroup accountGroup, CancellationToken cancellationToken = default);
        Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }

    public class AccountGroupRepository(QubeFinDataContext context) : IAccountGroupRepository
    {
        public async Task<IEnumerable<AccountGroupResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var entities = await context.TblAccountGroups
                .AsNoTracking()
                .Include(g => g.AccHead)
                .Include(g => g.Parent)
                .OrderBy(g => g.CodeSequence)
                .ToListAsync(cancellationToken);
            return entities.Select(e => e.ToResponse());
        }

        public async Task<AccountGroupResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await context.TblAccountGroups
                .AsNoTracking()
                .Include(g => g.AccHead)
                .Include(g => g.Parent)
                .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
            return entity?.ToResponse();
        }

        public async Task<(IReadOnlyList<AccountGroupResponse> Results, int TotalRecords)> SearchAsync(
            AccountGroupSearchParam searchParam, CancellationToken cancellationToken = default)
        {
            var query = context.TblAccountGroups
                .AsNoTracking()
                .Include(g => g.AccHead)
                .Include(g => g.Parent)
                .AsQueryable();

            if (searchParam.AccHeadId is not null && searchParam.AccHeadId != Guid.Empty)
                query = query.Where(g => g.AccHeadId == searchParam.AccHeadId);

            if (searchParam.ParentId is not null && searchParam.ParentId != Guid.Empty)
                query = query.Where(g => g.ParentId == searchParam.ParentId);

            if (!string.IsNullOrWhiteSpace(searchParam.SearchText))
            {
                var term = searchParam.SearchText.Trim();
                query = query.Where(g => g.Name.Contains(term) || g.Code.Contains(term) || g.AccHead.Name.Contains(term));
            }

            var isDesc = string.Equals(searchParam.SortDirection, "DESC", StringComparison.OrdinalIgnoreCase);

            query = searchParam.SortOn?.ToLowerInvariant() switch
            {
                "name" => isDesc ? query.OrderByDescending(g => g.Name) : query.OrderBy(g => g.Name),
                "code" => isDesc ? query.OrderByDescending(g => g.Code) : query.OrderBy(g => g.Code),
                "acchead" or "accheadname" => isDesc ? query.OrderByDescending(g => g.AccHead.Name) : query.OrderBy(g => g.AccHead.Name),
                _ => isDesc ? query.OrderByDescending(g => g.CodeSequence) : query.OrderBy(g => g.CodeSequence),
            };

            var total = await query.CountAsync(cancellationToken);

            if (searchParam.PageSize > 0)
                query = query.Skip(searchParam.PageIndex * searchParam.PageSize).Take(searchParam.PageSize);

            var entities = await query.ToListAsync(cancellationToken);
            return (entities.Select(e => e.ToResponse()).ToList(), total);
        }

        public async Task<AccountGroup?> GetDomainByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await context.TblAccountGroups.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
            return entity?.ToDomain();
        }

        public async Task<int> GetNextCodeSequenceAsync(CancellationToken cancellationToken = default)
        {
            var max = await context.TblAccountGroups.MaxAsync(g => (int?)g.CodeSequence, cancellationToken);
            return (max ?? 0) + 1;
        }

        public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken cancellationToken = default)
        {
            var trimmed = code.Trim();
            return context.TblAccountGroups.AnyAsync(g => g.Code == trimmed && (excludeId == null || g.Id != excludeId), cancellationToken);
        }

        public Task<bool> AccountHeadExistsAsync(Guid accHeadId, CancellationToken cancellationToken = default)
            => context.TblAccountHeads.AnyAsync(h => h.Id == accHeadId, cancellationToken);

        public Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
            => context.TblAccountGroups.AnyAsync(g => g.Id == id, cancellationToken);

        public async Task<bool> IsInUseAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var hasChildren = await context.TblAccountGroups.AnyAsync(g => g.ParentId == id, cancellationToken);
            if (hasChildren) return true;
            return await context.TblAccountLedgers.AnyAsync(l => l.AccGroupId == id, cancellationToken);
        }

        public async Task AddAsync(AccountGroup accountGroup, CancellationToken cancellationToken = default)
        {
            await context.TblAccountGroups.AddAsync(accountGroup.ToEntity(), cancellationToken);
        }

        public async Task UpdateAsync(AccountGroup accountGroup, CancellationToken cancellationToken = default)
        {
            var entity = await context.TblAccountGroups.FirstOrDefaultAsync(g => g.Id == accountGroup.Id, cancellationToken)
                ?? throw new InvalidOperationException("Account group not found.");

            entity.Name = accountGroup.Name;
            entity.Code = accountGroup.Code;
            entity.AccHeadId = accountGroup.AccHeadId;
            entity.ParentId = accountGroup.ParentId;
            entity.IsSystemDefined = accountGroup.IsSystemDefined;
            entity.LastModifiedBy = accountGroup.LastModifiedBy;
            entity.LastModifiedOn = accountGroup.LastModifiedOn;
        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var entity = await context.TblAccountGroups.FirstOrDefaultAsync(g => g.Id == id, cancellationToken)
                ?? throw new InvalidOperationException("Account group not found.");
            context.TblAccountGroups.Remove(entity);
        }
    }
}
