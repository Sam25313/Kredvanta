namespace Kredvanta.Services.Disbursement;

public sealed class MpesaOptions
{
    public const string SectionName = "Mpesa";

    public string Environment { get; set; } = "Sandbox";
    public string ConsumerKey { get; set; } = string.Empty;
    public string ConsumerSecret { get; set; } = string.Empty;
    public string Shortcode { get; set; } = string.Empty;
    public string Passkey { get; set; } = string.Empty;
    public string CallbackBaseUrl { get; set; } = string.Empty;
    public string BusinessShortCode { get; set; } = string.Empty;
    public string InitiatorName { get; set; } = string.Empty;
    public string SecurityCredential { get; set; } = string.Empty;
    public string CommandId { get; set; } = "BusinessPayment";
    public string ResultUrl { get; set; } = string.Empty;
    public string TimeoutUrl { get; set; } = string.Empty;
    public string CallbackToken { get; set; } = string.Empty;
    public string StkPasskey { get; set; } = string.Empty;
    public string StkCallbackUrl { get; set; } = string.Empty;
    public string StkTransactionType { get; set; } = "CustomerPayBillOnline";

    public string EffectiveShortcode => string.IsNullOrWhiteSpace(Shortcode) ? BusinessShortCode : Shortcode;
    public string EffectivePasskey => string.IsNullOrWhiteSpace(Passkey) ? StkPasskey : Passkey;
    public string EffectiveBusinessFundingCallbackUrl =>
        string.IsNullOrWhiteSpace(StkCallbackUrl) && Uri.TryCreate(CallbackBaseUrl, UriKind.Absolute, out var callbackBase)
            ? new Uri(new Uri(callbackBase.AbsoluteUri.TrimEnd('/') + "/"), "integrations/mpesa/business-funding").AbsoluteUri
            : StkCallbackUrl;

    public bool HasStkCredentials =>
        !string.IsNullOrWhiteSpace(ConsumerKey) &&
        !string.IsNullOrWhiteSpace(ConsumerSecret) &&
        !string.IsNullOrWhiteSpace(EffectiveShortcode) &&
        !string.IsNullOrWhiteSpace(EffectivePasskey);

    public bool IsSupportedEnvironment =>
        string.Equals(Environment, "Sandbox", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(Environment, "Production", StringComparison.OrdinalIgnoreCase);

    public bool IsRepaymentStkConfigured =>
        HasStkCredentials && Uri.TryCreate(CallbackBaseUrl, UriKind.Absolute, out var callbackUri) &&
        callbackUri.Scheme == Uri.UriSchemeHttps && IsSupportedEnvironment;

    public bool IsBusinessFundingStkConfigured =>
        HasStkCredentials && IsHttpsUrl(EffectiveBusinessFundingCallbackUrl) &&
        CallbackToken is { Length: >= 32 } && IsSupportedEnvironment;

    public IReadOnlyList<string> GetBusinessFundingMissingSettings()
    {
        var missing = new List<string>();
        if (string.IsNullOrWhiteSpace(ConsumerKey)) missing.Add("Mpesa:ConsumerKey");
        if (string.IsNullOrWhiteSpace(ConsumerSecret)) missing.Add("Mpesa:ConsumerSecret");
        if (string.IsNullOrWhiteSpace(EffectiveShortcode)) missing.Add("Mpesa:Shortcode");
        if (string.IsNullOrWhiteSpace(EffectivePasskey)) missing.Add("Mpesa:Passkey");
        if (!IsSupportedEnvironment) missing.Add("Mpesa:Environment (Sandbox or Production)");
        if (!IsHttpsUrl(EffectiveBusinessFundingCallbackUrl))
            missing.Add("Mpesa:StkCallbackUrl or Mpesa:CallbackBaseUrl (public HTTPS URL)");
        if (CallbackToken is not { Length: >= 32 })
            missing.Add("Mpesa:CallbackToken (at least 32 characters)");
        return missing;
    }

    private static bool IsHttpsUrl(string? value)
        => Uri.TryCreate(value, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps;

    public bool IsStkConfigured => IsRepaymentStkConfigured || IsBusinessFundingStkConfigured;

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ConsumerKey) &&
        !string.IsNullOrWhiteSpace(ConsumerSecret) &&
        !string.IsNullOrWhiteSpace(BusinessShortCode) &&
        !string.IsNullOrWhiteSpace(InitiatorName) &&
        !string.IsNullOrWhiteSpace(SecurityCredential) &&
        !string.IsNullOrWhiteSpace(ResultUrl) &&
        !string.IsNullOrWhiteSpace(TimeoutUrl) &&
        CallbackToken is { Length: >= 32 };
}
