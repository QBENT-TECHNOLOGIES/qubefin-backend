using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Tracking.Application.GeoTags.Commands;
using QubeFin.Tracking.Application.GeoTags.Points;
using QubeFin.Tracking.Application.GeoTags.Queries;
using System.Security.Claims;

namespace QubeFin.Tracking.Api.Endpoints;

public class GeoTagEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // The task picker's places is versioned: v1 = the whole branch in one answer (Tracking.USP_GetGeoTagPoints),
        // v2 = one page with filters, availability and facet counts (Tracking.USP_SearchGeoTagPoints)
        {
            app.MapGet("v1/geo-tags/points", async (Guid organizationUnitId, string? kinds, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }
                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new GetGeoTagPointsQuery(userId, organizationUnitId, kinds), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("v1 — Get geo-tagged places of a branch")
            .WithDescription("Returns every geo-tagged group, member and OD member of one branch for the task picker, and how many of each kind have no location yet. kinds is comma-separated, e.g. GroupCentre,Member,OdMember. v2 is POST v2/geo-tags/points/search.")
            .WithTags("Geo Tags")
            .RequireAuthorization();
        }

        // v2 of the task picker's places, plus the map and the selection (new, not versioned); all three take the same filter
        // body and use Tracking.USP_SearchGeoTagPoints, so the list, the map and the selection always agree
        {
            app.MapPost("v2/geo-tags/points/search", async (GeoTagPointSearchRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }
                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new SearchGeoTagPointsQuery(userId, request), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("v2 — Search the task picker's places (list)")
            .WithDescription("One page of geo-tagged groups, members and OD members of a branch for the task picker, each with its availability for the job being built, plus the facet counts (summary) when includeSummary is true. Only places with a location are returned; the rest are counted in untaggedByKind. Filters: kinds, searchText, creditOfficerId, groupId, dpdRange, verification, availability, assigneeId, startDate, endDate, jobId. sortOn: default | name | refCode | dpd | overdueAmount; pageSize 1–100 (default 50).")
            .WithTags("Geo Tags")
            .RequireAuthorization();

            app.MapPost("geo-tags/points/map", async (GeoTagPointMapRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }
                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new GetGeoTagPointMapQuery(userId, request), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Map the task picker's places")
            .WithDescription("For the visible map area (bounds) and zoom: pins when at most maxPoints places match or zoom >= 17, otherwise clusters on a grid of 90 / 2^zoom degrees (key zoom:row:col, position = average of its places). Same filters as v2/geo-tags/points/search.")
            .WithTags("Geo Tags")
            .RequireAuthorization();

            app.MapPost("geo-tags/points/select", async (GeoTagPointSelectRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }
                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new SelectGeoTagPointsQuery(userId, request), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Select the task picker's places")
            .WithDescription("The selectable places (Available or Warned; blocked places are never returned) matching the filters, for Select all (no area), Select in view (bounds) or Draw area (polygon of 3–200 points). Up to limit (1–2000, default 2000); truncated when more matched.")
            .WithTags("Geo Tags")
            .RequireAuthorization();

            app.MapPost("geo-tags/employees/search", async (TaskEmployeeSearchRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
            {
                if (principal.Identity is null || !principal.Identity.IsAuthenticated)
                {
                    return Results.Unauthorized();
                }
                var userId = principal.Identity.GetUserId();
                var result = await sender.Send(new SearchTaskEmployeesQuery(userId, request), cancellationToken);
                return result.ToHttpResult();
            })
            .WithSummary("Search employees for the task picker")
            .WithDescription("Active employees (no separation date) in the user's scope, for an EmployeeVisit task (target kind Employee). Body: searchText (name, code, designation), isLocationTagged (true = location and photo saved, false = not yet, null = all), pageIndex, pageSize 1–100 (default 50). Sorted by name. Response: items (id, code, employeeName, designation, company, organizationUnit, isLocationAvailable) and totalRecords. For a task send kind Employee with originRefId = id. An employee without a location can be picked: the task is created without a target and the location is updated at the visit through employees/{id}/location.")
            .WithTags("Geo Tags")
            .RequireAuthorization();
        }

        app.MapPost("geo-tags/search", async (GeoTagSearchRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetGeoTagsQuery(userId, request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Search geo-tagged places of one kind")
        .WithDescription("Paged list of places of one kind (Branch, GroupCentre, Member, OdMember or EmployeeHome) in the user's branches, with and without a location. Everything is in the body: kind, searchText, organizationUnitId, onlyUntagged, sortOn (name | code | branchName | taggedAt), sortDirection (asc | desc), pageIndex (0-based), pageSize. Employee homes list active employees (no separation date): a super admin sees all, a Divisional, Area or Branch Manager sees those posted in their division, area or branch.")
        .WithTags("Geo Tags")
        .RequireAuthorization();

        app.MapPut("geo-tags/{id:guid}", async (Guid id, UpdateGeoTagRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new UpdateGeoTagCommand(userId, id, request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Set or change a location")
        .WithDescription("Sets or changes the location of a branch, group, member or employee home (id = the place's id, as refId in GET geo-tags), with a radius and a reason.")
        .WithTags("Geo Tags")
        .RequireAuthorization();
    }
}
