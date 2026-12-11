using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.GeoTags;

internal static class GeoTagRules
{
    private static readonly string[] Managers = [TrackingRole.AssistantBranchManager, TrackingRole.BranchManager, TrackingRole.AreaManager, TrackingRole.DivisionalManager];

    public static bool IsGroupOrMember(GeoTagTarget target) => target.Kind is "GroupCentre" or "Member" or "OdMember";

    // Admin (super admin or Head Office) may update every place
    public static bool CanEdit(TrackingViewer viewer, GeoTagTarget target) => viewer.Role == TrackingRole.Admin || target.Kind switch
    {
        "Branch" => Managers.Contains(viewer.Role) && viewer.BranchIds.Contains(target.BranchId!.Value),
        "EmployeeHome" => viewer.Role == TrackingRole.Admin,
        _ => target.IsOwnedByViewer
            || (Managers.Contains(viewer.Role)
                && target.OwnerPostName is not null
                && TrackingRole.Rank(viewer.Role) > TrackingRole.Rank(target.OwnerPostName)
                && viewer.UnitIdsInScope.Contains(target.OwnerUnitId!.Value))
    };

    // The place as E1 shows it, read back after a change
    public static async Task<GeoTagRow> ReadBackAsync(ITrackingScopeRepository scopeRepository, IGeoTagRepository geoTagRepository, GeoTagTarget target, CancellationToken cancellationToken)
    {
        var setting = await scopeRepository.GetTrackingSettingAsync(cancellationToken);
        return (await geoTagRepository.GetGeoTagsAsync(new GeoTagFilter(
            target.Kind,
            null,
            null,
            null,
            false,
            setting is null ? null : setting.BranchOperatingRadiusInKm * 1000,
            setting?.TaskLocationMatchInMeters,
            target.RefId), cancellationToken)).Rows.Single();
    }
}
