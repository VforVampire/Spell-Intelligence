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

        Check(UpgradeValues.Card(140, 161) == "Now 140 -> <color=#8CF06E>161</color>\nChange +21 (+15%)", "card text with result");
        Check(UpgradeValues.Card(2, 1.5) == "Now 2 -> <color=#8CF06E>1.5</color>\nChange -0.5 (-25%)", "card text with a decrease");
        Check(UpgradeValues.Card(0, 2) == "Now 0 -> <color=#8CF06E>2</color>\nChange +2", "no percent of a zero value");
        Check(HudLayout.Frame(20, 1, 1.25f) == (5f, 4f) && HudLayout.Frame(0, 1, 1) == (0f, 1f), "frame glow is shrunk to four units");
        Check(Math.Abs(HudLayout.LineSpacing(14.7f, 13) - 10) < 0.001f && HudLayout.LineSpacing(16, 13) == 0 && HudLayout.LineSpacing(0, 13) == -15 &&
            HudLayout.Fit(132) == 1 && HudLayout.Fit(330) == 0.8f && HudLayout.Fit(9999) == 0.7f, "row pitch line spacing");
        Check(UpgradeValues.Card(0.441, null) == "Now 0.441", "card text without result");
        Check(UpgradeValues.Card(double.NaN, 1) is null, "no card text without a current value");
        Check(UpgradeValues.Bonus(0, 0, 15, percent, 5) == "Bonus now 15% -> <color=#8CF06E>20%</color>", "zero-base percent stat shows its modifier total");
        Check(UpgradeValues.Bonus(140, 140, 0, percent, 5) is null, "a stat with a base keeps the value text");
        Check(UpgradeValues.Bonus(0, 0, 0, flat, 5) is null, "flat mode has no bonus text");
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
