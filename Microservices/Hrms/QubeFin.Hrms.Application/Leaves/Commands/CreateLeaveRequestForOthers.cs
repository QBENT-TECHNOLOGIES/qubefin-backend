using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Http;
using QubeFin.Core.Results;
using QubeFin.Hrms.Persistence.Repositories;

namespace QubeFin.Hrms.Application.Leaves.Commands;

#region --- QUERY --
public record CreateLeaveRequestForOthersCommand(Guid? Id, Guid EmployeeId, Guid UserId, Guid LeaveTypeId, DateOnly FromDate, DateOnly ToDate, string Address, string Reason, string EnclosedFileName, IFormFile EnclosedFile)
    : IRequest<Result<string>>;
#endregion
#region --- HANDLER ---
internal sealed class CreateLeaveRequestForOthersCommandHandler(ILeaveRepository leaveRepository, IFileStorageRepository fileStorageRepository) :
    IRequestHandler<CreateLeaveRequestForOthersCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CreateLeaveRequestForOthersCommand request, CancellationToken cancellationToken)
    {
        var fileNo = string.Empty;
        if (request.EnclosedFile != null && request.EnclosedFile.Length > 0)
        {
            var file = request.EnclosedFile;
            await using var stream = file.OpenReadStream();
            fileNo = await fileStorageRepository.UploadFileAsync(stream, file.FileName, file.ContentType ?? "application/octet-stream", cancellationToken).ConfigureAwait(false);


            //fileNo = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(request.EnclosedFile.FileName);
            //var directory = Path.Combine(@"C:\WeGrow", "LeaveRequests");

            //Directory.CreateDirectory(directory);
            //var filePath = Path.Combine(directory, fileNo);

            //using var stream = File.Create(filePath);
            //await request.EnclosedFile.CopyToAsync(stream, cancellationToken);
        }

        var message = await leaveRepository.AddForOthersAsync(request.Id == null ? Guid.Empty : request.Id.Value, request.EmployeeId, request.UserId, request.LeaveTypeId, request.FromDate, request.ToDate, request.Address, request.Reason, request.EnclosedFileName, fileNo);
        if (!string.IsNullOrEmpty(message))
        {
            return new ValidationError(message);
        }
        //return Result.Ok(string.IsNullOrEmpty(message) ? $"Leave request {(request.Id == null ? "created" : "updated")} successfully." : message);
        return Result.Ok(string.IsNullOrEmpty(message) ? $"Leave request approved successfully." : message);
    }
}
#endregion