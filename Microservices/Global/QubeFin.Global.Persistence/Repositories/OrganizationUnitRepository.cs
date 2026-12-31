using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Mappers.Global;
using QubeFin.Persistence.Models.Global;

namespace QubeFin.Global.Persistence.Repositories;

public record InchargeCandidate(bool IsActive, bool IsIncharge, bool HasEmployee);

// Unassigned: the new incharge's own requests for which nobody above could be found; they are left as they were.
public record ApprovalReassignment(int Moved, int Unassigned);

public interface IOrganizationUnitRepository
{
    Task<IEnumerable<OrganizationUnitTree>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrganizationUnit?> GetByIdAsync(Guid id);
    Task AddAsync(OrganizationUnit organizationUnit);
    void Update(OrganizationUnit organizationUnit);
    Task<List<OrganizationUnit>> GetAllOrganisationUnit(CancellationToken cancellationToken);
    Task AddDesignationAsync(string name, Guid organizationUnitId, Guid postId, Guid roleId, Guid salaryGradeId, Guid userId);
    Task DesignationStatusUpdateAsync(Guid designationId);
    Task<InchargeCandidate?> GetDesignationForInchargeAsync(Guid designationId, CancellationToken cancellationToken);
    Task<List<Guid>> SetInchargeAsync(Guid designationId, Guid userId, CancellationToken cancellationToken);
    Task<ApprovalReassignment> ReassignPendingApprovalsAsync(IReadOnlyCollection<Guid> fromDesignationIds, Guid toDesignationId, CancellationToken cancellationToken);
    Task<int> GetNextCodeValAsync(CancellationToken cancellationToken);
    Task<bool> ExistsByNameAsync(string name, Guid? parentId, Guid? excludedId, CancellationToken cancellationToken);
    Task<bool> IsSelfOrDescendantAsync(Guid candidateParentId, Guid organizationUnitId, CancellationToken cancellationToken);
    Task<bool> IsDistrictAsync(Guid administrativeUnitId, CancellationToken cancellationToken);
}

internal class OrganizationUnitRepository(QubeFinDataContext context) : IOrganizationUnitRepository
{
    private static readonly string[] ClosedStatuses = ["Approved", "Rejected", "Cancelled"];
    private static readonly string[] RegularizationCategories = ["ATTENDANCE", "ONDUTY"];
    // Same posts that head a unit in the employee reporting hierarchy
    private static readonly string[] HeadPosts = ["Managing Director", "Divisional Manager", "Area Manager", "Branch Manager"];

    private sealed record PendingApproval(TblApprovalRequestEvent Event, Guid RequesterId);

    public async Task AddAsync(OrganizationUnit organizationUnit)
    {
        await context.TblOrganizationUnits.AddAsync(organizationUnit.ToEntity());
    }

    public async Task<IEnumerable<OrganizationUnitTree>> GetAllAsync(CancellationToken cancellationToken)
    {
        var organizationUnitEntities = await context
            .TblOrganizationUnits
            .Include(m => m.OrganizationUnitType)
            .AsNoTracking()
            .Select(m => new OrganizationUnitTree
            {
                Id = m.Id,
                OrganizationUnitTypeId = m.OrganizationUnitTypeId,
                OrganizationUnitTypeIcon = m.OrganizationUnitType.Icon,
                OrganizationUnitTypeName = m.OrganizationUnitType.Name,
                Name = m.Name,
                ParentId = m.ParentId
            })
            .ToListAsync(cancellationToken);

        return organizationUnitEntities;
    }
    public async Task<OrganizationUnit?> GetByIdAsync(Guid id)
    {
        var organizationUnitEntity = await context.TblOrganizationUnits.AsNoTracking().FirstOrDefaultAsync(m => m.Id == id);
        return organizationUnitEntity?.ToDomain();
    }

    public void Update(OrganizationUnit organizationUnit)
    {
        context.TblOrganizationUnits.Update(organizationUnit.ToEntity());
    }

    public async Task<List<OrganizationUnit>> GetAllOrganisationUnit(CancellationToken cancellationToken)
    {
        var organizationUnitEntity = await context.TblOrganizationUnits.AsNoTracking().OrderBy(m => m.CodeVal).ToListAsync(cancellationToken) ?? throw new Exception("No organization found.");
        return organizationUnitEntity?.ToDomain().ToList();
    }
    public async Task<int> GetNextCodeValAsync(CancellationToken cancellationToken)
    {
        var highestCodeVal = await context.TblOrganizationUnits
            .AsNoTracking()
            .MaxAsync(m => (int?)m.CodeVal, cancellationToken);

        return (highestCodeVal ?? 0) + 1;
    }

    public async Task<bool> ExistsByNameAsync(string name, Guid? parentId, Guid? excludedId, CancellationToken cancellationToken)
    {
        return await context.TblOrganizationUnits
            .AsNoTracking()
            .AnyAsync(m => m.Name.Trim().ToLower() == name.Trim().ToLower()
                && m.ParentId == parentId
                && (excludedId == null || m.Id != excludedId), cancellationToken);
    }

    public async Task<bool> IsSelfOrDescendantAsync(Guid candidateParentId, Guid organizationUnitId, CancellationToken cancellationToken)
    {
        var parentLookup = await context.TblOrganizationUnits
            .AsNoTracking()
            .Select(m => new { m.Id, m.ParentId })
            .ToDictionaryAsync(m => m.Id, m => m.ParentId, cancellationToken);

        var visitedIds = new HashSet<Guid>();
        var currentId = (Guid?)candidateParentId;

        while (currentId.HasValue && visitedIds.Add(currentId.Value))
        {
            if (currentId.Value == organizationUnitId)
            {
                return true;
            }

            currentId = parentLookup.TryGetValue(currentId.Value, out var parentId) ? parentId : null;
        }

        return false;
    }

    public async Task<bool> IsDistrictAsync(Guid administrativeUnitId, CancellationToken cancellationToken)
    {
        return await context.TblAdministrativeUnits
            .AsNoTracking()
            .AnyAsync(m => m.Id == administrativeUnitId && m.AdministrativeUnitType.Name == "District", cancellationToken);
    }

    public async Task AddDesignationAsync(string name, Guid organizationUnitId, Guid postId, Guid roleId, Guid salaryGradeId, Guid userId)
    {
        //var existingDesignation = await context.TblDesignations
        //    .AsNoTracking()
        //    .FirstOrDefaultAsync(d => d.Name.Trim().ToLower() == name.Trim().ToLower() && d.OrganizationUnitId == organizationUnitId);
        //if (existingDesignation != null)
        //{
        //    throw new InvalidOperationException($"Designation {name} already exists under the specified organization unit.");
        //}

        var designation = new TblDesignation
        {
            Id = Guid.NewGuid(),
            Name = name,
            OrganizationUnitId = organizationUnitId,
            PostId = postId,
            IsActive = true,
            CreatedBy = userId,
            CreatedOn = DateTime.UtcNow,
            TblDesignationRoles = new List<TblDesignationRole>
            {
                new TblDesignationRole
                {
                    Id = Guid.NewGuid(),
                    RoleId = roleId,
                    CreatedBy = userId,
                    CreatedOn = DateTime.UtcNow
                }
            },
            TblDesignationGradeMappings = new List<TblDesignationGradeMapping>
            {
                new TblDesignationGradeMapping
                {
                    Id = Guid.NewGuid(),
                    GradeId = salaryGradeId,
                    IsActive = true
                }
            }
        };
        await context.TblDesignations.AddAsync(designation);
    }
    public async Task DesignationStatusUpdateAsync(Guid DesignationId)
    {
        var desigantionEntity = await context.TblDesignations.FirstOrDefaultAsync(d => d.Id == DesignationId);
        if(desigantionEntity == null)
        {
            throw new InvalidOperationException($"Designation with ID {DesignationId} does not exist.");
        }
        desigantionEntity.IsActive = !desigantionEntity.IsActive;
        context.TblDesignations.Update(desigantionEntity);
    }

    public Task<InchargeCandidate?> GetDesignationForInchargeAsync(Guid designationId, CancellationToken cancellationToken) =>
        context.TblDesignations
            .AsNoTracking()
            .Where(d => d.Id == designationId)
            .Select(d => new InchargeCandidate(
                d.IsActive,
                d.IsIncharge,
                d.TblEmployeeDesignations.Any(ed => ed.EffectiveTo == null)))
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<List<Guid>> SetInchargeAsync(Guid designationId, Guid userId, CancellationToken cancellationToken)
    {
        var designation = await context.TblDesignations.FirstAsync(d => d.Id == designationId, cancellationToken);
        var previous = await context.TblDesignations
            .Where(d => d.IsIncharge && d.OrganizationUnitId == designation.OrganizationUnitId && d.Id != designationId)
            .ToListAsync(cancellationToken);

        foreach (var item in previous)
        {
            item.IsIncharge = false;
            item.LastModifiedBy = userId;
            item.LastModifiedOn = DateTime.Now;
        }

        designation.IsIncharge = true;
        designation.LastModifiedBy = userId;
        designation.LastModifiedOn = DateTime.Now;

        if (previous.Count > 0) return previous.Select(d => d.Id).ToList();

        // Nobody was marked incharge: a head who has left is still the receiver of the unit's pending approvals.
        return await context.TblDesignations
            .Where(d => d.OrganizationUnitId == designation.OrganizationUnitId && d.Id != designationId
                && HeadPosts.Contains(d.Post.Name)
                && !d.TblEmployeeDesignations.Any(ed => ed.EffectiveTo == null))
            .Select(d => d.Id)
            .ToListAsync(cancellationToken);
    }

    // Pending approvals of the previous incharge go to the new one. The new incharge cannot approve their own
    // requests, so those go to the level above (see FindApproverAboveAsync).
    public async Task<ApprovalReassignment> ReassignPendingApprovalsAsync(IReadOnlyCollection<Guid> fromDesignationIds, Guid toDesignationId, CancellationToken cancellationToken)
    {
        if (fromDesignationIds.Count == 0) return new ApprovalReassignment(0, 0);

        var organizationUnitId = await context.TblDesignations
            .Where(d => d.Id == toDesignationId)
            .Select(d => d.OrganizationUnitId)
            .FirstAsync(cancellationToken);

        var newHolderIds = await context.TblEmployeeDesignations
            .Where(ed => ed.DesignationId == toDesignationId && ed.EffectiveTo == null)
            .Select(ed => ed.EmployeeId)
            .ToListAsync(cancellationToken);

        var approverAbove = new Dictionary<Guid, Guid?>();
        var moves = new Dictionary<(Guid RequestId, Guid DesignationId), Guid>();   // -> new receiver designation
        var moved = 0;
        var unassigned = 0;

        foreach (var (approval, requesterId) in await GetPendingApprovalsAsync(fromDesignationIds, cancellationToken))
        {
            Guid? receiverId = toDesignationId;

            if (newHolderIds.Contains(requesterId))
            {
                if (!approverAbove.TryGetValue(requesterId, out receiverId))
                {
                    receiverId = await FindApproverAboveAsync(organizationUnitId, requesterId, cancellationToken);
                    approverAbove[requesterId] = receiverId;
                }
            }

            if (receiverId is not Guid newReceiverId)
            {
                unassigned++;
                continue;
            }

            moves[(approval.MappingId, approval.ReceiverDesignationId)] = newReceiverId;
            approval.ReceiverDesignationId = newReceiverId;
            moved++;
        }

        await MoveNotificationsAsync(moves, cancellationToken);

        return new ApprovalReassignment(moved, unassigned);
    }

    // Unread notifications follow the requests they belong to
    private async Task MoveNotificationsAsync(Dictionary<(Guid RequestId, Guid DesignationId), Guid> moves, CancellationToken cancellationToken)
    {
        var requestIds = moves.Keys.Select(k => k.RequestId).Distinct().ToList();
        var designationIds = moves.Keys.Select(k => k.DesignationId).Distinct().ToList();

        var notifications = await context.TblNotifications
            .Where(n => !n.IsRead && designationIds.Contains(n.DesignationId)
                && n.ReferenceId != null && requestIds.Contains(n.ReferenceId.Value))
            .ToListAsync(cancellationToken);

        foreach (var item in notifications)
        {
            if (moves.TryGetValue((item.ReferenceId!.Value, item.DesignationId), out var newDesignationId))
                item.DesignationId = newDesignationId;
        }
    }

    // Unsubmitted approval events of open requests that are waiting on any of the given designations
    private async Task<List<PendingApproval>> GetPendingApprovalsAsync(IReadOnlyCollection<Guid> receiverDesignationIds, CancellationToken cancellationToken)
    {
        var events = context.TblApprovalRequestEvents
            .Where(e => !e.IsSubmitted && receiverDesignationIds.Contains(e.ReceiverDesignationId));

        var leaveRequests = await events
            .Where(e => e.Category == "LEAVE")
            .Join(context.TblLeaveRequests.Where(r => !ClosedStatuses.Contains(r.CurrentStatus)),
                e => e.MappingId, r => r.Id, (e, r) => new PendingApproval(e, r.EmployeeId))
            .ToListAsync(cancellationToken);

        var leavePrayers = await events
            .Where(e => e.Category == "LEAVE_PRAYER")
            .Join(context.TblLeavePrayers.Where(r => !ClosedStatuses.Contains(r.CurrentStatus)),
                e => e.MappingId, r => r.Id, (e, r) => new PendingApproval(e, r.EmployeeId))
            .ToListAsync(cancellationToken);

        var regularizations = await events
            .Where(e => RegularizationCategories.Contains(e.Category))
            .Join(context.TblAttendanceRegularizations.Where(r => !ClosedStatuses.Contains(r.CurrentStatus)),
                e => e.MappingId, r => r.Id, (e, r) => new PendingApproval(e, r.EmployeeId))
            .ToListAsync(cancellationToken);

        return [.. leaveRequests, .. leavePrayers, .. regularizations];
    }

    // Who approves the requests of a unit's own incharge: the nearest incharge above, short of the head office
    // (Branch -> Area -> Division); then the HOD of the requester's department; then the head office incharge.
    private async Task<Guid?> FindApproverAboveAsync(Guid organizationUnitId, Guid requesterId, CancellationToken cancellationToken)
    {
        var parentLookup = await context.TblOrganizationUnits
            .AsNoTracking()
            .Select(m => new { m.Id, m.ParentId })
            .ToDictionaryAsync(m => m.Id, m => m.ParentId, cancellationToken);

        var ancestorIds = new List<Guid>();   // nearest first, head office last
        var visitedIds = new HashSet<Guid> { organizationUnitId };
        var currentId = parentLookup.GetValueOrDefault(organizationUnitId);

        while (currentId.HasValue && visitedIds.Add(currentId.Value))
        {
            ancestorIds.Add(currentId.Value);
            currentId = parentLookup.GetValueOrDefault(currentId.Value);
        }

        // The head office has nobody above it
        if (ancestorIds.Count == 0) return null;

        foreach (var ancestorId in ancestorIds.SkipLast(1))
        {
            var inchargeId = await FindInchargeAsync(ancestorId, requesterId, cancellationToken);
            if (inchargeId.HasValue) return inchargeId;
        }

        return await FindHodDesignationAsync(requesterId, cancellationToken)
            ?? await FindInchargeAsync(ancestorIds[^1], requesterId, cancellationToken);
    }

    private Task<Guid?> FindInchargeAsync(Guid organizationUnitId, Guid requesterId, CancellationToken cancellationToken) =>
        context.TblDesignations
            .Where(d => d.OrganizationUnitId == organizationUnitId && d.IsIncharge && d.IsActive
                && d.TblEmployeeDesignations.Any(ed => ed.EffectiveTo == null)
                && !d.TblEmployeeDesignations.Any(ed => ed.EffectiveTo == null && ed.EmployeeId == requesterId))
            .Select(d => (Guid?)d.Id)
            .FirstOrDefaultAsync(cancellationToken);

    // Current designation of the HOD of the requester's department, unless the requester is that HOD
    private Task<Guid?> FindHodDesignationAsync(Guid requesterId, CancellationToken cancellationToken) =>
        context.TblEmployees
            .Where(e => e.Id == requesterId && e.Department!.HodEmployeeId != requesterId)
            .SelectMany(e => context.TblEmployeeDesignations
                .Where(ed => ed.EmployeeId == e.Department!.HodEmployeeId && ed.EffectiveTo == null && ed.Designation.IsActive))
            .OrderByDescending(ed => ed.EffectiveFrom)
            .Select(ed => (Guid?)ed.DesignationId)
            .FirstOrDefaultAsync(cancellationToken);
}
