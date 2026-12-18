using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Loan.Application.LoanPurpose.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanPurpose.Queries;

#region --- QUERY ---
public record SearchLoanSubPurposesQuery(LoanSubPurposeSearchRequest Request)
    : IRequest<Result<PagedLoanPurposeResponse<LoanSubPurposeResponse>>>;
#endregion

#region --- VALIDATION ---
public class SearchLoanSubPurposesQueryValidator : AbstractValidator<SearchLoanSubPurposesQuery>
{
    public SearchLoanSubPurposesQueryValidator()
    {
        RuleFor(x => x.Request.PurposeId)
            .NotEmpty().WithMessage("Purpose Id is required.");

        RuleFor(x => x.Request.Skip)
            .GreaterThanOrEqualTo(0).WithMessage("Skip cannot be negative.");

        RuleFor(x => x.Request.Take)
            .InclusiveBetween(1, 100).WithMessage("Take must be between 1 and 100.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SearchLoanSubPurposesQueryHandler(ILoanPurposeRepository loanPurposeRepository)
    : IRequestHandler<SearchLoanSubPurposesQuery, Result<PagedLoanPurposeResponse<LoanSubPurposeResponse>>>
{
    public async Task<Result<PagedLoanPurposeResponse<LoanSubPurposeResponse>>> Handle(
        SearchLoanSubPurposesQuery query,
        CancellationToken cancellationToken)
    {
        var req = query.Request;

        var (rows, totalRecords) = await loanPurposeRepository.SearchSubPurposesAsync(
            req.PurposeId,
            req.SearchText,
            req.IsActive,
            req.Skip,
            req.Take,
            cancellationToken);

        var results = rows.Select(r => new LoanSubPurposeResponse(
            r.Id,
            r.PurposeId,
            r.Description,
            r.IsActive,
            r.CreatedOn,
            r.CreatedBy,
            r.LastModifiedBy,
            r.LastModifiedOn)).ToList();

        return Result.Ok(new PagedLoanPurposeResponse<LoanSubPurposeResponse>(results, totalRecords));
    }
}
#endregion
