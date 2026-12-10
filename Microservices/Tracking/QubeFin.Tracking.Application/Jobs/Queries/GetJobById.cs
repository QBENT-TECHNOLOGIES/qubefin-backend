using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Tracking.Application.Jobs.Models;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.Jobs.Queries;

#region --- QUERY ---
public record GetJobByIdQuery(Guid UserId, Guid JobId) : IRequest<Result<JobResponse>>;
#endregion

#region --- VALIDATOR ---
public class GetJobByIdQueryValidator : AbstractValidator<GetJobByIdQuery>
{
    public GetJobByIdQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.JobId).NotEmpty().WithMessage("Job Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetJobByIdQueryHandler(ITrackingScopeRepository scopeRepository, IJobRepository jobRepository, IAwsFileStorage fileStorage) : IRequestHandler<GetJobByIdQuery, Result<JobResponse>>
{
    public async Task<Result<JobResponse>> Handle(GetJobByIdQuery request, CancellationToken cancellationToken)
    {
        var viewer = await scopeRepository.GetViewerAsync(request.UserId, cancellationToken);
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");

        var job = await jobRepository.GetJobAsync(viewer, request.JobId, TrackingClock.Today(), cancellationToken);
        if (job is null) return new RecordNotFoundError("Job not found");

        // Tbl_JobTask.PhotoUrl holds the stored file name; the completion photo is sent as a signed link
        var tasks = new List<QubeFin.Persistence.Models.Tracking.JobTaskRow>();
        foreach (var t in job.Tasks)
        {
            tasks.Add(t with { PhotoUrl = string.IsNullOrWhiteSpace(t.PhotoUrl) ? null : await fileStorage.GetUrlAsync("Tracking", t.PhotoUrl) });
        }
        job = job with { Tasks = tasks };
        return Result.Ok(JobResponse.From(viewer, job));
    }
}
#endregion
