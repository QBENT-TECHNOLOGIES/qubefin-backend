using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblLoanProductScoreBand
{
    public Guid Id { get; set; }

    public Guid ScoreParameterId { get; set; }

    public string Label { get; set; } = null!;

    public decimal? MinValue { get; set; }

    public decimal? MaxValue { get; set; }

    public int Points { get; set; }

    public int SortOrder { get; set; }

    public virtual TblLoanProductScoreParameter ScoreParameter { get; set; } = null!;
}
