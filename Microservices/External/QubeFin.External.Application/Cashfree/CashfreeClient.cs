using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;

namespace QubeFin.External.Application.Cashfree;

// What came back from Cashfree. HttpStatus is null when no response was received (not configured, timeout, network).
public record CashfreeResponse(int? HttpStatus, string? Body, string Url, int DurationMs, string? Error)
{
    public bool IsSuccess => HttpStatus is >= 200 and < 300;

    // Cashfree's own error text ({"message": "..."}), else the transport error
    public string? ErrorMessage
    {
        get
        {
            if (Error is not null) return Error;
            if (IsSuccess || string.IsNullOrWhiteSpace(Body)) return null;
            try
            {
                using var doc = JsonDocument.Parse(Body);
                if (doc.RootElement.ValueKind == JsonValueKind.Object && doc.RootElement.TryGetProperty("message", out var m))
                    return m.GetString();
            }
            catch (JsonException) { }
            return $"Cashfree returned HTTP {HttpStatus}.";
        }
    }
}

public interface ICashfreeClient
{
    Task<CashfreeResponse> SendAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken = default);
}

// The only place that talks to Cashfree. It adds the client id / secret headers and never logs them.
public class CashfreeClient(HttpClient httpClient, IOptions<CashfreeSettings> options) : ICashfreeClient
{
    private readonly CashfreeSettings _settings = options.Value;

    public async Task<CashfreeResponse> SendAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken = default)
    {
        if (!_settings.IsConfigured)
            return new CashfreeResponse(null, null, path, 0, "Cashfree is not configured (Cashfree:BaseUrl, ClientId, ClientSecret).");

        var url = $"{_settings.BaseUrl!.TrimEnd('/')}/{path.TrimStart('/')}";
        using var request = new HttpRequestMessage(method, url);
        request.Headers.Add("x-client-id", _settings.ClientId);
        request.Headers.Add("x-client-secret", _settings.ClientSecret);
        if (body is not null)
            request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

        var watch = Stopwatch.StartNew();
        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            var text = await response.Content.ReadAsStringAsync(cancellationToken);
            return new CashfreeResponse((int)response.StatusCode, text, url, (int)watch.ElapsedMilliseconds, null);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return new CashfreeResponse(null, null, url, (int)watch.ElapsedMilliseconds, $"Could not reach Cashfree: {ex.Message}");
        }
    }
}
