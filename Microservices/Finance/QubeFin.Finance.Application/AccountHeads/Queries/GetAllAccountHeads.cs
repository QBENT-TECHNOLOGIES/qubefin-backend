using FluentResults;
using MediatR;
using QubeFin.Finance.Persistence.Repositories;
using QubeFin.Persistence.Models.Finance;

namespace QubeFin.Finance.Application.AccountHeads.Queries;

#region --- QUERY ---
public record GetAllAccountHeadsQuery : IRequest<Result<List<AccountHeadResponse>>>;
#endregion

#region --- HANDLER ---
internal sealed class GetAllAccountHeadsQueryHandler(IAccountHeadRepository repository)
    : IRequestHandler<GetAllAccountHeadsQuery, Result<List<AccountHeadResponse>>>
{
    public async Task<Result<List<AccountHeadResponse>>> Handle(GetAllAccountHeadsQuery request, CancellationToken cancellationToken)
    {
        var heads = await repository.GetAllAsync(cancellationToken);
        return Result.Ok(heads);
    }
}
#endregion
