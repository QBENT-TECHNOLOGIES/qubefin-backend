using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Loan.Application.LoanPurpose.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanPurpose.Queries;

#region --- QUERY ---
public record SearchLoanPurposesQuery(LoanPurposeSearchRequest Request)
    : IRequest<Result<PagedLoanPurposeResponse<LoanPurposeResponse>>>;
#endregion

#region --- VALIDATION ---
public class SearchLoanPurposesQueryValidator : AbstractValidator<SearchLoanPurposesQuery>
{
    public SearchLoanPurposesQueryValidator()
    {
        RuleFor(x => x.Request.Skip)
            .GreaterThanOrEqualTo(0).WithMessage("Skip cannot be negative.");

        RuleFor(x => x.Request.Take)
            .InclusiveBetween(1, 100).WithMessage("Take must be between 1 and 100.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SearchLoanPurposesQueryHandler(ILoanPurposeRepository loanPurposeRepository)
    : IRequestHandler<SearchLoanPurposesQuery, Result<PagedLoanPurposeResponse<LoanPurposeResponse>>>
{
    public async Task<Result<PagedLoanPurposeResponse<LoanPurposeResponse>>> Handle(
        SearchLoanPurposesQuery query,
        CancellationToken cancellationToken)
    {
        var req = query.Request;

        var (rows, totalRecords) = await loanPurposeRepository.SearchPurposesAsync(
            req.SearchText,
            req.IsActive,
            req.Skip,
            req.Take,
            cancellationToken);

        var results = rows.Select(r => new LoanPurposeResponse(
            r.Id,
            r.Description,
            r.IsActive,
            r.SubPurposeCount,
            r.CreatedOn,
            r.CreatedBy,
            r.LastModifiedBy,
            r.LastModifiedOn)).ToList();

        return Result.Ok(new PagedLoanPurposeResponse<LoanPurposeResponse>(results, totalRecords));
    }
}
#endregion
