using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblEwsRiskCategory
{
    public Guid Id { get; set; }

    public string ItemType { get; set; } = null!;

    public string? RiskCategory { get; set; }

    public string Particular { get; set; } = null!;

    public int? Score { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedOn { get; set; }

    public DateTime? ModifiedOn { get; set; }

    public virtual ICollection<TblJobTask> TblJobTaskEwsKeyIndicators { get; set; } = new List<TblJobTask>();

    public virtual ICollection<TblJobTask> TblJobTaskEwsRecommendations { get; set; } = new List<TblJobTask>();
}
