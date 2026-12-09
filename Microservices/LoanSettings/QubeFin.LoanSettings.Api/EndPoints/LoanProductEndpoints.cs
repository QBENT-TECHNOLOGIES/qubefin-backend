using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Results;
using QubeFin.LoanSettings.Application.LoanProducts.Queries;

namespace QubeFin.LoanSettings.Api.EndPoints;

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
    }
}
