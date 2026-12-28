using System.Security.Cryptography;
using System.Text;
using Kredvanta.Services.Disbursement;
using Kredvanta.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Kredvanta.Controllers;

[ApiController]
[AllowAnonymous]
[Route("integrations/mpesa")]
public sealed class MpesaCallbacksController : ControllerBase
{
    private readonly IDisbursementService _disbursements;
    private readonly IBusinessFundingService _businessFunding;
    private readonly MpesaOptions _options;
    private readonly ILogger<MpesaCallbacksController> _logger;

    public MpesaCallbacksController(
        IDisbursementService disbursements,
        IBusinessFundingService businessFunding,
        IOptions<MpesaOptions> options,
        ILogger<MpesaCallbacksController> logger)
    {
        _disbursements = disbursements;
        _businessFunding = businessFunding;
        _options = options.Value;
        _logger = logger;
    }

    [HttpPost("result")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Result(
        [FromQuery] string? token,
        [FromBody] MpesaCallbackEnvelope callback,
        CancellationToken cancellationToken)
    {
        if (!HasValidToken(token))
            return Unauthorized();
        if (callback.Result is null)
            return BadRequest(new { ResultCode = 1, ResultDesc = "Missing result payload." });

        var outcome = await _disbursements.ProcessMpesaResultAsync(callback.Result, cancellationToken);
        if (!outcome.Found || !outcome.Applied)
        {
            _logger.LogError(
                "Could not apply M-Pesa result callback. Found payout: {Found}. Reason: {Reason}",
                outcome.Found, outcome.Error);
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { ResultCode = 1, ResultDesc = "Result could not be processed." });
        }

        return Ok(new { ResultCode = 0, ResultDesc = "Accepted" });
    }

    [HttpPost("business-funding")]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> BusinessFunding(
        [FromQuery] string? token,
        [FromBody] StkCallbackEnvelope callback,
        CancellationToken cancellationToken)
    {
        if (!HasValidToken(token))
            return Unauthorized();

        var outcome = await _businessFunding.ProcessCallbackAsync(callback, cancellationToken);
        if (!outcome.Found || !outcome.Applied)
        {
            _logger.LogError("Could not apply M-Pesa financial statement payment callback. Found payment: {Found}. Reason: {Reason}",
                outcome.Found, outcome.Error);
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { ResultCode = 1, ResultDesc = "Payment result could not be processed." });
        }

        return Ok(new { ResultCode = 0, ResultDesc = "Accepted" });
    }

    [HttpPost("timeout")]
    [IgnoreAntiforgeryToken]
    public IActionResult Timeout([FromQuery] string? token)
    {
        if (!HasValidToken(token))
            return Unauthorized();

        _logger.LogError("Safaricom reported a timeout for an M-Pesa B2C payout request.");
        return Ok(new { ResultCode = 0, ResultDesc = "Accepted" });
    }

    private bool HasValidToken(string? candidate)
    {
        if (string.IsNullOrEmpty(candidate) ||
            string.IsNullOrEmpty(_options.CallbackToken) ||
            _options.CallbackToken.Length < 32)
            return false;

        var expectedBytes = Encoding.UTF8.GetBytes(_options.CallbackToken);
        var candidateBytes = Encoding.UTF8.GetBytes(candidate);
        return expectedBytes.Length == candidateBytes.Length &&
               CryptographicOperations.FixedTimeEquals(expectedBytes, candidateBytes);
    }
}
