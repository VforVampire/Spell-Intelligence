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
