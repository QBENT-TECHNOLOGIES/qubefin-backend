using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanApplications.Commands;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Application.LoanApplications.Queries;
using System.Security.Claims;

namespace QubeFin.Loan.Api.EndPoints;

// Business Sourcing (mobile app), step 5: Income & Expense.
public class IncomeExpenseEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("loan-applications/income-expense", async (IncomeExpenseRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SaveIncomeExpenseCommand(userId, request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: save income & expense (step 5)")
        .WithDescription("Needs the loan requirement (step 4). Income and expense heads are monthly amounts; irregular expenses are yearly. The server calculates the yearly totals, surplus, FOIR % and eligible loan amount and returns them.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        app.MapGet("loan-applications/income-expense/{memberId:guid}", async (Guid memberId, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetIncomeExpenseQuery(memberId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: get income & expense (step 5)")
        .WithDescription("The member's saved income & expense with the calculated values, or null when there is none. IsLocked is true once the application is submitted.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();
    }
}
