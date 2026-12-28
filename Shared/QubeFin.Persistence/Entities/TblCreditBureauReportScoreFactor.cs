using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblCreditBureauReportScoreFactor
{
    public Guid Id { get; set; }

    public Guid CreditBureauReportId { get; set; }

    public string ScoreType { get; set; } = null!;

    public int? SequenceNo { get; set; }

    public string? FactorCode { get; set; }

    public string? FactorDescription { get; set; }

    public virtual TblCreditBureauReport CreditBureauReport { get; set; } = null!;
}
