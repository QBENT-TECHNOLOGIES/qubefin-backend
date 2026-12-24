using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Global.Application.GroupTransfers.Commands;
using QubeFin.Global.Application.GroupTransfers.Queries;
using System.Security.Claims;

namespace QubeFin.Global.Api.Endpoints;

public class GroupTransferEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("group-transfers/groups", async (Guid? coId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetGroupsForTransferQuery(userId, coId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get a Credit Officer's groups for transfer")
        .WithDescription("Group list on the Group Transfer page (Global.USP_GetGroupsForTransfer): the groups of one Credit Officer (coId = employee id) in the user's branches, with branch, member count, formation date and latitude/longitude (null = not geo-tagged).")
        .WithTags("Group Transfers")
        .RequireAuthorization();

        app.MapPost("group-transfers", async (TransferGroupsRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new TransferGroupsCommand(userId, request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Transfer groups to another Credit Officer")
        .WithDescription("Moves the selected groups from one Credit Officer to another from the effective date (Global.USP_GroupTransfer). All groups move or none; the reply is the database message.")
        .WithTags("Group Transfers")
        .RequireAuthorization();

        app.MapGet("group-transfers/recent", async (Guid? organizationUnitId, int? top, int? skip, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetRecentGroupTransfersQuery(userId, organizationUnitId, top, skip), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get recent group transfers")
        .WithDescription("Latest transfers into or out of the user's branches, newest first (Global.USP_GetRecentGroupTransfers). Optional organizationUnitId narrows to one branch; top = page size (default 50), skip = rows to skip, for infinite scroll.")
        .WithTags("Group Transfers")
        .RequireAuthorization();

        app.MapGet("group-transfers/{groupId:guid}/history", async (Guid groupId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetGroupTransferHistoryQuery(userId, groupId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get one group's transfer history")
        .WithDescription("Every assignment period of the group, newest first (Global.USP_GetGroupTransferHistory). Empty when the group is outside the user's branches.")
        .WithTags("Group Transfers")
        .RequireAuthorization();
    }
}
