namespace SpellIntelligence;

// Configured values from the reviewed build-27205166 table.
internal static class ElementDetailConfiguration
{
    private const string Burn = "Burn x0.33 | 3 ticks | 0.5 s apart";
    private const string Ricochet = "Ricochet x0.5 | configured count 2";
    private const string Acid = "Acid 3 s | resistance input 0.5";
    private const string Chill = "Chill 4 s | input x0.001";
    private const string FireComparison = "Single / Double Fire: x0.33 / x0.45\nConfigured ticks: 3 / 5 | 0.5 s apart";
    private const string DarkComparison = "Single / Double Dark: x1.5 / x2.625";
    private const string Footer = "\nConfigured inputs only.\nOwned infusion does not identify a cast payload.\nRealized damage depends on hit and target.";
    private static readonly string[] summaries =
    {
        "No owned infusion.",
        Burn + "\n" + FireComparison,
        "Burn x0.45 | 5 ticks | 0.5 s apart\n" + FireComparison,
        Ricochet,
        Ricochet + "\nExtra strike input x1.45",
        Burn + "\n" + Ricochet + "\nRicochet burn input x0.2",
        Acid,
        Acid + "\nDamage reduction input 0.1",
        Acid + "\n" + Burn + "\nSplash input x0.25 | config radius 2",
        Acid + "\n" + Ricochet + "\nRicochet resistance input 0.25",
        Chill,
        Chill + "\nFreeze base chance input 0.5\nFreeze 2 s | immunity 2 s",
        Burn + "\n" + Chill + "\nKnockback force 8 | duration 0.4 s",
        Acid + "\n" + Chill + "\nKnockback force 8 | duration 0.4 s\nKnockback config radius 2",
        Chill + "\n" + Ricochet + "\nRicochet chill factor 0.25",
        "Corruption x1.5 | behavior mode 1\n" + DarkComparison,
        "Corruption x2.625 | behavior mode 2\nCorrupted-enemy input x1\n" + DarkComparison,
        Burn + "\nCorruption x1.5 | behavior mode 0",
        Ricochet + "\nCorruption x1.5 | behavior mode 1\nRicochet corruption factor 0.25",
        Acid + "\nCorruption x1.5 | behavior mode 0",
        Chill + "\nCorruption x1.5 | behavior mode 0",
    };

    internal static string Describe(int element) => (uint)element < summaries.Length
        ? element == 0 ? summaries[0] : summaries[element] + Footer
        : "Owned infusion configuration unavailable.";
}
