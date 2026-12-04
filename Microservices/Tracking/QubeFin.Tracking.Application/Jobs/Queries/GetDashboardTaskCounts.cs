using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Jobs.Queries;

#region --- QUERY ---
public record GetDashboardTaskCountsQuery(Guid EmployeeId) : IRequest<Result<DashboardTaskCountsResponse>>;
#endregion

#region --- VALIDATOR ---
public class GetDashboardTaskCountsQueryValidator : AbstractValidator<GetDashboardTaskCountsQuery>
{
    public GetDashboardTaskCountsQueryValidator()
    {
        RuleFor(v => v.EmployeeId).NotEmpty().WithMessage("Employee Id is required.");
    }
}
#endregion

#region --- RESPONSE ---
public record DashboardTaskCount(int Total, int Completed, int Pending);

public record DashboardTaskCountsResponse(
    DashboardTaskCount Member,
    DashboardTaskCount Group,
    DashboardTaskCount OverdueVisit,
    DashboardTaskCount Employee);
#endregion

#region --- HANDLER ---
internal sealed class GetDashboardTaskCountsQueryHandler(IJobRepository jobRepository) : IRequestHandler<GetDashboardTaskCountsQuery, Result<DashboardTaskCountsResponse>>
{
    public async Task<Result<DashboardTaskCountsResponse>> Handle(GetDashboardTaskCountsQuery request, CancellationToken cancellationToken)
    {
        var counts = await jobRepository.GetDashboardTaskCountsAsync(request.EmployeeId, cancellationToken);

        return Result.Ok(new DashboardTaskCountsResponse(
            new DashboardTaskCount(counts.Member.Total, counts.Member.Completed, counts.Member.Pending),
            new DashboardTaskCount(counts.Group.Total, counts.Group.Completed, counts.Group.Pending),
            new DashboardTaskCount(counts.OverdueVisit.Total, counts.OverdueVisit.Completed, counts.OverdueVisit.Pending),
            new DashboardTaskCount(counts.Employee.Total, counts.Employee.Completed, counts.Employee.Pending)));
    }
}
#endregion
