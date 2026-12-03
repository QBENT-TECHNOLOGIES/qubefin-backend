using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Hrms.Application.Attendances.Models;
using QubeFin.Hrms.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Hrms.Application.Attendances.Commands;

#region --- COMMAND ---
public record CreateAttendanceForOthersCommand(AttendanceForOthersRequest Request) : IRequest<Result<string>>;
#endregion

#region --- VALIDATOR ---
public class CreateAttendanceForOthersCommandValidator : AbstractValidator<CreateAttendanceForOthersCommand>
{
    public CreateAttendanceForOthersCommandValidator()
    {
        RuleFor(v => v.Request.EmployeeId).NotEmpty().WithMessage("Employee Id is required.");
        RuleFor(v => v.Request.AttendanceDate).NotEmpty().WithMessage("Attendance Date is required.");
        RuleFor(v => v.Request.ActualInTime).NotEmpty().WithMessage("Actual In Time is required.");
        RuleFor(v => v.Request.ActualOutTime).NotEmpty().WithMessage("Actual Out Time is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class CreateAttendanceForOthersCommandHandler(
    QubeFinDataContext context,
    IFileStorageRepository fileStorageRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateAttendanceForOthersCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateAttendanceForOthersCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        if (request.ActualOutTime <= request.ActualInTime) 
            return Result.Fail("Invalid attendance time. Out Time must be later than In Time.");

        var alreadyExists = await context.TblAttendances
            .AsNoTracking()
            .AnyAsync(m => m.EmployeeId == request.EmployeeId
                && m.AttendanceDate == request.AttendanceDate, cancellationToken);

        if (alreadyExists)
        {
            return Result.Fail("Attendance already exists for this employee on the selected date.");
        }

        var orgUnitId = await context.TblEmployees.AsNoTracking().Where(e => e.Id == request.EmployeeId) .Select(e => e.OrganizationUnitId) .FirstOrDefaultAsync(cancellationToken);

        var isHoliday = await context.TblHolidays.AsNoTracking().AnyAsync(m => m.OrgUnitId == orgUnitId && m.HolidayDate == request.AttendanceDate, cancellationToken);

        if (IsWeekOff(request.AttendanceDate))
        {
            return Result.Fail("Attendance cannot be created on a week off.");
        }

        var isOnLeave = await context.TblLeaveRequests.AsNoTracking().AnyAsync(m => m.EmployeeId == request.EmployeeId && m.CurrentStatus == "Approved" && m.FromDate <= request.AttendanceDate && m.ToDate >= request.AttendanceDate,  cancellationToken);
        if (isOnLeave)
        {
            return Result.Fail("Attendance cannot be created on leave day");
        }

        string? startPhoto = null;
        if (request.StartMileagePhoto is { Length: > 0 } inFile)
        {
            await using var stream = inFile.OpenReadStream();
            startPhoto = await fileStorageRepository.UploadFileAsync(
                stream,
                inFile.FileName,
                inFile.ContentType ?? "application/octet-stream",
                cancellationToken,
                "Mileage").ConfigureAwait(false);
        }

        string? endPhoto = null;
        if (request.EndMileagePhoto is { Length: > 0 } outFile)
        {
            await using var stream = outFile.OpenReadStream();
            endPhoto = await fileStorageRepository.UploadFileAsync(
                stream,
                outFile.FileName,
                outFile.ContentType ?? "application/octet-stream",
                cancellationToken,
                "Mileage").ConfigureAwait(false);
        }

        var attendance = new TblAttendance
        {
            Id = Guid.NewGuid(),
            EmployeeId = request.EmployeeId,
            AttendanceDate = request.AttendanceDate,
            ActualInTime = new TimeOnly(request.ActualInTime.Hour, request.ActualInTime.Minute),
            ActualOutTime = new TimeOnly(request.ActualOutTime.Hour, request.ActualOutTime.Minute),
            StartMileagePhoto = startPhoto,
            EndMileagePhoto = endPhoto
        };

        await context.TblAttendances.AddAsync(attendance, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok("Attendance saved successfully.");
    }
    private static bool IsWeekOff(DateOnly date)
    {
        if (date.DayOfWeek == DayOfWeek.Sunday)
            return true;

        if (date.DayOfWeek == DayOfWeek.Saturday)
        {
            var weekNo = (date.Day - 1) / 7 + 1;   // 1..5
            return weekNo == 2 || weekNo == 4;
        }

        return false;
    }
}
#endregion