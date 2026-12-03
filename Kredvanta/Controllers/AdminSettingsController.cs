using Kredvanta.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kredvanta.Controllers;

[Authorize(Roles = AppRoles.Administrator)]
[Route("admin/settings")]
public class AdminSettingsController : Controller
{
    private readonly IConfiguration _configuration;

    public AdminSettingsController(IConfiguration configuration) => _configuration = configuration;

    [HttpGet("")]
    public IActionResult Index()
    {
        var offerValidity = _configuration.GetValue<int>("Offers:ValidityDays", 7);
        var allowSelfReversal = _configuration.GetValue<bool>("Repayments:AllowSelfReversal");

        return View(new SettingsViewModel
        {
            DisplayName = _configuration["Branding:DisplayName"] ?? "Kings Microfinance",
            OfferValidityDays = offerValidity,
            AllowSelfReversal = allowSelfReversal,
            AgreementTemplateApproved = _configuration.GetValue<bool>("Agreements:TemplateApproved"),
            EnvironmentName = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().EnvironmentName
        });
    }

    public class SettingsViewModel
    {
        public string DisplayName { get; set; } = "";
        public int OfferValidityDays { get; set; }
        public bool AllowSelfReversal { get; set; }
        public bool AgreementTemplateApproved { get; set; }
        public string EnvironmentName { get; set; } = "";
    }
}
