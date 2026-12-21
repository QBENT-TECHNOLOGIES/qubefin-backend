using FluentResults;
using MediatR;
using QubeFin.Loan.Application.LoanWorkflows.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanWorkflows.Queries;

#region --- QUERIES ---
/// <summary>Steps of the loan product, flagged with the ones selected for the workflow.
/// WorkflowId may be Guid.Empty for a workflow that is not saved yet.</summary>
public record GetLoanWorkflowStepsQuery(Guid WorkflowId, Guid LoanProductId)
    : IRequest<Result<List<LoanApplicationStepModel>>>;

/// <summary>All application documents, flagged with the ones selected for the workflow.</summary>
public record GetLoanWorkflowDocumentsQuery(Guid WorkflowId)
    : IRequest<Result<List<LoanWorkflowDocumentModel>>>;

/// <summary>All application documents (nothing selected).</summary>
public record GetAllLoanApplicationDocumentsQuery()
    : IRequest<Result<List<LoanWorkflowDocumentModel>>>;
#endregion

#region --- HANDLERS ---
internal sealed class GetLoanWorkflowStepsQueryHandler(ILoanWorkflowRepository loanWorkflowRepository)
    : IRequestHandler<GetLoanWorkflowStepsQuery, Result<List<LoanApplicationStepModel>>>
{
    public async Task<Result<List<LoanApplicationStepModel>>> Handle(
        GetLoanWorkflowStepsQuery request, CancellationToken cancellationToken)
    {
        var productSteps = await loanWorkflowRepository.GetProductStepsAsync(request.LoanProductId, cancellationToken);
        var workflowSteps = (await loanWorkflowRepository.GetWorkflowStepsAsync(request.WorkflowId, cancellationToken))
            .ToDictionary(s => s.ApplicationStepId);

        var result = productSteps.Select(ps =>
        {
            workflowSteps.TryGetValue(ps.Id, out var ws);
            return new LoanApplicationStepModel
            {
                Id = ps.Id,
                StepName = ps.Name,
                Category = ps.Category,
                IsSelect = ws is not null,
                IsEditable = ws?.IsEditable ?? false,
                LoanWorkflowStepId = ws?.Id ?? Guid.NewGuid()
            };
        }).ToList();

        return Result.Ok(result);
    }
}

internal sealed class GetLoanWorkflowDocumentsQueryHandler(ILoanWorkflowRepository loanWorkflowRepository)
    : IRequestHandler<GetLoanWorkflowDocumentsQuery, Result<List<LoanWorkflowDocumentModel>>>
{
    public async Task<Result<List<LoanWorkflowDocumentModel>>> Handle(
        GetLoanWorkflowDocumentsQuery request, CancellationToken cancellationToken)
    {
        var documents = await loanWorkflowRepository.GetApplicationDocumentsAsync(cancellationToken);
        var workflowDocs = (await loanWorkflowRepository.GetWorkflowDocumentsAsync(request.WorkflowId, cancellationToken))
            .ToDictionary(d => d.DocumentId);

        var result = documents.Select(doc =>
        {
            workflowDocs.TryGetValue(doc.Id, out var wd);
            return new LoanWorkflowDocumentModel
            {
                DocumentId = doc.Id,
                DocumentName = doc.Name,
                IsSelect = wd is not null,
                IsUploadPermission = wd?.IsUploadPermission ?? false,
                IsMandatory = wd?.IsMandatory ?? false,
                LoanWorkflowDocumentId = wd?.Id ?? Guid.NewGuid()
            };
        }).ToList();

        return Result.Ok(result);
    }
}

internal sealed class GetAllLoanApplicationDocumentsQueryHandler(ILoanWorkflowRepository loanWorkflowRepository)
    : IRequestHandler<GetAllLoanApplicationDocumentsQuery, Result<List<LoanWorkflowDocumentModel>>>
{
    public async Task<Result<List<LoanWorkflowDocumentModel>>> Handle(
        GetAllLoanApplicationDocumentsQuery request, CancellationToken cancellationToken)
    {
        var documents = await loanWorkflowRepository.GetApplicationDocumentsAsync(cancellationToken);

        return Result.Ok(documents.Select(d => new LoanWorkflowDocumentModel
        {
            DocumentId = d.Id,
            DocumentName = d.Name
        }).ToList());
    }
}
#endregion
