namespace QubeFin.Tracking.Application.Enums;

// Values match the web models (features/tracking/models/geo-tag.ts) and are sent as plain strings.

// Member and OdMember are the member's home
public enum GeoTagKind
{
    Branch,
    GroupCentre,
    Member,
    OdMember,
    EmployeeHome
}

// Task picker filters (POST geo-tags/points/search, /map, /select)
public enum GeoTagVerification
{
    All,
    Verified,
    NotVerified
}

// Task picker list (POST v2/geo-tags/points/search): All = tagged and untagged (default), Tagged, Untagged
public enum GeoTagTagging
{
    All,
    Tagged,
    Untagged
}

// Selectable = Available + Warned
public enum GeoTagAvailability
{
    All,
    Selectable,
    Available
}

// Whether a place can be put in the job being built (same duplicate check as create job / add tasks)
public enum AvailabilityState
{
    Available,
    Warned,
    Blocked
}

public enum AvailabilityReason
{
    LocationNotVerified,
    AlreadyInJob,
    PendingWithAssignee,
    PendingWithOthers
}
