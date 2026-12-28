using Kredvanta.Services.Calculator;
using Kredvanta.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kredvanta.Controllers;

[AllowAnonymous]
[Route("loan-calculator")]
public sealed class LoanCalculatorController(ILoanCalculatorService calculator) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new LoanCalculatorViewModel
        {
            Products = await calculator.GetAvailableProductsAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpPost("calculate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(
        [FromForm] CalculateLoanRequest? request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await calculator.CalculateAsync(
                request?.ProductId ?? Guid.Empty,
                request?.Amount ?? 0m,
                request?.TermMonths ?? 0,
                cancellationToken);

            return Ok(result);
        }
        catch (LoanCalculatorValidationException exception)
        {
            return BadRequest(new
            {
                errors = new Dictionary<string, string[]>
                {
                    [exception.Field] = [exception.Message]
                }
            });
        }
    }

    public sealed class CalculateLoanRequest
    {
        public Guid? ProductId { get; set; }

        public decimal? Amount { get; set; }

        public int? TermMonths { get; set; }
    }
}
