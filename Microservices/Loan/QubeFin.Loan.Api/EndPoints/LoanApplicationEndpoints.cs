using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanApplications.Commands;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Application.LoanApplications.Queries;
using System.Security.Claims;

namespace QubeFin.Loan.Api.EndPoints;

// Business Sourcing (mobile app), step 4: Loan requirement.
public class LoanApplicationEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("loan-types/{id:guid}/products", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanProductsByTypeQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: loan products of a loan type")
        .WithDescription("The active products of the loan category (loan type). The categories come from GET loan-types.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        app.MapGet("loan-purposes/{id:guid}/sub-purposes", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanSubPurposesQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: sub purposes of a loan purpose")
        .WithDescription("The active sub purposes of the loan purpose. The purposes come from GET loan-purposes/dropdown.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        app.MapPost("loan-applications/requirement", async (LoanRequirementRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new SaveLoanRequirementCommand(principal.Identity.GetUserId(), request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: save the loan requirement (step 4)")
        .WithDescription("The first save creates the loan application with its number (WGLA/yy/000001); later saves change it until it is submitted. The rate, limits and fees come from the product's parameters for the tenure (months). Returns the saved requirement with the instalment (EMI).")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        app.MapGet("loan-applications/requirement/{memberId:guid}", async (Guid memberId, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanRequirementQuery(memberId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: get the loan requirement (step 4)")
        .WithDescription("The member's saved loan requirement, or null when there is none. IsLocked is true once the application is submitted.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();
    }
}
