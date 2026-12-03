using System.Text;
using Kredvanta.Authorization;
using Kredvanta.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Kredvanta.Models.Enums.LendingEnums;

namespace Kredvanta.Controllers;

[Authorize(Roles = AppRoles.Administrator)]
[Route("admin/reports")]
public class AdminReportsController : Controller
{
    private readonly ApplicationDbContext _db;

    public AdminReportsController(ApplicationDbContext db) => _db = db;

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var applicationsByStatus = await _db.LoanApplications.AsNoTracking()
            .GroupBy(a => a.Status)
            .Select(g => new StatusCount(g.Key.ToString(), g.Count()))
            .ToListAsync(cancellationToken);

        var loansByStatus = await _db.Loans.AsNoTracking()
            .GroupBy(l => l.Status)
            .Select(g => new StatusCount(g.Key.ToString(), g.Count()))
            .ToListAsync(cancellationToken);

        var disbursed = await _db.Loans.AsNoTracking()
            .Where(l => l.DisbursementDate != null)
            .SumAsync(l => (decimal?)l.PrincipalAmount, cancellationToken) ?? 0m;

        var outstanding = await _db.Loans.AsNoTracking()
            .Where(l => l.Status == LoanStatus.Active || l.Status == LoanStatus.Overdue)
            .SumAsync(l => (decimal?)l.OutstandingBalance, cancellationToken) ?? 0m;

        var repayments = await _db.Repayments.AsNoTracking()
            .Where(r => r.Status == RepaymentStatus.Confirmed)
            .SumAsync(r => (decimal?)r.Amount, cancellationToken) ?? 0m;

        var overdue = await _db.Loans.AsNoTracking()
            .CountAsync(l => l.Status == LoanStatus.Overdue, cancellationToken);

        return View(new ReportsViewModel
        {
            Disbursed = disbursed,
            Outstanding = outstanding,
            ConfirmedRepayments = repayments,
            OverdueLoans = overdue,
            ApplicationsByStatus = applicationsByStatus.OrderBy(x => x.Name).ToList(),
            LoansByStatus = loansByStatus.OrderBy(x => x.Name).ToList()
        });
    }

    [HttpGet("applications.csv")]
    public async Task<IActionResult> ApplicationsCsv(CancellationToken cancellationToken)
    {
        var rows = await _db.LoanApplications.AsNoTracking()
            .OrderByDescending(a => a.SubmittedAt ?? a.CreatedAt)
            .Select(a => new
            {
                a.ApplicationNumber,
                Borrower = a.Borrower.FirstName + " " + a.Borrower.LastName,
                Product = a.LoanProduct.ProductName,
                a.RequestedAmount,
                Status = a.Status.ToString(),
                Submitted = a.SubmittedAt ?? a.CreatedAt
            }).ToListAsync(cancellationToken);

        var csv = new StringBuilder();
        csv.AppendLine("ApplicationNumber,Borrower,Product,RequestedAmount,Status,SubmittedAtUtc");
        foreach (var row in rows)
            csv.AppendLine(string.Join(',', new[]
            {
                Csv(row.ApplicationNumber), Csv(row.Borrower), Csv(row.Product),
                row.RequestedAmount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                Csv(row.Status), Csv(row.Submitted.ToString("O"))
            }));

        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "loan-applications.csv");
    }

    private static string Csv(string value)
    {
        var escaped = value.Replace("\"", "\"\"");
        return escaped.IndexOfAny([',', '"', '\r', '\n']) >= 0 ? $"\"{escaped}\"" : escaped;
    }

    public record StatusCount(string Name, int Count);

    public class ReportsViewModel
    {
        public decimal Disbursed { get; set; }
        public decimal Outstanding { get; set; }
        public decimal ConfirmedRepayments { get; set; }
        public int OverdueLoans { get; set; }
        public List<StatusCount> ApplicationsByStatus { get; set; } = new();
        public List<StatusCount> LoansByStatus { get; set; } = new();
    }
}
