using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Tracking;

namespace QubeFin.Tracking.Persistence.Repositories;

public interface IEwsRepository
{
    Task<List<EwsMasterResult>> GetMastersAsync(CancellationToken cancellationToken = default);
    Task<EwsTaskInfoResult?> GetTaskInfoAsync(Guid taskId, Guid? employeeId, CancellationToken cancellationToken = default);
    Task<EwsSavedResult?> GetSavedAsync(Guid taskId, CancellationToken cancellationToken = default);
    Task<List<TblEwsRiskCategory>> GetActiveMasterRowsAsync(CancellationToken cancellationToken = default);
}

// EWS: every read goes through a Tracking.USP_GetEws* procedure; the scoring rows used when a task is completed come from the context
public class EwsRepository(QubeFinDataContext context) : IEwsRepository
{
    public async Task<List<EwsMasterResult>> GetMastersAsync(CancellationToken cancellationToken = default) =>
        await context.Set<EwsMasterResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetEwsMasters]")
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public async Task<EwsTaskInfoResult?> GetTaskInfoAsync(Guid taskId, Guid? employeeId, CancellationToken cancellationToken = default) =>
        (await context.Set<EwsTaskInfoResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetEwsTaskInfo] @TaskId = {taskId}, @EmployeeId = {employeeId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .FirstOrDefault();

    public async Task<EwsSavedResult?> GetSavedAsync(Guid taskId, CancellationToken cancellationToken = default) =>
        (await context.Set<EwsSavedResult>()
            .FromSqlInterpolated($"EXEC [Tracking].[USP_GetEwsTaskResult] @TaskId = {taskId}")
            .AsNoTracking()
            .ToListAsync(cancellationToken))
            .FirstOrDefault();

    // Scoring: the key indicators, borrower statuses and recommendations that are still active
    public async Task<List<TblEwsRiskCategory>> GetActiveMasterRowsAsync(CancellationToken cancellationToken = default) =>
        await context.TblEwsRiskCategories.AsNoTracking().Where(r => r.IsActive).ToListAsync(cancellationToken);
}
