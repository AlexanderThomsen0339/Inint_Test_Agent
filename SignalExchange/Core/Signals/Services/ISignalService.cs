using SignalExchange.Core.Signals.Models;

namespace SignalExchange.Core.Signals.Services;

/// <summary>
/// Henter anlæggets måleværdier til driftsbilledet.
/// </summary>
public interface ISignalService
{
    Task<IReadOnlyList<SignalReading>> GetReadingsAsync();
}
