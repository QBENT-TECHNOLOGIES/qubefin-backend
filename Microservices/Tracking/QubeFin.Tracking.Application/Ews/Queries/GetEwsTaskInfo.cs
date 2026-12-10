using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.Enums;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Ews.Queries;

#region --- QUERY ---
public record GetEwsTaskInfoQuery(Guid UserId, Guid JobId, Guid TaskId) : IRequest<Result<EwsTaskInfoResponse>>;
#endregion

#region --- VALIDATOR ---
public class GetEwsTaskInfoQueryValidator : AbstractValidator<GetEwsTaskInfoQuery>
{
    public GetEwsTaskInfoQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.JobId).NotEmpty().WithMessage("Job Id is required.");
        RuleFor(v => v.TaskId).NotEmpty().WithMessage("Task Id is required.");
    }
}
#endregion

#region --- HANDLER ---
// Opening an OD follow-up task: the automatic values (group, borrower, loan, status, previous follow-up, the signed-in employee),
// the signed-in employee (the responsible officer is whoever completes the task), and the saved EWS once the task is completed.
// Viewable by the job's assignee or anyone whose scope covers the task's branch (an Admin sees all); only the assignee can complete it.
internal sealed class GetEwsTaskInfoQueryHandler(
    ITrackingScopeRepository scopeRepository,
    IEwsRepository ewsRepository) : IRequestHandler<GetEwsTaskInfoQuery, Result<EwsTaskInfoResponse>>
{
    public async Task<Result<EwsTaskInfoResponse>> Handle(GetEwsTaskInfoQuery query, CancellationToken cancellationToken)
    {
        var viewer = await scopeRepository.GetViewerAsync(query.UserId, cancellationToken);
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");

        var info = await ewsRepository.GetTaskInfoAsync(query.TaskId, viewer.EmployeeId, cancellationToken);
        if (info is null || info.JobId != query.JobId) return new RecordNotFoundError("Task not found");
        if (info.TaskType != nameof(TaskType.OdFollowUp)) return new ValidationError("EWS applies only to OD follow-up tasks.");

        var isAssignee = viewer.EmployeeId is not null && info.AssigneeId == viewer.EmployeeId;
        var inScope = viewer.Role == TrackingRole.Admin || viewer.UnitIdsInScope.Contains(info.BranchId);
        if (!isAssignee && !inScope) return new RecordNotFoundError("Task not found");

        var saved = await ewsRepository.GetSavedAsync(query.TaskId, cancellationToken);

        return Result.Ok(new EwsTaskInfoResponse(
            info.JobId,
            info.TaskId,
            info.TaskNo,
            info.TaskStatus,
            info.TargetName,
            info.TargetLatitude.HasValue && info.TargetLongitude.HasValue
                ? new GeoPoint(Math.Round((decimal)info.TargetLatitude.Value, 6), Math.Round((decimal)info.TargetLongitude.Value, 6))
                : null,
            new EwsBorrowerResponse(
                info.GroupName, info.GroupCode, info.BorrowerId, info.BorrowerName, info.BorrowerCode, info.LoanId, info.LoanNo,
                info.DisbursementDate, info.LoanAmount, info.LoanOutstanding, info.OverdueAmount, info.DpdDays,
                info.BorrowerStatus, info.PreviousFollowUpDate),
            new EwsEmployeeResponse(info.EmployeeId, info.EmployeeCode, info.EmployeeName, info.Designation),
            saved is null ? null : SavedOf(saved)));
    }

    private static EwsSavedResponse SavedOf(EwsSavedResult s) => new(
        s.RiskCategory, s.KeyIndicatorId, s.KeyIndicator, s.RecommendationId, s.Recommendation, s.FollowUpFrequency,
        s.EscalationRequired, s.BorrowerCondition, s.BorrowerStatus, s.DpdDays, s.LoanOutstanding, s.OverdueAmount,
        s.PreviousFollowUpDate, s.Score, s.VisitDate, s.AmountRecovered,
        s.NextFollowUpDate, s.Comments, s.PhotoUrl,
        new EwsEmployeeResponse(s.ResponsibleOfficerId, s.ResponsibleOfficerCode, s.ResponsibleOfficerName, s.ResponsibleOfficerDesignation));
}
#endregion
