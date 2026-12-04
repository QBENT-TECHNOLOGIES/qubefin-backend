using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Lookups.Queries;

#region --- QUERY ---
// CoId: the Credit Officer's employee id (as in branch-wise-credit-officers)
public record GetCreditOfficerWiseGroupsQuery(Guid UserId, Guid? CoId) : IRequest<Result<List<CreditOfficerGroupItem>>>;
#endregion

#region --- VALIDATOR ---
public class GetCreditOfficerWiseGroupsQueryValidator : AbstractValidator<GetCreditOfficerWiseGroupsQuery>
{
    public GetCreditOfficerWiseGroupsQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.CoId).NotEmpty().WithMessage("Select a Credit Officer.");
    }
}
#endregion

#region --- HANDLER ---
// Group dropdown for one Credit Officer (Global.USP_GetCreditOfficerWiseGroups): id, code, name of the groups whose designation
// the Credit Officer holds now, limited to the user's branches (user-wise-branches). A Credit Officer always gets only their
// own groups, whatever coId says.
internal sealed class GetCreditOfficerWiseGroupsQueryHandler(ITrackingScopeRepository scopeRepository)
    : IRequestHandler<GetCreditOfficerWiseGroupsQuery, Result<List<CreditOfficerGroupItem>>>
{
    public async Task<Result<List<CreditOfficerGroupItem>>> Handle(GetCreditOfficerWiseGroupsQuery request, CancellationToken cancellationToken)
    {
        var viewer = await scopeRepository.GetViewerAsync(request.UserId, cancellationToken);
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");

        var coId = viewer.Role == TrackingRole.CreditOfficer && viewer.EmployeeId.HasValue
            ? viewer.EmployeeId.Value
            : request.CoId!.Value;

        return Result.Ok(await scopeRepository.GetCreditOfficerWiseGroupsAsync(viewer.UserId, coId, cancellationToken));
    }
}
#endregion
