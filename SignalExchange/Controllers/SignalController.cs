using Microsoft.AspNetCore.Mvc;
using SignalExchange.Core.Signals.Services;

namespace SignalExchange.Controllers;

/// <summary>
/// Driftsbilledets indgang. Kalder en service og returnerer resultatet. Ingen forretningslogik.
/// </summary>
[ApiController]
[Route("api/signals")]
public class SignalController : ControllerBase
{
    private readonly ISignalService _signals;

    public SignalController(ISignalService signals)
    {
        _signals = signals;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var readings = await _signals.GetReadingsAsync();
        return Ok(readings);
    }
}
