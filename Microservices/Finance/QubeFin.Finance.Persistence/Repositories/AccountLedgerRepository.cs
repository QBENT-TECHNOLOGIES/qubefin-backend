using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Mappers.Finance;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Persistence.Repositories
{
    public interface IAccountLedgerRepository
    {
        /// <summary>Ledgers ordered by code sequence, optionally filtered by search text and account group and capped by <paramref name="limit"/>.</summary>
        Task<IEnumerable<AccountLedger>> GetAllAsync(string? searchText = null, Guid? accGroupId = null, int? limit = null, CancellationToken cancellationToken = default);
        Task<AccountLedger?> GetByIdAsync(Guid id);
    }

    public class AccountLedgerRepository(QubeFinDataContext context) : IAccountLedgerRepository
    {
        public async Task<IEnumerable<AccountLedger>> GetAllAsync(string? searchText = null, Guid? accGroupId = null, int? limit = null, CancellationToken cancellationToken = default)
        {
            var query = context.TblAccountLedgers.AsNoTracking().AsQueryable();

            if (accGroupId.HasValue && accGroupId.Value != Guid.Empty)
            {
                query = query.Where(l => l.AccGroupId == accGroupId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var term = searchText.Trim();
                query = query.Where(l => l.Description.Contains(term) || l.Code.Contains(term) || l.Alias.Contains(term));
            }

            var ordered = query.OrderBy(l => l.CodeSequence);
            var entities = limit is > 0
                ? await ordered.Take(limit.Value).ToListAsync(cancellationToken)
                : await ordered.ToListAsync(cancellationToken);

            return entities.ToDomain();
        }

        public async Task<AccountLedger?> GetByIdAsync(Guid id)
        {
            var entity = await context.TblAccountLedgers.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
            return entity?.ToDomain();
        }
    }
}
