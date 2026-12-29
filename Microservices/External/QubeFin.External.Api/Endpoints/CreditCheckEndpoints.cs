using MediatR;
using Microsoft.AspNetCore.Http;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.External.Application.Equifax;
using System.Security.Claims;

namespace QubeFin.External.Api.Endpoints;

// Credit check (step 6 of Business Sourcing). The report comes from Equifax and is stored in the credit bureau report tables.
public class CreditCheckEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("credit-check", async (RunCreditCheckRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new RunCreditCheckCommand(userId, request.MemberId, request.LoanApplicationId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Run the credit check of a member")
        .WithDescription("Asks Equifax for the member's credit report and stores it. The member's name, date of birth, mobile, PAN, address and state are read from the member record. LoanApplicationId is optional (the member's latest application is used when it is not sent). Returns the scores and the key totals.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        app.MapGet("credit-check/{memberId:guid}", async (Guid memberId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var result = await sender.Send(new GetCreditCheckQuery(memberId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get the latest credit check of a member")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        // Placeholder: the BRE (business rule engine) rules are not defined yet.
        app.MapGet("credit-check/{memberId:guid}/bre-result", (Guid memberId, ClaimsPrincipal principal) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            return Results.Problem(statusCode: StatusCodes.Status501NotImplemented, title: "Not implemented", detail: "The credit check BRE rules are not available yet.");
        })
        .WithSummary("Get the credit check BRE result (not implemented yet)")
        .WithTags("Business Sourcing")
        .RequireAuthorization();
    }
}

public record RunCreditCheckRequest(Guid MemberId, Guid? LoanApplicationId);
