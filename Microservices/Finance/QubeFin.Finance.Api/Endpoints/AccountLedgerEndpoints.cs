using System.Security.Claims;
using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Finance.Application.AccountLedgers.Commands;
using QubeFin.Finance.Application.AccountLedgers.Models;
using QubeFin.Finance.Application.AccountLedgers.Queries;

namespace QubeFin.Finance.Api.Endpoints
{
    public class AccountLedgerEndpoints : IEndpoint
    {
        private const string Tag = "Account Ledger";

        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapGet("account-ledgers", async (string? searchText, Guid? accGroupId, int? limit, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAllAccountLedgerQuery(searchText, accGroupId, limit), cancellationToken);
                return result.ToHttpResult();
            })
            .RequireAuthorization()
            .WithName("GetAllAccountLedgers")
            .WithSummary("Get All Account Ledgers")
            .WithDescription("Returns account ledgers ordered by code sequence. Optional filters: searchText (matches description, code or alias), accGroupId (one account group) and limit (maximum rows, for searchable dropdowns). With no filters every ledger is returned.")
            .WithTags(Tag)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

            app.MapPost("account-ledgers/search", async (
                AccountLedgerSearchRequest request,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAccountLedgersBySearchQuery(request), cancellationToken);
                return result.ToHttpResult();
            })
            .RequireAuthorization()
            .WithName("SearchAccountLedgers")
            .WithSummary("Search Account Ledgers (Paginated)")
            .WithTags(Tag)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

            app.MapGet("account-ledgers/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAccountLedgerByIdQuery(id), cancellationToken);
                return result.ToHttpResult();
            })
            .RequireAuthorization()
            .WithName("GetAccountLedgerById")
            .WithSummary("Get Account Ledger By Id")
            .WithTags(Tag)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

            app.MapPost("account-ledgers", async (
                AccountLedgerRequest request,
                ClaimsPrincipal principal,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Forbid();
                }

                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new CreateAccountLedgerCommand(request, userId), cancellationToken);
                return result.ToHttpResult();
            })
            .RequireAuthorization()
            .WithName("CreateAccountLedger")
            .WithSummary("Create Account Ledger")
            .WithTags(Tag)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

            app.MapPut("account-ledgers/{id:guid}", async (
                Guid id,
                AccountLedgerRequest request,
                ClaimsPrincipal principal,
                ISender sender,
                CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Forbid();
                }

                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new UpdateAccountLedgerCommand(id, request, userId), cancellationToken);
                return result.ToHttpResult();
            })
            .RequireAuthorization()
            .WithName("UpdateAccountLedger")
            .WithSummary("Update Account Ledger")
            .WithTags(Tag)
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
        }
    }
}
