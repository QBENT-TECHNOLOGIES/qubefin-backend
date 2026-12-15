using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class Sheet1
{
    public string? BranchName { get; set; }

    public double? BranchId { get; set; }

    public double? GroupId { get; set; }

    public string? GroupName { get; set; }

    public string? CoName { get; set; }

    public string? WegrowId { get; set; }

    public string? EsafGravityId { get; set; }

    public string? Day { get; set; }

    public string? Installmentfrequency { get; set; }

    public DateTime? NextDemandDate { get; set; }
}
