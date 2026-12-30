using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Persistence.Repositories;

#region --- READ RECORDS ---
// Where a new application of the member belongs: the member's group, its branch and its credit officer designation.
public record ApplicationMemberContext(Guid MemberId, Guid GroupId, Guid? DesignationId, Guid OrganizationUnitId);

public record LoanRequirementRow(
    Guid ApplicationId,
    string ApplicationNo,
    Guid MemberId,
    Guid LoanProductId,
    string LoanProductName,
    Guid LoanTypeId,
    Guid? LoanPurposeId,
    string? LoanPurposeName,
    Guid? LoanSubPurposeId,
    string? LoanSubPurposeName,
    decimal? LoanAmount,
    decimal? InterestRate,
    int? TenureMonths,
    decimal? ProposedEmi,
    decimal? ProcessingFeeAmount,
    decimal? TotalCharges,
    bool IsSubmitted);
#endregion

public interface ILoanApplicationRepository
{
    Task<ApplicationMemberContext?> GetMemberContextAsync(Guid memberId, CancellationToken cancellationToken = default);
    // The member's latest application that is not cancelled (tracked, so it can be updated)
    Task<TblLoanApplication?> GetLatestForUpdateAsync(Guid memberId, CancellationToken cancellationToken = default);
    Task<bool> IsSubmittedAsync(Guid applicationId, CancellationToken cancellationToken = default);
    Task<bool> IsProductActiveAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<bool> IsSubPurposeOfAsync(Guid subPurposeId, Guid purposeId, CancellationToken cancellationToken = default);
    // The parameters of the product in force on the date for the tenure (months)
    Task<TblLoanSettingParameter?> GetParameterAsync(Guid productId, int tenureMonths, DateOnly date, CancellationToken cancellationToken = default);
    Task<string> NextApplicationNoAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task AddAsync(TblLoanApplication application, CancellationToken cancellationToken = default);
    Task<LoanRequirementRow?> GetRequirementAsync(Guid memberId, CancellationToken cancellationToken = default);
    Task<List<LoanApplicationSearchResult>> SearchAsync(Guid userId, Guid employeeId, string status, Guid? organizationUnitId, string? searchText,
        string? sortOn, string? sortDirection, int pageIndex, int pageSize, CancellationToken cancellationToken = default);
    Task<LoanApplicationSummaryResult?> GetSummaryAsync(Guid userId, Guid employeeId, Guid? organizationUnitId, DateOnly fromDate, DateOnly toDate,
        CancellationToken cancellationToken = default);
}

public class LoanApplicationRepository(QubeFinDataContext context) : ILoanApplicationRepository
{
    public async Task<ApplicationMemberContext?> GetMemberContextAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        var row = await context.TblMembers.AsNoTracking()
            .Where(m => m.Id == memberId && m.GroupId != null)
            .Select(m => new
            {
                m.Id,
                GroupId = m.GroupId!.Value,
                m.Group!.DesignationId,
                m.Group.BranchCode
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (row is null) return null;

        var unitId = await context.TblOrganizationUnits.AsNoTracking()
            .Where(o => o.CodeVal == row.BranchCode && o.OrganizationUnitType.Name == "Branch")
            .Select(o => (Guid?)o.Id)
            .FirstOrDefaultAsync(cancellationToken);
        return unitId is null ? null : new ApplicationMemberContext(row.Id, row.GroupId, row.DesignationId, unitId.Value);
    }

    public Task<TblLoanApplication?> GetLatestForUpdateAsync(Guid memberId, CancellationToken cancellationToken = default) =>
        context.TblLoanApplications
            .Where(a => a.BorrowerId == memberId && !a.IsCancelled)
            .OrderByDescending(a => a.CreatedOn)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> IsSubmittedAsync(Guid applicationId, CancellationToken cancellationToken = default) =>
        context.TblLoanApplicationWorkflows.AsNoTracking().AnyAsync(w => w.LoanApplicationId == applicationId && w.IsSubmit, cancellationToken);

    public Task<bool> IsProductActiveAsync(Guid productId, CancellationToken cancellationToken = default) =>
        context.TblLoanProducts.AsNoTracking().AnyAsync(p => p.Id == productId && p.IsActive, cancellationToken);

    public Task<bool> IsSubPurposeOfAsync(Guid subPurposeId, Guid purposeId, CancellationToken cancellationToken = default) =>
        context.TblLoanSubPurposes.AsNoTracking().AnyAsync(s => s.Id == subPurposeId && s.PurposeId == purposeId && s.IsActive, cancellationToken);

    public Task<TblLoanSettingParameter?> GetParameterAsync(Guid productId, int tenureMonths, DateOnly date, CancellationToken cancellationToken = default) =>
        context.TblLoanSettingParameters.AsNoTracking()
            .Where(p => p.LoanProductId == productId && p.EffectedFrom <= date && (p.EffectedTo == null || p.EffectedTo >= date)
                && ((p.TenureUnit.StartsWith("M") && p.Tenure == tenureMonths) || (p.TenureUnit.StartsWith("Y") && p.Tenure * 12 == tenureMonths)))
            .OrderByDescending(p => p.EffectedFrom)
            .FirstOrDefaultAsync(cancellationToken);

    // WGLA/yy/000001: the sequence restarts every year
    public async Task<string> NextApplicationNoAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var prefix = $"WGLA/{date:yy}/";
        var numbers = await context.TblLoanApplications.AsNoTracking()
            .Where(a => a.ApplicationNo.StartsWith(prefix))
            .Select(a => a.ApplicationNo)
            .ToListAsync(cancellationToken);
        var last = numbers
            .Select(n => int.TryParse(n[prefix.Length..], out var v) ? v : 0)
            .DefaultIfEmpty(0).Max();
        return $"{prefix}{last + 1:000000}";
    }

    public async Task AddAsync(TblLoanApplication application, CancellationToken cancellationToken = default) =>
        await context.TblLoanApplications.AddAsync(application, cancellationToken);

    public Task<List<LoanApplicationSearchResult>> SearchAsync(Guid userId, Guid employeeId, string status, Guid? organizationUnitId, string? searchText,
        string? sortOn, string? sortDirection, int pageIndex, int pageSize, CancellationToken cancellationToken = default) =>
        context.SP_SearchLoanApplications(userId, employeeId, status, organizationUnitId, searchText, sortOn, sortDirection, pageIndex, pageSize, cancellationToken);

    public Task<LoanApplicationSummaryResult?> GetSummaryAsync(Guid userId, Guid employeeId, Guid? organizationUnitId, DateOnly fromDate, DateOnly toDate,
        CancellationToken cancellationToken = default) =>
        context.SP_GetLoanApplicationSummary(userId, employeeId, organizationUnitId, fromDate, toDate, cancellationToken);

    public async Task<LoanRequirementRow?> GetRequirementAsync(Guid memberId, CancellationToken cancellationToken = default)
    {
        var a = await context.TblLoanApplications.AsNoTracking()
            .Where(x => x.BorrowerId == memberId && !x.IsCancelled)
            .OrderByDescending(x => x.CreatedOn)
            .FirstOrDefaultAsync(cancellationToken);
        if (a is null) return null;

        var product = await context.TblLoanProducts.AsNoTracking().Where(p => p.Id == a.LoanProductId)
            .Select(p => new { p.Name, p.LoanTypeId }).FirstAsync(cancellationToken);
        var purpose = a.LoanPurposeId == null ? null
            : await context.TblLoanPurposes.AsNoTracking().Where(p => p.Id == a.LoanPurposeId).Select(p => p.Description).FirstOrDefaultAsync(cancellationToken);
        var subPurpose = a.LoanSubPurposeId == null ? null
            : await context.TblLoanSubPurposes.AsNoTracking().Where(p => p.Id == a.LoanSubPurposeId).Select(p => p.Description).FirstOrDefaultAsync(cancellationToken);
        var submitted = await IsSubmittedAsync(a.Id, cancellationToken);

        return new LoanRequirementRow(a.Id, a.ApplicationNo, a.BorrowerId, a.LoanProductId, product.Name, product.LoanTypeId,
            a.LoanPurposeId, purpose, a.LoanSubPurposeId, subPurpose, a.ApplicationAmount, a.ApprovedInterestRate, a.ApprovedInstallmentPeriod,
            a.ProposedEmi, a.ProcessingFeeAmount, a.TotalCharges, submitted);
    }
}
