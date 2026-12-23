using QubeFin.Persistence.Models.Finance;
using Entity = QubeFin.Persistence.Entities.TblAccountLedger;

namespace QubeFin.Persistence.Mappers.Finance;

public static class AccountLedgerMapper
{
    public static AccountLedger ToDomain(this Entity entity)
    {
        return new AccountLedger(
            entity.Id,
            entity.CodeSequence,
            entity.Code,
            entity.Description,
            entity.Alias,
            entity.AccGroupId,
            entity.OpeningBalance,
            entity.OpeningDate,
            entity.IsSystemDefined,
            entity.CreatedBy,
            entity.CreatedOn,
            entity.LastModifiedBy,
            entity.LastModifiedOn
        );
    }

    public static IEnumerable<AccountLedger> ToDomain(this IEnumerable<Entity> entities)
    {
        return entities.Select(e => e.ToDomain());
    }
}
