using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Finance.Application.AccountLedgers.Models;
using QubeFin.Finance.Persistence.Repositories;

namespace QubeFin.Finance.Application.AccountLedgers.Queries;

#region --- QUERY ---
public record GetAccountLedgersBySearchQuery(AccountLedgerSearchRequest Request)
    : IRequest<Result<PagedAccountLedgerResponse<AccountLedgerRow>>>;
#endregion

#region --- VALIDATION ---
public class GetAccountLedgersBySearchQueryValidator : AbstractValidator<GetAccountLedgersBySearchQuery>
{
    public GetAccountLedgersBySearchQueryValidator()
    {
        RuleFor(x => x.Request.PageIndex)
            .GreaterThanOrEqualTo(0).WithMessage("Page index cannot be negative.");

        RuleFor(x => x.Request.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetAccountLedgersBySearchQueryHandler(IAccountLedgerRepository repository)
    : IRequestHandler<GetAccountLedgersBySearchQuery, Result<PagedAccountLedgerResponse<AccountLedgerRow>>>
{
    public async Task<Result<PagedAccountLedgerResponse<AccountLedgerRow>>> Handle(
        GetAccountLedgersBySearchQuery query,
        CancellationToken cancellationToken)
    {
        var req = query.Request;

        var (rows, totalRecords) = await repository.SearchAsync(
            req.SearchText,
            req.AccGroupId,
            req.SortOn,
            req.SortDirection,
            req.PageIndex,
            req.PageSize,
            cancellationToken);

        return Result.Ok(new PagedAccountLedgerResponse<AccountLedgerRow>(rows, totalRecords));
    }
}
#endregion
