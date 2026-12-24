using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanProductCeilingBand
{
    public Guid Id { get; set; }

    public Guid LoanProductId { get; set; }

    public string RiskGrade { get; set; } = null!;

    public string GradeDescription { get; set; } = null!;

    public int MinScore { get; set; }

    public int MaxScore { get; set; }

    public int MinEquifaxScore { get; set; }

    public int? MaxEquifaxScore { get; set; }

    public string Recommendation { get; set; } = null!;

    public decimal? IncomePercent { get; set; }

    public decimal? MaxOutstandingLimit { get; set; }

    public decimal? MaxLoanCeiling { get; set; }

    public int SortOrder { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTime CreatedOn { get; set; }

    public Guid? LastModifiedBy { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public virtual TblLoanProduct LoanProduct { get; set; } = null!;
}
