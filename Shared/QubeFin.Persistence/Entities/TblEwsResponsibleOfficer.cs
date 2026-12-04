using System;
using System.Collections.Generic;

namespace QubeFin.Persistence.Entities;

public partial class TblEwsResponsibleOfficer
{
    public Guid Id { get; set; }

    public Guid TaskId { get; set; }

    public Guid EmployeeId { get; set; }

    public DateTime CreatedOn { get; set; }

    public virtual TblEmployee Employee { get; set; } = null!;

    public virtual TblJobTask Task { get; set; } = null!;
}
