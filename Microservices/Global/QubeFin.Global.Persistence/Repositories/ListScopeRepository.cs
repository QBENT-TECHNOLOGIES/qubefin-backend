using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Tracking;

namespace QubeFin.Global.Persistence.Repositories;

// What a user may see in the Group list and the Member list. SeesAll = super admin or Head Office. Otherwise: the groups
// of the branches in BranchCodes, plus the groups of the designations the employee holds now.
public sealed record ListScope(bool SeesAll, List<int> BranchCodes, List<Guid> OwnDesignationIds);

public interface IListScopeRepository
{
    Task<ListScope> GetAsync(Guid userId, Guid employeeId, CancellationToken cancellationToken);
}

// The hierarchy and the Head Office rule come from [Tracking].[USP_GetTrackingViewer] (the same answer the Tracking pages use):
// Role Admin = super admin or Head Office; otherwise BranchIdsCsv holds the branches under the user.
public class ListScopeRepository(QubeFinDataContext context) : IListScopeRepository
{
    public async Task<ListScope> GetAsync(Guid userId, Guid employeeId, CancellationToken cancellationToken)
    {
        var viewer = (await context.SP_GetTrackingViewer(userId, cancellationToken)).FirstOrDefault();

        if (viewer is not null && viewer.Role == TrackingRole.Admin)
            return new ListScope(true, [], []);

        var branchIds = IdsOf(viewer?.BranchIdsCsv);
        var branchCodes = branchIds.Count == 0
            ? []
            : await context.TblOrganizationUnits.AsNoTracking()
                .Where(o => branchIds.Contains(o.Id))
                .Select(o => o.CodeVal)
                .ToListAsync(cancellationToken);

        var ownDesignationIds = await context.TblEmployeeDesignations.AsNoTracking()
            .Where(ed => ed.EmployeeId == employeeId && ed.EffectiveTo == null)
            .Select(ed => ed.DesignationId)
            .ToListAsync(cancellationToken);

        return new ListScope(false, branchCodes, ownDesignationIds);
    }

    private static List<Guid> IdsOf(string? csv) =>
        string.IsNullOrEmpty(csv)
            ? []
            : csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Guid.Parse).ToList();
}
