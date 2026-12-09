using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.External.Application.Files;
using System.Security.Claims;

namespace QubeFin.External.Api.Endpoints;

// File storage (AWS S3) for web, mobile and the other services. Every file is kept under the storage root (aws:root in appsettings); "folder" is the
// folder below it (for example MemberKyc). Files are private: open them with the get-link call.
public class FileEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("files/upload", async ([FromForm] FileUploadForm form, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new UploadFileCommand(userId, form), cancellationToken);
            return result.ToHttpResult();
        })
        .DisableAntiforgery()
        .WithSummary("Upload one file")
        .WithDescription("multipart/form-data with Folder and File. At most 10 MB; images, PDF, Word, Excel, CSV and text. Returns the stored name (keep it to get the link or delete the file) and a link valid for 30 minutes.")
        .WithTags("Files")
        .RequireAuthorization();

        app.MapPost("files/upload-bulk", async ([FromForm] FilesUploadForm form, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new UploadFilesCommand(userId, form), cancellationToken);
            return result.ToHttpResult();
        })
        .DisableAntiforgery()
        .WithSummary("Upload several files")
        .WithDescription("multipart/form-data with Folder, Files (repeat the field for every file, at most 20). Every file is checked on its own: items has one entry per file, with either the stored file or the reason it was refused.")
        .WithTags("Files")
        .RequireAuthorization();

        app.MapGet("files/url", async (string? folder, string? name, int? minutes, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new GetFileUrlQuery(userId, folder, name, minutes), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get a link to a file")
        .WithDescription("A short-lived link to open a private file. minutes is optional (default 30, at most 1440).")
        .WithTags("Files")
        .RequireAuthorization();

        app.MapGet("files/download", async (string? folder, string? name, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new DownloadFileQuery(userId, folder, name), cancellationToken);
            if (result.IsFailed) return result.ToHttpResult();
            var file = result.Value;
            return Results.File(file.Content, file.ContentType, file.FileName);
        })
        .WithSummary("Download a file")
        .WithDescription("Streams the file itself. Returns 404 when the file does not exist.")
        .WithTags("Files")
        .RequireAuthorization();

        app.MapDelete("files", async (string? folder, string? name, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new DeleteFileCommand(userId, folder, name), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Delete one file")
        .WithDescription("Deletes the stored file (folder and the stored name). Deleting a file that is already gone is not an error.")
        .WithTags("Files")
        .RequireAuthorization();

        app.MapPost("files/delete-bulk", async (DeleteFilesRequest request, ClaimsPrincipal principal, ISender sender, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new DeleteFilesCommand(userId, request), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Delete several files")
        .WithDescription("Deletes up to 100 stored files of one folder in one call. deleted lists the names removed, failed the ones that could not be.")
        .WithTags("Files")
        .RequireAuthorization();
    }
}
