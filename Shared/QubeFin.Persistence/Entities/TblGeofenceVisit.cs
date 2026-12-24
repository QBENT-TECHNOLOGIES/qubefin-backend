using System;
using System.Collections.Generic;
using NetTopologySuite.Geometries;

namespace QubeFin.Persistence.Entities;

public partial class TblGeofenceVisit
{
    public Guid Id { get; set; }

    public Guid EmployeeId { get; set; }

    public Guid TaskId { get; set; }

    public string? TaskName { get; set; }

    public DateTime EnteredAt { get; set; }

    public Geometry? EnteredLocation { get; set; }

    public bool EnteredAfterGap { get; set; }

    public DateTime? ExitedAt { get; set; }

    public Geometry? ExitedLocation { get; set; }

    public string? ExitReason { get; set; }

    public bool ExitInferred { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
