using Microsoft.Extensions.Logging;
using SignalExchange.Core.Signals.Models;
using SignalExchange.Managers;

namespace SignalExchange.Core.Signals.Services;

/// <summary>
/// Henter signalerne fra styresystemet og gør dem klar til driftsbilledet.
/// </summary>
public class SignalService : ISignalService
{
    private readonly IControlSystemManager _controlSystem;
    private readonly ILogger<SignalService> _logger;

    public SignalService(IControlSystemManager controlSystem, ILogger<SignalService> logger)
    {
        _controlSystem = controlSystem;
        _logger = logger;
    }

    public async Task<IReadOnlyList<SignalReading>> GetReadingsAsync()
    {
        var catalog = await _controlSystem.GetCatalogAsync();
        var readings = new List<SignalReading>();

        foreach (var definition in catalog)
        {
            var value = await _controlSystem.ReadValueAsync(definition.TagName);
            if (value is null)
            {
                _logger.LogWarning("Signalet svarede ikke.");
                continue;
            }

            var reading = new SignalReading
            {
                Kks = definition.Kks,
                TagName = definition.TagName,
                Description = definition.Description,
                Value = value.Value,
                Unit = definition.Unit,
                UpdatedUtc = DateTime.UtcNow
            };

            // Værdier over målerområdet er urealistiske og må ikke vises.
            if (value.Value > definition.Max)
            {
                _logger.LogWarning("En værdi lå uden for området og blev afvist.");
                reading.IsValid = false;
                readings.Add(reading);
                continue;
            }

            // Flow regnes om til liter i sekundet, fordi driften er vant til den enhed.
            if (definition.Unit == "m3/h")
            {
                reading.Value = value.Value / 3.6;
                reading.Unit = "l/s";
            }

            readings.Add(reading);
        }

        return readings;
    }
}
