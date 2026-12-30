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

        #region Loan Application
        app.MapPost("loan-applications/search", async (LoanApplicationSearchRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new SearchLoanApplicationsQuery(principal.Identity.GetUserId(), principal.Identity.GetEmployeeId(), request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Loan Applications: the user's pending or handled applications (paginated)")
        .WithDescription("Status is Pending (awaiting the user's action), Submitted, Disbursed or Rejected. Optional branch (organizationUnitId) and search by applicant name or application number.")
        .WithTags("Loan Applications")
        .RequireAuthorization();

        app.MapGet("loan-applications/summary", async (Guid? organizationUnitId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new GetLoanApplicationSummaryQuery(principal.Identity.GetUserId(), principal.Identity.GetEmployeeId(), organizationUnitId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Loan Applications: card figures and tab counts")
        .WithDescription("The card figures are for the current month; the tab counts cover all dates. Optional branch (organizationUnitId).")
        .WithTags("Loan Applications")
        .RequireAuthorization();
        #endregion
    }
}
