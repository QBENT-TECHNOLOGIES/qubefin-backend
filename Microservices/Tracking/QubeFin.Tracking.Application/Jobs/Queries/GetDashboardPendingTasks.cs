using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Tracking.Application.Jobs.Models;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Jobs.Queries;

#region --- QUERY ---
public record DashboardPendingTasksRequest(string Type, int PageIndex, int PageSize);

public record GetDashboardPendingTasksQuery(Guid UserId, Guid EmployeeId, DashboardPendingTasksRequest Request) : IRequest<Result<DashboardPendingTasksResponse>>;
#endregion

#region --- VALIDATOR ---
public class GetDashboardPendingTasksQueryValidator : AbstractValidator<GetDashboardPendingTasksQuery>
{
    public static readonly string[] Types = ["MemberVisit", "GroupVisit", "OdFollowUp", "EmployeeVisit"];

    public GetDashboardPendingTasksQueryValidator()
    {
        RuleFor(v => v.EmployeeId).NotEmpty().WithMessage("Employee Id is required.");
        RuleFor(v => v.Request.Type)
            .Must(t => Types.Contains(t, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Type must be MemberVisit, GroupVisit, OdFollowUp or EmployeeVisit.");
        RuleFor(v => v.Request.PageIndex).GreaterThanOrEqualTo(0).WithMessage("Page index cannot be negative.");
        RuleFor(v => v.Request.PageSize).InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");
    }
}
#endregion

#region --- RESPONSE ---
public record DashboardPendingTaskJob(
    Guid JobId,
    string JobCode,
    string JobTitle,
    string? JobDescription,
    DateOnly StartDate,
    DateOnly? EndDate);

public record DashboardPendingTaskResponse(DashboardPendingTaskJob Job, JobTaskResponse Task);

public record DashboardPendingTasksResponse(List<DashboardPendingTaskResponse> Tasks, int TotalRecords);
#endregion

#region --- HANDLER ---
internal sealed class GetDashboardPendingTasksQueryHandler(IJobRepository jobRepository) : IRequestHandler<GetDashboardPendingTasksQuery, Result<DashboardPendingTasksResponse>>
{
    public async Task<Result<DashboardPendingTasksResponse>> Handle(GetDashboardPendingTasksQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        var page = await jobRepository.GetDashboardPendingTasksAsync(query.EmployeeId, request.Type, request.PageIndex, request.PageSize, TrackingClock.Today(), cancellationToken);

        var tasks = page.Tasks.Select(t => new DashboardPendingTaskResponse(
            new DashboardPendingTaskJob(t.Task.JobId, t.JobCode, t.JobTitle, t.JobDescription, t.JobStartDate, t.JobEndDate),
            JobTaskResponse.From(t.Task, query.UserId))).ToList();

        return Result.Ok(new DashboardPendingTasksResponse(tasks, page.TotalRecords));
    }
}
#endregion
