using System.Net.Http.Headers;
using System.Xml;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using QubeFin.Persistence;

namespace QubeFin.External.Application.Sms;

public interface ISmsService
{
    // Sends the OTP message to an Indian mobile number. Returns false when the provider did not accept it.
    Task<bool> SendOtpAsync(string mobile, string otp, CancellationToken cancellationToken = default);
}

// Eservice2 SMS gateway. Appsettings "Sms": BaseUrl, SenderId, optional SkipCertValidation. The bearer token is the one stored in
// [Global].[Tbl_SmsProviderToken] (the newest row); it is shared with another live system, so it is only read here, never changed.
public class SmsService(HttpClient httpClient, QubeFinDataContext context, IConfiguration configuration, ILogger<SmsService> logger) : ISmsService
{
    // DLT template: must match the approved template EXACTLY. Only {0} (the OTP) changes.
    private const string OtpTemplate = "Dear Customer, Your Secret Code to verify the mobile number is {0}.-WEGROW FSPL";

    private const string XmlHeader =
        "<?xml version=\"1.0\" encoding=\"ISO-8859-1\"?><!DOCTYPE MESSAGE SYSTEM \"http://127.0.0.1:80/psms/dtd/messagev12.dtd\">";

    public async Task<bool> SendOtpAsync(string mobile, string otp, CancellationToken cancellationToken = default)
    {
        var baseUrl = configuration["Sms:BaseUrl"];
        var senderId = configuration["Sms:SenderId"];
        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(senderId))
        {
            logger.LogError("SMS is not configured: set Sms:BaseUrl and Sms:SenderId.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(otp) || !otp.All(char.IsDigit))
        {
            logger.LogError("SMS: OTP is empty or not numeric.");
            return false;
        }

        // The gateway needs the country code: 91XXXXXXXXXX (12 digits).
        var to = NormalizeIndianMobile(mobile);
        if (to is null)
        {
            logger.LogError("SMS: the mobile number is not a valid Indian mobile number.");
            return false;
        }
        var last4 = to[^4..];

        var token = await context.TblSmsProviderTokens.AsNoTracking()
            .OrderByDescending(t => t.UpdatedOn)
            .Select(t => t.Token)
            .FirstOrDefaultAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(token))
        {
            logger.LogError("SMS: no token in [Global].[Tbl_SmsProviderToken].");
            return false;
        }

        var text = string.Format(OtpTemplate, otp);
        // XElement escapes " & < > inside attribute values.
        var message = new XElement("MESSAGE", new XAttribute("VER", "1.2"),
            new XElement("USER"),
            new XElement("SMS",
                new XAttribute("UDH", "0"), new XAttribute("CODING", "1"), new XAttribute("TEXT", text),
                new XAttribute("PROPERTY", "0"), new XAttribute("ID", "1"),
                new XElement("ADDRESS", new XAttribute("FROM", senderId), new XAttribute("TO", to),
                    new XAttribute("SEQ", "1"), new XAttribute("TAG", ""))));
        var xml = XmlHeader + message.ToString(SaveOptions.DisableFormatting);

        // "action" is sent once, as a form field (same as the tested Postman request).
        using var request = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/psms/servlet/psms.Eservice2")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string> { ["data"] = xml, ["action"] = "send" })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogError("SMS to ******{Last4} failed: HTTP {Status}. {Hint}", last4, (int)response.StatusCode,
                    response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                        ? "Token expired or replaced - update [Global].[Tbl_SmsProviderToken]."
                        : Truncate(body));
                return false;
            }

            var (accepted, guid, errorCode, errorText) = ParseAck(body);
            if (accepted)
            {
                logger.LogInformation("SMS to ******{Last4} accepted. Provider GUID {Guid}", last4, guid);
                return true;
            }

            logger.LogError("SMS to ******{Last4} rejected. Code {Code} ({Reason}). GUID {Guid}",
                last4, errorCode, errorText, guid);
            return false;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw; // caller cancelled - let it propagate
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogError(ex, "SMS to ******{Last4} could not reach the provider (network error or timeout).", last4);
            return false;
        }
    }

    // Accepts 9876543210, 09876543210, 919876543210, +91 98765-43210. Returns 919876543210, or null if invalid.
    private static string? NormalizeIndianMobile(string? mobile)
    {
        if (string.IsNullOrWhiteSpace(mobile)) return null;
        var d = new string(mobile.Where(char.IsDigit).ToArray());

        if (d.Length == 11 && d[0] == '0') d = d[1..];
        else if (d.Length == 12 && d.StartsWith("91")) d = d[2..];

        return d.Length == 10 && d[0] is >= '6' and <= '9' ? "91" + d : null;
    }

    // Success: <MESSAGEACK><GUID GUID=".." SUBMITDATE=".." ID="1"/></MESSAGEACK>
    // Error:   <MESSAGEACK><GUID GUID=".."><ERROR SEQ="1" CODE="28682"/></GUID></MESSAGEACK>
    // Fatal:   <MESSAGEACK><Err Code="65535" Desc=".."/></MESSAGEACK>   (65535 also comes when the token is missing/invalid)
    private static (bool Accepted, string? Guid, string? Code, string Reason) ParseAck(string body)
    {
        XElement? root;
        try { root = XDocument.Parse(body).Root; }
        catch (XmlException) { return (false, null, "BAD_RESPONSE", Truncate(body)); }

        var fatal = root?.Element("Err");
        if (fatal is not null)
        {
            var code = (string?)fatal.Attribute("Code");
            return (false, null, code, code == "65535"
                ? "Invalid XML or token not accepted"
                : (string?)fatal.Attribute("Desc") ?? "Unknown");
        }

        var guidEl = root?.Element("GUID");
        if (guidEl is null) return (false, null, "BAD_RESPONSE", Truncate(body));

        var guid = (string?)guidEl.Attribute("GUID");
        var err = guidEl.Element("ERROR");
        if (err is null) return (true, guid, null, "OK");

        var errCode = (string?)err.Attribute("CODE");
        return (false, guid, errCode, Describe(errCode));
    }

    private static string Describe(string? code) => code switch
    {
        "28673" => "Destination number not numeric",
        "28674" => "Destination number empty",
        "28675" => "Sender address empty",
        "28676" => "Template mismatch",
        "28679" => "SMS text is empty",
        "28680" => "Invalid sender ID",
        "28681" => "Invalid / duplicate message",
        "28682" => "Invalid mobile number",
        "28702" => "Invalid DLT parameters",
        "52992" => "Authentication failed",
        "57089" => "Contract expired",
        "57090" => "SMS credits expired",
        "57091" => "User disabled",
        "65280" => "Provider temporarily unavailable",
        _ => "Provider error"
    };

    private static string Truncate(string? s, int max = 500) =>
        s is null ? "" : s.Length <= max ? s : s[..max];
}