using FluentResults;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountGroups.Queries;

#region --- QUERY ---
public record GetAccountGroupByIdQuery(Guid Id) : IRequest<Result<AccountGroupResponse>>;
#endregion

#region --- HANDLER ---
internal sealed class GetAccountGroupByIdQueryHandler(IAccountGroupRepository repository)
    : IRequestHandler<GetAccountGroupByIdQuery, Result<AccountGroupResponse>>
{
    public async Task<Result<AccountGroupResponse>> Handle(GetAccountGroupByIdQuery request, CancellationToken cancellationToken)
    {
        var group = await repository.GetByIdAsync(request.Id, cancellationToken);
        return group is null
            ? Result.Fail<AccountGroupResponse>(new RecordNotFoundError("Account group not found."))
            : Result.Ok(group);
    }
}
#endregion
