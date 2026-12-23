using FluentResults;
using MediatR;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountGroups.Queries;

#region --- QUERY ---
public record GetAllAccountGroupQuery : IRequest<Result<IEnumerable<AccountGroupResponse>>>;
#endregion

#region --- HANDLER ---
internal sealed class GetAllAccountGroupQueryHandler(IAccountGroupRepository repository)
    : IRequestHandler<GetAllAccountGroupQuery, Result<IEnumerable<AccountGroupResponse>>>
{
    public async Task<Result<IEnumerable<AccountGroupResponse>>> Handle(GetAllAccountGroupQuery request, CancellationToken cancellationToken)
    {
        var groups = await repository.GetAllAsync(cancellationToken);
        return Result.Ok(groups);
    }
}
#endregion
