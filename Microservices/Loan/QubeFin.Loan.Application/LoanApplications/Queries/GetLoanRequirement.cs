using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Loan.Application.LoanApplications.Commands;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanApplications.Queries;

#region --- QUERY ---
// The member's saved loan requirement (step 4), or null when there is none yet.
public record GetLoanRequirementQuery(Guid MemberId) : IRequest<Result<LoanRequirementResponse?>>;
#endregion

#region --- VALIDATION ---
public class GetLoanRequirementQueryValidator : AbstractValidator<GetLoanRequirementQuery>
{
    public GetLoanRequirementQueryValidator()
    {
        RuleFor(v => v.MemberId).NotEmpty().WithMessage("Member Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetLoanRequirementQueryHandler(ILoanApplicationRepository repository)
    : IRequestHandler<GetLoanRequirementQuery, Result<LoanRequirementResponse?>>
{
    public async Task<Result<LoanRequirementResponse?>> Handle(GetLoanRequirementQuery request, CancellationToken cancellationToken)
    {
        var row = await repository.GetRequirementAsync(request.MemberId, cancellationToken);
        return Result.Ok(row is null ? null : LoanRequirementMapper.Map(row));
    }
}
#endregion
