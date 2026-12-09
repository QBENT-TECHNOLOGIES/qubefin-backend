using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblGroupExcelDatum
{
    public string? BranchName { get; set; }

    public string? BranchId { get; set; }

    public string? GroupId { get; set; }

    public string? GroupName { get; set; }

    public string? Coname { get; set; }

    public string? Wegrowid { get; set; }

    public string? Esafgravityid { get; set; }

    public string? Collday { get; set; }

    public string? Installmentfrequency { get; set; }

    public DateOnly? Biweeklystartdate { get; set; }
}
