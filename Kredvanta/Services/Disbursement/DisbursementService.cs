using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Kredvanta.Authorization;
using Kredvanta.Data;
using Kredvanta.Models.Loans;
using Kredvanta.Models.Repayments;
using Kredvanta.Services.Audit;
using Kredvanta.Services.Contracts;
using Kredvanta.Services.Credit;
using Kredvanta.Services.Workflow;
using Microsoft.EntityFrameworkCore;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Services.Disbursement;

public class DisburseRequest
{
    public Guid ApplicationId { get; set; }

    public DisbursementMethod Method { get; set; }

    [StringLength(100)]
    public string Reference { get; set; } = "";

    [Required, StringLength(100)]
    public string RecipientAccount { get; set; } = "";

    [Range(typeof(decimal), "0.01", "9999999999999999.99")]
    public decimal AmountPaid { get; set; }

    [Required, StringLength(64, MinimumLength = 32)]
    public string IdempotencyKey { get; set; } = "";
}

public record DisburseResult(bool Succeeded, string? Error = null, string? Message = null)
{
    public static DisburseResult Fail(string e) => new(false, e);
    public static DisburseResult Ok(string m) => new(true, null, m);
}

public interface IDisbursementService
{
    Task<DisburseResult> DisburseAsync(DisburseRequest r, string financeUserId, CancellationToken ct = default);
    Task<MpesaCallbackProcessResult> ProcessMpesaResultAsync(MpesaCallbackResult result, CancellationToken ct = default);
}

public class DisbursementService : IDisbursementService
{
    private readonly ApplicationDbContext _db;
    private readonly IApplicationWorkflowService _workflow;
    private readonly IAuditService _audit;
    private readonly IMpesaDisbursementClient _mpesa;
    private readonly ILogger<DisbursementService> _logger;
    private readonly IUserRoleReader _roles;

    public DisbursementService(
        ApplicationDbContext db,
        IApplicationWorkflowService workflow,
        IAuditService audit,
        IMpesaDisbursementClient mpesa,
        ILogger<DisbursementService> logger,
        IUserRoleReader roles)
    {
        _db = db;
        _workflow = workflow;
        _audit = audit;
        _mpesa = mpesa;
        _logger = logger;
        _roles = roles;
    }

    public async Task<DisburseResult> DisburseAsync(DisburseRequest r, string financeUserId,
        CancellationToken ct = default)
    {
        var roles = await _roles.GetRolesAsync(financeUserId, ct);
        if (roles is null || (!roles.Contains(AppRoles.DisbursementOfficer) && !roles.Contains(AppRoles.Administrator)))
            return DisburseResult.Fail("Only a Disbursement Officer or Administrator can initiate a payout.");

        var idempotencyKey = r.IdempotencyKey?.Trim();
        if (string.IsNullOrWhiteSpace(idempotencyKey) || idempotencyKey.Length is < 32 or > 64)
            return DisburseResult.Fail("Reload the page and try again.");
        if (!Enum.IsDefined(r.Method))
            return DisburseResult.Fail("Select a valid disbursement method.");
        if (r.AmountPaid <= 0)
            return DisburseResult.Fail("The amount paid must be greater than zero.");
        if (r.Method == DisbursementMethod.Mpesa && !_mpesa.IsConfigured)
            return DisburseResult.Fail("M-Pesa B2C is not configured. Contact an administrator.");

        var priorRequest = await FindPriorRequestAsync(idempotencyKey, r.ApplicationId, financeUserId, ct);
        if (priorRequest is not null) return priorRequest;

        var app = await _db.LoanApplications.Include(a => a.Borrower)
            .FirstOrDefaultAsync(a => a.Id == r.ApplicationId, ct);
        if (app is null) return DisburseResult.Fail("Application not found.");
        if (app.Status != LoanApplicationStatus.ReadyForDisbursement)
            return DisburseResult.Fail("This application is not ready for disbursement.");
        if (app.Borrower.ApplicationUserId == financeUserId)
            return DisburseResult.Fail("You cannot disburse your own loan.");

        var existingLoan = await _db.Loans.FirstOrDefaultAsync(l => l.LoanApplicationId == app.Id, ct);
        var retryingMpesa = false;
        if (existingLoan is not null)
        {
            var latestDisbursement = await _db.LoanDisbursements
                .Where(d => d.LoanId == existingLoan.Id)
                .OrderByDescending(d => d.CreatedAt)
                .FirstOrDefaultAsync(ct);
            retryingMpesa = r.Method == DisbursementMethod.Mpesa &&
                            existingLoan.Status == LoanStatus.PendingDisbursement &&
                            latestDisbursement?.Method == DisbursementMethod.Mpesa &&
                            latestDisbursement.Status == DisbursementStatus.Failed;
            if (retryingMpesa)
                _db.Entry(existingLoan).Property(loan => loan.Status).IsModified = true;
            if (!retryingMpesa)
                return DisburseResult.Fail("A loan or payout request already exists for this application.");
        }

        var offer = await _db.LoanOffers.Where(o => o.LoanApplicationId == app.Id && o.Status == OfferStatus.Accepted)
            .OrderByDescending(o => o.Version).FirstOrDefaultAsync(ct);
        if (offer is null) return DisburseResult.Fail("There is no accepted offer.");

        var agreement = await _db.LoanAgreements
            .FirstOrDefaultAsync(a => a.LoanOfferId == offer.Id && a.Status == AgreementStatus.Signed, ct);
        if (agreement is null) return DisburseResult.Fail("The agreement has not been signed.");
        if (OfferService.Hash(agreement.Text) != agreement.Sha256Hash)
            return DisburseResult.Fail("The agreement failed its integrity check. Do not pay out.");
        if (!await _db.AgreementSignatures.AnyAsync(s =>
                s.LoanAgreementId == agreement.Id && s.AgreementHash == agreement.Sha256Hash, ct))
            return DisburseResult.Fail("The agreement signature could not be verified. Do not pay out.");

        var expected = offer.Principal - offer.ProcessingFee;
        if (r.AmountPaid != expected)
            return DisburseResult.Fail($"The amount must be exactly {offer.CurrencyCode} {expected:N2} " +
                                       "(approved principal minus the processing fee).");
        if (r.Method == DisbursementMethod.Mpesa &&
            (!string.Equals(offer.CurrencyCode, "KES", StringComparison.OrdinalIgnoreCase) ||
             expected != decimal.Truncate(expected)))
            return DisburseResult.Fail("M-Pesa disbursements require a whole-number amount in KES.");

        var reference = r.Reference?.Trim() ?? "";
        if (reference.Length > 100)
            return DisburseResult.Fail("The transaction reference cannot exceed 100 characters.");
        if (r.Method is not (DisbursementMethod.Cash or DisbursementMethod.Mpesa) && reference.Length == 0)
            return DisburseResult.Fail("Enter the provider's transaction reference.");
        if (reference.Length > 0 && await _db.LoanDisbursements.AnyAsync(d => d.TransactionReference == reference, ct))
            return DisburseResult.Fail("This transaction reference has already been recorded.");
        var recipientAccount = r.Method == DisbursementMethod.Mpesa
            ? NormalizeKenyanMobile(app.Borrower.PhoneNumber)
            : r.RecipientAccount?.Trim();
        if (string.IsNullOrWhiteSpace(recipientAccount))
            return DisburseResult.Fail(r.Method == DisbursementMethod.Mpesa
                ? "The borrower's registered phone number is not a valid Kenyan M-Pesa number. Update it before disbursing."
                : "Enter where the money was sent.");
        if (recipientAccount.Length > 100)
            return DisburseResult.Fail("The recipient details cannot exceed 100 characters.");

        List<ScheduleLine>? schedule;
        try
        {
            schedule = JsonSerializer.Deserialize<List<ScheduleLine>>(offer.ScheduleJson);
        }
        catch (JsonException)
        {
            return DisburseResult.Fail("The offer schedule is invalid. Do not pay out.");
        }

        if (schedule is null || schedule.Count != offer.TermPeriods || schedule.Any(line => line is null) ||
            schedule.Where((line, index) => line.Number != index + 1 || line.Principal < 0 || line.Interest < 0 ||
                                           line.Total != line.Principal + line.Interest).Any() ||
            schedule.Sum(line => line.Principal) != offer.Principal ||
            schedule.Sum(line => line.Interest) != offer.TotalInterest ||
            schedule.Sum(line => line.Total) != offer.TotalRepayable)
            return DisburseResult.Fail("The offer schedule is inconsistent. Do not pay out.");

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var loan = existingLoan ?? new Loan
        {
            LoanNumber = $"LN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            LoanApplicationId = app.Id,
            BorrowerId = app.BorrowerId,
            LoanOfferId = offer.Id,
            ProductNameSnapshot = offer.ProductNameSnapshot,
            ProductCodeSnapshot = offer.ProductCodeSnapshot,
            PrincipalAmount = offer.Principal,
            InterestRate = offer.InterestRate,
            InterestRateBasis = offer.InterestRateBasis,
            InterestMethod = offer.InterestMethod,
            RepaymentFrequency = offer.RepaymentFrequency,
            NumberOfInstallments = offer.TermPeriods,
            StartDate = r.Method == DisbursementMethod.Mpesa ? null : today,
            TotalInterest = offer.TotalInterest,
            ProcessingFee = offer.ProcessingFee,
            TotalRepayable = offer.TotalRepayable,
            OutstandingBalance = offer.TotalRepayable,
            CurrencyCode = offer.CurrencyCode,
            Status = r.Method == DisbursementMethod.Mpesa
                ? LoanStatus.PendingDisbursement
                : LoanStatus.Active,
            DisbursementDate = r.Method == DisbursementMethod.Mpesa ? null : today,
            MaturityDate = offer.MaturityDate
        };
        if (existingLoan is null)
            _db.Loans.Add(loan);

        if (!retryingMpesa)
        {
            foreach (var l in schedule)
                _db.RepaymentSchedules.Add(new RepaymentSchedule
            {
                LoanId = loan.Id,
                InstallmentNumber = l.Number,
                DueDate = l.DueDate,
                PrincipalDue = l.Principal,
                InterestDue = l.Interest,
                FeesDue = 0m,
                TotalDue = l.Total,
                AmountPaid = 0m,
                Status = ScheduleStatus.Pending
            });
        }

        var disbursement = new LoanDisbursement
        {
            LoanId = loan.Id,
            Amount = r.AmountPaid,
            Method = r.Method,
            TransactionReference = reference.Length == 0 ? null : reference,
            RecipientAccount = recipientAccount,
            IdempotencyKey = idempotencyKey,
            ProcessedByUserId = financeUserId,
            Status = r.Method == DisbursementMethod.Mpesa
                ? DisbursementStatus.Pending
                : DisbursementStatus.Successful,
            DisbursedAt = r.Method == DisbursementMethod.Mpesa ? null : DateTime.UtcNow
        };
        _db.LoanDisbursements.Add(disbursement);

        _audit.Record(r.Method == DisbursementMethod.Mpesa ? "MpesaPayoutInitiated" : "LoanDisbursed",
            nameof(Loan), loan.Id.ToString(), null, new
            {
                ApplicationId = app.Id,
                loan.LoanNumber,
                PreviousLoanStatus = existingLoan?.Status.ToString(),
                NewLoanStatus = loan.Status.ToString(),
                PreviousPayoutStatus = retryingMpesa ? DisbursementStatus.Failed.ToString() : null,
                NewPayoutStatus = disbursement.Status.ToString(),
                r.Method,
                Amount = r.AmountPaid,
                Reference = reference,
                Principal = offer.Principal,
                Fee = offer.ProcessingFee,
                Offer = $"v{offer.Version}"
            });

        if (r.Method == DisbursementMethod.Mpesa)
        {
            await using var pendingTransaction = await _db.Database.BeginTransactionAsync(ct);
            try
            {
                await _db.SaveChangesAsync(ct);
                await pendingTransaction.CommitAsync(ct);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                await pendingTransaction.RollbackAsync(ct);
                Discard();
                _logger.LogInformation(ex, "A concurrent M-Pesa retry already claimed application {ApplicationId}.", app.Id);
                return DisburseResult.Fail("Another payout attempt is already being processed. No M-Pesa request was sent.");
            }
            catch (DbUpdateException ex)
            {
                await pendingTransaction.RollbackAsync(ct);
                Discard();
                _logger.LogError(ex, "Could not persist pending M-Pesa payout for application {ApplicationId}.", app.Id);
                return DisburseResult.Fail("The payout request could not be saved. No M-Pesa request was sent.");
            }

            var submission = await _mpesa.SubmitAsync(idempotencyKey, recipientAccount, r.AmountPaid, ct);
            if (submission.Succeeded)
            {
                disbursement.MpesaConversationId = submission.ConversationId;
                disbursement.MpesaOriginatorConversationId = submission.OriginatorConversationId;
                disbursement.Notes = "M-Pesa accepted the payout request; awaiting the result callback.";
                await _db.SaveChangesAsync(ct);
                return DisburseResult.Ok("M-Pesa accepted the payout request. The loan will activate after Safaricom confirms the transfer.");
            }

            if (!submission.IsAmbiguous)
            {
                disbursement.Status = DisbursementStatus.Failed;
                disbursement.Notes = submission.Error;
                await _db.SaveChangesAsync(ct);
            }
            else
            {
                disbursement.Notes = "M-Pesa submission outcome is uncertain. Check the provider status before retrying.";
                await _db.SaveChangesAsync(ct);
            }

            return DisburseResult.Fail(submission.Error ?? "M-Pesa could not confirm the payout request.");
        }

        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            // Saves the loan, schedule, disbursement and audit row together with the status change.
            var t = await _workflow.TransitionAsync(app.Id, LoanApplicationStatus.Disbursed, financeUserId,
                $"Disbursed as {loan.LoanNumber}.", ct);
            if (!t.Succeeded)
            {
                await tx.RollbackAsync(ct);
                Discard();
                return DisburseResult.Fail(t.Error ?? "The disbursement could not be recorded.");
            }
            await tx.CommitAsync(ct);
        }
        catch (DbUpdateException)
        {
            await tx.RollbackAsync(ct);
            Discard();
            return DisburseResult.Fail(
                "This payout conflicts with one already recorded. Check the list before trying again.");
        }

        return DisburseResult.Ok($"Loan {loan.LoanNumber} created and recorded as disbursed.");
    }

    public async Task<MpesaCallbackProcessResult> ProcessMpesaResultAsync(
        MpesaCallbackResult result,
        CancellationToken ct = default)
    {
        var originatorConversationId = result.OriginatorConversationId?.Trim();
        if (string.IsNullOrWhiteSpace(originatorConversationId) ||
            originatorConversationId.Length > 100 || result.ResultCode is null)
            return new(false, false, "The callback is missing a valid correlation ID or result code.");

        var disbursement = await _db.LoanDisbursements
            .Include(d => d.Loan)
            .FirstOrDefaultAsync(d => d.MpesaOriginatorConversationId == originatorConversationId, ct);
        if (disbursement is null)
        {
            _logger.LogWarning("M-Pesa result callback had no matching payout for {OriginatorConversationId}.",
                originatorConversationId);
            return new(false, false, "No matching payout was found.");
        }

        var transactionId = GetTransactionId(result);
        if (disbursement.Status != DisbursementStatus.Pending)
        {
            var duplicateSuccess = disbursement.Status == DisbursementStatus.Successful &&
                                   result.ResultCode == 0 &&
                                   disbursement.TransactionReference == transactionId;
            var duplicateFailure = disbursement.Status == DisbursementStatus.Failed &&
                                   result.ResultCode != 0 &&
                                   disbursement.MpesaResultCode == result.ResultCode;
            var duplicate = duplicateSuccess || duplicateFailure;
            return new(true, duplicate, duplicate ? null : "The payout has already been finalized.");
        }

        if (string.IsNullOrWhiteSpace(disbursement.MpesaConversationId) ||
            string.IsNullOrWhiteSpace(result.ConversationId) ||
            result.ConversationId.Length > 100 ||
            !string.Equals(disbursement.MpesaConversationId, result.ConversationId, StringComparison.Ordinal))
            return new(true, false, "The callback conversation identifier did not match the payout.");

        disbursement.MpesaResultCode = result.ResultCode;
        if (result.ResultCode != 0)
        {
            disbursement.Status = DisbursementStatus.Failed;
            disbursement.Notes = TrimNote(result.ResultDescription ?? "M-Pesa reported that the payout failed.");
            _audit.Record("MpesaPayoutFailed", nameof(LoanDisbursement), disbursement.Id.ToString(),
                disbursement.Notes, new
                {
                    ApplicationId = disbursement.Loan.LoanApplicationId,
                    PreviousStatus = DisbursementStatus.Pending.ToString(),
                    NewStatus = disbursement.Status.ToString(),
                    result.ResultCode,
                    disbursement.MpesaOriginatorConversationId
                });
            await _db.SaveChangesAsync(ct);
            _logger.LogWarning(
                "M-Pesa payout {OriginatorConversationId} failed with result code {ResultCode}.",
                originatorConversationId, result.ResultCode);
            return new(true, true);
        }

        if (string.IsNullOrWhiteSpace(transactionId) || transactionId.Length > 100)
            return new(true, false, "The successful callback did not contain a valid transaction ID.");
        if (await _db.LoanDisbursements.AnyAsync(d =>
                d.TransactionReference == transactionId && d.Id != disbursement.Id, ct))
            return new(true, false, "The M-Pesa transaction ID is already recorded against another payout.");

        await using var transaction = await _db.Database.BeginTransactionAsync(ct);
        var previousPayoutStatus = disbursement.Status;
        var previousLoanStatus = disbursement.Loan.Status;
        disbursement.Status = DisbursementStatus.Successful;
        disbursement.TransactionReference = transactionId;
        disbursement.DisbursedAt = DateTime.UtcNow;
        disbursement.Notes = "M-Pesa confirmed the payout.";
        disbursement.Loan.Status = LoanStatus.Active;
        disbursement.Loan.DisbursementDate = DateOnly.FromDateTime(DateTime.UtcNow);
        disbursement.Loan.StartDate = DateOnly.FromDateTime(DateTime.UtcNow);
        _audit.Record("MpesaPayoutConfirmed", nameof(LoanDisbursement), disbursement.Id.ToString(),
            null, new
            {
                ApplicationId = disbursement.Loan.LoanApplicationId,
                PreviousPayoutStatus = previousPayoutStatus.ToString(),
                NewPayoutStatus = disbursement.Status.ToString(),
                PreviousLoanStatus = previousLoanStatus.ToString(),
                NewLoanStatus = disbursement.Loan.Status.ToString(),
                TransactionId = transactionId,
                disbursement.Amount
            });

        var transition = await _workflow.TransitionAsync(
            disbursement.Loan.LoanApplicationId,
            LoanApplicationStatus.Disbursed,
            disbursement.ProcessedByUserId,
            $"M-Pesa payout confirmed as {transactionId}.",
            ct);
        if (!transition.Succeeded)
        {
            await transaction.RollbackAsync(ct);
            return new(true, false, transition.Error ?? "The loan could not be finalized.");
        }

        await transaction.CommitAsync(ct);
        _logger.LogInformation(
            "M-Pesa payout {OriginatorConversationId} was confirmed for loan {LoanNumber}.",
            originatorConversationId, disbursement.Loan.LoanNumber);
        return new(true, true);
    }

    private static string? GetTransactionId(MpesaCallbackResult result)
    {
        if (!string.IsNullOrWhiteSpace(result.TransactionId))
            return result.TransactionId.Trim();

        var receipt = result.ResultParameters?.Parameters?
            .FirstOrDefault(parameter => parameter.Key == "TransactionReceipt")?.Value;
        return receipt?.ValueKind == System.Text.Json.JsonValueKind.String
            ? receipt.Value.GetString()?.Trim()
            : null;
    }

    private static string TrimNote(string note) => note.Length <= 1000 ? note : note[..1000];

    private static string? NormalizeKenyanMobile(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return null;
        var digits = new string(phone.Where(char.IsDigit).ToArray());
        if (digits.Length == 10 && digits[0] == '0')
            digits = "254" + digits[1..];
        else if (digits.Length == 12 && digits.StartsWith("254", StringComparison.Ordinal))
            digits = digits;
        else
            return null;

        return digits.Length == 12 && digits.StartsWith("254", StringComparison.Ordinal) &&
               digits[3] is '1' or '7'
            ? digits
            : null;
    }

    private async Task<DisburseResult?> FindPriorRequestAsync(string key, Guid applicationId, string userId,
        CancellationToken ct)
    {
        var prior = await _db.LoanDisbursements.AsNoTracking()
            .Where(d => d.IdempotencyKey == key)
            .Select(d => new { d.Loan.LoanApplicationId, d.ProcessedByUserId })
            .FirstOrDefaultAsync(ct);

        if (prior is null) return null;
        return prior.LoanApplicationId == applicationId && prior.ProcessedByUserId == userId
            ? DisburseResult.Ok("This payout was already recorded.")
            : DisburseResult.Fail("This request key has already been used.");
    }

    private void Discard()
    {
        foreach (var e in _db.ChangeTracker.Entries()
                     .Where(e => e.State == EntityState.Added).ToList())
            e.State = EntityState.Detached;
    }
}