using FluentResults;
using MediatR;
using QubeFin.Loan.Application.LoanPurpose.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanPurpose.Queries;

#region --- QUERY ---
public record GetLoanPurposeSummaryQuery() : IRequest<Result<LoanPurposeSummaryResponse>>;
#endregion

#region --- HANDLER ---
internal sealed class GetLoanPurposeSummaryQueryHandler(ILoanPurposeRepository loanPurposeRepository)
    : IRequestHandler<GetLoanPurposeSummaryQuery, Result<LoanPurposeSummaryResponse>>
{
    public async Task<Result<LoanPurposeSummaryResponse>> Handle(
        GetLoanPurposeSummaryQuery request,
        CancellationToken cancellationToken)
    {
        var row = await loanPurposeRepository.GetSummaryAsync(cancellationToken);

        return Result.Ok(new LoanPurposeSummaryResponse(
            row.TotalPurposes,
            row.TotalSubPurposes,
            row.InactiveCount));
    }
}
#endregion
