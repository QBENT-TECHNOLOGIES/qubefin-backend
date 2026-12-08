using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.Enums;

namespace QubeFin.Tracking.Application.GeoTags.Points;

// The task picker's places, split into a paged list (B5a), a map (B5b) and a selection (B5c).
// All three take the same filter body, so the list, the map and the selection always agree.

#region --- REQUEST ---
public record GeoBounds(double South, double West, double North, double East);

public record GeoLatLng(double Lat, double Lng);

// Shared filters; every one is optional except OrganizationUnitId, and they combine with AND
public class GeoTagPointFilter
{
    // The branch (required). Outside the user's scope → 403.
    public Guid? OrganizationUnitId { get; set; }
    // GroupCentre, Member, OdMember; null or empty = all three
    public List<GeoTagKind>? Kinds { get; set; }
    // Trimmed; under 2 characters is ignored; every space-separated word must be found in the name, code, loan no,
    // address, group name, or the Credit Officer's name or code
    public string? SearchText { get; set; }
    // Places mapped to this Credit Officer (employee id)
    public Guid? CreditOfficerId { get; set; }
    // The group and its members
    public Guid? GroupId { get; set; }
    // OD members only; other kinds are not affected
    public DpdRange? DpdRange { get; set; }
    public GeoTagVerification Verification { get; set; } = GeoTagVerification.All;
    public GeoTagAvailability Availability { get; set; } = GeoTagAvailability.All;
    // The person the job is for; without it only AlreadyInJob is checked
    public Guid? AssigneeId { get; set; }
    // The job's dates (start empty = today), for the overlap rule
    public DateOnly? StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    // Add tasks only: places already pending in this job are Blocked (AlreadyInJob)
    public Guid? JobId { get; set; }
}

// B5a. SortOn: default (kind, DPD high to low, name) | name | refCode | dpd | overdueAmount
public class GeoTagPointSearchRequest : GeoTagPointFilter
{
    // All (default) | Tagged | Untagged. An untagged place has location null and can still become a task (to capture it).
    public GeoTagTagging Tagging { get; set; } = GeoTagTagging.All;
    public int PageIndex { get; set; }
    public int PageSize { get; set; } = 50;
    public string? SortOn { get; set; } = "default";
    public SortDirection SortDirection { get; set; } = SortDirection.Asc;
    // true on the first page and after a filter change; false when only the page changes
    public bool IncludeSummary { get; set; } = true;
}

// B5b
public class GeoTagPointMapRequest : GeoTagPointFilter
{
    public GeoBounds? Bounds { get; set; }
    // Google Maps zoom, 0–22
    public int? Zoom { get; set; }
    // Above this many places in the bounds, clusters are returned
    public int MaxPoints { get; set; } = 1500;
}

// B5c. At most one area: Bounds (Select in view) or Polygon (Draw area); neither = the whole filter (Select all)
public class GeoTagPointSelectRequest : GeoTagPointFilter
{
    public GeoBounds? Bounds { get; set; }
    public List<GeoLatLng>? Polygon { get; set; }
    public int Limit { get; set; } = 2000;
}
#endregion

#region --- RESPONSE ---
public record PendingWithResponse(Guid AssigneeId, string? AssigneeName, Guid JobId, string JobCode);

public record AvailabilityResponse(AvailabilityState State, AvailabilityReason? Reason, List<PendingWithResponse> PendingWith);

public record GeoTagPointItem(
    Guid Id,
    GeoTagKind Kind,
    Guid RefId,
    string Name,
    string? RefCode,
    string? LoanAccountNo,
    Guid OrganizationUnitId,
    string? Address,
    // null for an untagged place (list with tagging Untagged / All)
    GeoPoint? Location,
    int? TaskLocationMatchInMeters,
    bool Verified,
    Guid? CreditOfficerId,
    string? CreditOfficerName,
    string? CreditOfficerCode,
    Guid? GroupId,
    string? GroupName,
    int? Dpd,
    decimal? OverdueAmount,
    AvailabilityResponse Availability);

public record GeoTagPointCreditOfficerCount(Guid Id, string? Name, string? EmployeeCode, int Count);

// Facet counts: each applies every filter except its own
public record GeoTagPointSummary(
    Dictionary<string, int> CountByKind,
    Dictionary<string, int> UntaggedByKind,
    Dictionary<string, int> CountByDpdRange,
    Dictionary<string, int> CountByState,
    int NotVerifiedCount,
    List<GeoTagPointCreditOfficerCount> CreditOfficers);

public record GeoTagPointSearchResponse(List<GeoTagPointItem> Items, int TotalRecords, GeoTagPointSummary? Summary);

// A map pin: the list item without address, group name and loan no
public record GeoTagMapPin(
    Guid Id,
    GeoTagKind Kind,
    Guid RefId,
    string Name,
    string? RefCode,
    Guid OrganizationUnitId,
    GeoPoint Location,
    int? TaskLocationMatchInMeters,
    bool Verified,
    Guid? CreditOfficerId,
    string? CreditOfficerName,
    string? CreditOfficerCode,
    Guid? GroupId,
    int? Dpd,
    decimal? OverdueAmount,
    AvailabilityResponse Availability);

public record GeoTagMapCluster(
    string Key,
    GeoPoint Position,
    int Count,
    Dictionary<string, int> CountByKind,
    int SelectableCount,
    GeoBounds Bounds);

// Mode: Points (Points filled, Clusters empty) | Clusters (Clusters filled, Points empty)
public record GeoTagPointMapResponse(string Mode, int TotalInBounds, bool Truncated, List<GeoTagMapPin> Points, List<GeoTagMapCluster> Clusters);

public record GeoTagSelectItem(
    Guid Id,
    GeoTagKind Kind,
    Guid RefId,
    string Name,
    string? RefCode,
    GeoPoint Location,
    int? TaskLocationMatchInMeters,
    AvailabilityResponse Availability);

public record GeoTagPointSelectResponse(List<GeoTagSelectItem> Items, int Total, bool Truncated);
#endregion
