using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Finance.Application.AccountGroups.Commands;
using QubeFin.Finance.Application.AccountGroups.Models;
using QubeFin.Finance.Application.AccountGroups.Queries;
using QubeFin.Persistence.Models.Finance;
using System.Security.Claims;

namespace QubeFin.Finance.Api.Endpoints
{
    public class AccountGroupEndpoints : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("account-groups", async (ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAllAccountGroupQuery(), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Get All Account Groups")
            .WithTags("Account Group")
            .RequireAuthorization();

            app.MapGet("account-groups/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAccountGroupByIdQuery(id), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Get Account Group By Id")
            .WithTags("Account Group")
            .RequireAuthorization();

            app.MapPost("account-groups/search", async (AccountGroupSearchParam searchParam, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAccountGroupsBySearchQuery(searchParam), cancellationToken);
                return Results.Ok(result);
            })
            .WithSummary("Search Account Groups")
            .WithDescription("Paginated search by name, code or account head, with optional account head / parent filters.")
            .WithTags("Account Group")
            .RequireAuthorization();

            app.MapPost("account-groups", async (AccountGroupRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null)
                {
                    return Results.Forbid();
                }
                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new CreateAccountGroupCommand(request, userId), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Create Account Group")
            .WithTags("Account Group")
            .RequireAuthorization();

            app.MapPut("account-groups", async (AccountGroupRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null)
                {
                    return Results.Forbid();
                }
                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new UpdateAccountGroupCommand(request, userId), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Update Account Group")
            .WithTags("Account Group")
            .RequireAuthorization();

            app.MapDelete("account-groups/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new DeleteAccountGroupCommand(id), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Delete Account Group")
            .WithTags("Account Group")
            .RequireAuthorization();
        }
    }
}
