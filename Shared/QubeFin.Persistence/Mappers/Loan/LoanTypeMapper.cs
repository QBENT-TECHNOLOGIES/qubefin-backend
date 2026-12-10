using QubeFin.Persistence.Models.Loan;
using System;
using System.Collections.Generic;
using System.Text;

namespace QubeFin.Persistence.Mappers.Loan;

public static class LoanTypeMapper
{
    public static LoanType ToDomain(this Entities.TblLoanType entity)
    {
        return new LoanType(
            entity.Id,
            entity.Name,
            entity.Alias,
            entity.IsActive,
            entity.CreatedOn,
            entity.CreatedBy,
            entity.LastModifiedOn,
            entity.LastModifiedBy);
    }
    public static Entities.TblLoanType ToEntity(this LoanType domain)
    {
        return new Entities.TblLoanType
        {
            Id = domain.Id,
            Name = domain.Name,
            Alias = domain.Alias,
            IsActive = domain.IsActive,
            CreatedOn = domain.CreatedOn,
            CreatedBy = domain.CreatedBy,
            LastModifiedOn = domain.LastModifiedOn,
            LastModifiedBy = domain.LastModifiedBy
        };
    }
}
