using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Tracking.Application.Ews.Queries;
using System.Security.Claims;

namespace QubeFin.Tracking.Api.Endpoints;

// EWS (Overdue Recovery & Early Warning System) read APIs. Completing an OD follow-up with its EWS is PUT jobs/{id}/tasks/{taskId}/complete.
public class EwsEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("ews/lookups", async (ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetEwsLookupsQuery(userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get the EWS dropdowns")
        .WithDescription("Risk Categories with their Key Indicators (the Key Indicator list depends on the chosen Risk Category), Recommendations, Follow-up Frequencies and Borrower's Conditions (Tracking.USP_GetEwsMasters). Escalation Required is Yes / No (true / false).")
        .WithTags("EWS")
        .RequireAuthorization();

        app.MapGet("jobs/{id:guid}/tasks/{taskId:guid}/ews", async (Guid id, Guid taskId, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetEwsTaskInfoQuery(userId, id, taskId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get the EWS details of an OD follow-up task")
        .WithDescription("For an OdFollowUp task: the values filled in automatically (group, borrower, loan, disbursement date, loan amount, outstanding, overdue, borrower status, previous follow-up date, the signed-in employee), the signed-in employee, who is the responsible officer, and the saved EWS once the task is completed (Tracking.USP_GetEwsTaskInfo, USP_GetEwsTaskResult). Viewable by the assignee and anyone whose scope covers the task's branch; only the assignee can complete it. Other task types return 400.")
        .WithTags("EWS")
        .RequireAuthorization();
    }
}
