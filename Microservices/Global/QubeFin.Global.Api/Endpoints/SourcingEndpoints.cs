using MediatR;
using QubeFin.Core.Identity;
using System.Security.Claims;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Results;
using QubeFin.Global.Api.Requests;
using QubeFin.Global.Application.Members.Queries;
using QubeFin.Global.Application.Sourcing.Queries;

namespace QubeFin.Global.Api.Endpoints;

// Business Sourcing (mobile app): the member list and the steps of a member.
public class SourcingEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("sourcing-members", async (Guid? groupId, SourcingMembersRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetSourcingMembersQuery(principal.Identity!.GetEmployeeId(), groupId, request.Status, request.SearchText, request.PageIndex, request.PageSize), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: members of a group")
        .WithDescription("Member List screen. The logged-in employee (from the token) gets the members of their current designation. Optional query parameter groupId narrows the list to that group; the group object is null when groupId is not sent. Status: All, Borrower or Pending (a member with a loan application is a Borrower, the rest are Pending). SearchText matches name or code. PageIndex starts at 0; PageSize 0 returns all. Returns the members (status, masked Aadhaar and mobile), TotalRecords for the tab, the counts of the three tabs, and one group object (name, code, branch, total members, active borrowers, pending).")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        app.MapGet("members/{id:guid}/sourcing-steps", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMemberSourcingStepsQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: steps of a member")
        .WithDescription("Seven steps, each NotStarted, Pending or Completed. IsLocked is true once the last step (application submit) is Completed: nothing can be changed after that.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();

        app.MapGet("members/{id:guid}/kyc-details", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetMemberKycDetailsQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Business Sourcing: details of steps 1 to 3")
        .WithDescription("Member, mobile and Aadhaar status, Voter ID with its saved verification result, and the status of steps 1 to 3.")
        .WithTags("Business Sourcing")
        .RequireAuthorization();
    }
}
