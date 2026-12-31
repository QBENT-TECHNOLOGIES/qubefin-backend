using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanProductScoreParameter
{
    public Guid Id { get; set; }

    public Guid LoanProductId { get; set; }

    public int GroupNo { get; set; }

    public string ParameterCode { get; set; } = null!;

    public string ParameterName { get; set; } = null!;

    public string InputType { get; set; } = null!;

    public int SortOrder { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public virtual TblLoanProduct LoanProduct { get; set; } = null!;

    public virtual ICollection<TblLoanProductScoreBand> TblLoanProductScoreBands { get; set; } = new List<TblLoanProductScoreBand>();
}
