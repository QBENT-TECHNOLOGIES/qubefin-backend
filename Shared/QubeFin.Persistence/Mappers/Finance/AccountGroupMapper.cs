using QubeFin.Persistence.Models.Finance;
using Entity = QubeFin.Persistence.Entities.TblAccountGroup;

namespace QubeFin.Persistence.Mappers.Finance;

public static class AccountGroupMapper
{
    public static AccountGroup ToDomain(this Entity entity)
    {
        return new AccountGroup(
            entity.Id,
            entity.Name,
            entity.CodeSequence,
            entity.Code,
            entity.AccHeadId,
            entity.ParentId,
            entity.IsSystemDefined,
            entity.CreatedBy,
            entity.CreatedOn,
            entity.LastModifiedBy,
            entity.LastModifiedOn
        );
    }

    public static Entity ToEntity(this AccountGroup domain)
    {
        return new Entity
        {
            Id = domain.Id,
            Name = domain.Name,
            CodeSequence = domain.CodeSequence,
            Code = domain.Code,
            AccHeadId = domain.AccHeadId,
            ParentId = domain.ParentId,
            IsSystemDefined = domain.IsSystemDefined,
            CreatedBy = domain.CreatedBy,
            CreatedOn = domain.CreatedOn,
            LastModifiedBy = domain.LastModifiedBy,
            LastModifiedOn = domain.LastModifiedOn
        };
    }

    public static AccountGroupResponse ToResponse(this Entity entity)
    {
        return new AccountGroupResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            CodeSequence = entity.CodeSequence,
            Code = entity.Code,
            AccHeadId = entity.AccHeadId,
            AccHeadName = entity.AccHead?.Name,
            ParentId = entity.ParentId,
            ParentName = entity.Parent?.Name,
            IsSystemDefined = entity.IsSystemDefined
        };
    }
}
