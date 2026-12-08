namespace QubeFin.Persistence.Models.Tracking;

// What Tracking.USP_SearchGeoTagPoints is asked for. Mode: List (B5a) | Map (B5b) | Select (B5c).
public record GeoTagPointQuery(
    string Mode,
    Guid OrganizationUnitId,
    DateOnly Today,
    IReadOnlyList<string>? Kinds,
    string? SearchText,
    Guid? CreditOfficerId,
    Guid? GroupId,
    int? DpdMin,
    int? DpdMax,
    string Verification,
    string Availability,
    Guid? AssigneeId,
    DateOnly? StartDate,
    DateOnly? EndDate,
    Guid? JobId,
    double? South = null,
    double? West = null,
    double? North = null,
    double? East = null,
    // Planar POLYGON((lng lat, ...)) for a drawn area
    string? PolygonWkt = null,
    string? SortOn = null,
    bool SortDescending = false,
    int PageIndex = 0,
    int PageSize = 50,
    bool IncludeSummary = false,
    int? Zoom = null,
    int MaxPoints = 1500,
    int Limit = 2000,
    // List only: All (default) | Tagged | Untagged
    string Tagging = "All");

// The rows plus the OUTPUT values: SummaryJson (List with summary), MapMode / ClustersJson (Map), Truncated (Map, Select)
public record GeoTagPointQueryResult(
    List<GeoTagPointRowResult> Rows,
    int TotalRecords,
    string? SummaryJson,
    string? MapMode,
    string? ClustersJson,
    bool Truncated);

// One place of Tracking.USP_SearchGeoTagPoints. PendingWithJson is [{ assigneeId, assigneeName, jobId, jobCode }], up to 3.
public class GeoTagPointRowResult
{
    public Guid Id { get; set; }
    public string Kind { get; set; } = null!;
    public string? Name { get; set; }
    public string? Code { get; set; }
    public string? LoanNo { get; set; }
    public string? Address { get; set; }
    public double? Lat { get; set; }
    public double? Lng { get; set; }
    public bool Verified { get; set; }
    public Guid? CreditOfficerId { get; set; }
    public string? CreditOfficerName { get; set; }
    public string? CreditOfficerCode { get; set; }
    public Guid? GroupId { get; set; }
    public string? GroupName { get; set; }
    public int? Dpd { get; set; }
    public decimal? OverdueAmount { get; set; }
    public string? State { get; set; }
    public string? Reason { get; set; }
    public string? PendingWithJson { get; set; }
}
