namespace SignalExchange.Core.Signals.Models;

/// <summary>
/// Ét signal, som det står i OT-holdets signalliste.
/// </summary>
public class SignalDefinition
{
    public string Kks { get; set; } = "";

    /// <summary>Navnet i 800xA. Det er det gældende navn.</summary>
    public string TagName { get; set; } = "";

    public string Description { get; set; } = "";

    public string Unit { get; set; } = "";

    public double Min { get; set; }

    public double Max { get; set; }
}
