using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Loan.Persistence.Repositories;

#region --- READ RECORDS ---
public record LoanPurposeSummaryRow(
    int TotalPurposes,
    int TotalSubPurposes,
    int InactiveCount);

public record LoanPurposeRow(
    Guid Id,
    string Description,
    bool IsActive,
    int SubPurposeCount,
    DateTime CreatedOn,
    string CreatedBy,
    string? LastModifiedBy,
    DateTime? LastModifiedOn);

public record LoanSubPurposeRow(
    Guid Id,
    Guid PurposeId,
    string Description,
    bool IsActive,
    DateTime CreatedOn,
    string CreatedBy,
    string? LastModifiedBy,
    DateTime? LastModifiedOn);
#endregion

public interface ILoanPurposeRepository
{
    #region --- QUERIES ---
    Task<LoanPurposeSummaryRow> GetSummaryAsync(CancellationToken cancellationToken = default);
    Task<List<LoanPurposeRow>> GetDropdownAsync(CancellationToken cancellationToken = default);
    Task<(List<LoanPurposeRow> Results, int TotalRecords)> SearchPurposesAsync(
        string? searchText,
        bool? isActive,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
    Task<(List<LoanSubPurposeRow> Results, int TotalRecords)> SearchSubPurposesAsync(
        Guid purposeId,
        string? searchText,
        bool? isActive,
        int skip,
        int take,
        CancellationToken cancellationToken = default);
    #endregion

    #region --- COMMANDS ---
    Task<bool> PurposeExistsAsync(Guid purposeId, CancellationToken cancellationToken = default);
    Task<bool> PurposeDescriptionExistsAsync(string description, Guid? exceptId, CancellationToken cancellationToken = default);
    Task<TblLoanPurpose?> GetPurposeForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddPurposeAsync(TblLoanPurpose purpose, CancellationToken cancellationToken = default);

    Task<bool> SubPurposeDescriptionExistsAsync(Guid purposeId, string description, Guid? exceptId, CancellationToken cancellationToken = default);
    Task<TblLoanSubPurpose?> GetSubPurposeForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddSubPurposeAsync(TblLoanSubPurpose subPurpose, CancellationToken cancellationToken = default);
    #endregion
}

public class LoanPurposeRepository(QubeFinDataContext context) : ILoanPurposeRepository
{
    #region --- QUERIES ---
    public async Task<LoanPurposeSummaryRow> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var totalPurposes = await context.TblLoanPurposes
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var totalSubPurposes = await context.TblLoanSubPurposes
            .AsNoTracking()
            .CountAsync(cancellationToken);

        var inactivePurposes = await context.TblLoanPurposes
            .AsNoTracking()
            .CountAsync(p => !p.IsActive, cancellationToken);

        var inactiveSubPurposes = await context.TblLoanSubPurposes
            .AsNoTracking()
            .CountAsync(s => !s.IsActive, cancellationToken);

        return new LoanPurposeSummaryRow(
            totalPurposes,
            totalSubPurposes,
            inactivePurposes + inactiveSubPurposes);
    }

    public Task<List<LoanPurposeRow>> GetDropdownAsync(CancellationToken cancellationToken = default)
        => context.TblLoanPurposes
            .AsNoTracking()
            .OrderBy(p => p.Description)
            .Select(p => new LoanPurposeRow(
                p.Id,
                p.Description,
                p.IsActive,
                p.TblLoanSubPurposes.Count,
                p.CreatedOn,
                p.CreatedBy.ToString(),
                p.LastModifiedBy.HasValue ? p.LastModifiedBy.Value.ToString() : null,
                p.LastModifiedOn))
            .ToListAsync(cancellationToken);

    // Implementation-e:
    public async Task<(List<LoanPurposeRow> Results, int TotalRecords)> SearchPurposesAsync(
        string? searchText,
        bool? isActive,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = context.TblLoanPurposes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim();
            query = query.Where(p => p.Description.Contains(term));
        }

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var results = await query
            .OrderBy(p => p.CreatedOn)
            .ThenBy(p => p.Description)
            .Skip(skip)
            .Take(take)
            .Select(p => new LoanPurposeRow(
                p.Id,
                p.Description,
                p.IsActive,
                p.TblLoanSubPurposes.Count,
                p.CreatedOn,
                context.TblUsers.Where(u => u.Id == p.CreatedBy).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                p.LastModifiedBy.HasValue
                    ? context.TblUsers.Where(u => u.Id == p.LastModifiedBy.Value).Select(u => u.UserName).FirstOrDefault()
                    : null,
                p.LastModifiedOn))
            .ToListAsync(cancellationToken);

        return (results, totalRecords);
    }

    public async Task<(List<LoanSubPurposeRow> Results, int TotalRecords)> SearchSubPurposesAsync(
        Guid purposeId,
        string? searchText,
        bool? isActive,
        int skip,
        int take,
        CancellationToken cancellationToken = default)
    {
        var query = context.TblLoanSubPurposes
            .AsNoTracking()
            .Where(s => s.PurposeId == purposeId);

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim();
            query = query.Where(s => s.Description.Contains(term));
        }

        if (isActive.HasValue)
        {
            query = query.Where(s => s.IsActive == isActive.Value);
        }

        var totalRecords = await query.CountAsync(cancellationToken);

        var results = await query
            .OrderBy(s => s.CreatedOn)
            .ThenBy(s => s.Description)
            .Skip(skip)
            .Take(take)
            .Select(s => new LoanSubPurposeRow(
                s.Id,
                s.PurposeId,
                s.Description,
                s.IsActive,
                s.CreatedOn,
                context.TblUsers.Where(u => u.Id == s.CreatedBy).Select(u => u.UserName).FirstOrDefault() ?? string.Empty,
                s.LastModifiedBy.HasValue
                    ? context.TblUsers.Where(u => u.Id == s.LastModifiedBy.Value).Select(u => u.UserName).FirstOrDefault()
                    : null,
                s.LastModifiedOn))
            .ToListAsync(cancellationToken);

        return (results, totalRecords);
    }

    #endregion

    #region --- COMMANDS ---
    public Task<bool> PurposeExistsAsync(Guid purposeId, CancellationToken cancellationToken = default)
        => context.TblLoanPurposes
            .AsNoTracking()
            .AnyAsync(p => p.Id == purposeId, cancellationToken);

    public Task<bool> PurposeDescriptionExistsAsync(string description, Guid? exceptId, CancellationToken cancellationToken = default)
    {
        var normalized = description.Trim().ToLower();
        return context.TblLoanPurposes
            .AsNoTracking()
            .AnyAsync(p =>
                p.Description.ToLower() == normalized
                && (exceptId == null || p.Id != exceptId.Value),
                cancellationToken);
    }

    public Task<TblLoanPurpose?> GetPurposeForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        => context.TblLoanPurposes
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task AddPurposeAsync(TblLoanPurpose purpose, CancellationToken cancellationToken = default)
        => await context.TblLoanPurposes.AddAsync(purpose, cancellationToken);

    public Task<bool> SubPurposeDescriptionExistsAsync(Guid purposeId, string description, Guid? exceptId, CancellationToken cancellationToken = default)
    {
        var normalized = description.Trim().ToLower();
        return context.TblLoanSubPurposes
            .AsNoTracking()
            .AnyAsync(s =>
                s.PurposeId == purposeId
                && s.Description.ToLower() == normalized
                && (exceptId == null || s.Id != exceptId.Value),
                cancellationToken);
    }

    public Task<TblLoanSubPurpose?> GetSubPurposeForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
        => context.TblLoanSubPurposes
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);

    public async Task AddSubPurposeAsync(TblLoanSubPurpose subPurpose, CancellationToken cancellationToken = default)
        => await context.TblLoanSubPurposes.AddAsync(subPurpose, cancellationToken);
    #endregion
}
