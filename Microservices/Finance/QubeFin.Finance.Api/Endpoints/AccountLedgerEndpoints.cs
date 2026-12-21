using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Results;
using QubeFin.Finance.Application.AccountLedgers.Queries;

namespace QubeFin.Finance.Api.Endpoints
{
    public class AccountLedgerEndpoints : IEndpoint
    {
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
            .WithTags("Account Ledger")
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

            app.MapGet("account-ledgers/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Send(new GetAccountLedgerByIdQuery(id), cancellationToken);
                return result.ToHttpResult();
            })
            .RequireAuthorization()
            .WithName("GetAccountLedgerById")
            .WithSummary("Get Account Ledger By Id")
            .WithTags("Account Ledger")
            .Produces(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status500InternalServerError);
        }
    }
}
