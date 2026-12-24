using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Global;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.GroupTransfers.Queries;

#region --- QUERY ---
public record GetGroupTransferHistoryQuery(Guid UserId, Guid GroupId) : IRequest<Result<List<GroupTransferRowResult>>>;
#endregion

#region --- VALIDATOR ---
public class GetGroupTransferHistoryQueryValidator : AbstractValidator<GetGroupTransferHistoryQuery>
{
    public GetGroupTransferHistoryQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.GroupId).NotEmpty().WithMessage("Group Id is required.");
    }
}
#endregion

#region --- HANDLER ---
// Every assignment period of one group, newest first (Global.USP_GetGroupTransferHistory).
// Empty when the group is outside the user's branches.
internal sealed class GetGroupTransferHistoryQueryHandler(
    IGroupTransferRepository groupTransferRepository) : IRequestHandler<GetGroupTransferHistoryQuery, Result<List<GroupTransferRowResult>>>
{
    public async Task<Result<List<GroupTransferRowResult>>> Handle(GetGroupTransferHistoryQuery request, CancellationToken cancellationToken)
    {
        return Result.Ok(await groupTransferRepository.GetHistoryAsync(request.UserId, request.GroupId, cancellationToken));
    }
}
#endregion
