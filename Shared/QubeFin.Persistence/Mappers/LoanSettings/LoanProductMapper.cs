using QubeFin.Persistence.Models.LoanSettings;
using Entity = QubeFin.Persistence.Entities.TblLoanProduct;

namespace QubeFin.Persistence.Mappers.LoanSettings;

public static class LoanProductMapper
{
    public static LoanProduct ToDomain(this Entity entity)
    {
        return new LoanProduct(
            entity.Id,
            entity.Name,
            entity.Alias,
            entity.ProductCode,
            entity.LoanTypeId,
            entity.IsActive,
            entity.Methodology,
            entity.RepaymentFrequency,
            entity.CreatedOn,
            entity.CreatedBy,
            entity.LastModifiedOn,
            entity.LastModifiedBy,
            entity.LoanType?.Name);
    }
}
