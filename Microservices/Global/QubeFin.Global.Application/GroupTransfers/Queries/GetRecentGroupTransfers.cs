using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Global;
using QubeFin.Global.Persistence.Repositories;

namespace QubeFin.Global.Application.GroupTransfers.Queries;

#region --- QUERY ---
// OrganizationUnitId (optional): only transfers into or out of that branch. Top: page size (1–500, default 50). Skip: rows to skip (paging).
public record GetRecentGroupTransfersQuery(Guid UserId, Guid? OrganizationUnitId, int? Top, int? Skip = null) : IRequest<Result<List<GroupTransferRowResult>>>;
#endregion

#region --- VALIDATOR ---
public class GetRecentGroupTransfersQueryValidator : AbstractValidator<GetRecentGroupTransfersQuery>
{
    public GetRecentGroupTransfersQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Top).InclusiveBetween(1, 500).WithMessage("Top must be between 1 and 500.").When(v => v.Top.HasValue);
        RuleFor(v => v.Skip).GreaterThanOrEqualTo(0).WithMessage("Skip cannot be negative.").When(v => v.Skip.HasValue);
    }
}
#endregion

#region --- HANDLER ---
// Latest transfers whose From or To branch is one of the user's branches (Global.USP_GetRecentGroupTransfers)
internal sealed class GetRecentGroupTransfersQueryHandler(
    IGroupTransferRepository groupTransferRepository) : IRequestHandler<GetRecentGroupTransfersQuery, Result<List<GroupTransferRowResult>>>
{
    public async Task<Result<List<GroupTransferRowResult>>> Handle(GetRecentGroupTransfersQuery request, CancellationToken cancellationToken)
    {
        return Result.Ok(await groupTransferRepository.GetRecentTransfersAsync(
            request.UserId, request.OrganizationUnitId, request.Top ?? 50, request.Skip ?? 0, cancellationToken));
    }
}
#endregion
