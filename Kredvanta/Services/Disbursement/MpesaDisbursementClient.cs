using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace Kredvanta.Services.Disbursement;

public sealed record MpesaSubmissionResult(
    bool Succeeded,
    string? ConversationId = null,
    string? OriginatorConversationId = null,
    string? Error = null,
    bool IsAmbiguous = false);

public sealed class MpesaCallbackEnvelope
{
    [JsonPropertyName("Result")]
    public MpesaCallbackResult? Result { get; set; }
}

public sealed class MpesaCallbackResult
{
    [JsonPropertyName("ResultCode")]
    public int? ResultCode { get; set; }

    [JsonPropertyName("ResultDesc")]
    public string? ResultDescription { get; set; }

    [JsonPropertyName("OriginatorConversationID")]
    public string? OriginatorConversationId { get; set; }

    [JsonPropertyName("ConversationID")]
    public string? ConversationId { get; set; }

    [JsonPropertyName("TransactionID")]
    public string? TransactionId { get; set; }

    [JsonPropertyName("ResultParameters")]
    public MpesaResultParameters? ResultParameters { get; set; }
}

public sealed class MpesaResultParameters
{
    [JsonPropertyName("ResultParameter")]
    public List<MpesaResultParameter>? Parameters { get; set; }
}

public sealed class MpesaResultParameter
{
    [JsonPropertyName("Key")]
    public string? Key { get; set; }

    [JsonPropertyName("Value")]
    public JsonElement Value { get; set; }
}

public sealed record MpesaCallbackProcessResult(bool Found, bool Applied, string? Error = null);

public interface IMpesaDisbursementClient
{
    bool IsConfigured { get; }
    Task<MpesaSubmissionResult> SubmitAsync(
        string originatorConversationId,
        string phoneNumber,
        decimal amount,
        CancellationToken cancellationToken);
}

public sealed class MpesaDisbursementClient : IMpesaDisbursementClient
{
    private readonly HttpClient _httpClient;
    private readonly MpesaOptions _options;
    private readonly ILogger<MpesaDisbursementClient> _logger;

    public MpesaDisbursementClient(
        HttpClient httpClient,
        IOptions<MpesaOptions> options,
        ILogger<MpesaDisbursementClient> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _logger = logger;
    }

    public bool IsConfigured => _options.IsConfigured;

    public async Task<MpesaSubmissionResult> SubmitAsync(
        string originatorConversationId,
        string phoneNumber,
        decimal amount,
        CancellationToken cancellationToken)
    {
        if (!IsConfigured)
            return new(false, Error: "M-Pesa B2C is not configured. Contact an administrator.");

        if (!string.Equals(_options.Environment, "Sandbox", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(_options.Environment, "Production", StringComparison.OrdinalIgnoreCase))
        {
            return new(false, Error: "The configured M-Pesa environment is invalid.");
        }

        if (amount != decimal.Truncate(amount) || amount > int.MaxValue)
            return new(false, Error: "M-Pesa B2C payouts must be whole KES amounts.");

        var resultUrl = WithCallbackToken(_options.ResultUrl);
        var timeoutUrl = WithCallbackToken(_options.TimeoutUrl);
        if (resultUrl is null || timeoutUrl is null)
            return new(false, Error: "M-Pesa callback URLs must be absolute HTTPS URLs.");

        var baseUrl = string.Equals(_options.Environment, "Production", StringComparison.OrdinalIgnoreCase)
            ? "https://api.safaricom.co.ke"
            : "https://sandbox.safaricom.co.ke";

        try
        {
            var token = await GetAccessTokenAsync(baseUrl, cancellationToken);
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{baseUrl}/mpesa/b2c/v1/paymentrequest");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            request.Content = JsonContent.Create(new
            {
                InitiatorName = _options.InitiatorName,
                SecurityCredential = _options.SecurityCredential,
                CommandID = _options.CommandId,
                Amount = decimal.ToInt32(amount),
                PartyA = _options.BusinessShortCode,
                PartyB = phoneNumber,
                Remarks = "Approved loan disbursement",
                QueueTimeOutURL = timeoutUrl,
                ResultURL = resultUrl,
                Occasion = "Loan payout"
            });

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "M-Pesa B2C submission failed with HTTP status {StatusCode}.",
                    (int)response.StatusCode);
                return new(false, Error: "M-Pesa did not accept the payout request. Check the payout status before retrying.", IsAmbiguous: true);
            }

            var result = JsonSerializer.Deserialize<B2cSubmissionResponse>(body);
            if (result is null || string.IsNullOrWhiteSpace(result.ResponseCode))
            {
                _logger.LogError("M-Pesa B2C response did not include a response code.");
                return new(false, Error: "M-Pesa returned an incomplete response. Check the payout status before retrying.", IsAmbiguous: true);
            }
            if (result.ResponseCode != "0")
            {
                _logger.LogWarning(
                    "M-Pesa B2C submission was rejected. Provider response code: {ResponseCode}.",
                    result.ResponseCode);
                return new(false, Error: "M-Pesa rejected the payout request. You can retry after confirming the rejection.");
            }

            if (string.IsNullOrWhiteSpace(result.ConversationId) ||
                string.IsNullOrWhiteSpace(result.OriginatorConversationId))
            {
                _logger.LogError(
                    "M-Pesa accepted payout {OriginatorConversationId} but omitted callback identifiers.",
                    originatorConversationId);
                return new(false, Error: "M-Pesa accepted the request but its tracking identifiers were missing. Contact an administrator before retrying.", IsAmbiguous: true);
            }

            return new(true, result.ConversationId, result.OriginatorConversationId);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogError("M-Pesa B2C submission timed out for payout {OriginatorConversationId}.",
                originatorConversationId);
            return new(false, Error: "M-Pesa did not respond in time. The payout may still be processing; check its status before retrying.", IsAmbiguous: true);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Could not reach M-Pesa for payout {OriginatorConversationId}.",
                originatorConversationId);
            return new(false, Error: "Could not reach M-Pesa. Check the payout status before retrying.", IsAmbiguous: true);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "M-Pesa returned an invalid response for payout {OriginatorConversationId}.",
                originatorConversationId);
            return new(false, Error: "M-Pesa returned an invalid response. Check the payout status before retrying.", IsAmbiguous: true);
        }
    }

    private string? WithCallbackToken(string callbackUrl)
    {
        if (!Uri.TryCreate(callbackUrl, UriKind.Absolute, out var uri) ||
            uri.Scheme != Uri.UriSchemeHttps)
            return null;

        var builder = new UriBuilder(uri);
        var existingQuery = builder.Query.TrimStart('?');
        var tokenQuery = $"token={Uri.EscapeDataString(_options.CallbackToken)}";
        builder.Query = string.IsNullOrEmpty(existingQuery)
            ? tokenQuery
            : $"{existingQuery}&{tokenQuery}";
        return builder.Uri.AbsoluteUri;
    }

    private async Task<string> GetAccessTokenAsync(string baseUrl, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"{baseUrl}/oauth/v1/generate?grant_type=client_credentials");
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_options.ConsumerKey}:{_options.ConsumerSecret}"));
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning(
                "M-Pesa access-token request failed with HTTP status {StatusCode}.",
                (int)response.StatusCode);
            throw new HttpRequestException("M-Pesa access-token request failed.");
        }

        var token = await response.Content.ReadFromJsonAsync<AccessTokenResponse>(
            cancellationToken: cancellationToken);
        if (string.IsNullOrWhiteSpace(token?.AccessToken))
            throw new JsonException("M-Pesa access-token response did not contain a token.");

        return token.AccessToken;
    }

    private sealed class AccessTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
    }

    private sealed class B2cSubmissionResponse
    {
        [JsonPropertyName("ResponseCode")]
        public string? ResponseCode { get; set; }

        [JsonPropertyName("ConversationID")]
        public string? ConversationId { get; set; }

        [JsonPropertyName("OriginatorConversationID")]
        public string? OriginatorConversationId { get; set; }
    }
}
