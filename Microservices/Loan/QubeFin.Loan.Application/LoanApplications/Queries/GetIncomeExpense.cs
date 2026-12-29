using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Loan.Application.LoanApplications.Commands;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanApplications.Queries;

#region --- QUERY ---
// The member's saved income & expense (step 5), or null when there is none.
public record GetIncomeExpenseQuery(Guid MemberId) : IRequest<Result<IncomeExpenseResponse?>>;
#endregion

#region --- VALIDATION ---
public class GetIncomeExpenseQueryValidator : AbstractValidator<GetIncomeExpenseQuery>
{
    public GetIncomeExpenseQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetIncomeExpenseQueryHandler(IIncomeExpenseRepository repository)
    : IRequestHandler<GetIncomeExpenseQuery, Result<IncomeExpenseResponse?>>
{
    public async Task<Result<IncomeExpenseResponse?>> Handle(GetIncomeExpenseQuery request, CancellationToken cancellationToken)
    {
        var row = await repository.GetLatestAsync(request.MemberId, cancellationToken);
        if (row is null) return Result.Ok<IncomeExpenseResponse?>(null);
        return Result.Ok<IncomeExpenseResponse?>(IncomeExpenseMapper.Map(row));
    }
}
#endregion
