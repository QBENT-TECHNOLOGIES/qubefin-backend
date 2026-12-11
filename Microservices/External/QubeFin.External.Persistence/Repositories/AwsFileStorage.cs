using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace QubeFin.External.Persistence.Repositories;

public record DeleteFailure(string Name, string Error);

public record DeleteManyResult(List<string> Deleted, List<DeleteFailure> Failed);

// The file stream is disposed by whoever reads it (the endpoint hands it to Results.File).
public record DownloadedFile(Stream Content, string ContentType, string FileName, long Length);

// The one place that talks to AWS S3 for files (upload, link, download, delete). Settings, as in the other services:
// aws:awsAccessKeyId, aws:awsSecretAccessKey, aws:region, aws:bucket and aws:root (the root folder of every file in the
// bucket, for example WeGrow; "WeGrow" when it is not set). In Production a key is root/folder/name (root/name for a file
// directly under the root). In any other environment the environment name goes after the root, so test files never mix
// with live ones: root/development/folder/name (root/development/name). Folder is the folder below that
// (for example "MemberKyc").
public interface IAwsFileStorage
{
    // Files are private: open them through a short-lived link. Returns the name the file was stored under.
    Task<string> UploadAsync(Stream stream, string fileName, string folder, CancellationToken cancellationToken = default);
    Task<string> GetUrlAsync(string folder, string name, TimeSpan? validFor = null);
    Task DeleteAsync(string folder, string name, CancellationToken cancellationToken = default);
    Task<DeleteManyResult> DeleteManyAsync(string folder, IEnumerable<string> names, CancellationToken cancellationToken = default);
    // null when the file does not exist
    Task<DownloadedFile?> DownloadAsync(string folder, string name, CancellationToken cancellationToken = default);
}

public class AwsFileStorage(IConfiguration configuration, IHostEnvironment environment) : IAwsFileStorage
{
    // aws:DevRoot (for example "Development"): a folder after the root so test files never mix with live ones. Leave it out in Production.
    private string DevRoot => string.IsNullOrWhiteSpace(configuration["aws:rootFolder"]) ? string.Empty : configuration["aws:rootFolder"]!;
    private static readonly TimeSpan DefaultLinkLifetime = TimeSpan.FromMinutes(30);

    public async Task<string> UploadAsync(Stream stream, string fileName, string folder, CancellationToken cancellationToken = default)
    {
        var storedName = $"{DateTime.Now.Ticks}_{fileName}";
        using var client = CreateClient();
        var uploadRequest = new TransferUtilityUploadRequest
        {
            InputStream = stream,
            Key = BuildKey(folder, storedName),
            BucketName = Bucket
        };
        await new TransferUtility(client).UploadAsync(uploadRequest, cancellationToken);
        return storedName;
    }

    // A link that works for validFor (30 minutes when not given).
    public Task<string> GetUrlAsync(string folder, string name, TimeSpan? validFor = null)
    {
        using var client = CreateClient();
        var request = new GetPreSignedUrlRequest
        {
            BucketName = Bucket,
            Key = BuildKey(folder, name),
            Expires = DateTime.UtcNow.Add(validFor ?? DefaultLinkLifetime)
        };
        return Task.FromResult(client.GetPreSignedURL(request));
    }

    public async Task DeleteAsync(string folder, string name, CancellationToken cancellationToken = default)
    {
        using var client = CreateClient();
        await client.DeleteObjectAsync(Bucket, BuildKey(folder, name), cancellationToken);
    }

    public async Task<DeleteManyResult> DeleteManyAsync(string folder, IEnumerable<string> names, CancellationToken cancellationToken = default)
    {
        var deleted = new List<string>();
        var failed = new List<DeleteFailure>();
        using var client = CreateClient();

        // S3 deletes up to 1000 files in one request
        foreach (var batch in names.Distinct().Chunk(1000))
        {
            var request = new DeleteObjectsRequest
            {
                BucketName = Bucket,
                Objects = batch.Select(n => new KeyVersion { Key = BuildKey(folder, n) }).ToList(),
                Quiet = false
            };
            try
            {
                var response = await client.DeleteObjectsAsync(request, cancellationToken);
                deleted.AddRange(response.DeletedObjects.Select(d => NameOf(d.Key)));
            }
            catch (DeleteObjectsException ex)
            {
                deleted.AddRange(ex.Response.DeletedObjects.Select(d => NameOf(d.Key)));
                failed.AddRange(ex.Response.DeleteErrors.Select(e => new DeleteFailure(NameOf(e.Key), e.Message)));
            }
        }
        return new DeleteManyResult(deleted, failed);
    }

    public async Task<DownloadedFile?> DownloadAsync(string folder, string name, CancellationToken cancellationToken = default)
    {
        using var client = CreateClient();
        try
        {
            var response = await client.GetObjectAsync(Bucket, BuildKey(folder, name), cancellationToken);
            var displayName = name.Contains('_') ? name[(name.IndexOf('_') + 1)..] : name;
            return new DownloadedFile(response.ResponseStream, response.Headers.ContentType ?? "application/octet-stream", displayName, response.ContentLength);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    private string Bucket => configuration["aws:bucket"] ?? throw new InvalidOperationException("The file storage is not configured (aws:bucket).");
    private string Region => configuration["aws:region"] ?? throw new InvalidOperationException("The file storage is not configured (aws:region).");

    private AmazonS3Client CreateClient() =>
        new(configuration["aws:awsAccessKeyId"], configuration["aws:awsSecretAccessKey"], RegionEndpoint.GetBySystemName(Region));

    // aws:root, without slashes
    //private string Root => (configuration["aws:root"] ?? "WeGrow").Trim('/');

    private string BuildKey(string folder, string name)
    {

        // Production: root/folder/name. Otherwise: root/<environment, lower case>/folder/name
        var stage = DevRoot;
        //var parts = new[] { Root, stage, folder?.Trim('/'), name }.Where(p => !string.IsNullOrWhiteSpace(p));
        var parts = new[] { stage, folder?.Trim('/'), name }.Where(p => !string.IsNullOrWhiteSpace(p));
        return string.Join('/', parts);
    }

    private static string NameOf(string key) => key[(key.LastIndexOf('/') + 1)..];
}
