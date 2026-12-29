using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace QubeFin.External.Application.Equifax;

// What came back from Equifax. HttpStatus is null when no response was received (not configured, timeout, network).
public record EquifaxResponse(int? HttpStatus, string? Body, string Url, int DurationMs, string? Error)
{
    public bool IsSuccess => Error is null && HttpStatus is >= 200 and < 300;
}

public interface IEquifaxClient
{
    // Sends the cir360Report request (an object that is written as JSON).
    Task<EquifaxResponse> GetReportAsync(object request, CancellationToken cancellationToken = default);
}

// The only place that talks to Equifax. It gets an OAuth token (kept until just before it expires), adds it to the
// report call, and never logs credentials.
public class EquifaxClient(HttpClient httpClient, IOptions<EquifaxSettings> options) : IEquifaxClient
{
    private readonly EquifaxSettings _settings = options.Value;

    private static readonly SemaphoreSlim TokenLock = new(1, 1);
    private static string? _token;
    private static DateTime _tokenExpiresOn = DateTime.MinValue;

    public async Task<EquifaxResponse> GetReportAsync(object request, CancellationToken cancellationToken = default)
    {
        if (!_settings.IsConfigured)
            return new EquifaxResponse(null, null, "", 0, "Equifax is not configured (see the Equifax section of appsettings).");

        var url = _settings.ReportUrl!;
        var watch = Stopwatch.StartNew();
        try
        {
            var token = await GetTokenAsync(cancellationToken);
            if (token is null)
                return new EquifaxResponse(null, null, url, (int)watch.ElapsedMilliseconds, "Could not get an Equifax access token.");

            using var message = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json")
            };
            message.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var response = await httpClient.SendAsync(message, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized) _token = null;   // fetch a new token next time
            return new EquifaxResponse((int)response.StatusCode, text, url, (int)watch.ElapsedMilliseconds, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new EquifaxResponse(null, null, url, (int)watch.ElapsedMilliseconds, $"Could not reach Equifax: {ex.Message}");
        }
    }

    private async Task<string?> GetTokenAsync(CancellationToken cancellationToken)
    {
        if (_token is not null && DateTime.UtcNow < _tokenExpiresOn) return _token;

        await TokenLock.WaitAsync(cancellationToken);
        try
        {
            if (_token is not null && DateTime.UtcNow < _tokenExpiresOn) return _token;

            using var message = new HttpRequestMessage(HttpMethod.Post, _settings.TokenUrl)
            {
                Content = new FormUrlEncodedContent(new Dictionary<string, string>
                {
                    ["grant_type"] = "client_credentials",
                    ["scope"] = _settings.Scope!
                })
            };
            var basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{_settings.ClientId}:{_settings.ClientSecret}"));
            message.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);

            using var response = await httpClient.SendAsync(message, cancellationToken);
            if (!response.IsSuccessStatusCode) return null;

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            _token = doc.RootElement.GetProperty("access_token").GetString();
            var seconds = doc.RootElement.TryGetProperty("expires_in", out var e) && e.TryGetInt32(out var s) ? s : 300;
            _tokenExpiresOn = DateTime.UtcNow.AddSeconds(Math.Max(seconds - 60, 30));   // renew a minute early
            return _token;
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException)
        {
            return null;
        }
        finally
        {
            TokenLock.Release();
        }
    }
}
