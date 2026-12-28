using System.Globalization;
using System.Text.Json;
using Kredvanta.Data;
using Kredvanta.Models.Applications;
using Kredvanta.Models.Repayments;
using Kredvanta.Services.Repayments;
using Kredvanta.ViewModels.Borrower;
using Microsoft.EntityFrameworkCore;

namespace Kredvanta.Services.Payments;

public sealed record MpesaRepaymentStartResult(bool Succeeded, Guid? AttemptId = null, string? Error = null);
public sealed record MpesaRepaymentCallbackResult(bool Succeeded, string? Error = null);

public interface IMpesaRepaymentService
{
    Task<MpesaRepaymentStartResult> StartAsync(Guid loanId, string borrowerUserId, decimal amount,
        string phoneNumber, CancellationToken cancellationToken = default);
    Task<MpesaRepaymentStatusViewModel?> GetStatusAsync(Guid loanId, Guid attemptId, string borrowerUserId,
        CancellationToken cancellationToken = default);
    Task<MpesaRepaymentCallbackResult> ProcessCallbackAsync(StkCallbackEnvelope callback,
        CancellationToken cancellationToken = default);
}

public sealed class MpesaRepaymentService : IMpesaRepaymentService
{
    private static readonly TimeSpan PromptLifetime = TimeSpan.FromSeconds(90);
    private readonly ApplicationDbContext _db;
    private readonly IMpesaService _mpesa;
    private readonly IRepaymentService _repaymentService;
    private readonly TimeProvider _clock;
    private readonly ILogger<MpesaRepaymentService> _logger;

    public MpesaRepaymentService(ApplicationDbContext db, IMpesaService mpesa,
        IRepaymentService repaymentService, TimeProvider clock, ILogger<MpesaRepaymentService> logger)
    {
        _db = db;
        _mpesa = mpesa;
        _repaymentService = repaymentService;
        _clock = clock;
        _logger = logger;
    }

    public async Task<MpesaRepaymentStartResult> StartAsync(Guid loanId, string borrowerUserId,
        decimal amount, string phoneNumber, CancellationToken cancellationToken = default)
    {
        if (!_mpesa.IsStkConfigured)
            return new(false, Error: "Online M-Pesa repayments are not configured. Please try again later.");
        if (amount <= 0 || amount != decimal.Truncate(amount))
            return new(false, Error: "Enter a positive whole-number amount in KSh for M-Pesa.");

        var normalizedPhone = BusinessFundingService.NormalizeKenyanPhone(phoneNumber);
        if (normalizedPhone is null)
            return new(false, Error: "Enter a valid Kenyan M-Pesa number, such as 0712345678.");

        var loan = await _db.Loans.Include(item => item.Borrower)
            .FirstOrDefaultAsync(item => item.Id == loanId && item.Borrower.ApplicationUserId == borrowerUserId,
                cancellationToken);
        if (loan is null) return new(false, Error: "Loan not found.");
        if (loan.Status is not (Models.Enums.LendingEnums.LoanStatus.Active or Models.Enums.LendingEnums.LoanStatus.Overdue))
            return new(false, Error: "This loan cannot accept repayments at the moment.");
        if (amount > loan.OutstandingBalance)
            return new(false, Error: "The payment cannot be greater than the outstanding loan balance.");

        var hasPending = await _db.MpesaRepaymentAttempts.AnyAsync(attempt =>
            attempt.LoanId == loanId && attempt.BorrowerUserId == borrowerUserId &&
            attempt.Status == MpesaRepaymentAttemptStatus.Pending && attempt.StartedAt > _clock.GetUtcNow().UtcDateTime - PromptLifetime,
            cancellationToken);
        if (hasPending)
            return new(false, Error: "An M-Pesa repayment prompt is already awaiting a result for this loan.");

        var attempt = new MpesaRepaymentAttempt
        {
            LoanId = loanId,
            BorrowerUserId = borrowerUserId,
            Amount = amount,
            PhoneNumber = normalizedPhone,
            StartedAt = _clock.GetUtcNow().UtcDateTime,
            Status = MpesaRepaymentAttemptStatus.Pending
        };
        _db.MpesaRepaymentAttempts.Add(attempt);
        await _db.SaveChangesAsync(cancellationToken);

        try
        {
            var submission = await _mpesa.InitiateStkPushAsync(normalizedPhone, amount,
                attempt.Id.ToString("N")[..12], $"Loan repayment {loan.LoanNumber}", CancellationToken.None);
            attempt.CheckoutRequestId = submission.CheckoutRequestId;
            attempt.MerchantRequestId = submission.MerchantRequestId;
            if (!submission.Succeeded)
            {
                attempt.Status = MpesaRepaymentAttemptStatus.Failed;
                attempt.ResultDescription = submission.Error ?? "M-Pesa did not accept the payment request.";
                attempt.CompletedAt = _clock.GetUtcNow().UtcDateTime;
                await _db.SaveChangesAsync(CancellationToken.None);
                return new(false, attempt.Id, attempt.ResultDescription);
            }

            attempt.ResultDescription = "Check your phone to complete the M-Pesa payment.";
            await _db.SaveChangesAsync(CancellationToken.None);
            return new(true, attempt.Id);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or TaskCanceledException)
        {
            _logger.LogWarning(exception, "M-Pesa repayment prompt could not be initiated for loan {LoanId}.", loanId);
            attempt.Status = MpesaRepaymentAttemptStatus.Failed;
            attempt.ResultDescription = "M-Pesa could not be reached. Check your phone before starting another request.";
            attempt.CompletedAt = _clock.GetUtcNow().UtcDateTime;
            await _db.SaveChangesAsync(cancellationToken);
            return new(false, attempt.Id, attempt.ResultDescription);
        }
    }

    public async Task<MpesaRepaymentStatusViewModel?> GetStatusAsync(Guid loanId, Guid attemptId,
        string borrowerUserId, CancellationToken cancellationToken = default)
    {
        var attempt = await _db.MpesaRepaymentAttempts.FirstOrDefaultAsync(item =>
            item.Id == attemptId && item.LoanId == loanId && item.BorrowerUserId == borrowerUserId,
            cancellationToken);
        if (attempt is null) return null;

        if (attempt.Status == MpesaRepaymentAttemptStatus.Pending &&
            _clock.GetUtcNow().UtcDateTime - attempt.StartedAt >= PromptLifetime)
        {
            attempt.Status = MpesaRepaymentAttemptStatus.TimedOut;
            attempt.ResultDescription = "No response was received from M-Pesa. If you approved the prompt, check again shortly or contact support before retrying.";
            attempt.CompletedAt = _clock.GetUtcNow().UtcDateTime;
            await _db.SaveChangesAsync(cancellationToken);
        }

        return new MpesaRepaymentStatusViewModel
        {
            AttemptId = attempt.Id,
            Status = attempt.Status,
            Message = attempt.ResultDescription,
            ReceiptNumber = attempt.MpesaReceiptNumber
        };
    }

    public async Task<MpesaRepaymentCallbackResult> ProcessCallbackAsync(StkCallbackEnvelope callback,
        CancellationToken cancellationToken = default)
    {
        var result = callback.Body?.StkCallback;
        if (result is null || string.IsNullOrWhiteSpace(result.CheckoutRequestId) ||
            result.CheckoutRequestId.Length > 100 || result.ResultCode is null ||
            (result.MerchantRequestId?.Length ?? 0) > 100)
            return new(false, "Callback is missing a valid checkout ID or result code.");

        var attempt = await FindCallbackAttemptAsync(result.CheckoutRequestId, cancellationToken);
        if (attempt is null)
            return new(false, "No matching repayment request was found.");
        if (!string.IsNullOrWhiteSpace(attempt.MerchantRequestId) &&
            !string.Equals(attempt.MerchantRequestId, result.MerchantRequestId, StringComparison.Ordinal))
            return new(false, "The callback merchant request ID did not match.");
        if (attempt.Status == MpesaRepaymentAttemptStatus.Paid || attempt.Status == MpesaRepaymentAttemptStatus.Failed)
            return new(true);

        attempt.ResultCode = result.ResultCode;
        if (result.ResultCode != 0)
        {
            attempt.Status = result.ResultCode switch
            {
                1032 => MpesaRepaymentAttemptStatus.Failed,
                1037 => MpesaRepaymentAttemptStatus.TimedOut,
                _ => MpesaRepaymentAttemptStatus.Failed
            };
            attempt.ResultDescription = DescribeFailure(result.ResultCode.Value, result.ResultDescription);
            attempt.CompletedAt = _clock.GetUtcNow().UtcDateTime;
            await _db.SaveChangesAsync(cancellationToken);
            return new(true);
        }

        var metadata = result.CallbackMetadata?.Items ?? [];
        var amountText = FindMetadataValue(metadata, "Amount");
        var receipt = FindMetadataValue(metadata, "MpesaReceiptNumber");
        var phoneText = FindMetadataValue(metadata, "PhoneNumber");
        if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out var paidAmount) ||
            paidAmount != attempt.Amount || string.IsNullOrWhiteSpace(receipt) || receipt.Length > 30 ||
            BusinessFundingService.NormalizeKenyanPhone(phoneText) != attempt.PhoneNumber)
        {
            _logger.LogWarning("M-Pesa repayment callback validation failed for attempt {AttemptId}.", attempt.Id);
            return new(false, "The callback amount, receipt, or phone did not match the request.");
        }

        var repayment = new RecordPaymentRequest
        {
            LoanId = attempt.LoanId,
            Amount = attempt.Amount,
            Method = Models.Enums.LendingEnums.RepaymentMethod.Mpesa,
            Reference = receipt,
            ExternalTransactionId = attempt.CheckoutRequestId,
            PayerPhone = attempt.PhoneNumber,
            ReceivedAt = _clock.GetUtcNow().UtcDateTime,
            IdempotencyKey = attempt.CheckoutRequestId!
        };
        var recorded = await _repaymentService.RecordMpesaCallbackAsync(repayment, attempt.BorrowerUserId,
            cancellationToken);
        if (!recorded.Succeeded)
            return new(false, recorded.Error ?? "The repayment could not be recorded.");

        attempt.Status = MpesaRepaymentAttemptStatus.Paid;
        attempt.MpesaReceiptNumber = receipt;
        attempt.ResultDescription = "M-Pesa payment confirmed and applied to your loan.";
        attempt.CompletedAt = _clock.GetUtcNow().UtcDateTime;
        await _db.SaveChangesAsync(cancellationToken);
        return new(true);
    }

    private async Task<MpesaRepaymentAttempt?> FindCallbackAttemptAsync(string checkoutRequestId,
        CancellationToken cancellationToken)
    {
        for (var retry = 0; retry < 5; retry++)
        {
            var attempt = await _db.MpesaRepaymentAttempts.FirstOrDefaultAsync(item =>
                item.CheckoutRequestId == checkoutRequestId, cancellationToken);
            if (attempt is not null) return attempt;
            if (retry < 4) await Task.Delay(TimeSpan.FromMilliseconds(500), cancellationToken);
        }
        return null;
    }

    private static string DescribeFailure(int resultCode, string? description) => resultCode switch
    {
        1 => "M-Pesa reported insufficient funds. Please top up and start a new payment.",
        1032 => "The payment was cancelled on your phone. You can start a new payment when ready.",
        2001 => "M-Pesa could not verify the PIN. Confirm your PIN and try again.",
        1037 => "The M-Pesa prompt timed out without a response. You can try again.",
        _ => string.IsNullOrWhiteSpace(description)
            ? "M-Pesa did not complete the payment. Please try again or contact support."
            : description[..Math.Min(description.Length, 500)]
    };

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
}
