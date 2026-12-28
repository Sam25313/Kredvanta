using System.Security.Claims;
using Kredvanta.Authorization;
using Kredvanta.Data;
using Kredvanta.Services.Payments;
using Kredvanta.ViewModels.Borrower;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Controllers;

[Authorize(Roles = AppRoles.Borrower)]
[Route("my-loan/{id:guid}")]
public class BorrowerLoanController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IMpesaRepaymentService _mpesaRepayments;

    public BorrowerLoanController(ApplicationDbContext db, IMpesaRepaymentService mpesaRepayments)
    {
        _db = db;
        _mpesaRepayments = mpesaRepayments;
    }

    [HttpGet("")]
    public async Task<IActionResult> Statement(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Ownership is part of the query: another borrower's loan simply isn't found.
        var loan = await _db.Loans.AsNoTracking().Include(l => l.Borrower).Include(l => l.RepaymentSchedules)
            .FirstOrDefaultAsync(l => l.Id == id && l.Borrower.ApplicationUserId == userId);
        if (loan is null) return NotFound();

        var payments = await _db.Repayments.AsNoTracking()
            .Where(p => p.LoanId == id && p.Status == RepaymentStatus.Confirmed)
            .OrderByDescending(p => p.ReceivedAt).ToListAsync();
        var mpesaAttempts = await _db.MpesaRepaymentAttempts.AsNoTracking()
            .Where(attempt => attempt.LoanId == id && attempt.BorrowerUserId == userId)
            .OrderByDescending(attempt => attempt.StartedAt).Take(10).ToListAsync();

        return View(new StatementPage
        {
            Loan = loan,
            Payments = payments,
            MpesaAttempts = mpesaAttempts,
            Schedule = loan.RepaymentSchedules.OrderBy(s => s.InstallmentNumber).ToList(),
            Paid = payments.Sum(p => p.Amount),
            MpesaPayment = new MpesaRepaymentInput
            {
                PhoneNumber = loan.Borrower.PhoneNumber,
                Amount = Math.Max(0, decimal.Truncate(loan.OutstandingBalance))
            }
        });
    }

    [HttpPost("mpesa")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PayWithMpesa(Guid id, MpesaRepaymentInput input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Enter a valid whole-number KSh amount and M-Pesa phone number.";
            return RedirectToAction(nameof(Statement), new { id });
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();

        var result = await _mpesaRepayments.StartAsync(id, userId, input.Amount, input.PhoneNumber, cancellationToken);
        if (result.AttemptId is Guid attemptId)
            return RedirectToAction(nameof(MpesaStatus), new { id, attemptId });

        TempData["Error"] = result.Error ?? "Unable to start the M-Pesa payment.";
        return RedirectToAction(nameof(Statement), new { id });
    }

    [HttpGet("mpesa/{attemptId:guid}")]
    public async Task<IActionResult> MpesaStatus(Guid id, Guid attemptId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        var status = await _mpesaRepayments.GetStatusAsync(id, attemptId, userId, cancellationToken);
        if (status is null) return NotFound();
        ViewBag.LoanId = id;
        return View("MpesaStatus", status);
    }

    [HttpGet("mpesa/{attemptId:guid}/status")]
    public async Task<IActionResult> CheckMpesaStatus(Guid id, Guid attemptId, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        var status = await _mpesaRepayments.GetStatusAsync(id, attemptId, userId, cancellationToken);
        if (status is null) return NotFound();
        return Json(new
        {
            status = status.Status.ToString(),
            message = status.Message,
            receipt = status.ReceiptNumber,
            isComplete = status.IsComplete
        });
    }

    public class StatementPage
    {
        public Kredvanta.Models.Loans.Loan Loan { get; set; } = null!;
        public List<Kredvanta.Models.Repayments.RepaymentSchedule> Schedule { get; set; } = new();
        public List<Kredvanta.Models.Repayments.Repayment> Payments { get; set; } = new();
        public List<Kredvanta.Models.Repayments.MpesaRepaymentAttempt> MpesaAttempts { get; set; } = new();
        public decimal Paid { get; set; }
        public MpesaRepaymentInput MpesaPayment { get; set; } = new();
    }
}