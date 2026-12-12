namespace SpellIntelligence;

internal static class ElementIntelligence
{
    private static readonly string[] names =
    {
        "None", "Fire", "Double Fire", "Lightning", "Double Lightning", "Fire + Lightning",
        "Acid", "Double Acid", "Acid + Fire", "Acid + Lightning", "Ice", "Double Ice",
        "Fire + Ice", "Acid + Ice", "Ice + Lightning", "Dark", "Double Dark", "Dark + Fire",
        "Dark + Lightning", "Acid + Dark", "Dark + Ice"
    };

    internal static string Name(int element) => (uint)element < names.Length ? names[element] : "Unknown";

    // Only used after an offered core and owned element resolve to a supported result.
    // Doubles compare the shared field with the single core or show a variant-specific parameter.
    // Build 27205166 configuration. The suffixes use rounded configured values, not hit outcomes.
    internal static string? OfferConfiguration(int result) => result switch
    {
        1 => "Burn input x0.33, 3 at 0.5s",
        2 => "Burn x0.33 \u2192 x0.45, 3 \u2192 5 at 0.5s",
        3 => "Ricochet input x0.5, count 2",
        4 => "Extra strike input x1.45, ricochets 2",
        5 => "Burn input x0.33, ricochets 2",
        6 => "Acid 3s, resist input 0.5",
        7 => "Acid 3s, dmg reduction input 0.1",
        8 => "Burn input x0.33, Acid 3s",
        9 => "Acid 3s, ricochets 2",
        10 => "Chill 4s, input x0.001",
        11 => "Freeze 2s, immunity 2s",
        12 => "Burn input x0.33, Chill 4s",
        13 => "Acid 3s, Chill 4s",
        14 => "Chill 4s, ricochets 2",
        15 => "Corruption input x1.5",
        16 => "Corruption x1.5 \u2192 x2.625",
        17 => "Burn x0.33, corruption x1.5",
        18 => "Ricochets 2, corruption x1.5",
        19 => "Acid 3s, corruption x1.5",
        20 => "Chill 4s, corruption x1.5",
        _ => null
    };

    // One compact configured property for the selected owned infusion on Steam builds 27031902 and 27205166.
    // These lines neither describe the current cast element nor predict a hit result.
    internal static string ConfigurationLine(int element) => element switch
    {
        1 or 8 or 12 or 17 => "Infusion config | Burn x0.33, 3 at 0.5s",
        2 => "Infusion config | Burn x0.45, 5 at 0.5s",
        3 or 4 or 5 or 9 or 14 or 18 => "Infusion config | Ricochet count 2",
        6 or 7 or 13 or 19 => "Infusion config | Acid duration 3s",
        10 or 11 or 20 => "Infusion config | Chill duration 4s",
        15 => "Infusion config | Corruption x1.5",
        16 => "Infusion config | Corruption x2.625",
        _ => ""
    };
}
