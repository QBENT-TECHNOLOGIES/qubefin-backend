namespace QubeFin.Persistence.Models.Tracking;

// One geo-tagged (or not yet tagged) place of one kind, for the Geo Tags/POIs page
public record GeoTagRow(
    string Kind,
    Guid RefId,
    string Name,
    string? RefCode,
    Guid? BranchId,
    string? BranchName,
    string? Address,
    GeoPoint? Location,
    int? RadiusMeters,
    string? PhotoUrl,
    string? TaggedByName,
    DateTime? TaggedAt,
    // GroupCentre / Member / OdMember: the current holder of the group's designation (null for Branch and EmployeeHome)
    string? FieldOfficerName = null,
    string? FieldOfficerCode = null,
    // Member / OdMember: the member's group (null for the other kinds)
    string? GroupCode = null,
    string? GroupName = null);

public record GeoTagFilter(
    string Kind,
    IReadOnlyList<Guid>? BranchIds,
    Guid? OrganizationUnitId,
    string? SearchText,
    bool OnlyUntagged,
    int? BranchRadiusMeters,
    int? MatchRadiusMeters,
    Guid? RefId = null,
    // name (default) | code | branchName | taggedAt
    string? SortOn = null,
    bool SortDescending = false,
    // 0-based; PageSize null = every row
    int? PageIndex = null,
    int? PageSize = null,
    // GroupCentre / Member / OdMember of this Credit Officer (employee id) only; null = everyone's
    Guid? CoId = null,
    // Member / OdMember of this group only; null = every group
    Guid? GroupId = null);

public record GeoTagSearchResult(List<GeoTagRow> Rows, int TotalRecords);

// The place behind a geo-tag id, with the designation that owns it (a group's mapped CO; a member uses its group's)
public record GeoTagTarget(
    string Kind,
    Guid RefId,
    Guid? BranchId,
    Guid? OwnerDesignationId,
    string? OwnerPostName,
    Guid? OwnerUnitId,
    bool IsOwnedByViewer);
