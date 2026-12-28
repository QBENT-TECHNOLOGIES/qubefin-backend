using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanProductAssessmentParameter
{
    public Guid Id { get; set; }

    public Guid LoanProductId { get; set; }

    public string ParameterCode { get; set; } = null!;

    public string ParameterName { get; set; } = null!;

    public string Requirement { get; set; } = null!;

    public int SortOrder { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public virtual TblLoanProduct LoanProduct { get; set; } = null!;
}
