using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanCreditAssessmentQuery(Guid LoanProductId, bool Defaults = false)
    : IRequest<Result<LoanCreditAssessmentResponse>>;
#endregion

#region --- VALIDATION ---
public class GetLoanCreditAssessmentQueryValidator : AbstractValidator<GetLoanCreditAssessmentQuery>
{
    public GetLoanCreditAssessmentQueryValidator()
    {
        RuleFor(x => x.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetLoanCreditAssessmentQueryHandler(ILoanCreditAssessmentRepository loanCreditAssessmentRepository)
    : IRequestHandler<GetLoanCreditAssessmentQuery, Result<LoanCreditAssessmentResponse>>
{
    public async Task<Result<LoanCreditAssessmentResponse>> Handle(
        GetLoanCreditAssessmentQuery request, CancellationToken cancellationToken)
    {
        var row = await loanCreditAssessmentRepository.GetAsync(request.LoanProductId, cancellationToken);
        if (row is null)
        {
            return new RecordNotFoundError("Loan product not found for the given Id.");
        }

        var nothingSaved = row.Data.AssessmentParameters.Count == 0
            && row.Data.ScoreParameters.Count == 0
            && row.Data.CeilingBands.Count == 0;

        var useDefaults = request.Defaults || nothingSaved;
        var data = useDefaults ? LoanCreditAssessmentDefaults.Create() : row.Data;

        return Result.Ok(LoanCreditAssessmentMapper.ToResponse(row.ProductId, row.ProductName, data, useDefaults));
    }
}
#endregion
