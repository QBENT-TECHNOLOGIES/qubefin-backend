using FluentValidation;
using MediatR;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountGroups.Queries;

#region --- QUERY ---
public record GetAccountGroupsBySearchQuery(AccountGroupSearchParam SearchParam) : IRequest<GetAccountGroupsBySearchResponse>;
#endregion

#region --- RESPONSE ---
public record GetAccountGroupsBySearchResponse(IReadOnlyList<AccountGroupResponse> Results, int TotalRecords);
#endregion

#region --- VALIDATOR ---
public class GetAccountGroupsBySearchQueryValidator : AbstractValidator<GetAccountGroupsBySearchQuery>
{
    public GetAccountGroupsBySearchQueryValidator()
    {
        RuleFor(x => x.SearchParam.PageIndex).GreaterThanOrEqualTo(0).WithMessage("Page index should be >= 0.");
        RuleFor(x => x.SearchParam.PageSize).GreaterThanOrEqualTo(0).WithMessage("Page size should be >= 0.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetAccountGroupsBySearchQueryHandler(IAccountGroupRepository repository)
    : IRequestHandler<GetAccountGroupsBySearchQuery, GetAccountGroupsBySearchResponse>
{
    public async Task<GetAccountGroupsBySearchResponse> Handle(GetAccountGroupsBySearchQuery request, CancellationToken cancellationToken)
    {
        var (results, total) = await repository.SearchAsync(request.SearchParam, cancellationToken);
        return new GetAccountGroupsBySearchResponse(results, total);
    }
}
#endregion
