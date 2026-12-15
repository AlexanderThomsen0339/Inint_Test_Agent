namespace SignalExchange.Core.Signals.Models;

/// <summary>
/// En måleværdi, som den vises på driftsbilledet.
/// </summary>
public class SignalReading
{
    public string Kks { get; set; } = "";

    public string TagName { get; set; } = "";

    public string Description { get; set; } = "";

    public double Value { get; set; }

    public string Unit { get; set; } = "";

    /// <summary>Falsk, når værdien er afvist, fx fordi den lå uden for målerområdet.</summary>
    public bool IsValid { get; set; } = true;

    public DateTime UpdatedUtc { get; set; }
}
