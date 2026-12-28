using System.Security.Claims;
using Kredvanta.Authorization;
using Kredvanta.Data;
using Kredvanta.Services.Journey;
using Kredvanta.ViewModels.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Controllers;

[Authorize(Roles = AppRoles.Borrower)]
[Route("BorrowerDashboard")]
public class DashboardController : Controller
{
    private static readonly LoanApplicationStatus[] PendingReviewStatuses =
    [
        LoanApplicationStatus.Submitted,
        LoanApplicationStatus.UnderReview,
        LoanApplicationStatus.VerificationInProgress,
        LoanApplicationStatus.DocumentsRequired,
        LoanApplicationStatus.Recommended,
        LoanApplicationStatus.OfferIssued,
        LoanApplicationStatus.AgreementPending,
        LoanApplicationStatus.ReadyForDisbursement
    ];

    private readonly ApplicationDbContext _context;
    private readonly IBorrowerJourneyService _journey;

    public DashboardController(ApplicationDbContext context, IBorrowerJourneyService journey)
    {
        _context = context;
        _journey = journey;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId)) return Challenge();

        var borrower = await _context.Borrowers
            .AsNoTracking()
            .Where(b => b.ApplicationUserId == userId && b.IsActive)
            .Select(b => new { b.Id, b.FirstName, b.BorrowerNumber })
            .FirstOrDefaultAsync();

        if (borrower is null)
            return RedirectToAction("Step1", "Profile");

        var applications = _context.LoanApplications
            .AsNoTracking()
            .Where(application => application.BorrowerId == borrower.Id);
        var loans = _context.Loans
            .AsNoTracking()
            .Where(loan => loan.BorrowerId == borrower.Id && loan.Status != LoanStatus.Cancelled);

        var model = new BorrowerDashboardViewModel
        {
            BorrowerFirstName = borrower.FirstName,
            BorrowerNumber = borrower.BorrowerNumber,
            TotalApplications = await applications.CountAsync(),
            ActiveLoans = await loans.CountAsync(loan =>
                loan.Status == LoanStatus.Active ||
                loan.Status == LoanStatus.Overdue ||
                loan.Status == LoanStatus.Restructured),
            PendingReview = await applications.CountAsync(application =>
                PendingReviewStatuses.Contains(application.Status)),
            TotalOutstanding = await loans
                .Where(loan => loan.Status != LoanStatus.PendingDisbursement)
                .SumAsync(loan => (decimal?)loan.OutstandingBalance) ?? 0m,

            // TODO: Add a borrower-owned top-up application entity before reporting this count.
            TopupApplications = 0
        };

        model.RecentApplications = await applications
            .OrderByDescending(application => application.CreatedAt)
            .Take(10)
            .Select(application => new BorrowerDashboardViewModel.RecentApplicationVm
            {
                Id = application.Id,
                Reference = application.ApplicationNumber,
                ProductName = application.LoanProduct.ProductName,
                Amount = application.RequestedAmount,
                Status = application.Status,
                Date = application.CreatedAt
            })
            .ToListAsync();

        model.AvailableProducts = await _context.LoanProducts
            .AsNoTracking()
            .Where(product => product.IsActive && product.IsAvailableForApplication)
            .OrderBy(product => product.Category)
            .ThenBy(product => product.ProductName)
            .Take(3)
            .Select(product => new BorrowerDashboardViewModel.DashboardProductVm
            {
                Id = product.Id,
                Name = product.ProductName,
                Description = product.Description ?? string.Empty,
                MinimumAmount = product.MinimumAmount,
                MaximumAmount = product.MaximumAmount,
                InterestRate = product.InterestRate,
                InterestRateBasis = product.InterestRateBasis,
                InterestMethod = product.InterestMethod,
                MinimumTermPeriods = product.MinimumTermPeriods,
                MaximumTermPeriods = product.MaximumTermPeriods,
                RepaymentFrequency = product.RepaymentFrequency
            })
            .ToListAsync();

        model.UpcomingRepayments = await _context.RepaymentSchedules
            .AsNoTracking()
            .Where(schedule => schedule.Loan.BorrowerId == borrower.Id &&
                               schedule.Loan.Status != LoanStatus.Cancelled &&
                               schedule.Status != ScheduleStatus.Paid &&
                               schedule.TotalDue > schedule.AmountPaid)
            .OrderBy(schedule => schedule.DueDate)
            .Take(10)
            .Select(schedule => new BorrowerDashboardViewModel.UpcomingRepaymentVm
            {
                LoanId = schedule.LoanId,
                LoanNumber = schedule.Loan.LoanNumber,
                InstallmentNumber = schedule.InstallmentNumber,
                DueDate = schedule.DueDate,
                AmountDue = schedule.TotalDue - schedule.AmountPaid,
                Status = schedule.Status
            })
            .ToListAsync();

        model.StatementLoanId = await loans
            .OrderByDescending(loan => loan.DisbursementDate)
            .Select(loan => (Guid?)loan.Id)
            .FirstOrDefaultAsync();

        model.CanStartApplication =
            (await _journey.BuildAsync(userId)).CanStartApplication;

        ViewData["BorrowerStatementLoanId"] = model.StatementLoanId;
        return View(model);
    }
}
