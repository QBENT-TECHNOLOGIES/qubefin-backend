using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Persistence.Repositories
{
    public interface IGroupRepository
    {
        Task<TblGroup?> GetByIdAsync(Guid id);
        Task AddAsync(TblGroup group);
        Task<BranchInfo?> GetBranchByCodeAsync(int branchCode);
        Task<int?> GetBranchCodeAsync(Guid branchId);
        Task<int> GetNextCodeValAsync(int branchCode);
        Task<bool> NameExistsAsync(int branchCode, string name, Guid? excludedId);
        Task<List<CreditOfficerPost>> GetCreditOfficerPostsOfBranchAsync(Guid branchId);
        Task<CreditOfficerPost?> GetCreditOfficerPostOfEmployeeAsync(Guid employeeId);
        Task<List<Guid>> GetCurrentHolderEmployeeIdsAsync(Guid designationId);
        Task<bool> AdministrativeUnitExistsAsync(Guid administrativeUnitId, CancellationToken cancellationToken);
        Task<TblGroup?> GetByIdNoTrackingAsync(Guid id, CancellationToken cancellationToken);
        Task<bool> IsCurrentHolderOfDesignationAsync(Guid employeeId, Guid designationId, CancellationToken cancellationToken);
        Task<List<EmployeePosition>> GetActivePositionsOfEmployeeAsync(Guid employeeId, CancellationToken cancellationToken);
        Task<List<OrganizationUnitNode>> GetOrganizationUnitNodesAsync(CancellationToken cancellationToken);
        Task<Guid?> GetBranchIdByCodeAsync(int branchCode, CancellationToken cancellationToken);
        Task AddMemberWithTransferAsync(TblMember member, TblMemberTransfer transfer);
        Task<TblSurvey?> GetSurveyWithAssigneesNoTrackingAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<TblGroupGrt?> GetGrtOfSurveyNoTrackingAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<bool> GroupExistsForSurveyAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<Geometry?> GetGroupSurveyLocationAsync(Guid surveyId, CancellationToken cancellationToken);
        Task<List<TblGroupBorrower>> GetBorrowersOfSurveyAsync(Guid surveyId, List<Guid> borrowerIds, CancellationToken cancellationToken);
    }

    // A current Credit Officer position: the designation (which owns the groups) and who holds it now.
    // A current position of an employee (used to work out which groups he can see).
    public record EmployeePosition(Guid DesignationId, Guid OrganizationUnitId, bool IsIncharge, string PostName);

    // One organization unit with its parent, its code and its type name.
    public record OrganizationUnitNode(Guid Id, Guid? ParentId, int CodeVal, string TypeName);

    public record CreditOfficerPost(Guid DesignationId, Guid EmployeeId, string EmployeeName, Guid BranchId, string BranchName);

    // Group Master data access. The branch of a group is found from Tbl_Group.BranchCode = the branch organization unit code.
    public class GroupRepository(QubeFinDataContext context) : IGroupRepository
    {
        public async Task<TblGroup?> GetByIdAsync(Guid id)
        {
            return await context.TblGroups.FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task AddAsync(TblGroup group)
        {
            await context.TblGroups.AddAsync(group);
        }

        public async Task<BranchInfo?> GetBranchByCodeAsync(int branchCode)
        {
            return await context.TblOrganizationUnits.AsNoTracking()
                .Where(o => o.CodeVal == branchCode && o.OrganizationUnitType.Name == "Branch")
                .Select(o => new BranchInfo(o.Id, o.Name))
                .FirstOrDefaultAsync();
        }

        public async Task<int?> GetBranchCodeAsync(Guid branchId)
        {
            return await context.TblOrganizationUnits.AsNoTracking()
                .Where(o => o.Id == branchId)
                .Select(o => (int?)o.CodeVal)
                .FirstOrDefaultAsync();
        }

        // The sequence (1, 2, 3 ...) restarts for each branch.
        public async Task<int> GetNextCodeValAsync(int branchCode)
        {
            var highest = await context.TblGroups.AsNoTracking()
                .Where(g => g.BranchCode == branchCode)
                .MaxAsync(g => (int?)g.CodeVal);
            return (highest ?? 0) + 1;
        }

        public async Task<bool> NameExistsAsync(int branchCode, string name, Guid? excludedId)
        {
            var lowered = name.Trim().ToLower();
            return await context.TblGroups.AsNoTracking()
                .AnyAsync(g => g.BranchCode == branchCode
                    && g.Name.Trim().ToLower() == lowered
                    && (excludedId == null || g.Id != excludedId));
        }

        public async Task<List<CreditOfficerPost>> GetCreditOfficerPostsOfBranchAsync(Guid branchId)
        {
            return await context.TblEmployeeDesignations.AsNoTracking()
                .Where(ed => ed.EffectiveTo == null
                    && ed.Designation.IsActive
                    && ed.Designation.OrganizationUnitId == branchId
                    && ed.Designation.Post.Name == "Credit Officer")
                .Select(ed => new CreditOfficerPost(ed.DesignationId, ed.EmployeeId, ed.Employee.FullName + " (" + ed.Employee.Code + ")",
                    ed.Designation.OrganizationUnitId, ed.Designation.OrganizationUnit.Name))
                .ToListAsync();
        }

        // The Credit Officer position the employee holds now, at a branch.
        public async Task<CreditOfficerPost?> GetCreditOfficerPostOfEmployeeAsync(Guid employeeId)
        {
            return await context.TblEmployeeDesignations.AsNoTracking()
                .Where(ed => ed.EmployeeId == employeeId
                    && ed.EffectiveTo == null
                    && ed.Designation.IsActive
                    && ed.Designation.Post.Name == "Credit Officer"
                    && ed.Designation.OrganizationUnit.OrganizationUnitType.Name == "Branch")
                .Select(ed => new CreditOfficerPost(ed.DesignationId, ed.EmployeeId, ed.Employee.FullName + " (" + ed.Employee.Code + ")",
                    ed.Designation.OrganizationUnitId, ed.Designation.OrganizationUnit.Name))
                .FirstOrDefaultAsync();
        }

        public async Task<List<Guid>> GetCurrentHolderEmployeeIdsAsync(Guid designationId)
        {
            return await context.TblEmployeeDesignations.AsNoTracking()
                .Where(ed => ed.DesignationId == designationId && ed.EffectiveTo == null)
                .Select(ed => ed.EmployeeId)
                .Distinct()
                .ToListAsync();
        }

        public async Task<bool> AdministrativeUnitExistsAsync(Guid administrativeUnitId, CancellationToken cancellationToken)
        {
            return await context.TblAdministrativeUnits.AnyAsync(a => a.Id == administrativeUnitId, cancellationToken);
        }

        public async Task<TblGroup?> GetByIdNoTrackingAsync(Guid id, CancellationToken cancellationToken)
        {
            return await context.TblGroups.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
        }

        public async Task<List<EmployeePosition>> GetActivePositionsOfEmployeeAsync(Guid employeeId, CancellationToken cancellationToken)
        {
            return await context.TblEmployeeDesignations.AsNoTracking()
                .Where(ed => ed.EmployeeId == employeeId && ed.EffectiveTo == null && ed.Designation.IsActive)
                .Select(ed => new EmployeePosition(ed.DesignationId, ed.Designation.OrganizationUnitId, ed.Designation.IsIncharge, ed.Designation.Post.Name))
                .ToListAsync(cancellationToken);
        }

        public async Task<List<OrganizationUnitNode>> GetOrganizationUnitNodesAsync(CancellationToken cancellationToken)
        {
            return await context.TblOrganizationUnits.AsNoTracking()
                .Select(o => new OrganizationUnitNode(o.Id, o.ParentId, o.CodeVal, o.OrganizationUnitType.Name))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> IsCurrentHolderOfDesignationAsync(Guid employeeId, Guid designationId, CancellationToken cancellationToken)
        {
            return await context.TblEmployeeDesignations.AsNoTracking()
                .AnyAsync(ed => ed.EmployeeId == employeeId && ed.EffectiveTo == null && ed.DesignationId == designationId, cancellationToken);
        }

        // The branch (organization unit) of a group is found from its branch code.
        public async Task<Guid?> GetBranchIdByCodeAsync(int branchCode, CancellationToken cancellationToken)
        {
            return await context.TblOrganizationUnits.AsNoTracking()
                .Where(o => o.CodeVal == branchCode && o.OrganizationUnitType.Name == "Branch")
                .Select(o => (Guid?)o.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // One Tbl_Member row and one Tbl_MemberTransfer row, saved together by the unit of work.
        public Task AddMemberWithTransferAsync(TblMember member, TblMemberTransfer transfer)
        {
            context.TblMembers.Add(member);
            context.TblMemberTransfers.Add(transfer);
            return Task.CompletedTask;
        }

        public async Task<TblSurvey?> GetSurveyWithAssigneesNoTrackingAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblSurveys.AsNoTracking()
                .Include(s => s.TblSurveyAssigneds)
                .FirstOrDefaultAsync(s => s.Id == surveyId, cancellationToken);
        }

        public async Task<TblGroupGrt?> GetGrtOfSurveyNoTrackingAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblGroupGrts.AsNoTracking().FirstOrDefaultAsync(g => g.SurveyId == surveyId, cancellationToken);
        }

        public async Task<bool> GroupExistsForSurveyAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblGroups.AnyAsync(g => g.SurveyId == surveyId, cancellationToken);
        }

        public async Task<Geometry?> GetGroupSurveyLocationAsync(Guid surveyId, CancellationToken cancellationToken)
        {
            return await context.TblGroupSurveys.AsNoTracking()
                .Where(g => g.SurveyId == surveyId)
                .Select(g => g.Location)
                .FirstOrDefaultAsync(cancellationToken);
        }

        // Tracked: the caller links the borrowers to the new group and saves.
        public async Task<List<TblGroupBorrower>> GetBorrowersOfSurveyAsync(Guid surveyId, List<Guid> borrowerIds, CancellationToken cancellationToken)
        {
            return await context.TblGroupBorrowers
                .Where(b => b.SurveyId == surveyId && borrowerIds.Contains(b.Id))
                .ToListAsync(cancellationToken);
        }
    }
}
