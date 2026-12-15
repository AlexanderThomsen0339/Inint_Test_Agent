using SignalExchange.Core.Signals.Models;

namespace SignalExchange.Managers;

/// <summary>
/// Taler med anlæggets styresystem. I demoen er styresystemet erstattet af faste værdier,
/// så projektet kan køre uden et anlæg.
/// </summary>
public class ControlSystemManager : IControlSystemManager
{
    // Signalerne, integrationen kender. Svarer til OT-holdets signalliste for Anlæg 2.
    private static readonly SignalDefinition[] Catalog =
    {
        new()
        {
            Kks = "MKA10CT001",
            TagName = "TT_FREM_01",
            Description = "Fremløbstemperatur veksler 1",
            Unit = "°C",
            Min = 0,
            Max = 120
        },
        new()
        {
            Kks = "MKA10CT002",
            TagName = "MKA10CT002_PV",
            Description = "Returtemperatur veksler 1",
            Unit = "°C",
            Min = 0,
            Max = 120
        },
        new()
        {
            Kks = "MKA10CP001",
            TagName = "MKA10CP001_PV",
            Description = "Fremløbstryk veksler 1",
            Unit = "bar",
            Min = 0,
            Max = 16
        },
        new()
        {
            Kks = "MKA10CF001",
            TagName = "MKA10CF001_PV",
            Description = "Flow veksler 1",
            Unit = "m3/h",
            Min = 0,
            Max = 250
        },
        new()
        {
            Kks = "MKF20AP001B",
            TagName = "MKF20AP001B_SPD",
            Description = "Kølevandspumpe 2 hastighed",
            Unit = "%",
            Min = 0,
            Max = 100
        },
        new()
        {
            Kks = "MKB10AA001",
            TagName = "MKB10AA001_TRIP",
            Description = "Kedel 1 fyr nødud",
            Unit = "-",
            Min = 0,
            Max = 1
        }
    };

    // Faste værdier i stedet for et rigtigt anlæg. MKA10CP001 sender med vilje en negativ værdi,
    // som om trykmåleren er defekt.
    private static readonly Dictionary<string, double> Values = new()
    {
        ["TT_FREM_01"] = 78.4,
        ["MKA10CT002_PV"] = 41.2,
        ["MKA10CP001_PV"] = -3.0,
        ["MKA10CF001_PV"] = 180.0,
        ["MKF20AP001B_SPD"] = 62.0,
        ["MKB10AA001_TRIP"] = 0
    };

    public Task<IReadOnlyList<SignalDefinition>> GetCatalogAsync()
    {
        return Task.FromResult<IReadOnlyList<SignalDefinition>>(Catalog);
    }

    public Task<double?> ReadValueAsync(string tagName)
    {
        return Task.FromResult(Values.TryGetValue(tagName, out var value) ? value : (double?)null);
    }
}
