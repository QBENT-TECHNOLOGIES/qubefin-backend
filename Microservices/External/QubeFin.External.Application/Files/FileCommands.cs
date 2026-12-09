using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.External.Persistence.Repositories;

namespace QubeFin.External.Application.Files;

#region --- UPLOAD (single) ---
public record UploadFileCommand(Guid UserId, FileUploadForm Form) : IRequest<Result<StoredFileResponse>>;

public class UploadFileCommandValidator : AbstractValidator<UploadFileCommand>
{
    public UploadFileCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Form.Folder).Must(FileRules.IsValidFolder)
            .WithMessage("Folder is required (letters, digits, '_' and '-', with '/' between levels).");
        RuleFor(v => v.Form.File).NotNull().WithMessage("File is required.")
            .DependentRules(() => RuleFor(v => v.Form.File).Must(f => FileRules.CheckFile(f) is null)
                .WithMessage(v => FileRules.CheckFile(v.Form.File)));
    }
}

internal sealed class UploadFileCommandHandler(IAwsFileStorage storage) : IRequestHandler<UploadFileCommand, Result<StoredFileResponse>>
{
    public async Task<Result<StoredFileResponse>> Handle(UploadFileCommand command, CancellationToken cancellationToken) =>
        Result.Ok(await FileUploads.StoreAsync(storage, command.Form.File!, command.Form.Folder!, cancellationToken));
}
#endregion

#region --- UPLOAD (bulk) ---
public record UploadFilesCommand(Guid UserId, FilesUploadForm Form) : IRequest<Result<BulkUploadResponse>>;

public class UploadFilesCommandValidator : AbstractValidator<UploadFilesCommand>
{
    public UploadFilesCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Form.Folder).Must(FileRules.IsValidFolder)
            .WithMessage("Folder is required (letters, digits, '_' and '-', with '/' between levels).");
        RuleFor(v => v.Form.Files).Must(f => f is { Count: > 0 }).WithMessage("At least one file is required.")
            .Must(f => f is null || f.Count <= FileRules.MaxFilesPerUpload)
            .WithMessage($"At most {FileRules.MaxFilesPerUpload} files can be uploaded at a time.");
    }
}

// Each file is checked and stored on its own: one refused or failed file does not stop the others.
internal sealed class UploadFilesCommandHandler(IAwsFileStorage storage) : IRequestHandler<UploadFilesCommand, Result<BulkUploadResponse>>
{
    public async Task<Result<BulkUploadResponse>> Handle(UploadFilesCommand command, CancellationToken cancellationToken)
    {
        var items = new List<BulkUploadItem>();
        foreach (var file in command.Form.Files!)
        {
            var problem = FileRules.CheckFile(file);
            if (problem is not null)
            {
                items.Add(new BulkUploadItem(file.FileName, null, problem));
                continue;
            }
            try
            {
                items.Add(new BulkUploadItem(file.FileName,
                    await FileUploads.StoreAsync(storage, file, command.Form.Folder!, cancellationToken), null));
            }
            catch (Exception ex) when (ex is Amazon.S3.AmazonS3Exception or InvalidOperationException)
            {
                items.Add(new BulkUploadItem(file.FileName, null, $"Could not store the file: {ex.Message}"));
            }
        }
        return Result.Ok(new BulkUploadResponse(items.Count(i => i.File is not null), items.Count(i => i.File is null), items));
    }
}

internal static class FileUploads
{
    public static async Task<StoredFileResponse> StoreAsync(IAwsFileStorage storage, Microsoft.AspNetCore.Http.IFormFile file, string folder, CancellationToken cancellationToken)
    {
        await using var stream = file.OpenReadStream();
        var cleanFolder = folder.Trim('/');
        var fileName = Path.GetFileName(file.FileName);
        var name = await storage.UploadAsync(stream, fileName, cleanFolder, cancellationToken);
        var lifetime = TimeSpan.FromMinutes(FileRules.DefaultLinkMinutes);
        var url = await storage.GetUrlAsync(cleanFolder, name, lifetime);
        return new StoredFileResponse(cleanFolder, name, fileName, file.Length, file.ContentType, url, DateTime.UtcNow.Add(lifetime));
    }
}
#endregion

#region --- GET LINK ---
public record GetFileUrlQuery(Guid UserId, string? Folder, string? Name, int? Minutes) : IRequest<Result<FileUrlResponse>>;

public class GetFileUrlQueryValidator : AbstractValidator<GetFileUrlQuery>
{
    public GetFileUrlQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Folder).Must(FileRules.IsValidFolder).WithMessage("Folder is not valid.");
        RuleFor(v => v.Name).Must(FileRules.IsValidName).WithMessage("File name is not valid.");
        RuleFor(v => v.Minutes).InclusiveBetween(1, FileRules.MaxLinkMinutes)
            .WithMessage($"Minutes must be between 1 and {FileRules.MaxLinkMinutes}.").When(v => v.Minutes.HasValue);
    }
}

internal sealed class GetFileUrlQueryHandler(IAwsFileStorage storage) : IRequestHandler<GetFileUrlQuery, Result<FileUrlResponse>>
{
    public async Task<Result<FileUrlResponse>> Handle(GetFileUrlQuery query, CancellationToken cancellationToken)
    {
        var lifetime = TimeSpan.FromMinutes(query.Minutes ?? FileRules.DefaultLinkMinutes);
        var url = await storage.GetUrlAsync(query.Folder!.Trim('/'), query.Name!, lifetime);
        return Result.Ok(new FileUrlResponse(url, DateTime.UtcNow.Add(lifetime)));
    }
}
#endregion

#region --- DELETE (single) ---
public record DeleteFileCommand(Guid UserId, string? Folder, string? Name) : IRequest<Result<string>>;

public class DeleteFileCommandValidator : AbstractValidator<DeleteFileCommand>
{
    public DeleteFileCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Folder).Must(FileRules.IsValidFolder).WithMessage("Folder is not valid.");
        RuleFor(v => v.Name).Must(FileRules.IsValidName).WithMessage("File name is not valid.");
    }
}

internal sealed class DeleteFileCommandHandler(IAwsFileStorage storage) : IRequestHandler<DeleteFileCommand, Result<string>>
{
    public async Task<Result<string>> Handle(DeleteFileCommand command, CancellationToken cancellationToken)
    {
        await storage.DeleteAsync(command.Folder!.Trim('/'), command.Name!, cancellationToken);
        return Result.Ok("File deleted.");
    }
}
#endregion

#region --- DELETE (bulk) ---
public record DeleteFilesCommand(Guid UserId, DeleteFilesRequest Request) : IRequest<Result<BulkDeleteResponse>>;

public class DeleteFilesCommandValidator : AbstractValidator<DeleteFilesCommand>
{
    public DeleteFilesCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request.Folder).Must(FileRules.IsValidFolder).WithMessage("Folder is not valid.");
        RuleFor(v => v.Request.Names).Must(n => n is { Count: > 0 }).WithMessage("At least one file name is required.")
            .Must(n => n is null || n.Count <= FileRules.MaxFilesPerDelete)
            .WithMessage($"At most {FileRules.MaxFilesPerDelete} files can be deleted at a time.")
            .Must(n => n is null || n.All(FileRules.IsValidName)).WithMessage("A file name is not valid.");
    }
}

internal sealed class DeleteFilesCommandHandler(IAwsFileStorage storage) : IRequestHandler<DeleteFilesCommand, Result<BulkDeleteResponse>>
{
    public async Task<Result<BulkDeleteResponse>> Handle(DeleteFilesCommand command, CancellationToken cancellationToken)
    {
        var result = await storage.DeleteManyAsync(command.Request.Folder!.Trim('/'), command.Request.Names!, cancellationToken);
        return Result.Ok(new BulkDeleteResponse(result.Deleted, result.Failed.Select(f => new FileDeleteFailure(f.Name, f.Error)).ToList()));
    }
}
#endregion

#region --- DOWNLOAD ---
public record DownloadFileQuery(Guid UserId, string? Folder, string? Name) : IRequest<Result<DownloadedFile>>;

public class DownloadFileQueryValidator : AbstractValidator<DownloadFileQuery>
{
    public DownloadFileQueryValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Folder).Must(FileRules.IsValidFolder).WithMessage("Folder is not valid.");
        RuleFor(v => v.Name).Must(FileRules.IsValidName).WithMessage("File name is not valid.");
    }
}

internal sealed class DownloadFileQueryHandler(IAwsFileStorage storage) : IRequestHandler<DownloadFileQuery, Result<DownloadedFile>>
{
    public async Task<Result<DownloadedFile>> Handle(DownloadFileQuery query, CancellationToken cancellationToken)
    {
        var file = await storage.DownloadAsync(query.Folder!.Trim('/'), query.Name!, cancellationToken);
        if (file is null) return new RecordNotFoundError("File not found");
        return Result.Ok(file);
    }
}
#endregion
