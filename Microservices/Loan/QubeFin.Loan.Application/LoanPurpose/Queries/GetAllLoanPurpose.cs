using FluentResults;
using MediatR;
using QubeFin.Loan.Application.LoanPurpose.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanPurpose.Queries;

#region --- QUERY ---
public record GetLoanPurposeDropdownQuery() : IRequest<Result<List<LoanPurposeResponse>>>;
#endregion

#region --- HANDLER ---
internal sealed class GetLoanPurposeDropdownQueryHandler(ILoanPurposeRepository loanPurposeRepository)
    : IRequestHandler<GetLoanPurposeDropdownQuery, Result<List<LoanPurposeResponse>>>
{
    public async Task<Result<List<LoanPurposeResponse>>> Handle(
        GetLoanPurposeDropdownQuery request,
        CancellationToken cancellationToken)
    {
        var rows = await loanPurposeRepository.GetDropdownAsync(cancellationToken);

        var response = rows.Select(r => new LoanPurposeResponse(
            r.Id,
            r.Description,
            r.IsActive,
            r.SubPurposeCount,
            r.CreatedOn,
            r.CreatedBy,
            r.LastModifiedBy,
            r.LastModifiedOn)).ToList();

        return Result.Ok(response);
    }
}
#endregion
