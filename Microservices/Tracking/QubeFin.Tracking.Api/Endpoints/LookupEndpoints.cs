using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Tracking.Application.Lookups.Queries;
using System.Security.Claims;

namespace QubeFin.Tracking.Api.Endpoints;

public class LookupEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("organization-units", async (ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetTrackingBranchesQuery(userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get Organization Units in the user's scope")
        .WithDescription("Returns the branches the signed-in user may see (every branch for an Admin), sorted by name, with area, division, location and operating radius.")
        .WithTags("Lookups")
        .RequireAuthorization();

        app.MapGet("user-wise-branches", async (ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetUserWiseBranchesQuery(userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get the signed-in user's branches")
        .WithDescription("Branch dropdown (Global.Fn_GetUserWiseBranches): a Branch Manager gets their branch, an Area Manager the area's branches, a Divisional Manager the division's, a super admin every branch. id, name, code, sorted by name.")
        .WithTags("Lookups")
        .RequireAuthorization();

        app.MapGet("branch-wise-credit-officers", async (Guid? organizationUnitId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetBranchWiseCreditOfficersQuery(userId, organizationUnitId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get the Credit Officers of a branch")
        .WithDescription("Credit Officer dropdown for a branch from user-wise-branches (Global.USP_GetBranchWiseCreditOfficers): employeeId, employeeCode, name. A branch outside the user's branches is 404; a Credit Officer gets only themself.")
        .WithTags("Lookups")
        .RequireAuthorization();

        app.MapGet("credit-officer-wise-groups", async (Guid? coId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetCreditOfficerWiseGroupsQuery(userId, coId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get the groups of a Credit Officer")
        .WithDescription("Group dropdown for one Credit Officer (Global.USP_GetCreditOfficerWiseGroups): id, code, name of the groups whose designation the Credit Officer (coId = employee id) holds now, in the user's branches, sorted by name. A Credit Officer always gets only their own groups.")
        .WithTags("Lookups")
        .RequireAuthorization();

        app.MapGet("field-officers", async (Guid? organizationUnitId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetFieldOfficersQuery(userId, organizationUnitId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get field officers the user may monitor")
        .WithDescription("Returns everyone in a lower role inside the user's scope (plus, for a Branch Manager, the Assistant Branch Manager of their branch), with canAssign telling who may be given work. Optional organizationUnitId keeps only people who may work in that branch.")
        .WithTags("Lookups")
        .RequireAuthorization();
    }
}
