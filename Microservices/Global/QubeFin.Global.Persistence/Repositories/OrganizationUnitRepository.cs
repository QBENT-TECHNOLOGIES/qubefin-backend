using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Mappers.Global;
using QubeFin.Persistence.Models.Global;

namespace QubeFin.Global.Persistence.Repositories;

// The State and District above an administrative unit (Ward / Village / Block ...).
public record AreaOfUnit(Guid? StateId, string? StateName, Guid? DistrictId, string? DistrictName);

public record InchargeCandidate(bool IsActive, bool IsIncharge, bool HasEmployee);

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
    Task<int> ReassignPendingApprovalsAsync(IReadOnlyCollection<Guid> fromDesignationIds, Guid toDesignationId, CancellationToken cancellationToken);
    Task<int> GetNextCodeValAsync(CancellationToken cancellationToken);
    Task<bool> ExistsByNameAsync(string name, Guid? parentId, Guid? excludedId, CancellationToken cancellationToken);
    Task<bool> IsSelfOrDescendantAsync(Guid candidateParentId, Guid organizationUnitId, CancellationToken cancellationToken);
    Task<bool> IsDistrictAsync(Guid administrativeUnitId, CancellationToken cancellationToken);
    Task<Guid?> GetBranchTypeIdAsync(CancellationToken cancellationToken);
    Task<AreaOfUnit?> GetAreaOfAsync(Guid administrativeUnitId, CancellationToken cancellationToken);
}

internal class OrganizationUnitRepository(QubeFinDataContext context) : IOrganizationUnitRepository
{
    private static readonly string[] ClosedStatuses = ["Approved", "Rejected", "Cancelled"];
    private static readonly string[] RegularizationCategories = ["ATTENDANCE", "ONDUTY"];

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

    // The organization unit type named "Branch".
    public async Task<Guid?> GetBranchTypeIdAsync(CancellationToken cancellationToken)
    {
        return await context.TblOrganizationUnitTypes.AsNoTracking()
            .Where(t => t.Name == "Branch")
            .Select(t => (Guid?)t.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    // Walks up from an administrative unit (ward, village, block ...) to the District and the State above it.
    public async Task<AreaOfUnit?> GetAreaOfAsync(Guid administrativeUnitId, CancellationToken cancellationToken)
    {
        var units = await context.TblAdministrativeUnits.AsNoTracking()
            .Select(m => new { m.Id, m.Name, m.ParentId, TypeName = m.AdministrativeUnitType.Name })
            .ToDictionaryAsync(m => m.Id, cancellationToken);

        Guid? stateId = null, districtId = null;
        string? stateName = null, districtName = null;

        var visitedIds = new HashSet<Guid>();
        var currentId = (Guid?)administrativeUnitId;
        while (currentId.HasValue && visitedIds.Add(currentId.Value) && units.TryGetValue(currentId.Value, out var unit))
        {
            if (unit.TypeName == "District") { districtId = unit.Id; districtName = unit.Name; }
            else if (unit.TypeName == "State") { stateId = unit.Id; stateName = unit.Name; }
            currentId = unit.ParentId;
        }
        return districtId is null && stateId is null ? null : new AreaOfUnit(stateId, stateName, districtId, districtName);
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

        return previous.Select(d => d.Id).ToList();
    }

    public async Task<int> ReassignPendingApprovalsAsync(IReadOnlyCollection<Guid> fromDesignationIds, Guid toDesignationId, CancellationToken cancellationToken)
    {
        if (fromDesignationIds.Count == 0) return 0;

        var newHolderIds = context.TblEmployeeDesignations
            .Where(ed => ed.DesignationId == toDesignationId && ed.EffectiveTo == null)
            .Select(ed => ed.EmployeeId);

        var pending = await context.TblApprovalRequestEvents
            .Where(e => !e.IsSubmitted && fromDesignationIds.Contains(e.ReceiverDesignationId))
            .Where(e =>
                (e.Category == "LEAVE" && context.TblLeaveRequests.Any(r => r.Id == e.MappingId
                    && !ClosedStatuses.Contains(r.CurrentStatus) && !newHolderIds.Contains(r.EmployeeId)))
                || (e.Category == "LEAVE_PRAYER" && context.TblLeavePrayers.Any(r => r.Id == e.MappingId
                    && !ClosedStatuses.Contains(r.CurrentStatus) && !newHolderIds.Contains(r.EmployeeId)))
                || (RegularizationCategories.Contains(e.Category) && context.TblAttendanceRegularizations.Any(r => r.Id == e.MappingId
                    && !ClosedStatuses.Contains(r.CurrentStatus) && !newHolderIds.Contains(r.EmployeeId))))
            .ToListAsync(cancellationToken);

        foreach (var item in pending)
            item.ReceiverDesignationId = toDesignationId;

        var requestIds = pending.Select(e => e.MappingId).ToList();
        var notifications = await context.TblNotifications
            .Where(n => !n.IsRead && fromDesignationIds.Contains(n.DesignationId)
                && n.ReferenceId != null && requestIds.Contains(n.ReferenceId.Value))
            .ToListAsync(cancellationToken);

        foreach (var item in notifications)
            item.DesignationId = toDesignationId;

        return pending.Count;
    }
}
