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

        app.MapGet("credit-check/{memberId:guid}/bre-result", async (Guid memberId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var result = await sender.Send(new GetBreResultQuery(memberId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get the BRE (business rules engine) result of a member")
        .WithDescription("CIC Result screen. Worked out by [Loan].[USP_GetBreResult] from the rules of the member's loan product and the credit report. Decision: APPROVED, REFER, HOLD, REJECTED or PENDING. Returns the score, risk grade, requested and eligible amount, passed / warning (data missing) / failed counts, every rule with its result, and the Part K score rows.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();
    }
}

public record RunCreditCheckRequest(Guid MemberId, Guid? LoanApplicationId);
