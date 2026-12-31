using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using QubeFin.Core.Results;
using QubeFin.Hrms.Application.Attendances.Models;
using QubeFin.Hrms.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Models.Hrms;


namespace QubeFin.Hrms.Application.Attendances.Commands
{

    #region --- COMMAND ---
    public record CreateAttendanceCommand(Guid EmployeeId, Guid UserId, AttendancePunchRequest Request) : IRequest<Result<string>>;
    #endregion

    #region --- VALIDATOR ---
    public class CreateAttendanceCommandValidator : AbstractValidator<CreateAttendanceCommand>
    {
        public CreateAttendanceCommandValidator()
        {
            RuleFor(v => v.EmployeeId).NotEmpty().WithMessage("Employee Id is required.");
            RuleFor(v => v.Request.OrganizationUnitId).NotEmpty().WithMessage("Organization Unit Id is required.");
            RuleFor(v => v.Request.Lat).NotEmpty().WithMessage("Latitude is required");
            RuleFor(v => v.Request.Long).NotEmpty().WithMessage("Longitude is required");
            RuleFor(v => v.Request.Time).NotEmpty().WithMessage("Time is required");
        }
    }
    #endregion

    #region --- HANDLER ---
    internal sealed class CreateAttendanceCommandHandler(IAttendanceRepository attendanceRepository, ILeaveRepository leaveRepository, IFileStorageRepository fileStorageRepository, IUnitOfWork unitOfWork, ILogger<CreateAttendanceCommandHandler> logger)
        : IRequestHandler<CreateAttendanceCommand, Result<string>>
    {
        private const string MileageFolder = "Mileage";

        public async Task<Result<string>> Handle(CreateAttendanceCommand command, CancellationToken cancellationToken)
        {
            var request = command.Request;
            var organization = await attendanceRepository.GetOrganization(request.OrganizationUnitId);
            if (organization?.AttendanceInTime is null || organization.AttendanceOutTime is null)
            {
                return Result.Fail<string>(new RecordNotFoundError("Organization not found or In/Out Time not set."));
            }

            var todayAttendance = await attendanceRepository.GetTodayAttendanceData(command.EmployeeId);
            var expectedInTime = ToTimeOnly(organization.AttendanceInTime.Value);
            var expectedOutTime = ToTimeOnly(organization.AttendanceOutTime.Value);
            var actualTime = ToTimeOnly(request.Time);
            if (todayAttendance is null)
            {
                var startPhoto = await UploadMileagePhotoAsync(request.StartMileagePhoto, cancellationToken);

                var attendance = Attendance.MarkCheckIn(Guid.NewGuid(), command.EmployeeId, actualTime, null, request.OrganizationUnitId, expectedInTime, expectedOutTime, request.Lat, request.Long, null, null, DateOnly.FromDateTime(DateTime.Now), startMileage: request.StartMileage, startMileagePhoto: startPhoto);
                await attendanceRepository.Create(attendance);
            }
            //else if (request.EndMileage.HasValue && todayAttendance.StartMileage.HasValue && request.EndMileage.Value < todayAttendance.StartMileage.Value)
            //{
            //    return Result.Fail<string>($"Your starting mileage is {todayAttendance.StartMileage.Value}, so the end mileage must be equal to or greater than {todayAttendance.StartMileage.Value}, not {request.EndMileage.Value}.");
            //}
            else
            {
                var endPhoto = await UploadMileagePhotoAsync(request.EndMileagePhoto, cancellationToken);

                todayAttendance.MarchCheckOut(actualTime, expectedOutTime, request.Lat, request.Long, request.OrganizationUnitId, endMileage: request.EndMileage,
                    endMileagePhoto: endPhoto,
                    personalUseKm: request.PersonalUseKm);
                await attendanceRepository.Update(todayAttendance);
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);

            // Present on an approved leave day: cancel the leave and restore its balance.
            // The punch is already saved, so a failure is only logged; failing here would make the user punch again and check out.
            var message = await leaveRepository.RejectApprovedOnAttendanceAsync(command.EmployeeId, command.UserId, DateOnly.FromDateTime(DateTime.Now), cancellationToken);
            if (!string.IsNullOrEmpty(message))
            {
                logger.LogWarning("Attendance saved but approved leave could not be cancelled for Employee {EmployeeId}: {ErrorMessage}", command.EmployeeId, message);
            }

            return Result.Ok(todayAttendance is null ? "Checked In Success" : "Checked Out Success");
        }

        private static TimeOnly ToTimeOnly(TimeOnly value) => new(value.Hour, value.Minute);

        private async Task<string?> UploadMileagePhotoAsync(IFormFile? file, CancellationToken cancellationToken)
        {
            if (file is null || file.Length == 0)
            {
                return null;
            }

            await using var stream = file.OpenReadStream();
            return await fileStorageRepository.UploadFileAsync(stream, file.FileName, file.ContentType ?? "application/octet-stream", cancellationToken, MileageFolder).ConfigureAwait(false);
        }
    }
    #endregion
}
