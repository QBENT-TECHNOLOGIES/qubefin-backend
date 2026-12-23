using FluentResults;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanWorkflows.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanWorkflows.Queries;

#region --- QUERY ---
public record GetLoanProductStepsQuery(Guid LoanProductId) : IRequest<Result<LoanProductStepModel>>;
#endregion

#region --- HANDLER ---
internal sealed class GetLoanProductStepsQueryHandler(ILoanWorkflowRepository loanWorkflowRepository)
    : IRequestHandler<GetLoanProductStepsQuery, Result<LoanProductStepModel>>
{
    public async Task<Result<LoanProductStepModel>> Handle(GetLoanProductStepsQuery request, CancellationToken cancellationToken)
    {
        var product = await loanWorkflowRepository.GetLoanProductInfoAsync(request.LoanProductId, cancellationToken);
        if (product is null)
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        var selectedStepIds = (await loanWorkflowRepository.GetProductStepIdsAsync(request.LoanProductId, cancellationToken)).ToHashSet();
        var steps = await loanWorkflowRepository.GetApplicationStepsAsync(cancellationToken);

        return Result.Ok(new LoanProductStepModel
        {
            LoanProductId = product.Id,
            LoanProductName = product.Name,
            ApplicationSteps = steps.Select(s => new LoanApplicationStepModel
            {
                Id = s.Id,
                StepName = s.Name,
                Category = s.Category,
                IsSelect = selectedStepIds.Contains(s.Id)
            }).ToList()
        });
    }
}
#endregion
