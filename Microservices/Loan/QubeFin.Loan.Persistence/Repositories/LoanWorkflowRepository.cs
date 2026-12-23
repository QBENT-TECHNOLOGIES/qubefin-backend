using Microsoft.EntityFrameworkCore;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Loan.Persistence.Repositories;

#region --- READ RECORDS ---
public record LoanProductInfo(Guid Id, string Name);
public record ApplicationStepInfo(Guid Id, string Name, string Category);
public record ApplicationDocumentInfo(Guid Id, string Name);
public record LoanWorkflowRow(
    Guid Id,
    Guid PostId,
    string PostName,
    int Sequence,
    bool IsReverse,
    bool IsApprovalAccess,
    bool IsAutofill,
    string? WorkflowStatus,
    int StepCount,
    int DocumentCount);
#endregion

public interface ILoanWorkflowRepository
{
    #region --- QUERIES ---
    Task<LoanProductInfo?> GetLoanProductInfoAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    /// <summary>All application steps ordered by sequence.</summary>
    Task<List<ApplicationStepInfo>> GetApplicationStepsAsync(CancellationToken cancellationToken = default);
    Task<List<Guid>> GetProductStepIdsAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    /// <summary>Steps configured on the product, ordered by step sequence.</summary>
    Task<List<ApplicationStepInfo>> GetProductStepsAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    Task<List<TblLoanWorkflowStep>> GetWorkflowStepsAsync(Guid workflowId, CancellationToken cancellationToken = default);
    /// <summary>All application documents ordered by sequence then name.</summary>
    Task<List<ApplicationDocumentInfo>> GetApplicationDocumentsAsync(CancellationToken cancellationToken = default);
    Task<List<TblLoanWorkflowDocument>> GetWorkflowDocumentsAsync(Guid workflowId, CancellationToken cancellationToken = default);
    Task<List<LoanWorkflowRow>> GetWorkflowsByProductAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    Task<LoanWorkflowRow?> GetWorkflowByIdAsync(Guid workflowId, CancellationToken cancellationToken = default);
    /// <summary>True when a forward (non-reverse) stage exists at the level, optionally ignoring one workflow.</summary>
    Task<bool> ForwardStageExistsAtAsync(Guid loanProductId, int sequence, Guid? exceptWorkflowId, CancellationToken cancellationToken = default);
    Task<bool> IsUsedByApplicationsAsync(Guid workflowId, CancellationToken cancellationToken = default);
    #endregion

    #region --- COMMANDS ---
    Task<bool> LoanProductExistsAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    Task<bool> PostExistsAsync(Guid postId, CancellationToken cancellationToken = default);
    Task<bool> ApplicationStepsExistAsync(IReadOnlyCollection<Guid> stepIds, CancellationToken cancellationToken = default);
    Task<bool> ProductStepsExistAsync(Guid loanProductId, IReadOnlyCollection<Guid> stepIds, CancellationToken cancellationToken = default);
    Task<bool> ApplicationDocumentsExistAsync(IReadOnlyCollection<Guid> documentIds, CancellationToken cancellationToken = default);

    /// <summary>Makes the product's steps equal to <paramref name="stepIds"/> and removes deselected steps from the product's workflows.</summary>
    Task SetProductStepsAsync(Guid loanProductId, IReadOnlyCollection<Guid> stepIds, CancellationToken cancellationToken = default);

    /// <summary>Tracked workflow with its steps and documents, or null when it is not part of the product.</summary>
    Task<TblLoanWorkflow?> GetForUpdateAsync(Guid workflowId, Guid loanProductId, CancellationToken cancellationToken = default);
    Task AddAsync(TblLoanWorkflow workflow, CancellationToken cancellationToken = default);
    /// <summary>Tracked reverse stages of the product at the given level.</summary>
    Task<List<TblLoanWorkflow>> GetReverseStagesAtAsync(Guid loanProductId, int sequence, CancellationToken cancellationToken = default);
    /// <summary>Tracked workflows of the product (no children).</summary>
    Task<List<TblLoanWorkflow>> GetTrackedByProductAsync(Guid loanProductId, CancellationToken cancellationToken = default);
    /// <summary>Removes the workflow with its steps and documents (children must be loaded).</summary>
    void Remove(TblLoanWorkflow workflow);

    /// <summary>Replaces all steps and documents of the workflow.</summary>
    void ReplaceChildren(TblLoanWorkflow workflow, IEnumerable<TblLoanWorkflowStep> steps, IEnumerable<TblLoanWorkflowDocument> documents);
    #endregion
}

public class LoanWorkflowRepository(QubeFinDataContext context) : ILoanWorkflowRepository
{
    public Task<LoanProductInfo?> GetLoanProductInfoAsync(Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanProducts.AsNoTracking()
            .Where(p => p.Id == loanProductId)
            .Select(p => new LoanProductInfo(p.Id, p.Name))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<List<ApplicationStepInfo>> GetApplicationStepsAsync(CancellationToken cancellationToken = default)
        => context.TblApplicationSteps.AsNoTracking()
            .OrderBy(s => s.Sequence)
            .Select(s => new ApplicationStepInfo(s.Id, s.Description, s.Category))
            .ToListAsync(cancellationToken);

    public Task<List<Guid>> GetProductStepIdsAsync(Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanProductSteps.AsNoTracking()
            .Where(s => s.LoanProductId == loanProductId)
            .Select(s => s.ApplicationStepId)
            .ToListAsync(cancellationToken);

    public Task<List<ApplicationStepInfo>> GetProductStepsAsync(Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanProductSteps.AsNoTracking()
            .Where(s => s.LoanProductId == loanProductId)
            .OrderBy(s => s.ApplicationStep.Sequence)
            .Select(s => new ApplicationStepInfo(s.ApplicationStepId, s.ApplicationStep.Description, s.ApplicationStep.Category))
            .ToListAsync(cancellationToken);

    public Task<List<TblLoanWorkflowStep>> GetWorkflowStepsAsync(Guid workflowId, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflowSteps.AsNoTracking()
            .Where(s => s.WorkflowId == workflowId)
            .ToListAsync(cancellationToken);

    public Task<List<ApplicationDocumentInfo>> GetApplicationDocumentsAsync(CancellationToken cancellationToken = default)
        => context.TblApplicationDocuments.AsNoTracking()
            .OrderBy(d => d.Sequence).ThenBy(d => d.Name)
            .Select(d => new ApplicationDocumentInfo(d.Id, d.Name))
            .ToListAsync(cancellationToken);

    public Task<List<TblLoanWorkflowDocument>> GetWorkflowDocumentsAsync(Guid workflowId, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflowDocuments.AsNoTracking()
            .Where(d => d.WorkflowId == workflowId)
            .ToListAsync(cancellationToken);

    public Task<List<LoanWorkflowRow>> GetWorkflowsByProductAsync(Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflows.AsNoTracking()
            .Where(w => w.LoanProductId == loanProductId && w.IsActive)
            .OrderBy(w => w.Sequence).ThenByDescending(w => w.IsReverse)
            .Select(w => new LoanWorkflowRow(w.Id, w.PostId, w.Post.Name, w.Sequence, w.IsReverse,
                w.IsApprovalAccess, w.IsAutofill, w.WorkflowStatus,
                w.TblLoanWorkflowSteps.Count, w.TblLoanWorkflowDocuments.Count))
            .ToListAsync(cancellationToken);

    public Task<LoanWorkflowRow?> GetWorkflowByIdAsync(Guid workflowId, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflows.AsNoTracking()
            .Where(w => w.Id == workflowId && w.IsActive)
            .Select(w => new LoanWorkflowRow(w.Id, w.PostId, w.Post.Name, w.Sequence, w.IsReverse,
                w.IsApprovalAccess, w.IsAutofill, w.WorkflowStatus,
                w.TblLoanWorkflowSteps.Count, w.TblLoanWorkflowDocuments.Count))
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> LoanProductExistsAsync(Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanProducts.AsNoTracking().AnyAsync(p => p.Id == loanProductId, cancellationToken);

    public Task<bool> PostExistsAsync(Guid postId, CancellationToken cancellationToken = default)
        => context.TblPosts.AsNoTracking().AnyAsync(p => p.Id == postId, cancellationToken);

    public async Task<bool> ApplicationStepsExistAsync(IReadOnlyCollection<Guid> stepIds, CancellationToken cancellationToken = default)
        => await context.TblApplicationSteps.AsNoTracking()
            .CountAsync(s => stepIds.Contains(s.Id), cancellationToken) == stepIds.Count;

    public async Task<bool> ProductStepsExistAsync(Guid loanProductId, IReadOnlyCollection<Guid> stepIds, CancellationToken cancellationToken = default)
        => await context.TblLoanProductSteps.AsNoTracking()
            .CountAsync(s => s.LoanProductId == loanProductId && stepIds.Contains(s.ApplicationStepId), cancellationToken) == stepIds.Count;

    public async Task<bool> ApplicationDocumentsExistAsync(IReadOnlyCollection<Guid> documentIds, CancellationToken cancellationToken = default)
        => await context.TblApplicationDocuments.AsNoTracking()
            .CountAsync(d => documentIds.Contains(d.Id), cancellationToken) == documentIds.Count;

    public async Task SetProductStepsAsync(Guid loanProductId, IReadOnlyCollection<Guid> stepIds, CancellationToken cancellationToken = default)
    {
        var existing = await context.TblLoanProductSteps
            .Where(s => s.LoanProductId == loanProductId)
            .ToListAsync(cancellationToken);

        var removed = existing.Where(e => !stepIds.Contains(e.ApplicationStepId)).ToList();
        context.TblLoanProductSteps.RemoveRange(removed);

        var existingIds = existing.Select(e => e.ApplicationStepId).ToHashSet();
        await context.TblLoanProductSteps.AddRangeAsync(stepIds
            .Where(id => !existingIds.Contains(id))
            .Select(id => new TblLoanProductStep
            {
                Id = Guid.NewGuid(),
                LoanProductId = loanProductId,
                ApplicationStepId = id
            }), cancellationToken);

        if (removed.Count > 0)
        {
            var removedIds = removed.Select(r => r.ApplicationStepId).ToList();
            var staleWorkflowSteps = await context.TblLoanWorkflowSteps
                .Where(ws => removedIds.Contains(ws.ApplicationStepId)
                    && context.TblLoanWorkflows.Any(w => w.Id == ws.WorkflowId && w.LoanProductId == loanProductId))
                .ToListAsync(cancellationToken);
            context.TblLoanWorkflowSteps.RemoveRange(staleWorkflowSteps);
        }
    }

    public Task<TblLoanWorkflow?> GetForUpdateAsync(Guid workflowId, Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflows
            .Include(w => w.TblLoanWorkflowSteps)
            .Include(w => w.TblLoanWorkflowDocuments)
            .FirstOrDefaultAsync(w => w.Id == workflowId && w.LoanProductId == loanProductId && w.IsActive, cancellationToken);

    public async Task AddAsync(TblLoanWorkflow workflow, CancellationToken cancellationToken = default)
        => await context.TblLoanWorkflows.AddAsync(workflow, cancellationToken);

    public Task<bool> ForwardStageExistsAtAsync(Guid loanProductId, int sequence, Guid? exceptWorkflowId, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflows.AsNoTracking().AnyAsync(w =>
            w.LoanProductId == loanProductId && w.IsActive && w.Sequence == sequence && !w.IsReverse
            && (exceptWorkflowId == null || w.Id != exceptWorkflowId), cancellationToken);

    public Task<bool> IsUsedByApplicationsAsync(Guid workflowId, CancellationToken cancellationToken = default)
        => context.TblLoanApplicationWorkflows.AsNoTracking().AnyAsync(a => a.WorkflowId == workflowId, cancellationToken);

    public Task<List<TblLoanWorkflow>> GetReverseStagesAtAsync(Guid loanProductId, int sequence, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflows
            .Where(w => w.LoanProductId == loanProductId && w.IsActive && w.Sequence == sequence && w.IsReverse)
            .ToListAsync(cancellationToken);

    public Task<List<TblLoanWorkflow>> GetTrackedByProductAsync(Guid loanProductId, CancellationToken cancellationToken = default)
        => context.TblLoanWorkflows.Where(w => w.LoanProductId == loanProductId && w.IsActive).ToListAsync(cancellationToken);

    public void Remove(TblLoanWorkflow workflow)
    {
        context.TblLoanWorkflowSteps.RemoveRange(workflow.TblLoanWorkflowSteps);
        context.TblLoanWorkflowDocuments.RemoveRange(workflow.TblLoanWorkflowDocuments);
        context.TblLoanWorkflows.Remove(workflow);
    }

    public void ReplaceChildren(TblLoanWorkflow workflow, IEnumerable<TblLoanWorkflowStep> steps, IEnumerable<TblLoanWorkflowDocument> documents)
    {
        context.TblLoanWorkflowSteps.RemoveRange(workflow.TblLoanWorkflowSteps);
        context.TblLoanWorkflowDocuments.RemoveRange(workflow.TblLoanWorkflowDocuments);
        context.TblLoanWorkflowSteps.AddRange(steps);
        context.TblLoanWorkflowDocuments.AddRange(documents);
    }
}
