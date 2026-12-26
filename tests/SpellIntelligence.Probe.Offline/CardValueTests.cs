using SpellIntelligence;

internal static class CardValueTests
{
    internal static void Run()
    {
        const int percent = UpgradeValues.PercentAdd, flat = UpgradeValues.Flat;
        // Once upgraded already (+15%), the gain still comes from the base value.
        Check(UpgradeValues.CharacterAfter(161, 140, 15, percent, 15) == 182, "percent gain uses the base");
        Check(UpgradeValues.CharacterAfter(12, 10, 2, flat, 3) == 15, "flat gain adds");
        Check(UpgradeValues.CharacterAfter(150, 140, 0, percent, 15) is null, "inconsistent current gives no result");
        Check(UpgradeValues.CharacterAfter(140, 140, 0, 2, 15) is null, "logarithmic mode gives no result");
        Check(UpgradeValues.CharacterAfter(10, 10, 0, flat, 0) is null, "no change gives no result");

        Check(UpgradeValues.SpellAfter(140, 140, 161, 140, percent, 15) == 161, "spell result when both sources agree");
        Check(UpgradeValues.SpellAfter(140, 120, 141, 140, percent, 15) is null, "override selection gives no result");
        Check(UpgradeValues.SpellAfter(140, 140, 150, 140, percent, 15) is null, "gain that differs from base gives no result");
        Check(UpgradeValues.SpellAfter(0, 0, 0, 0, percent, 15) is null, "missing stat gives no result");
        Check(UpgradeValues.SpellAfter(double.NaN, 1, 2, 1, flat, 1) is null, "non-finite gives no result");

        Check(UpgradeValues.Card(140, 161) == "Now 140 -> <color=#8CF06E>161</color>", "card text with result");
        Check(UpgradeValues.Card(0.441, null) == "Now 0.441", "card text without result");
        Check(UpgradeValues.Card(double.NaN, 1) is null, "no card text without a current value");
        string armor = UpgradeValues.ArmorLine(0, 10);
        Check(armor.StartsWith("Damage reduced 0", StringComparison.Ordinal) && armor.Contains("->"), "armor line");

        var offers = new UpgradeOfferPresentation();
        Check(!offers.OnCards, "the fallback panel is the default");
    }

    private static void Check(bool condition, string name)
    {
        if (!condition)
            throw new InvalidOperationException($"Card value test failed: {name}");
    }
}
