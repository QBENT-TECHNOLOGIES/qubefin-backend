using QubeFin.Persistence.Models.Loan;
using Entity = QubeFin.Persistence.Entities.TblLoanProduct;

namespace QubeFin.Persistence.Mappers.Loan;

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
            entity.LoanType?.Name,
            string.IsNullOrWhiteSpace(entity.HolidayAdjustmentType) ? "NWD" : entity.HolidayAdjustmentType
        );
    }

    public static Entity ToEntity(this LoanProduct product)
    {
        return new Entity
        {
            Id = product.Id,
            Name = product.Name,
            Alias = product.Alias,
            ProductCode = product.ProductCode,
            LoanTypeId = product.LoanTypeId,
            IsActive = product.IsActive,

            Methodology = product.Methodology,
            RepaymentFrequency = product.RepaymentFrequency,
            HolidayAdjustmentType = product.HolidayAdjustmentType,

            CreatedBy = product.CreatedBy,
            CreatedOn = product.CreatedOn,
            LastModifiedBy = product.LastModifiedBy,
            LastModifiedOn = product.LastModifiedOn
        };
    }
}