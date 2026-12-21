using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Global;

namespace QubeFin.Global.Persistence.Repositories;

public interface IGroupTransferRepository
{
    Task<List<Guid>> GetUserBranchIdsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<GroupForTransferItem>> GetGroupsForTransferAsync(Guid userId, Guid coId, CancellationToken cancellationToken = default);
    Task<List<GroupTransferRowResult>> GetRecentTransfersAsync(Guid userId, Guid? organizationUnitId, int top, int skip, CancellationToken cancellationToken = default);
    Task<List<GroupTransferRowResult>> GetHistoryAsync(Guid userId, Guid groupId, CancellationToken cancellationToken = default);
    Task<List<Guid>> GetCurrentDesignationIdsAsync(Guid employeeId, Guid organizationUnitId, CancellationToken cancellationToken = default);
    Task<List<Guid>> GetGroupDesignationIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken = default);
    Task<string> TransferAsync(Guid userId, Guid fromDesignationId, Guid toDesignationId, DateOnly effectedFrom, string? remarks,
        IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken = default);
}

// Group Transfer page: group list, transfer, recent transfers and per-group history (Global.USP_*GroupTransfer*)
public class GroupTransferRepository(QubeFinDataContext context) : IGroupTransferRepository
{
    // Branches the user may work with (Global.Fn_GetUserWiseBranches)
    public async Task<List<Guid>> GetUserBranchIdsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await context.Database
            .SqlQuery<Guid>($"SELECT DISTINCT B.Id AS Value FROM [Global].[Fn_GetUserWiseBranches]({userId}) B")
            .ToListAsync(cancellationToken);

    public async Task<List<GroupForTransferItem>> GetGroupsForTransferAsync(Guid userId, Guid coId, CancellationToken cancellationToken = default) =>
        await context.Set<GroupForTransferItem>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetGroupsForTransfer] @UserId = {userId}, @CoId = {coId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<List<GroupTransferRowResult>> GetRecentTransfersAsync(Guid userId, Guid? organizationUnitId, int top, int skip, CancellationToken cancellationToken = default) =>
        await context.Set<GroupTransferRowResult>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetRecentGroupTransfers] @UserId = {userId}, @OrganizationUnitId = {organizationUnitId}, @Top = {top}, @Skip = {skip}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<List<GroupTransferRowResult>> GetHistoryAsync(Guid userId, Guid groupId, CancellationToken cancellationToken = default) =>
        await context.Set<GroupTransferRowResult>()
            .FromSqlInterpolated($"EXEC [Global].[USP_GetGroupTransferHistory] @UserId = {userId}, @GroupId = {groupId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    // The designations this employee holds today inside one branch (a Credit Officer normally holds exactly one)
    public async Task<List<Guid>> GetCurrentDesignationIdsAsync(Guid employeeId, Guid organizationUnitId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.Now;
        return await context.TblEmployeeDesignations
            .AsNoTracking()
            .Where(ed => ed.EmployeeId == employeeId
                         && ed.EffectiveFrom <= now
                         && (ed.EffectiveTo == null || ed.EffectiveTo >= now)
                         && ed.Designation.OrganizationUnitId == organizationUnitId
                         && ed.Designation.IsActive)
            .Select(ed => ed.DesignationId)
            .Distinct()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Guid>> GetGroupDesignationIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken = default) =>
        await context.TblBcgroups
            .AsNoTracking()
            .Where(g => groupIds.Contains(g.Id))
            .Select(g => g.DesignationId)
            .Distinct()
            .ToListAsync(cancellationToken);

    // Global.USP_GroupTransfer: all groups or none; returns its @p_Message ('SUCCESS: ...' or the reason it refused)
    public async Task<string> TransferAsync(Guid userId, Guid fromDesignationId, Guid toDesignationId, DateOnly effectedFrom, string? remarks,
        IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken = default)
    {
        var ids = new DataTable();
        ids.Columns.Add("Id", typeof(Guid));
        foreach (var id in groupIds.Distinct()) ids.Rows.Add(id);

        var messageParam = new SqlParameter("@p_Message", SqlDbType.VarChar, 500) { Direction = ParameterDirection.Output };
        var parameters = new[]
        {
            new SqlParameter("@UserId", SqlDbType.UniqueIdentifier) { Value = userId },
            new SqlParameter("@FromDesignationId", SqlDbType.UniqueIdentifier) { Value = fromDesignationId },
            new SqlParameter("@ToDesignationId", SqlDbType.UniqueIdentifier) { Value = toDesignationId },
            new SqlParameter("@EffectedFrom", SqlDbType.Date) { Value = effectedFrom.ToDateTime(TimeOnly.MinValue) },
            new SqlParameter("@Remarks", SqlDbType.NVarChar, 500) { Value = string.IsNullOrWhiteSpace(remarks) ? DBNull.Value : remarks.Trim() },
            new SqlParameter("@GroupIds", SqlDbType.Structured) { TypeName = "dbo.IdParams", Value = ids },
            messageParam,
        };

        await context.Database.ExecuteSqlRawAsync(
            @"EXEC [Global].[USP_GroupTransfer]
                @UserId = @UserId,
                @FromDesignationId = @FromDesignationId,
                @ToDesignationId = @ToDesignationId,
                @EffectedFrom = @EffectedFrom,
                @Remarks = @Remarks,
                @GroupIds = @GroupIds,
                @p_Message = @p_Message OUTPUT",
            parameters,
            cancellationToken);

        return messageParam.Value as string ?? "Transfer failed: no response from the database.";
    }
}
