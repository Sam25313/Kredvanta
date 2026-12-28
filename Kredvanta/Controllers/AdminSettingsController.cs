using Kredvanta.Authorization;
using Kredvanta.Data;
using Kredvanta.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kredvanta.Controllers;

[Authorize(Roles = AppRoles.Administrator)]
[Route("admin/settings")]
public class AdminSettingsController : Controller
{
    private readonly IConfiguration _configuration;
    private readonly ApplicationDbContext _db;

    public AdminSettingsController(IConfiguration configuration, ApplicationDbContext db)
    {
        _configuration = configuration;
        _db = db;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var offerValidity = _configuration.GetValue<int>("Offers:ValidityDays", 7);
        var allowSelfReversal = _configuration.GetValue<bool>("Repayments:AllowSelfReversal");

        return View(new SettingsViewModel
        {
            DisplayName = _configuration["Branding:DisplayName"] ?? "Kings Microfinance",
            OfferValidityDays = offerValidity,
            AllowSelfReversal = allowSelfReversal,
            AgreementTemplateApproved = _configuration.GetValue<bool>("Agreements:TemplateApproved"),
            EnvironmentName = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().EnvironmentName,
            FinancialStatementFee = await BusinessFundingPricing.GetFeeAsync(_db, _configuration, cancellationToken)
        });
    }

    [HttpPost("financial-statement-fee")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateFinancialStatementFee(decimal fee, CancellationToken cancellationToken)
    {
        if (fee is <= 0 or > 1000000 || fee != decimal.Truncate(fee))
        {
            TempData["Error"] = "Enter a whole-number fee greater than KSh 0 and no more than KSh 1,000,000.";
            return RedirectToAction(nameof(Index));
        }

        await BusinessFundingPricing.SetFeeAsync(_db, fee, cancellationToken);
        TempData["Success"] = "Financial statement generation fee updated.";
        return RedirectToAction(nameof(Index));
    }

    public class SettingsViewModel
    {
        public string DisplayName { get; set; } = "";
        public int OfferValidityDays { get; set; }
        public bool AllowSelfReversal { get; set; }
        public bool AgreementTemplateApproved { get; set; }
        public string EnvironmentName { get; set; } = "";
        public decimal FinancialStatementFee { get; set; }
    }
}
