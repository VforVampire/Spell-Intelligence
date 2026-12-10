using SpellIntelligence;

internal static class UpgradeOfferTests
{
    internal static void Run()
    {
        var hud = new UpgradeOfferPresentation();
        UpgradeOffer[] offers = [new(UpgradeOfferKind.Infusion, 5, 6, 0),
            new(UpgradeOfferKind.CharacterStat, -1, 14, 12), default];
        OwnedSpell[] owned = [new(5, 7, 1)];
        hud.Apply(100, offers, owned);
        Check(hud.Count == 3 && hud.Row(0).EndsWith("Acid \u2192 Acid + Fire") &&
            hud.Row(1) == "2. Character | Armor input +12" && hud.Row(2) == "3. Other choice",
            "offer slot order, limited conditional result and raw descriptor");
        string row = hud.Row(0), block = hud.Text;
        hud.Apply(101, offers, owned);
        Check(ReferenceEquals(row, hud.Row(0)) && ReferenceEquals(block, hud.Text) && hud.IsFresh(105, 4) && !hud.IsFresh(106, 4),
            "cached rows and monotonic expiry");
        owned[0] = new(5, 7, 8);
        hud.Apply(111, offers, owned);
        Check(hud.Row(0).EndsWith("Infuse Acid") && UpgradeOfferPresentation.ConditionalInfusion(0, 6) == 6 &&
            UpgradeOfferPresentation.ConditionalInfusion(3, 3) == 4 &&
            UpgradeOfferPresentation.ConditionalInfusion(15, 10) == 20 &&
            UpgradeOfferPresentation.ConditionalInfusion(8, 6) is null &&
            UpgradeOfferPresentation.ConditionalInfusion(0, 99) is null,
            "single and pair identity, mixed states and unknown elements");
        hud.Apply(112, new UpgradeOffer[5], owned);
        Check(hud.Count == 0, "over-limit snapshot is unavailable");
        hud.Apply(113, offers, owned);
        hud.Apply(113, offers.AsSpan(0, 2), owned);
        Check(!hud.Text.Contains("Other choice") && SpellHudPresentation.DisplayName(2) == "Necro Whirl",
            "grouped offers drop removed rows and use the verified public name");
        hud.Clear();
        Check(!hud.IsFresh(113, 0), "closed snapshot is unavailable");
        Console.WriteLine("PASS: bounded and expiring upgrade offers, raw stat inputs and conditional infusion identity.");
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }
}

