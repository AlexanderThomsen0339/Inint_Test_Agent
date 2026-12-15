using SignalExchange.Core.Signals.Models;

namespace SignalExchange.Managers;

/// <summary>
/// Forbindelsen til anlæggets styresystem. Kun services kalder den.
/// </summary>
public interface IControlSystemManager
{
    Task<IReadOnlyList<SignalDefinition>> GetCatalogAsync();

    Task<double?> ReadValueAsync(string tagName);
}
