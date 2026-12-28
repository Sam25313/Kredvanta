using System.Globalization;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kredvanta.Services.Disbursement;
using Microsoft.Extensions.Options;

namespace Kredvanta.Services.Payments;

public sealed record StkPushSubmission(bool Succeeded, string? CheckoutRequestId = null,
    string? MerchantRequestId = null, string? Error = null);

public interface IMpesaService
{
    bool IsStkConfigured { get; }
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default);
    Task<StkPushSubmission> InitiateStkPushAsync(string phoneNumber, decimal amount,
        string accountReference, string transactionDescription, CancellationToken cancellationToken = default);
}

public interface IMpesaStkPushClient
{
    bool IsConfigured { get; }
    string? ConfigurationError { get; }
    Task<StkPushSubmission> RequestPaymentAsync(string phoneNumber, string accountReference,
        CancellationToken cancellationToken, decimal amount = 50m);
}

public sealed class MpesaStkPushClient : IMpesaStkPushClient, IMpesaService
{
    private const decimal WorksheetFee = 50m;
    private static readonly TimeSpan TokenRefreshBuffer = TimeSpan.FromMinutes(1);
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly MpesaOptions _options;
    private readonly ILogger<MpesaStkPushClient> _logger;
    private readonly TimeProvider _clock;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);
    private string? _cachedAccessToken;
    private DateTimeOffset _accessTokenExpiresAt;

    public MpesaStkPushClient(IHttpClientFactory httpClientFactory, IOptions<MpesaOptions> options,
        ILogger<MpesaStkPushClient> logger, TimeProvider clock)
    {
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _logger = logger;
        _clock = clock;
    }

    public bool IsConfigured => _options.IsBusinessFundingStkConfigured;
    public string? ConfigurationError => IsConfigured
        ? null
        : "M-Pesa STK Push is not configured. Set: " + string.Join(", ", _options.GetBusinessFundingMissingSettings()) + ".";
    public bool IsStkConfigured => _options.IsRepaymentStkConfigured;

    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        if (!_options.HasStkCredentials)
            throw new InvalidOperationException("M-Pesa STK credentials are not configured.");

        await _tokenLock.WaitAsync(cancellationToken);
        try
        {
            if (!string.IsNullOrWhiteSpace(_cachedAccessToken) && _clock.GetUtcNow() < _accessTokenExpiresAt)
                return _cachedAccessToken;

            var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes(
                $"{_options.ConsumerKey}:{_options.ConsumerSecret}"));
            using var request = new HttpRequestMessage(HttpMethod.Get,
                $"{ApiBaseUrl}/oauth/v1/generate?grant_type=client_credentials");
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
            using var response = await _httpClientFactory.CreateClient("Daraja").SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("M-Pesa access-token request failed with status {StatusCode}.", (int)response.StatusCode);
                throw new HttpRequestException($"M-Pesa access-token request failed with HTTP {(int)response.StatusCode}.");
            }

            var token = await response.Content.ReadFromJsonAsync<AccessTokenResponse>(cancellationToken: cancellationToken);
            if (string.IsNullOrWhiteSpace(token?.AccessToken))
                throw new InvalidOperationException("M-Pesa returned an invalid access-token response.");

            var lifetimeSeconds = int.TryParse(token.ExpiresIn, NumberStyles.Integer,
                CultureInfo.InvariantCulture, out var seconds) ? seconds : 3600;
            _cachedAccessToken = token.AccessToken;
            _accessTokenExpiresAt = _clock.GetUtcNow() +
                TimeSpan.FromSeconds(Math.Max(1, lifetimeSeconds - (int)TokenRefreshBuffer.TotalSeconds));
            return _cachedAccessToken;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    public Task<StkPushSubmission> InitiateStkPushAsync(string phoneNumber, decimal amount,
        string accountReference, string transactionDescription, CancellationToken cancellationToken = default)
    {
        if (!IsStkConfigured)
            return Task.FromResult(new StkPushSubmission(false,
                Error: "Online M-Pesa repayments are not configured. Please try again later."));

        var callbackUrl = BuildRepaymentCallbackUrl(_options.CallbackBaseUrl);
        return callbackUrl is null
            ? Task.FromResult(new StkPushSubmission(false, Error: "The M-Pesa callback URL is invalid."))
            : SendStkPushAsync(phoneNumber, amount, accountReference, transactionDescription, callbackUrl, cancellationToken);
    }

    public Task<StkPushSubmission> RequestPaymentAsync(string phoneNumber,
        string accountReference, CancellationToken cancellationToken, decimal amount = WorksheetFee)
    {
        if (!IsConfigured)
            return Task.FromResult(new StkPushSubmission(false,
                Error: "M-Pesa STK Push is not configured. Please contact support."));

        var callbackUrl = WithCallbackToken(_options.EffectiveBusinessFundingCallbackUrl);
        return callbackUrl is null
            ? Task.FromResult(new StkPushSubmission(false, Error: "The M-Pesa callback URL is invalid. Configure a public HTTPS URL."))
            : SendStkPushAsync(phoneNumber, amount, accountReference,
                "Financial statement report", callbackUrl, cancellationToken);
    }

    private async Task<StkPushSubmission> SendStkPushAsync(string phoneNumber, decimal amount,
        string accountReference, string transactionDescription, string callbackUrl,
        CancellationToken cancellationToken)
    {
        var normalizedPhone = BusinessFundingService.NormalizeKenyanPhone(phoneNumber);
        if (normalizedPhone is null)
            return new(false, Error: "Enter a valid Kenyan M-Pesa phone number.");
        if (amount <= 0 || amount != decimal.Truncate(amount) || amount > int.MaxValue)
            return new(false, Error: "M-Pesa requires a positive whole-number KSh amount.");

        var timestamp = _clock.GetUtcNow().ToOffset(TimeSpan.FromHours(3))
            .ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        var shortcode = _options.EffectiveShortcode;
        var password = Convert.ToBase64String(Encoding.UTF8.GetBytes(
            shortcode + _options.EffectivePasskey + timestamp));

        try
        {
            var accessToken = await GetAccessTokenAsync(cancellationToken);
            using var request = new HttpRequestMessage(HttpMethod.Post,
                $"{ApiBaseUrl}/mpesa/stkpush/v1/processrequest");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            request.Content = JsonContent.Create(new
            {
                BusinessShortCode = shortcode,
                Password = password,
                Timestamp = timestamp,
                TransactionType = _options.StkTransactionType,
                Amount = decimal.ToInt32(amount),
                PartyA = normalizedPhone,
                PartyB = shortcode,
                PhoneNumber = normalizedPhone,
                CallBackURL = callbackUrl,
                AccountReference = accountReference,
                TransactionDesc = transactionDescription
            });

            using var response = await _httpClientFactory.CreateClient("Daraja").SendAsync(request, cancellationToken);
            var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonSerializer.Deserialize<StkResponse>(responseBody);
            if (!response.IsSuccessStatusCode || result is null || result.ResponseCode != "0" ||
                string.IsNullOrWhiteSpace(result.CheckoutRequestId) ||
                string.IsNullOrWhiteSpace(result.MerchantRequestId))
            {
                _logger.LogWarning(
                    "M-Pesa STK request failed. AccountReference={AccountReference}, HTTP={HttpStatusCode}, " +
                    "ResponseCode={ResponseCode}, ResponseDescription={ResponseDescription}, " +
                    "ErrorCode={ErrorCode}, ErrorMessage={ErrorMessage}, CustomerMessage={CustomerMessage}, RequestId={RequestId}.",
                    SafeLogValue(accountReference, 100), (int)response.StatusCode,
                    SafeLogValue(result?.ResponseCode, 100), SafeLogValue(result?.ResponseDescription, 500),
                    SafeLogValue(result?.ErrorCode, 100), SafeLogValue(result?.ErrorMessage, 500),
                    SafeLogValue(result?.CustomerMessage, 500), SafeLogValue(result?.RequestId, 100));
                return new(false, Error: result?.CustomerMessage ??
                    "M-Pesa did not accept the payment request. Please check the number and try again.");
            }

            return new(true, result.CheckoutRequestId, result.MerchantRequestId);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning("M-Pesa STK request timed out for account reference {AccountReference}.", accountReference);
            return new(false, Error: "M-Pesa did not respond in time. Check your phone before trying again.");
        }
        catch (HttpRequestException exception)
        {
            _logger.LogError(exception, "Could not reach M-Pesa for account reference {AccountReference}.", accountReference);
            return new(false, Error: "Could not reach M-Pesa. Please try again later.");
        }
        catch (JsonException exception)
        {
            _logger.LogError(exception, "M-Pesa returned an invalid STK response for account reference {AccountReference}.", accountReference);
            return new(false, Error: "M-Pesa returned an invalid response. Please try again later.");
        }
        catch (InvalidOperationException exception)
        {
            _logger.LogError(exception, "M-Pesa returned an unusable STK response for account reference {AccountReference}.", accountReference);
            return new(false, Error: "M-Pesa returned an invalid response. Please try again later.");
        }
    }

    private string ApiBaseUrl => string.Equals(_options.Environment, "Sandbox", StringComparison.OrdinalIgnoreCase)
        ? "https://sandbox.safaricom.co.ke"
        : "https://api.safaricom.co.ke";

    private static string? BuildRepaymentCallbackUrl(string callbackBaseUrl)
    {
        if (!Uri.TryCreate(callbackBaseUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            return null;
        var builder = new UriBuilder(uri);
        builder.Path = $"{builder.Path.TrimEnd('/')}/mpesa/callback";
        return builder.Uri.AbsoluteUri;
    }

    private static string? SafeLogValue(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        var safeValue = new string(value.Where(character => !char.IsControl(character)).ToArray());
        return safeValue.Length <= maxLength ? safeValue : safeValue[..maxLength];
    }

    private string? WithCallbackToken(string callbackUrl)
    {
        if (!Uri.TryCreate(callbackUrl, UriKind.Absolute, out var uri) || uri.Scheme != Uri.UriSchemeHttps)
            return null;
        var builder = new UriBuilder(uri);
        var query = builder.Query.TrimStart('?');
        var token = $"token={Uri.EscapeDataString(_options.CallbackToken)}";
        builder.Query = string.IsNullOrEmpty(query) ? token : $"{query}&{token}";
        return builder.Uri.AbsoluteUri;
    }

    private sealed class AccessTokenResponse
    {
        [JsonPropertyName("access_token")]
        public string? AccessToken { get; set; }
        [JsonPropertyName("expires_in")]
        public string? ExpiresIn { get; set; }
    }

    private sealed class StkResponse
    {
        [JsonPropertyName("ResponseCode")]
        public string? ResponseCode { get; set; }
        [JsonPropertyName("ResponseDescription")]
        public string? ResponseDescription { get; set; }
        [JsonPropertyName("CheckoutRequestID")]
        public string? CheckoutRequestId { get; set; }
        [JsonPropertyName("MerchantRequestID")]
        public string? MerchantRequestId { get; set; }
        [JsonPropertyName("CustomerMessage")]
        public string? CustomerMessage { get; set; }
        [JsonPropertyName("errorCode")]
        public string? ErrorCode { get; set; }
        [JsonPropertyName("errorMessage")]
        public string? ErrorMessage { get; set; }
        [JsonPropertyName("requestId")]
        public string? RequestId { get; set; }
    }
}
