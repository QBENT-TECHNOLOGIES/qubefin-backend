using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Global;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.GroupTransfers.Queries;

#region --- QUERY ---
// CoId: the Credit Officer's employee id (as in branch-wise-credit-officers)
public record GetGroupsForTransferQuery(Guid UserId, Guid? CoId) : IRequest<Result<List<GroupForTransferItem>>>;
#endregion

#region --- VALIDATOR ---
public class GetGroupsForTransferQueryValidator : AbstractValidator<GetGroupsForTransferQuery>
{
    public GetGroupsForTransferQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.CoId).NotEmpty().WithMessage("Select a Credit Officer.");
    }
}
#endregion

#region --- HANDLER ---
// Group list on the Group Transfer page (Global.USP_GetGroupsForTransfer): the CO's groups in the user's branches,
// with branch, member count, formation date and location.
internal sealed class GetGroupsForTransferQueryHandler(
    IGroupTransferRepository groupTransferRepository) : IRequestHandler<GetGroupsForTransferQuery, Result<List<GroupForTransferItem>>>
{
    public async Task<Result<List<GroupForTransferItem>>> Handle(GetGroupsForTransferQuery request, CancellationToken cancellationToken)
    {
        return Result.Ok(await groupTransferRepository.GetGroupsForTransferAsync(request.UserId, request.CoId!.Value, cancellationToken));
    }
}
#endregion
