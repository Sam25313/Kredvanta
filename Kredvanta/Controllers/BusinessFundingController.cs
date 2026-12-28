using System.Security.Claims;
using Kredvanta.Authorization;
using Kredvanta.Services.Payments;
using Kredvanta.ViewModels.Borrower;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kredvanta.Controllers;

[Authorize(Roles = AppRoles.Borrower)]
[Route("business-funding")]
public sealed class BusinessFundingController : Controller
{
    private readonly IBusinessFundingService _funding;

    public BusinessFundingController(IBusinessFundingService funding) => _funding = funding;

    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet("statements")]
    public IActionResult Statements() => View(new FinancialStatementInput());

    [HttpPost("statements/preview")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateStatementPreview(FinancialStatementInput input,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid) return View("Statements", input);
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        var result = await _funding.CreateStatementPreviewAsync(input, userId, cancellationToken);
        if (result.ReportId is Guid reportId) return RedirectToAction(nameof(StatementPreview), new { id = reportId });
        ModelState.AddModelError(string.Empty, result.Error ?? "Unable to create the preview.");
        return View("Statements", input);
    }

    [HttpGet("statements/{id:guid}/preview")]
    public async Task<IActionResult> StatementPreview(Guid id, CancellationToken cancellationToken)
    {
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        var report = await _funding.FindOwnedAsync(id, userId, cancellationToken);
        if (report is null || !BusinessFundingService.HasStatementData(report)) return NotFound();
        return View("StatementPreview", ToStatementPreview(report));
    }

    [HttpPost("statements/{id:guid}/pay")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartStatementPayment(Guid id, CancellationToken cancellationToken)
    {
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        var result = await _funding.StartStatementPaymentAsync(id, userId, cancellationToken);
        if (!result.Succeeded) TempData["Error"] = result.Error;
        return RedirectToAction(nameof(StatementStatus), new { id });
    }

    [HttpGet("statements/{id:guid}/status")]
    public async Task<IActionResult> StatementStatus(Guid id, CancellationToken cancellationToken)
    {
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        var report = await _funding.FindOwnedAsync(id, userId, cancellationToken);
        if (report is null || !BusinessFundingService.HasStatementData(report)) return NotFound();
        ViewBag.ReportId = id;
        return View("StatementStatus", ToStatementPreview(report));
    }

    [HttpGet("statements/{id:guid}/check")]
    public async Task<IActionResult> CheckStatementStatus(Guid id, CancellationToken cancellationToken)
    {
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();
        var report = await _funding.FindOwnedAsync(id, userId, cancellationToken);
        if (report is null || !BusinessFundingService.HasStatementData(report)) return NotFound();
        return Json(new { status = report.PaymentStatus.ToString(), message = report.PaymentResult, receipt = report.MpesaReceiptNumber });
    }

    [HttpGet("statements/{id:guid}/excel")]
    public async Task<IActionResult> DownloadStatementExcel(Guid id, CancellationToken cancellationToken)
    {
        var report = await FindPaidStatementAsync(id, cancellationToken);
        if (report is null) return NotFound();
        if (report.PaymentStatus != Models.Applications.BusinessFundingPaymentStatus.Paid) return Forbid();
        var bytes = BusinessFundingWorkbook.CreateFinancialStatements(report);
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"financial-statements-{id:N}.xlsx");
    }

    [HttpGet("statements/{id:guid}/pdf")]
    public async Task<IActionResult> DownloadStatementPdf(Guid id, CancellationToken cancellationToken)
    {
        var report = await FindPaidStatementAsync(id, cancellationToken);
        if (report is null) return NotFound();
        if (report.PaymentStatus != Models.Applications.BusinessFundingPaymentStatus.Paid) return Forbid();
        return File(BusinessFinancialStatementPdf.Create(report), "application/pdf", $"financial-statements-{id:N}.pdf");
    }

    private async Task<Models.Applications.BusinessFundingReport?> FindPaidStatementAsync(Guid id,
        CancellationToken cancellationToken)
    {
        var userId = UserId;
        if (string.IsNullOrWhiteSpace(userId)) return null;
        var report = await _funding.FindOwnedAsync(id, userId, cancellationToken);
        return report is not null && BusinessFundingService.HasStatementData(report) ? report : null;
    }

    private static FinancialStatementPreviewViewModel ToStatementPreview(Models.Applications.BusinessFundingReport report)
        => new()
        {
            Id = report.Id,
            BusinessName = report.BusinessName,
            Assets = BusinessFundingService.ReadLines(report.StatementAssetsJson),
            Liabilities = BusinessFundingService.ReadLines(report.StatementLiabilitiesJson),
            Income = BusinessFundingService.ReadLines(report.StatementIncomeJson),
            Expenses = BusinessFundingService.ReadLines(report.StatementExpensesJson),
            FeeAmount = report.FeeAmount,
            PaymentStatus = report.PaymentStatus,
            PaymentResult = report.PaymentResult,
            ReceiptNumber = report.MpesaReceiptNumber
        };
}
