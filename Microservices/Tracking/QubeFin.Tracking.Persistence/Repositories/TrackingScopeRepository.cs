using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Tracking;
using System.Text.Json;

namespace QubeFin.Tracking.Persistence.Repositories;

public interface ITrackingScopeRepository
{
    Task<TrackingViewer?> GetViewerAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<TrackingBranch>> GetBranchesAsync(IReadOnlyList<Guid> branchIds, CancellationToken cancellationToken = default);
    Task<List<UserWiseBranchItem>> GetUserWiseBranchesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<CreditOfficerGroupItem>> GetCreditOfficerWiseGroupsAsync(Guid userId, Guid coId, CancellationToken cancellationToken = default);
    Task<List<BranchCreditOfficerItem>> GetBranchWiseCreditOfficersAsync(Guid userId, Guid organizationUnitId, CancellationToken cancellationToken = default);
    Task<TblTrackingSetting?> GetTrackingSettingAsync(CancellationToken cancellationToken = default);
    Task<List<TrackingFieldOfficer>> GetFieldOfficersAsync(TrackingViewer viewer, Guid? organizationUnitId, CancellationToken cancellationToken = default);
    Task<TrackingOfficer?> GetOfficerAsync(Guid employeeId, CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, BranchCode>> GetBranchCodesAsync(IEnumerable<Guid> branchIds, CancellationToken cancellationToken = default);
    Task<DateOnly?> GetFinancialYearStartAsync(DateOnly day, CancellationToken cancellationToken = default);
}

public class TrackingScopeRepository(QubeFinDataContext context) : ITrackingScopeRepository
{
    private const string AllBranches = "All branches";
    public async Task<TrackingViewer?> GetViewerAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = (await context.Set<TrackingViewerResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetTrackingViewer] @UserId = {userId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .FirstOrDefault();
        if (user is null) return null;

        // The procedure decides the access: Role is Admin (super admin or Head Office: everything), a tracking post, or there is no row
        if (user.Role == TrackingRole.Admin)
        {
            return new TrackingViewer(
                user.UserId,
                user.EmployeeId,
                user.EmployeeName ?? user.UserName,
                TrackingRole.Admin,
                null,
                AllBranches,
                IdsOf(user.UnitIdsCsv),
                IdsOf(user.BranchIdsCsv));
        }

        if (user.EmployeeId is null || user.UnitId is null || !TrackingRole.IsTrackingPost(user.Role)) return null;

        return new TrackingViewer(
            user.UserId,
            user.EmployeeId,
            user.EmployeeName ?? user.UserName,
            user.Role,
            user.UnitId,
            user.UnitName ?? string.Empty,
            IdsOf(user.UnitIdsCsv),
            IdsOf(user.BranchIdsCsv));
    }
    public async Task<List<TrackingBranch>> GetBranchesAsync(IReadOnlyList<Guid> branchIds, CancellationToken cancellationToken = default)
    {
        var branches = await context.Set<TrackingBranchResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetTrackingBranches] @BranchIds = {CsvOf(branchIds)}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
        var setting = await GetTrackingSettingAsync(cancellationToken);

        return branches
            .Select(b => new TrackingBranch(
                b.Id,
                b.Name,
                b.Code,
                b.AreaName,
                b.DivisionName,
                GeoCoordinates.ToGeoPoint(b.Latitude, b.Longitude),
                setting?.BranchOperatingRadiusInKm))
            .ToList();
    }

    public async Task<List<UserWiseBranchItem>> GetUserWiseBranchesAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await context.Set<UserWiseBranchItem>()
            .FromSqlInterpolated($@"SELECT DISTINCT B.Id, B.Name, CAST(OU.CodeVal AS NVARCHAR(20)) AS Code
                FROM [Global].[Fn_GetUserWiseBranches]({userId}) B
                INNER JOIN [Global].[Tbl_OrganizationUnit] OU ON OU.Id = B.Id")
            .AsNoTracking()
            .OrderBy(b => b.Name)
            .ToListAsync(cancellationToken);

    // Global.USP_GetCreditOfficerWiseGroups: the groups whose designation this Credit Officer holds now, in the user's branches
    public async Task<List<CreditOfficerGroupItem>> GetCreditOfficerWiseGroupsAsync(Guid userId, Guid coId, CancellationToken cancellationToken = default) =>
        await context.Set<CreditOfficerGroupItem>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetCreditOfficerWiseGroups] @UserId = {userId}, @CoId = {coId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<List<BranchCreditOfficerItem>> GetBranchWiseCreditOfficersAsync(Guid userId, Guid organizationUnitId, CancellationToken cancellationToken = default) =>
        await context.Set<BranchCreditOfficerItem>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetBranchWiseCreditOfficers] @UserId = {userId}, @OrganizationUnitId = {organizationUnitId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    public async Task<TblTrackingSetting?> GetTrackingSettingAsync(CancellationToken cancellationToken = default) =>
        (await context.TblTrackingSettings
            .FromSqlRaw("EXEC [Tracking].[USP_GetTrackingSetting]")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .FirstOrDefault();
    public async Task<List<TrackingFieldOfficer>> GetFieldOfficersAsync(TrackingViewer viewer, Guid? organizationUnitId, CancellationToken cancellationToken = default)
    {
        var rows = await context.Set<FieldOfficerResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetFieldOfficers] @UserId = {viewer.UserId}, @OrganizationUnitId = {organizationUnitId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return rows.Select(r => new TrackingFieldOfficer(
            r.Id,
            r.EmployeeCode,
            r.Name,
            r.Role,
            r.Designation,
            r.OrganizationUnitId,
            r.OrganizationUnitName,
            r.UnitName,
            string.IsNullOrEmpty(r.OrganizationUnitsJson)
                ? []
                : JsonSerializer.Deserialize<List<OrganizationUnits>>(r.OrganizationUnitsJson, JsonOptions) ?? [],
            r.Phone,
            r.PresentLatitude.HasValue && r.PresentLongitude.HasValue
                ? GeoCoordinates.ToGeoPoint((decimal)r.PresentLatitude.Value, (decimal)r.PresentLongitude.Value)
                : null,
            r.ReportingOfficerName,
            r.CanAssign)).ToList();
    }

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };
    public async Task<TrackingOfficer?> GetOfficerAsync(Guid employeeId, CancellationToken cancellationToken = default)
    {
        var officer = (await context.Set<TrackingOfficerResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetTrackingOfficer] @EmployeeId = {employeeId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .FirstOrDefault();
        if (officer is null) return null;

        return new TrackingOfficer(
            officer.EmployeeId,
            officer.FullName,
            officer.DesignationId,
            officer.PostName,
            officer.UnitId,
            IdsOf(officer.BranchIdsCsv));
    }
    public async Task<Dictionary<Guid, BranchCode>> GetBranchCodesAsync(IEnumerable<Guid> branchIds, CancellationToken cancellationToken = default)
    {
        var ids = branchIds.Distinct().ToList();
        return (await context.Set<BranchCodeResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetBranchCodes] @BranchIds = {CsvOf(ids)}")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .ToDictionary(b => b.Id, b => new BranchCode(b.Id, b.Name, b.CodeVal));
    }
    public async Task<DateOnly?> GetFinancialYearStartAsync(DateOnly day, CancellationToken cancellationToken = default)
    {
        var starts = await context.Database
            .SqlQuery<DateOnly>($"EXEC [Tracking].[USP_GetFinancialYearStart] @Day = {day}")
            .ToListAsync(cancellationToken);
        return starts.Count == 0 ? null : starts[0];
    }

    private static string CsvOf(IEnumerable<Guid> ids) => string.Join(',', ids);

    private static List<Guid> IdsOf(string? csv) =>
        string.IsNullOrEmpty(csv)
            ? []
            : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Guid.Parse).ToList();
}
