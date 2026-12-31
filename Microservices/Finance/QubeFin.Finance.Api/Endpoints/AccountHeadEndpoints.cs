using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Finance.Application.AccountHeads.Commands;
using QubeFin.Finance.Application.AccountHeads.Models;
using QubeFin.Finance.Application.AccountHeads.Queries;
using System.Security.Claims;

namespace QubeFin.Finance.Api.Endpoints
{
    public class AccountHeadEndpoints : IEndpoint
    {
        private const string Tag = "Account Head";

        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("account-heads", async (ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAllAccountHeadsQuery(), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Get all account heads with group count")
            .WithTags(Tag)
            .RequireAuthorization();

            app.MapPost("account-heads/save", async (
                AccountHeadRequest request,
                ClaimsPrincipal principal,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Forbid();
                }

                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new SaveAccountHeadCommand(request, userId), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Create or update an account head")
            .WithTags(Tag)
            .RequireAuthorization();
        }
    }
}
