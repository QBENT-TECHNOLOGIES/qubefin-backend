using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using QubeFin.Core.Results;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Tracking;
using QubeFin.Tracking.Application.GeoTags.Queries;
using QubeFin.External.Persistence.Repositories;
using QubeFin.Tracking.Persistence.Repositories;

namespace QubeFin.Tracking.Application.GeoTags.Commands;

#region --- COMMAND ---
// Sent as multipart/form-data: the photo taken at the place and its GPS position
public class UpdateBcLocationRequest
{
    public IFormFile? Photo { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
}

public enum BcPlace
{
    Group,
    Member,
    // An employee's home (Tbl_Employee.PresentLocation): anyone with access to Tracking may set it
    Employee
}

public record UpdateBcLocationCommand(Guid UserId, BcPlace Place, Guid Id, UpdateBcLocationRequest Request) : IRequest<Result<string>>;
#endregion

#region --- VALIDATOR ---
public class UpdateBcLocationCommandValidator : AbstractValidator<UpdateBcLocationCommand>
{
    private const long MaxPhotoBytes = 5 * 1024 * 1024;

    public UpdateBcLocationCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Id).NotEmpty().WithMessage("Id is required.");
        RuleFor(v => v.Request.Photo).NotNull().WithMessage("Take a photo of the place.");
        RuleFor(v => v.Request.Photo!)
            .Must(f => f.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)).WithMessage("The photo must be an image.")
            .Must(f => f.Length > 0 && f.Length <= MaxPhotoBytes).WithMessage("The photo must be at most 5 MB.")
            .When(v => v.Request.Photo is not null);
        RuleFor(v => v.Request.Latitude).NotNull().InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");
        RuleFor(v => v.Request.Longitude).NotNull().InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");
    }
}
#endregion

#region --- HANDLER ---
// Sets a group's, member's or employee's location with the photo taken there, and records who did it (TaggedBy / TaggedOn).
// Groups and members: whoever holds the group's mapped designation (the CO) and the Branch, Area or Divisional Manager above it.
// Employees: anyone with access to Tracking.
internal sealed class UpdateBcLocationCommandHandler(
    ITrackingScopeRepository scopeRepository,
    IGeoTagRepository geoTagRepository,
    IAwsFileStorage fileStorage,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateBcLocationCommand, Result<string>>
{
    public async Task<Result<string>> Handle(UpdateBcLocationCommand command, CancellationToken cancellationToken)
    {
        var viewer = await scopeRepository.GetViewerAsync(command.UserId, cancellationToken);
        if (viewer is null) return new ForbiddenError("You do not have access to Tracking.");

        var target = await geoTagRepository.FindGeoTagAsync(command.Id, viewer.EmployeeId, cancellationToken);
        var place = command.Place switch
        {
            BcPlace.Group => "group",
            BcPlace.Member => "member",
            _ => "employee"
        };
        var isExpectedPlace = target is not null && command.Place switch
        {
            BcPlace.Group => target.Kind == "GroupCentre",
            BcPlace.Member => target.Kind is "Member" or "OdMember",
            _ => target.Kind == "EmployeeHome"
        };
        if (!isExpectedPlace) return new RecordNotFoundError(command.Place switch
        {
            BcPlace.Group => "Group not found",
            BcPlace.Member => "Member not found",
            _ => "Employee not found"
        });
        // Employees: everyone may set the location; groups and members keep their edit rule
        if (command.Place != BcPlace.Employee && !GeoTagRules.CanEdit(viewer, target!)) return new ForbiddenError("You cannot change this location.");

        // A group, member or employee with a pending task keeps its location until that work is done, cancelled or moved
        var pendingTasks = await geoTagRepository.GetPendingTasksAtAsync(target!, cancellationToken);
        bool isLocationAvailable = await geoTagRepository.IsLocationAvailable(target.Kind, target.RefId);
        if (pendingTasks.Count > 0 && isLocationAvailable)
        {
            return new ValidationError(
                $"The location cannot be updated: this {place} is in pending task{(pendingTasks.Count > 1 ? "s" : string.Empty)} {string.Join(", ", pendingTasks)}.");
        }

        var photo = command.Request.Photo!;
        string photoKey;
        await using (var stream = photo.OpenReadStream())
        {
            // Saved as WeGrow/Tracking/{ticks}_{file name}; LocationPhoto keeps "{ticks}_{file name}"
            photoKey = await fileStorage.UploadAsync(stream, photo.FileName, "Tracking", cancellationToken);
        }

        var location = new GeoPoint(command.Request.Latitude!.Value, command.Request.Longitude!.Value);
        var now = DateTime.Now;
        await geoTagRepository.UpdateLocationAsync(target!, location, photoKey, viewer.UserId, now, cancellationToken);
        // Pending tasks created while this group, member or employee had no location (target NULL) get the new location as their target
        await geoTagRepository.FillPendingTaskTargetsAsync(target!, location, now, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (command.Place == BcPlace.Employee) return Result.Ok("Location updated for the employee.");
        var updated = await GeoTagRules.ReadBackAsync(scopeRepository, geoTagRepository, target!, cancellationToken);
        return Result.Ok($"Location updated for {place} {updated.Name}.");
    }
}
#endregion
