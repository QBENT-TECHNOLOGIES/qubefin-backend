using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Application.LoanProducts.Queries;

namespace QubeFin.Loan.Api.EndPoints;

public class LoanProductEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("loan-products", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetAllLoanProductQuery(), cancellationToken);
            return result.ToHttpResult();
        }).WithSummary("Get all loan products")
          .WithDescription("Retrieves a list of loan products.")
          .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPost("loan-products/search", async (
            ISender sender,
            LoanProductSearchParam searchParam,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanProductsBySearchQuery(searchParam), cancellationToken);
            return TypedResults.Ok(result);
        })
        .WithSummary("Search Loan Products by Name, Code, or Category")
        .WithDescription("Retrieves a paginated and filtered list of loan products.")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapGet("loan-types", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetAllLoanTypesQuery(), cancellationToken);
            return TypedResults.Ok(result);
        })
        .WithSummary("Get all active loan types")
        .WithDescription("Retrieves active loan types for category dropdown filter.")
        .WithTags("LoanProducts")
        .RequireAuthorization();
    }
}
