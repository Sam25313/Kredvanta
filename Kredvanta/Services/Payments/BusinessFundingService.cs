using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Kredvanta.Data;
using Kredvanta.Models.Applications;
using Kredvanta.ViewModels.Borrower;
using Microsoft.EntityFrameworkCore;

namespace Kredvanta.Services.Payments;

public sealed record BusinessFundingStartResult(bool Succeeded, Guid? ReportId = null, string? Error = null);
public sealed record BusinessFundingCallbackResult(bool Found, bool Applied, string? Error = null);

public interface IBusinessFundingService
{
    Task<BusinessFundingStartResult> CreateStatementPreviewAsync(FinancialStatementInput input, string userId,
        CancellationToken cancellationToken = default);
    Task<BusinessFundingStartResult> StartStatementPaymentAsync(Guid reportId, string userId,
        CancellationToken cancellationToken = default);
    Task<BusinessFundingCallbackResult> ProcessCallbackAsync(StkCallbackEnvelope callback,
        CancellationToken cancellationToken = default);
    Task<BusinessFundingReport?> FindOwnedAsync(Guid id, string userId, CancellationToken cancellationToken = default);
}

public sealed class BusinessFundingService : IBusinessFundingService
{
    private readonly ApplicationDbContext _db;
    private readonly IMpesaStkPushClient _stkPush;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BusinessFundingService> _logger;

    public BusinessFundingService(ApplicationDbContext db, IMpesaStkPushClient stkPush,
        IConfiguration configuration, ILogger<BusinessFundingService> logger)
    {
        _db = db;
        _stkPush = stkPush;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<BusinessFundingStartResult> CreateStatementPreviewAsync(FinancialStatementInput input,
        string userId, CancellationToken cancellationToken = default)
    {
        var phone = NormalizeKenyanPhone(input.MpesaPhoneNumber);
        if (phone is null)
            return new(false, Error: "Enter a valid Kenyan M-Pesa number, such as 0712345678.");
        if (string.IsNullOrWhiteSpace(input.BusinessName) || input.BusinessName.Trim().Length > 150)
            return new(false, Error: "Enter a valid business name.");
        if (!AreValidLines(input.Assets, true) || !AreValidLines(input.Liabilities, false) ||
            !AreValidLines(input.Income, true) || !AreValidLines(input.Expenses, false))
            return new(false, Error: "Add at least one asset and one income item. Each item needs a description and a non-negative amount; up to 50 entries are allowed in each section.");

        var fee = await BusinessFundingPricing.GetFeeAsync(_db, _configuration, cancellationToken);
        var report = new BusinessFundingReport
        {
            OwnerUserId = userId,
            BusinessName = input.BusinessName.Trim(),
            MpesaPhoneNumber = phone,
            OperatingReserveMonths = 3,
            FeeAmount = fee,
            PaymentStatus = BusinessFundingPaymentStatus.Draft,
            PaymentResult = "Preview ready. Review your figures, then pay to generate the final reports.",
            StatementAssetsJson = SerializeLines(input.Assets),
            StatementLiabilitiesJson = SerializeLines(input.Liabilities),
            StatementIncomeJson = SerializeLines(input.Income),
            StatementExpensesJson = SerializeLines(input.Expenses)
        };
        _db.BusinessFundingReports.Add(report);
        await _db.SaveChangesAsync(cancellationToken);
        return new(true, report.Id);
    }

    public async Task<BusinessFundingStartResult> StartStatementPaymentAsync(Guid reportId, string userId,
        CancellationToken cancellationToken = default)
    {
        var report = await _db.BusinessFundingReports.FirstOrDefaultAsync(item =>
            item.Id == reportId && item.OwnerUserId == userId, cancellationToken);
        if (report is null) return new(false, Error: "Financial statement preview not found.");
        if (!HasStatementData(report)) return new(false, report.Id, "This report does not contain financial statement data.");
        if (report.PaymentStatus == BusinessFundingPaymentStatus.Pending)
            return new(true, report.Id);
        if (report.PaymentStatus != BusinessFundingPaymentStatus.Draft)
            return new(false, report.Id, "This preview can no longer be paid. Create a new preview to try again.");
        if (!_stkPush.IsConfigured)
            return new(false, report.Id, _stkPush.ConfigurationError ??
                "M-Pesa STK Push is not configured. Please try again later.");

        report.PaymentStatus = BusinessFundingPaymentStatus.Pending;
        report.PaymentStartedAt = DateTime.UtcNow;
        report.PaymentResult = $"A KSh {report.FeeAmount:N2} payment prompt is being sent to your phone.";
        await _db.SaveChangesAsync(cancellationToken);

        var submission = await RequestPaymentSafelyAsync(report.MpesaPhoneNumber, report.Id,
            report.FeeAmount, cancellationToken);
        if (!submission.Succeeded)
        {
            report.PaymentStatus = BusinessFundingPaymentStatus.Failed;
            report.PaymentResult = submission.Error;
            await _db.SaveChangesAsync(cancellationToken);
            return new(false, report.Id, submission.Error);
        }

        report.CheckoutRequestId = submission.CheckoutRequestId;
        report.MerchantRequestId = submission.MerchantRequestId;
        report.PaymentResult = $"Approve the KSh {report.FeeAmount:N2} M-Pesa prompt on your phone.";
        await _db.SaveChangesAsync(cancellationToken);
        return new(true, report.Id);
    }

    public async Task<BusinessFundingCallbackResult> ProcessCallbackAsync(StkCallbackEnvelope callback,
        CancellationToken cancellationToken = default)
    {
        var result = callback.Body?.StkCallback;
        if (result is null || string.IsNullOrWhiteSpace(result.CheckoutRequestId) || result.ResultCode is null)
            return new(false, false, "Callback did not contain a checkout result.");

        var report = await _db.BusinessFundingReports.FirstOrDefaultAsync(
            item => item.CheckoutRequestId == result.CheckoutRequestId, cancellationToken);
        if (report is null)
            return new(false, false, "No financial statement payment matched the checkout request.");
        if (report.PaymentStatus != BusinessFundingPaymentStatus.Pending)
            return new(true, true);

        if (result.ResultCode != 0)
        {
            report.PaymentStatus = BusinessFundingPaymentStatus.Failed;
            report.PaymentResult = string.IsNullOrWhiteSpace(result.ResultDescription)
                ? "M-Pesa payment was not completed. You can start a new request."
                : result.ResultDescription;
            await _db.SaveChangesAsync(cancellationToken);
            return new(true, true);
        }

        var metadata = result.CallbackMetadata?.Items ?? [];
        var amount = FindMetadataValue(metadata, "Amount");
        var receipt = FindMetadataValue(metadata, "MpesaReceiptNumber");
        var phoneValue = FindMetadataValue(metadata, "PhoneNumber");
        if (!decimal.TryParse(amount, NumberStyles.Number, CultureInfo.InvariantCulture, out var paidAmount) ||
            paidAmount != report.FeeAmount || string.IsNullOrWhiteSpace(receipt) ||
            NormalizeKenyanPhone(phoneValue) != report.MpesaPhoneNumber)
        {
            _logger.LogError("M-Pesa callback verification failed for financial statement report {ReportId}.", report.Id);
            return new(true, false, "Payment callback did not match the expected amount, receipt, and phone number.");
        }

        report.PaymentStatus = BusinessFundingPaymentStatus.Paid;
        report.MpesaReceiptNumber = receipt;
        report.PaymentResult = "Payment confirmed. Your financial statements are ready to download.";
        report.PaidAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
        return new(true, true);
    }

    public Task<BusinessFundingReport?> FindOwnedAsync(Guid id, string userId,
        CancellationToken cancellationToken = default)
        => _db.BusinessFundingReports.AsNoTracking()
            .FirstOrDefaultAsync(report => report.Id == id && report.OwnerUserId == userId, cancellationToken);

    private async Task<StkPushSubmission> RequestPaymentSafelyAsync(string phone, Guid reportId, decimal fee,
        CancellationToken cancellationToken)
    {
        try
        {
            return await _stkPush.RequestPaymentAsync(phone, reportId.ToString("N")[..12], cancellationToken, fee);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or TaskCanceledException or InvalidOperationException)
        {
            _logger.LogWarning(exception, "M-Pesa report payment initiation failed for report {ReportId}.", reportId);
            return new(false, Error: "M-Pesa could not complete the payment request. Please try again later.");
        }
    }

    private static bool AreValidLines(IReadOnlyCollection<FinancialStatementLineInput>? lines, bool required)
        => lines is not null && lines.Count <= 50 && (!required || lines.Count > 0) &&
           lines.All(item => item is not null && !string.IsNullOrWhiteSpace(item.Description) &&
               item.Description.Trim().Length <= 120 && !item.Description.Any(char.IsControl) &&
               item.Amount >= 0 && item.Amount <= 9999999999999999.99m);

    private static string SerializeLines(IEnumerable<FinancialStatementLineInput> lines)
        => JsonSerializer.Serialize(lines.Select(item => new FinancialStatementLine(item.Description.Trim(), item.Amount)));

    public static bool HasStatementData(BusinessFundingReport report)
        => !string.IsNullOrWhiteSpace(report.StatementAssetsJson);

    public static IReadOnlyList<FinancialStatementLine> ReadLines(string? serialized)
    {
        if (string.IsNullOrWhiteSpace(serialized)) return [];
        try
        {
            return JsonSerializer.Deserialize<List<FinancialStatementLine>>(serialized)
                ?? throw new InvalidDataException("Stored financial statement entries are empty.");
        }
        catch (JsonException exception)
        {
            throw new InvalidDataException("Stored financial statement entries are invalid.", exception);
        }
    }

    private static string? FindMetadataValue(IEnumerable<StkCallbackMetadataItem> items, string key)
    {
        var item = items.FirstOrDefault(value => string.Equals(value.Name, key, StringComparison.OrdinalIgnoreCase));
        if (item?.Value is not { } value) return null;
        return value.ValueKind switch
        {
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number => value.ToString(),
            _ => null
        };
    }

    public static string? NormalizeKenyanPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return null;
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length == 10 && digits[0] == '0') digits = "254" + digits[1..];
        else if (digits.Length == 12 && digits.StartsWith("254", StringComparison.Ordinal)) { }
        else return null;
        return digits.Length == 12 && digits[3] is '1' or '7' ? digits : null;
    }
}

public sealed class StkCallbackEnvelope
{
    [JsonPropertyName("Body")]
    public StkCallbackBody? Body { get; set; }
}

public sealed class StkCallbackBody
{
    [JsonPropertyName("stkCallback")]
    public StkCallbackResult? StkCallback { get; set; }
}

public sealed class StkCallbackResult
{
    [JsonPropertyName("MerchantRequestID")]
    public string? MerchantRequestId { get; set; }
    [JsonPropertyName("CheckoutRequestID")]
    public string? CheckoutRequestId { get; set; }
    [JsonPropertyName("ResultCode")]
    public int? ResultCode { get; set; }
    [JsonPropertyName("ResultDesc")]
    public string? ResultDescription { get; set; }
    [JsonPropertyName("CallbackMetadata")]
    public StkCallbackMetadata? CallbackMetadata { get; set; }
}

public sealed class StkCallbackMetadata
{
    [JsonPropertyName("Item")]
    public List<StkCallbackMetadataItem>? Items { get; set; }
}

public sealed class StkCallbackMetadataItem
{
    [JsonPropertyName("Name")]
    public string? Name { get; set; }
    [JsonPropertyName("Value")]
    public JsonElement? Value { get; set; }
}
