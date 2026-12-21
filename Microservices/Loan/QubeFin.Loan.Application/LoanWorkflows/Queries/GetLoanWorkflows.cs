using FluentResults;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanWorkflows.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanWorkflows.Queries;

#region --- QUERIES ---
public record GetLoanWorkflowsByProductQuery(Guid LoanProductId)
    : IRequest<Result<List<LoanWorkflowSummaryModel>>>;

public record GetLoanWorkflowByIdQuery(Guid Id)
    : IRequest<Result<LoanWorkflowSummaryModel>>;
#endregion

#region --- MAPPING ---
internal static class LoanWorkflowRowMapper
{
    public static LoanWorkflowSummaryModel ToModel(this LoanWorkflowRow row) => new()
    {
        LoanWorkflowId = row.Id,
        PostId = row.PostId,
        PostName = row.PostName,
        Sequence = row.Sequence,
        IsReverse = row.IsReverse,
        IsApprovalAccess = row.IsApprovalAccess,
        IsAutofill = row.IsAutofill,
        WorkflowStatus = row.WorkflowStatus,
        StepCount = row.StepCount,
        DocumentCount = row.DocumentCount,
        IsSelect = true
    };
}
#endregion

#region --- HANDLERS ---
internal sealed class GetLoanWorkflowsByProductQueryHandler(ILoanWorkflowRepository loanWorkflowRepository)
    : IRequestHandler<GetLoanWorkflowsByProductQuery, Result<List<LoanWorkflowSummaryModel>>>
{
    public async Task<Result<List<LoanWorkflowSummaryModel>>> Handle(
        GetLoanWorkflowsByProductQuery request, CancellationToken cancellationToken)
    {
        if (!await loanWorkflowRepository.LoanProductExistsAsync(request.LoanProductId, cancellationToken))
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        var rows = await loanWorkflowRepository.GetWorkflowsByProductAsync(request.LoanProductId, cancellationToken);
        return Result.Ok(rows.Select(r => r.ToModel()).ToList());
    }
}

internal sealed class GetLoanWorkflowByIdQueryHandler(ILoanWorkflowRepository loanWorkflowRepository)
    : IRequestHandler<GetLoanWorkflowByIdQuery, Result<LoanWorkflowSummaryModel>>
{
    public async Task<Result<LoanWorkflowSummaryModel>> Handle(
        GetLoanWorkflowByIdQuery request, CancellationToken cancellationToken)
    {
        var row = await loanWorkflowRepository.GetWorkflowByIdAsync(request.Id, cancellationToken);
        if (row is null)
        {
            return new ValidationError("Loan Workflow does not exist with the given id.");
        }

        return Result.Ok(row.ToModel());
    }
}
#endregion
