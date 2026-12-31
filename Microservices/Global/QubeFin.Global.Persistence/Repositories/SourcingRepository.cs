using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Global.Persistence.Repositories;

public record SourcingGroupRow(Guid Id, string Name, string? Code, string? BranchName, int TotalMembers, int ActiveBorrowers, int PendingMembers);
public record SourcingMemberRow(Guid Id, string? Code, string FullName, string MobileNo, string? AadharNo, bool IsBorrower);

// Member counts of the group for the All / Borrower / Pending tabs
public record SourcingMemberCounts(int All, int Borrower, int Pending);

// What each step of Business Sourcing looks at for one member. The step status is decided from these flags.
public record SourcingStepFlags(
    Guid MemberId,
    bool MobileVerified,
    bool AadhaarVerified,
    bool AdditionalDocumentSaved,
    bool AdditionalDocumentVerified,
    bool HasApplication,
    bool HasIncomeExpense,
    bool HasCreditCheck,
    bool IsSubmitted);

public interface ISourcingRepository
{
    Task<SourcingGroupRow?> GetGroupAsync(Guid groupId, CancellationToken cancellationToken);
    // The members of the logged-in employee's current designation (and of one group when groupId is given) filtered by tab (All / Borrower / Pending) and text, one page.
    Task<(List<SourcingMemberRow> Rows, int Total)> SearchGroupMembersAsync(Guid employeeId, Guid? groupId, string? filter, string? searchText, int pageIndex, int pageSize, CancellationToken cancellationToken);
    Task<SourcingMemberCounts> GetCountsAsync(Guid employeeId, Guid? groupId, CancellationToken cancellationToken);
    Task<List<SourcingStepFlags>> GetStepFlagsAsync(IReadOnlyCollection<Guid> memberIds, CancellationToken cancellationToken);
}

public class SourcingRepository(QubeFinDataContext context) : ISourcingRepository
{
    public async Task<SourcingGroupRow?> GetGroupAsync(Guid groupId, CancellationToken cancellationToken)
    {
        var group = await context.TblGroups.AsNoTracking()
            .Where(g => g.Id == groupId)
            .Select(g => new
            {
                g.Id,
                g.Name,
                g.Code,
                BranchName = context.TblOrganizationUnits
                    .Where(o => o.CodeVal == g.BranchCode && o.OrganizationUnitType.Name == "Branch")
                    .Select(o => o.Name).FirstOrDefault()
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (group is null) return null;

        var memberIds = await context.TblMembers.AsNoTracking().Where(m => m.GroupId == groupId).Select(m => m.Id).ToListAsync(cancellationToken);
        // Active borrower: the member has a loan application that is not cancelled
        var activeBorrowers = await context.TblLoanApplications.AsNoTracking()
            .Where(a => memberIds.Contains(a.BorrowerId) && !a.IsCancelled)
            .Select(a => a.BorrowerId).Distinct().CountAsync(cancellationToken);
        // Pending: the members who are not borrowers yet
        var pending = memberIds.Count - activeBorrowers;

        return new SourcingGroupRow(group.Id, group.Name, group.Code, group.BranchName, memberIds.Count, activeBorrowers, pending);
    }

    // Borrower: the member has a loan application that is not cancelled. Pending: every other member.
    public async Task<(List<SourcingMemberRow> Rows, int Total)> SearchGroupMembersAsync(
        Guid employeeId, Guid? groupId, string? filter, string? searchText, int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        var query = await MembersOfAsync(employeeId, groupId, cancellationToken);
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var text = searchText.Trim();
            query = query.Where(m => m.FullName.Contains(text) || (m.Code != null && m.Code.Contains(text)));
        }

        // filter and sort on the entity, then project (EF cannot sort on a record's property)
        var isBorrower = (Expression<Func<TblMember, bool>>)(m => context.TblLoanApplications.Any(a => a.BorrowerId == m.Id && !a.IsCancelled));
        if (string.Equals(filter, "Borrower", StringComparison.OrdinalIgnoreCase)) query = query.Where(isBorrower);
        else if (string.Equals(filter, "Pending", StringComparison.OrdinalIgnoreCase)) query = query.Where(m => !context.TblLoanApplications.Any(a => a.BorrowerId == m.Id && !a.IsCancelled));

        var total = await query.CountAsync(cancellationToken);
        var page = query.OrderBy(m => m.Code).ThenBy(m => m.FullName);
        var paged = pageSize > 0 ? page.Skip(pageIndex * pageSize).Take(pageSize) : page;
        var list = await paged
            .Select(m => new SourcingMemberRow(m.Id, m.Code, m.FullName, m.MobileNo, m.AadharNo,
                context.TblLoanApplications.Any(a => a.BorrowerId == m.Id && !a.IsCancelled)))
            .ToListAsync(cancellationToken);
        return (list, total);
    }

    // Members created under the current designation of the employee; narrowed to one group when groupId is given.
    private async Task<IQueryable<TblMember>> MembersOfAsync(Guid employeeId, Guid? groupId, CancellationToken cancellationToken)
    {
        var designationId = await context.TblEmployeeDesignations.AsNoTracking()
            .Where(ed => ed.EmployeeId == employeeId && ed.EffectiveTo == null)
            .Select(ed => (Guid?)ed.DesignationId).FirstOrDefaultAsync(cancellationToken);

        var query = context.TblMembers.AsNoTracking().Where(m => designationId != null && m.DesignationId == designationId);
        return groupId is { } g ? query.Where(m => m.GroupId == g) : query;
    }

    public async Task<SourcingMemberCounts> GetCountsAsync(Guid employeeId, Guid? groupId, CancellationToken cancellationToken)
    {
        var members = await MembersOfAsync(employeeId, groupId, cancellationToken);
        var all = await members.CountAsync(cancellationToken);
        var borrowers = await members
            .CountAsync(m => context.TblLoanApplications.Any(a => a.BorrowerId == m.Id && !a.IsCancelled), cancellationToken);
        return new SourcingMemberCounts(all, borrowers, all - borrowers);
    }

    public async Task<List<SourcingStepFlags>> GetStepFlagsAsync(IReadOnlyCollection<Guid> memberIds, CancellationToken cancellationToken)
    {
        if (memberIds.Count == 0) return [];
        var ids = memberIds.Distinct().ToList();

        var members = await context.TblMembers.AsNoTracking().Where(m => ids.Contains(m.Id))
            .Select(m => new { m.Id, m.IsMobileVerified, m.IsAadharVerified }).ToListAsync(cancellationToken);

        var documents = (await context.TblMemberDocuments.AsNoTracking()
            .Where(d => d.MemberId != null && ids.Contains(d.MemberId.Value) && d.CoBorrowerId == null)
            .Select(d => new { MemberId = d.MemberId!.Value, Name = d.KycDocument.Name.ToLower(), d.IsVerify })
            .ToListAsync(cancellationToken)).ToLookup(d => d.MemberId);

        // the latest application that is not cancelled
        var applications = (await context.TblLoanApplications.AsNoTracking()
            .Where(a => ids.Contains(a.BorrowerId) && !a.IsCancelled)
            .Select(a => new { a.Id, a.BorrowerId, a.BorrowerCreditDataId, a.CreatedOn })
            .ToListAsync(cancellationToken))
            .GroupBy(a => a.BorrowerId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.CreatedOn).First());
        var applicationIds = applications.Values.Select(a => a.Id).ToList();

        var withIncome = (await context.TblLoanIncomeExpances.AsNoTracking()
            .Where(i => i.IsActive && i.LoanApplicationId != null && applicationIds.Contains(i.LoanApplicationId.Value))
            .Select(i => i.LoanApplicationId!.Value).Distinct().ToListAsync(cancellationToken)).ToHashSet();
        var submitted = (await context.TblLoanApplicationWorkflows.AsNoTracking()
            .Where(w => w.IsSubmit && applicationIds.Contains(w.LoanApplicationId))
            .Select(w => w.LoanApplicationId).Distinct().ToListAsync(cancellationToken)).ToHashSet();

        var result = new List<SourcingStepFlags>(members.Count);
        foreach (var m in members)
        {
            // Aadhaar document and member record agree (same rule as the KYC status), other documents are the additional ones
            var docs = documents[m.Id].ToList();
            bool IsAadhaar(string n) => n.Contains("aadhar") || n.Contains("aadhaar");
            var aadhaarDocs = docs.Where(d => IsAadhaar(d.Name)).ToList();
            var aadhaarVerified = m.IsAadharVerified && aadhaarDocs.All(d => d.IsVerify);
            var additional = docs.Where(d => !IsAadhaar(d.Name) && !d.Name.Contains("application form")).ToList();

            applications.TryGetValue(m.Id, out var app);
            result.Add(new SourcingStepFlags(
                m.Id,
                m.IsMobileVerified,
                aadhaarVerified,
                additional.Count > 0,
                additional.Any(d => d.IsVerify),
                app is not null,
                app is not null && withIncome.Contains(app.Id),
                app?.BorrowerCreditDataId != null,
                app is not null && submitted.Contains(app.Id)));
        }
        return result;
    }
}
