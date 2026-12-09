using MediatR;
using Microsoft.AspNetCore.Http;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.External.Application.Verifications;
using System.Security.Claims;

namespace QubeFin.External.Api.Endpoints;

// Third-party verifications for web and mobile. Voter ID is checked with Cashfree; an account is checked either at once
// (mode Instant) or by a UPI link the account holder pays (mode UpiLink, read later with GET verifications/{id}).
public class VerificationEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("verifications/voter-id", async (VoterIdVerifyRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new VerifyVoterIdCommand(userId, request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Verify a voter ID")
        .WithDescription("Verifies an EPIC number with Cashfree. Status is Valid, Invalid or Failed; result holds the provider's answer (name, address, photo link ...). LinkedType (Member, LoanApplication) and LinkedId are optional and must be sent together.")
        .WithTags("Verifications")
        .RequireAuthorization();

        app.MapPost("verifications/bank-account", async (BankAccountVerifyRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new VerifyBankAccountCommand(userId, request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Verify a bank account")
        .WithDescription("mode Instant: Bank Account Verification Sync (bankAccount, ifsc, name, phone optional); the answer comes back at once. mode UpiLink: Reverse Penny Drop (name, redirectUrl optional); returns Pending with the UPI links and QR code in result, and the account holder pays Rs 1. Read the outcome later with GET verifications/{id}.")
        .WithTags("Verifications")
        .RequireAuthorization();

        app.MapGet("verifications/{id:guid}", async (Guid id, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetVerificationQuery(userId, id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get a verification")
        .WithDescription("One stored verification. A UPI-link verification that is still Pending is checked with Cashfree first, so call this until the status is Valid or Failed.")
        .WithTags("Verifications")
        .RequireAuthorization();

        // Cashfree's callback: no bearer token. For now the call is only kept in the audit log; the signature check and the
        // webhook read/write methods are added once Cashfree's webhook details are known.
        app.MapPost("webhooks/cashfree", async (HttpRequest httpRequest, ISender sender, CancellationToken cancellationToken) =>
        {
            using var reader = new StreamReader(httpRequest.Body);
            var body = await reader.ReadToEndAsync(cancellationToken);
            await sender.Send(new RecordWebhookCommand(body), cancellationToken);
            return Results.Ok();
        })
        .WithSummary("Cashfree webhook")
        .WithDescription("Receives Cashfree's callback and records it in the audit log.")
        .WithTags("Webhooks")
        .AllowAnonymous();
    }
}
