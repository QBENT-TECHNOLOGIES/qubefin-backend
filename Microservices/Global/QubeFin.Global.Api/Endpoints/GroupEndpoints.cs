using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Global.Api.Requests;
using QubeFin.Global.Application.Groups.Commands;
using QubeFin.Global.Application.Groups.Models;
using QubeFin.Global.Application.Groups.Queries;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Global.Application.Members.Queries;
using QubeFin.Persistence.Models;
using System.Security.Claims;

namespace QubeFin.Global.Api.Endpoints
{
    public record GroupsKycSummaryRequest(List<Guid>? GroupIds);
    public class GroupEndpoints : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder app)
        {
            app.MapPost("groups/search", async (GroupSearchRequest request, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var userId = principal.Identity.GetUserId();
                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new SearchGroupsQuery(request.SearchText, request.Status, request.SortOn, request.SortDirection,
                    request.PageIndex, request.PageSize, userId, employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Search Groups")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapGet("groups/add-info", async (ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new GetGroupAddInfoQuery(employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Can The User Add A Group, And The Choices For The Add Group Form")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapGet("groups/{id:guid}", async (Guid id, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var userId = principal.Identity.GetUserId();
                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new GetGroupByIdQuery(id, userId, employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Get Group By Id")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups/{id:guid}/members/search", async (Guid id, GroupMemberSearchParam searchParam, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new GetGroupMembersQuery(id, employeeId, searchParam));
                return result.ToHttpResult();
            })
            .WithSummary("Search Group Members")
            .WithDescription("SearchText matches the name, code, mobile, or the last 4 digits of the Aadhaar number. SortOn: name, code, createdOn (default). PageIndex starts at 0; PageSize 1 to 100. TotalRecords is the count across all pages. The Aadhaar number comes back masked (XXXX XXXX 1234).")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapGet("groups/{id:guid}/members", async (Guid id, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new GetGroupMembersQuery(id, employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Get The Members Of A Group")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapGet("groups/{id:guid}/members/kyc-status", async (Guid id, ISender sender) =>
            {
                var result = await sender.Send(new GetGroupMembersKycStatusQuery(id));
                return result.ToHttpResult();
            })
            .WithSummary("Get The KYC Status Of Every Member Of A Group")
            .WithDescription("The same items as GET members/{id}/kyc-status, for all members of the group in one call, in the group's member order.")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups/kyc-summary", async (GroupsKycSummaryRequest request, ISender sender) =>
            {
                var result = await sender.Send(new GetGroupsKycSummaryQuery(request.GroupIds));
                return result.ToHttpResult();
            })
            .WithSummary("Get The KYC Counts Of Many Groups")
            .WithDescription("For each group id (at most 500): members, KYC verified (Aadhaar and Voter ID verified) and pending. A group with no members, or an unknown id, comes back with zeros.")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups/{id:guid}/members", async (Guid id, AddGroupMemberRequest request, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var userId = principal.Identity.GetUserId();
                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new AddGroupMemberCommand(id, request, userId, employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Add A Member To A Group With The Initial Info")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups", async (GroupRequest request, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var userId = principal.Identity.GetUserId();
                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new CreateGroupCommand(request, userId, employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Add Group")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPut("groups/{id:guid}", async (Guid id, GroupRequest request, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var userId = principal.Identity.GetUserId();
                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new UpdateGroupCommand(id, request, userId, employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Update Group")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups/{id:guid}/decision", async (Guid id, GroupDecisionRequest request, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var userId = principal.Identity.GetUserId();
                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new DecideGroupCommand(id, request, userId, employeeId));
                return result.ToHttpResult();
            })
            .WithSummary("Approve Or Reject A Group")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups/userwise-search-by-text", async (ClaimsPrincipal principal, SearchTextRequest request, ISender sender) =>
            {
                if (principal.Identity is null)
                {
                    return Results.Forbid();
                }

                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new GetUserWiseGroupBySearchTextQuery(employeeId, request.SearchText));
                return result.ToHttpResult();
            })
            .WithSummary("Search Groups by Credit Officer and Text")
            .RequireAuthorization();

            app.MapGet("groups/sourcing-summary", async (ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new GetGroupAndIndividualSummaryQuery(employeeId), cancellationToken);
                return Results.Ok(result);
            })
            .WithSummary("Get The Group And Individual Summary Of Business Sourcing")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups/userwise-groups/search", async (SearchParam searchParam, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var employeeId = principal.Identity.GetEmployeeId();
                var result = await sender.Send(new GetUserWiseGroupsBySearchQuery(employeeId, searchParam), cancellationToken);
                return Results.Ok(result);
            })
            .WithSummary("Search User-Wise Groups")
            .WithTags("Groups")
            .RequireAuthorization();

            app.MapPost("groups/{id:guid}/member-search", async (Guid id, SearchParam searchParam, ClaimsPrincipal principal, ISender sender) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }

                var result = await sender.Send(new GetGroupWiseMembersBySearchQuery(id, searchParam));
                return result.ToHttpResult();
            })
             .WithSummary("Search Group Members With KYC Status")
             .WithTags("Groups")
             .RequireAuthorization();

        }
    }
}
