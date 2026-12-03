using MediatR;
using Microsoft.AspNetCore.Mvc;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Hrms.Application.Attendances.Commands;
using QubeFin.Hrms.Application.Attendances.Models;
using QubeFin.Hrms.Application.Attendances.Queries;
using System.Security.Claims;

namespace QubeFin.Hrms.Api.Endpoints;

public class AttendanceEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("attendances/punch", async (ClaimsPrincipal principal, [FromForm] AttendancePunchRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new CreateAttendanceCommand(empId, request));
            return result.ToHttpResult();
        })
        .WithSummary("Attendance Check in and Check out Saved")
        .WithTags("Attendance")
        .RequireAuthorization()
        .DisableAntiforgery();

        app.MapPost("attendances/apply-for-others", async (ClaimsPrincipal principal, [FromForm] AttendanceForOthersRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new CreateAttendanceForOthersCommand(request));
            return result.ToHttpResult();
        })
        .WithSummary("Attendance For Others")
        .WithTags("Attendance")
        .RequireAuthorization()
        .DisableAntiforgery();
        app.MapGet("attendances", async (ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetAttendanceByEmployeeQuery(empId));
            return result.ToHttpResult();
        }).WithSummary("Today's Attendance").WithTags("Attendance").RequireAuthorization();

        app.MapPost("attendances/history", async (ClaimsPrincipal principal, ISender sender, AttendanceSearchRequest request) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetAttendanceHistoryByEmployee(empId, request));
            return Results.Ok(result);
        }).WithSummary("Get attendance history for logged-in employee with optional filters").WithTags("Attendance").RequireAuthorization();

        app.MapPost("attendances/history-all", async (ClaimsPrincipal principal, ISender sender, AttendanceSearchRequest request) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetAttendanceHistoryByQuery(request, empId));
            return Results.Ok(result);
        }).WithSummary("Get all employees attendance history with optional filters").WithTags("Attendance").RequireAuthorization();

        app.MapPost("attendances/regularizations", async (ClaimsPrincipal principal, [FromForm] RegularizationRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var empId = principal.Identity.GetEmployeeId();
            var userId = principal.Identity.GetUserId();
            var command = new CreateAttendanceRegularizationCommand(request, empId, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        }).DisableAntiforgery().WithSummary("Create Attendance Regularization").WithTags("Regularization").RequireAuthorization();

        app.MapPost("attendances/regularizations/apply-for-others", async (ClaimsPrincipal principal, [FromForm] RegularizationRequestForOthers request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var empId = request.EmployeeId;
            var userId = principal.Identity.GetUserId();
            var command = new CreateAttendanceRegularizationForOthersCommand(request, empId, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        }).DisableAntiforgery().WithSummary("Create Attendance Regularization For Others").WithTags("Regularization").RequireAuthorization();

        app.MapPost("attendances/regularizations/search", async (ClaimsPrincipal principal, ISender sender, AttendanceSearchRequest request) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetAttendanceRegularizationBySearch(empId, request));
            return Results.Ok(result);
        }).WithSummary("Search attendance regularization for logged-in employee with optional filters").WithTags("Regularization"); ;

        app.MapGet("attendances/regularizations/{id:guid}", async (Guid id, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetAttendanceRegularizationsByIdQuery(id, empId));
            return result.ToHttpResult();
        })
        .WithSummary("Get Attendance Regularizations by Id")
        .WithTags("Regularization")
        .RequireAuthorization();

        app.MapPost("attendances/regularizations/search-approval", async (ClaimsPrincipal principal, ISender sender, AttendanceApprovalSearchRequest request) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetApprovalRegularizationBySearch(empId, request));
            return Results.Ok(result);
        })
        .WithSummary("Search approvals regularization for logged-in employee with optional filters")
        .WithTags("Regularization")
        .RequireAuthorization();

        app.MapPost("attendances/regularizations/submit", async (ClaimsPrincipal principal, ISender sender, RegularizationSubmit request) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var empId = principal.Identity.GetEmployeeId();
            var CurrentUserId = principal.Identity.GetUserId();
            var result = await sender.Send(new SubmitAttendanceRegularizationCommand(request, empId, CurrentUserId));
            return result.ToHttpResult();
        })
        .WithSummary("Decision regularization (Approved/Reject/Recommend)")
        .WithTags("Regularization")
        .RequireAuthorization();

        app.MapPost("attendances/regularizations/submit-for-others", async (ClaimsPrincipal principal, ISender sender, RegularizationSubmit request) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var empId = principal.Identity.GetEmployeeId();
            var CurrentUserId = principal.Identity.GetUserId();
            var result = await sender.Send(new RegularizationActionsForOthersCommand(request, empId, CurrentUserId));
            return result.ToHttpResult();
        })
       .WithSummary("Decision regularization (Approved/Recommend) for Others")
       .WithTags("Regularization For Others")
       .RequireAuthorization();

        app.MapGet("attendances/last-working-days", async (ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var empId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetLastWorkingDaysQuery(empId));
            return result.ToHttpResult();
        })
        .WithSummary("Get Last Working Days")
        .WithTags("Attendance")
        .RequireAuthorization();
    }
}
