using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanProductBranch
{
    public Guid Id { get; set; }

    public Guid LoanProductId { get; set; }

    public Guid OrganizationUnitId { get; set; }

    public virtual TblLoanProduct LoanProduct { get; set; } = null!;

    public virtual TblOrganizationUnit OrganizationUnit { get; set; } = null!;
}
