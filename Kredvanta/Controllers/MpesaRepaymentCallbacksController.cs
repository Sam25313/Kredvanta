using Kredvanta.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Kredvanta.Controllers;

[ApiController]
[AllowAnonymous]
[Route("mpesa")]
public sealed class MpesaRepaymentCallbacksController : ControllerBase
{
    private readonly IMpesaRepaymentService _repayments;
    private readonly ILogger<MpesaRepaymentCallbacksController> _logger;

    public MpesaRepaymentCallbacksController(
        IMpesaRepaymentService repayments,
        ILogger<MpesaRepaymentCallbacksController> logger)
    {
        _repayments = repayments;
        _logger = logger;
    }

    [HttpPost("callback")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Callback(
        [FromBody] StkCallbackEnvelope? callback,
        CancellationToken cancellationToken)
    {
        var result = callback?.Body?.StkCallback;
        if (result is null || string.IsNullOrWhiteSpace(result.CheckoutRequestId) || result.ResultCode is null)
            return BadRequest(new { ResultCode = 1, ResultDesc = "Invalid callback payload." });

        var outcome = await _repayments.ProcessCallbackAsync(callback!, cancellationToken);
        if (!outcome.Succeeded)
        {
            _logger.LogWarning("M-Pesa repayment callback could not be applied: {Reason}", outcome.Error);
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { ResultCode = 1, ResultDesc = "Callback could not be processed." });
        }

        return Ok(new { ResultCode = 0, ResultDesc = "Accepted" });
    }
}
