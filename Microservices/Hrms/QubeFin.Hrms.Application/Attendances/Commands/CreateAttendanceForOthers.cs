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

        var alreadyExists = await context.TblAttendances
            .AsNoTracking()
            .AnyAsync(m => m.EmployeeId == request.EmployeeId
                && m.AttendanceDate == request.AttendanceDate, cancellationToken);

        if (alreadyExists)
        {
            return Result.Fail("Attendance already exists for this employee on the selected date.");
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
}
#endregion