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

    public static Entity ToEntity(this AccountLedger domain)
    {
        return new Entity
        {
            Id = domain.Id,
            CodeSequence = domain.CodeSequence,
            Code = domain.Code,
            Description = domain.Description,
            Alias = domain.Alias,
            AccGroupId = domain.AccGroupId,
            OpeningBalance = domain.OpeningBalance,
            OpeningDate = domain.OpeningDate,
            IsSystemDefined = domain.IsSystemDefined,
            CreatedBy = domain.CreatedBy,
            CreatedOn = domain.CreatedOn,
            LastModifiedBy = domain.LastModifiedBy,
            LastModifiedOn = domain.LastModifiedOn
        };
    }
}
