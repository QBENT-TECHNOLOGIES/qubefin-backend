using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;

namespace QubeFin.External.Application.Files;

// multipart/form-data: Folder, File
public class FileUploadForm
{
    public string? Folder { get; set; }
    public IFormFile? File { get; set; }
}

// multipart/form-data: Folder, Files (repeat the field for every file)
public class FilesUploadForm
{
    public string? Folder { get; set; }
    public IFormFileCollection? Files { get; set; }
}

public record DeleteFilesRequest(string? Folder, List<string>? Names);

// Folder is the folder under the storage root set in aws:root (for example "MemberKyc"); Name is the stored file name to give back to
// the get-link, download and delete calls. Url is a private link valid until UrlExpiresOn.
public record StoredFileResponse(
    string Folder,
    string Name,
    string FileName,
    long Size,
    string ContentType,
    string Url,
    DateTime UrlExpiresOn);

// One entry per file sent: either File (stored) or Error (this file was refused or failed; the others are not affected)
public record BulkUploadItem(string FileName, StoredFileResponse? File, string? Error);

public record BulkUploadResponse(int Uploaded, int Failed, List<BulkUploadItem> Items);

public record FileUrlResponse(string Url, DateTime ExpiresOn);

public record BulkDeleteResponse(List<string> Deleted, List<FileDeleteFailure> Failed);

public record FileDeleteFailure(string Name, string Error);

public static class FileRules
{
    public const long MaxFileSizeInBytes = 10 * 1024 * 1024; // 10 MB
    public const int MaxFilesPerUpload = 20;
    public const int MaxFilesPerDelete = 100;
    public const int DefaultLinkMinutes = 30;
    public const int MaxLinkMinutes = 24 * 60;

    public static readonly string[] AllowedContentTypes =
    [
        "image/jpeg", "image/jpg", "image/png", "image/webp", "image/gif",
        "application/pdf",
        "application/msword", "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-excel", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "text/csv", "text/plain"
    ];

    // A folder under the root: letters, digits, "_" and "-", one or more levels ("MemberKyc", "Hrms/Employee")
    private static readonly Regex FolderPattern = new("^[A-Za-z0-9_-]+(/[A-Za-z0-9_-]+)*$", RegexOptions.Compiled);

    public static bool IsValidFolder(string? folder) => !string.IsNullOrWhiteSpace(folder) && folder.Length <= 150 && FolderPattern.IsMatch(folder);

    // A stored file name: no path parts
    public static bool IsValidName(string? name) =>
        !string.IsNullOrWhiteSpace(name) && name.Length <= 255 && !name.Contains('/') && !name.Contains('\\') && !name.Contains("..");

    // The reason a file is refused, or null when it is fine
    public static string? CheckFile(IFormFile? file)
    {
        if (file is null || file.Length == 0) return "The file is empty.";
        if (file.Length > MaxFileSizeInBytes) return $"The file can be at most {MaxFileSizeInBytes / (1024 * 1024)} MB.";
        if (!AllowedContentTypes.Contains(file.ContentType, StringComparer.OrdinalIgnoreCase))
            return "This file type is not allowed (images, PDF, Word, Excel, CSV and text only).";
        return null;
    }
}
