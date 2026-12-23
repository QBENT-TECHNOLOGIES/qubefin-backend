using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanPurpose.Commands;
using QubeFin.Loan.Application.LoanPurpose.Models;
using QubeFin.Loan.Application.LoanPurpose.Queries;
using System.Security.Claims;

namespace QubeFin.Loan.Api.EndPoints;

public class LoanPurposeEndpoints : IEndpoint
{
    private const string Tag = "LoanPurpose";

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("loan-purposes/summary", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLoanPurposeSummaryQuery(), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get loan purpose summary counts")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapGet("loan-purposes/dropdown", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLoanPurposeDropdownQuery(), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get all loan purposes for dropdown")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPost("loan-purposes/search", async (
            LoanPurposeSearchRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new SearchLoanPurposesQuery(request), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Search loan purposes (paginated)")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPost("loan-purposes/save", async (
            SaveLoanPurposeRequest request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken ct) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SaveLoanPurposeCommand(request, userId), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Create or update a loan purpose")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPost("loan-sub-purposes/search", async (
            LoanSubPurposeSearchRequest request,
            ISender sender,
            CancellationToken ct) =>
        {
            var result = await sender.Send(new SearchLoanSubPurposesQuery(request), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Search loan sub purposes by purpose (paginated)")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPost("loan-sub-purposes/save", async (
            SaveLoanSubPurposeRequest request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken ct) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SaveLoanSubPurposeCommand(request, userId), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Create or update a loan sub purpose")
        .WithTags(Tag)
        .RequireAuthorization();
    }
}
