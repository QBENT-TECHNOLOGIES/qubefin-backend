using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanProductStepsQuery(Guid LoanProductId)
    : IRequest<Result<List<LoanProductStepResponse>>>;
#endregion

#region --- VALIDATION ---
public class GetLoanProductStepsQueryValidator
    : AbstractValidator<GetLoanProductStepsQuery>
{
    public GetLoanProductStepsQueryValidator()
    {
        RuleFor(x => x.LoanProductId)
            .NotEmpty()
            .WithMessage("Loan Product Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetLoanProductStepsQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetLoanProductStepsQuery, Result<List<LoanProductStepResponse>>>
{
    public async Task<Result<List<LoanProductStepResponse>>> Handle(
        GetLoanProductStepsQuery request,
        CancellationToken cancellationToken)
    {
        var selectedStepIds = await context.TblLoanProductSteps
            .AsNoTracking()
            .Where(x => x.LoanProductId == request.LoanProductId)
            .Select(x => x.ApplicationStepId)
            .ToListAsync(cancellationToken);

        var selectedSet = selectedStepIds.ToHashSet();

        var steps = await context.TblApplicationSteps
            .AsNoTracking()
            .OrderBy(s => s.Sequence)
            .Select(s => new
            {
                s.Id,
                s.Description,
                s.Sequence
            })
            .ToListAsync(cancellationToken);

        var result = steps
            .Select(s => new LoanProductStepResponse(
                s.Id,
                s.Description,
                s.Sequence,
                selectedSet.Contains(s.Id)
            ))
            .ToList();

        return Result.Ok(result);
    }
}
#endregion