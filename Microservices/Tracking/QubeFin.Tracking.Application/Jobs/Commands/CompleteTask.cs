using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using QubeFin.Core.Results;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.Enums;
using QubeFin.Tracking.Application.Ews;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Jobs.Commands;

#region --- COMMAND ---
// Sent as multipart/form-data from the mobile app: the completion photo, its GPS position and remarks.
// OD follow-up tasks also send the visit outcome: MemberAvailable, the payment (PaymentStatus, or the older Paid true/false),
// AmountCollected (Paid / PartialPaid) and PtpDate (NotPaid; optional for PartialPaid).
public class CompleteTaskRequest
{
    public IFormFile? Photo { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public string? Remarks { get; set; }
    public bool? MemberAvailable { get; set; }
    // Paid | PartialPaid | NotPaid. When missing, Paid true / false is used (true = Paid, false = NotPaid).
    public PaymentStatus? PaymentStatus { get; set; }
    public bool? Paid { get; set; }
    public decimal? AmountCollected { get; set; }
    public DateOnly? PtpDate { get; set; }
    // EWS details: required for an OD follow-up (OdFollowUp), never read for any other task type
    public EwsRequest? Ews { get; set; }
}

public record CompleteTaskCommand(Guid UserId, Guid JobId, Guid TaskId, CompleteTaskRequest Request) : IRequest<Result<string>>;
#endregion

#region --- VALIDATOR ---
public class CompleteTaskCommandValidator : AbstractValidator<CompleteTaskCommand>
{
    private const long MaxPhotoBytes = 5 * 1024 * 1024;

    public CompleteTaskCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.JobId).NotEmpty().WithMessage("Job Id is required.");
        RuleFor(v => v.TaskId).NotEmpty().WithMessage("Task Id is required.");
        RuleFor(v => v.Request.Photo).NotNull().WithMessage("Take a photo at the place.");
        RuleFor(v => v.Request.Photo!)
            .Must(f => f.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)).WithMessage("The photo must be an image.")
            .Must(f => f.Length > 0 && f.Length <= MaxPhotoBytes).WithMessage("The photo must be at most 5 MB.")
            .When(v => v.Request.Photo is not null);
        RuleFor(v => v.Request.Latitude).NotNull().InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");
        RuleFor(v => v.Request.Longitude).NotNull().InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");
        RuleFor(v => v.Request.Remarks).MaximumLength(500).WithMessage("Remarks can be at most 500 characters.");
        RuleFor(v => v.Request.AmountCollected).GreaterThanOrEqualTo(0).When(v => v.Request.AmountCollected.HasValue)
            .WithMessage("Amount collected cannot be negative.");
    }
}
#endregion

#region --- HANDLER ---
// Only the job's assignee completes a Pending task of a job that is not cancelled. The server works out the distance from
// the task's target; farther than the task's radius is refused as out of range (nothing is uploaded or saved).
// The task gets a TaskCompleted history row; if no pending task is left the job completes in the same save (no background job).
internal sealed class CompleteTaskCommandHandler(
    ITrackingScopeRepository scopeRepository,
    IJobRepository jobRepository,
    IGeoTagRepository geoTagRepository,
    EwsEvaluator ewsEvaluator,
    IFileStorageRepository fileStorage,
    IUnitOfWork unitOfWork) : IRequestHandler<CompleteTaskCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CompleteTaskCommand command, CancellationToken cancellationToken)
    {
        var viewer = await scopeRepository.GetViewerAsync(command.UserId, cancellationToken);
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");

        var job = await jobRepository.GetJobForUpdateAsync(command.JobId, cancellationToken);
        if (job is null) return new RecordNotFoundError("Job not found");
        if (viewer.EmployeeId is null || job.AssignTo != viewer.EmployeeId) return new ForbiddenError("Only the job's assignee can complete its tasks.");
        if (job.IsCancel) return new ValidationError($"{job.JobCode} is cancelled.");

        var task = job.TblJobTasks.FirstOrDefault(t => t.Id == command.TaskId);
        if (task is null) return new RecordNotFoundError("Task not found");
        if (!JobRepository.IsPending(task)) return new ValidationError($"{task.TaskNo} is {JobRepository.StatusOf(task)}.");

        var request = command.Request;
        var isOdFollowUp = task.TaskType == nameof(TaskType.OdFollowUp);
        var payment = request.PaymentStatus
            ?? (request.Paid is { } paid ? (paid ? PaymentStatus.Paid : PaymentStatus.NotPaid) : null);
        if (isOdFollowUp)
        {
            if (request.MemberAvailable is null) return new ValidationError("Say whether the member was available.");
            if (payment is null) return new ValidationError("Say whether the member paid.");
            // Paid and PartialPaid need the amount received (any amount above 0 for a partial payment)
            if (payment is PaymentStatus.Paid or PaymentStatus.PartialPaid && (request.AmountCollected is null || request.AmountCollected <= 0))
            {
                return new ValidationError("Enter the amount collected.");
            }
            // NotPaid needs a promise-to-pay date; PartialPaid may give one for the rest
            if (payment == PaymentStatus.NotPaid && request.PtpDate is null) return new ValidationError("Enter the promise-to-pay date.");
            if (payment != PaymentStatus.Paid && request.PtpDate < TrackingClock.Today()) return new ValidationError("The promise-to-pay date cannot be in the past.");
        }

        // EWS (OD follow-up only): checked before anything is uploaded; other task types never reach this
        EwsEvaluation? ews = null;
        if (isOdFollowUp)
        {
            var evaluation = await ewsEvaluator.EvaluateAsync(task, viewer.EmployeeId, request.Ews, cancellationToken);
            if (evaluation.IsFailed) return Result.Fail<string>(evaluation.Errors);
            ews = evaluation.Value;
        }

        // Out of range: farther from the place than the task's radius (the tracking setting's when the task has none) is refused
        // before anything is uploaded or saved. An OD follow-up where money was collected (Paid or PartialPaid, amount above 0)
        // is not checked: the payment counts wherever it was taken; the distance is still recorded and the match flagged.
        var location = new GeoPoint(request.Latitude!.Value, request.Longitude!.Value);
        var target = GeoCoordinates.ToGeoPoint(task.TargetLocation);
        decimal? distance = target is null ? null : Math.Round((decimal)DistanceInMeters(target, location), 2);
        var moneyCollected = isOdFollowUp && payment is PaymentStatus.Paid or PaymentStatus.PartialPaid && request.AmountCollected > 0;
        var withinRange = false;
        if (distance.HasValue)
        {
            var radius = task.RadiusMeters ?? (await scopeRepository.GetTrackingSettingAsync(cancellationToken))?.TaskLocationMatchInMeters ?? MaxSavedDistance;
            withinRange = distance.Value <= Math.Min(radius, MaxSavedDistance);
            if (!withinRange && !moneyCollected)
            {
                return new ValidationError(
                    $"You are out of range: {distance.Value:0} m from {task.TargetName ?? "the place"}. Go within {Math.Min(radius, MaxSavedDistance):0} m of it to complete {task.TaskNo}.");
            }
        }

        // ADDED: an EmployeeVisit created while the employee had no location (no target) tags the employee at the completion point
        var tagEmployee = task.TaskType == nameof(TaskType.EmployeeVisit) && task.TargetLocation is null && task.OriginRefId is { } employeeId
            && !await geoTagRepository.IsLocationAvailable(EmployeeHomeKind, employeeId);

        var photo = request.Photo!;
        string photoKey;
        await using (var stream = photo.OpenReadStream())
        {
            // Saved as WeGrow/Tracking/{ticks}_{file name}; PhotoUrl keeps "{ticks}_{file name}"
            photoKey = await fileStorage.UploadFileAsync(stream, photo.FileName, photo.ContentType, cancellationToken);
        }

        var performedAt = DateTimeOffset.Now;
        var now = performedAt.DateTime;

        task.Status = nameof(JobTaskStatus.Completed);
        task.IsCompleted = true;
        task.TaskCompletedBy = viewer.UserId;
        task.TaskCompletedOn = now;
        task.CompletedLocation = GeoCoordinates.ToGeometry(location);
        // CompletedDistanceMeter is DECIMAL(9, 6) (at most 999.999999 m): a farther distance (only possible when money was
        // collected) is not stored. IsLocationMatched is false outside the radius or when the task has no place location.
        task.CompletedDistanceMeter = distance <= MaxSavedDistance ? distance : null;
        task.IsLocationMatched = withinRange;
        task.PhotoUrl = photoKey;
        task.Remarks = string.IsNullOrWhiteSpace(request.Remarks) ? null : request.Remarks.Trim();
        if (isOdFollowUp)
        {
            task.IsOdMemberAvailable = request.MemberAvailable!.Value;
            // Paid: EMI received with the amount. PartialPaid: not received in full (IsEMIReceived = false) but with the amount,
            // and a PTP date when given. NotPaid: no amount, with the PTP date.
            task.IsEmireceived = payment == PaymentStatus.Paid;
            task.ReceivedAmount = payment == PaymentStatus.NotPaid ? null : request.AmountCollected;
            task.Odptpdate = payment == PaymentStatus.Paid ? null : request.PtpDate;
        }
        if (ews is not null) ewsEvaluator.Apply(task, ews);
        if (tagEmployee)
        {
            // The employee gets this location and the completion photo (TaggedBy / TaggedOn); their other pending tasks without
            // a target get it too, and this task's target becomes the completion point (distance 0, matched).
            var employeeTarget = new GeoTagTarget(EmployeeHomeKind, task.OriginRefId!.Value, null, null, null, null, false);
            await geoTagRepository.UpdateLocationAsync(employeeTarget, location, photoKey, viewer.UserId, now, cancellationToken);
            await geoTagRepository.FillPendingTaskTargetsAsync(employeeTarget, location, now, cancellationToken);
            task.TargetLocation = GeoCoordinates.ToGeometry(location);
            task.CompletedDistanceMeter = 0;
            task.IsLocationMatched = true;
        }
        task.ModifiedOn = now;
        job.ModifiedBy = viewer.UserId;
        job.ModifiedOn = now;

        await jobRepository.AddHistoryAsync(
            JobHistoryEntries.New(job.Id, JobHistoryAction.TaskCompleted, viewer.UserId, performedAt, [task], toAssigneeId: job.AssignTo, remarks: task.Remarks),
            cancellationToken);
        var completed = JobHistoryEntries.CompleteIfDone(job, viewer.UserId, performedAt);
        if (completed is not null) await jobRepository.AddHistoryAsync(completed, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var message = tagEmployee ? $"Task {task.TaskNo} completed. Location updated for the employee." : $"Task {task.TaskNo} completed.";
        if (ews is not null) message += $" EWS score: {ews.Score} ({ews.Info.BorrowerStatus}).";
        return Result.Ok(completed is null ? message : $"{message} {job.JobCode} is now completed.");
    }

    // Tbl_JobTask.CompletedDistanceMeter is DECIMAL(9, 6): at most 999.999999 m can be stored
    private const int MaxSavedDistance = 999;

    private const string EmployeeHomeKind = "EmployeeHome";

    // Great-circle distance (haversine) on the WGS-84 mean radius
    private static double DistanceInMeters(GeoPoint from, GeoPoint to)
    {
        const double earthRadius = 6371008.8;
        static double Radians(decimal degrees) => (double)degrees * Math.PI / 180;

        var dLat = Radians(to.Lat - from.Lat);
        var dLng = Radians(to.Lng - from.Lng);
        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
            + Math.Cos(Radians(from.Lat)) * Math.Cos(Radians(to.Lat)) * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
        return 2 * earthRadius * Math.Asin(Math.Min(1, Math.Sqrt(a)));
    }
}
#endregion
