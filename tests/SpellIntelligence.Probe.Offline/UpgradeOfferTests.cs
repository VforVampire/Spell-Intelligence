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
        CheckArmorProjection();
        Console.WriteLine("PASS: bounded and expiring upgrade offers, raw stat inputs and conditional infusion identity.");
    }

    private static void CheckArmorProjection()
    {
        UpgradeOffer offer = new(UpgradeOfferKind.CharacterStat, -1, 14, 16);
        foreach (float amount in new[] { 16f, 26f, 36f, 50f })
        {
            var result = ArmorProjection.Calculate(100, 1350, offer with { Amount = amount });
            Check(result is ArmorProjection p && p.Before == 100 && p.After == 100 + amount &&
                p.ReductionPoints > 0 && p.FullEhpAfter > p.FullEhpBefore && p.RelativeFullEhp > 0, "supported amount");
        }
        var first = ArmorProjection.Calculate(100, 1350, offer)!.Value;
        var second = ArmorProjection.Calculate(116, 1350, offer)!.Value;
        Check(first.After == 116 && second.After == 132 && Math.Abs(first.FullEhpAfter - 2127.81445f) < .001f &&
            Math.Abs(second.FullEhpAfter - 2183.57593f) < .001f &&
            Math.Abs(first.ReductionPoints - 1.93924f) < .001f &&
            Math.Abs(second.ReductionPoints - 1.62019f) < .001f, "observed SI-T029 Armor endpoints and derived values");
        Check(ArmorProjection.Calculate(0, 1350, offer) is { FullEhpBefore: 1350 } &&
            ArmorProjection.Calculate(float.NaN, 1350, offer) is null &&
            ArmorProjection.Calculate(float.MaxValue, 1350, offer) is null &&
            ArmorProjection.Calculate(100, float.MaxValue, offer) is null &&
            ArmorProjection.Calculate(100, 0, offer) is null &&
            ArmorProjection.Calculate(100, 1350, offer with { Amount = float.PositiveInfinity }) is null &&
            ArmorProjection.Calculate(100, 1350, offer with { Amount = 17 }) is null &&
            ArmorProjection.Calculate(100, 1350, offer with { Spell = 5 }) is null &&
            ArmorProjection.Calculate(100, 1350, offer with { Identifier = 15 }) is null, "qualification and invalid inputs");

        long age = System.Diagnostics.Stopwatch.Frequency + System.Diagnostics.Stopwatch.Frequency / 4;
        var roster = new SpellRosterSnapshot(age + 10, 1, new(2, 3), new(1, 2, 3, 4, 5, 6, 7, 8, 9),
            1, 1, SpellReadStatus.Available);
        var defense = new DefenseSnapshot(roster.Tick, 1, 1, new(1, 2, 3, 4, 5, 6, 7), DefenseReason.None,
            550, 1350, false, DefenseDepletion.Active, DefenseStatGate.Complete,
            new(DefenseStatStatus.Valid, 100), default, null);
        var hud = new UpgradeOfferPresentation();
        hud.Apply(roster.Tick, [offer], []);
        hud.UpdateProjection(roster, defense);
        var (rendered, lines) = hud.Display(roster.Tick);
        Check(lines == 6 && rendered.Contains("Conditional Armor 100 \u2192 116") &&
            rendered.Contains("Full HP EHP") && rendered.Contains("No override. Other stat inputs fixed."),
            "semantic labels and assumptions");
        hud.Apply(roster.Tick, [offer], []);
        hud.UpdateProjection(roster, defense);
        Check(!hud.ProjectionRefreshed && ReferenceEquals(rendered, hud.Display(roster.Tick).Text) &&
            hud.Display(roster.Tick + age + 1).Text == hud.Text, "cached projection and paint expiry");
        foreach (DefenseSnapshot bad in new[] { defense with { Tick = 1 }, defense with { Run = 2 },
            defense with { Key = new(1, 2, 3, 4, 5, 6, 999) }, defense with { Lifecycle = null } })
        {
            hud.UpdateProjection(roster, bad);
            Check(hud.Display(roster.Tick).Text == hud.Text, "stale or incompatible defense hides projection");
        }
        hud.UpdateProjection(roster, defense);
        hud.InvalidateProjection(roster.Tick + 1, defense with { Tick = roster.Tick + 1, Lifecycle = 2 });
        Check(hud.Display(roster.Tick + 1).Text == hud.Text, "replacement invalidates pending text immediately");
        hud.Clear();
        Check(!hud.IsFresh(roster.Tick, age) && hud.Display(roster.Tick).Lines == 0, "closed lifecycle clears visibility");
        Check(SpellHudPresentation.DisplayName(6) == "Magic Missile", "build-matched public name");
        UpgradeOffer maxHp = new(UpgradeOfferKind.CharacterStat, -1, 8, 100);
        foreach (float amount in new[] {100f, 200f, 300f, 400f})
        {
            var hp = MaxHealthProjection.Calculate(100, 1350, maxHp with { Amount = amount });
            Check(hp is MaxHealthProjection p && p.After == 1350 + amount &&
                Math.Abs(p.RelativeFullEhp - amount / 1350f) < .000001f, "Max HP offer and full-health EHP");
        }
        Check(MaxHealthProjection.Calculate(100, 1350, maxHp with { Amount = 50 }) is null &&
            MaxHealthProjection.Calculate(100, float.MaxValue, maxHp) is null &&
            MaxHealthProjection.Calculate(float.NaN, 1350, maxHp) is null, "Max HP rejects unsupported inputs");
        hud.Apply(roster.Tick, [offer, maxHp, new(UpgradeOfferKind.CharacterStat, -1, 15, 6)], []);
        hud.UpdateProjection(roster, defense);
        var (comparison, _) = hud.Display(roster.Tick);
        Check(comparison.Contains("Conditional Max HP 1350 \u2192 1450") &&
            comparison.Contains("Conditional Armor 100 \u2192 116") &&
            comparison.Contains("No healing forecast.") && !comparison.Contains("Conditional Dodge"),
            "comparative output and Dodge remains a raw offer");
        Check(HudLayout.TryCreate(0, 0, 1920, 1080, 5, out var layout) &&
            layout.OfferOffset > HudLayout.SpellOffset &&
            layout.X + (layout.OfferOffset + HudLayout.SpellWidth) * layout.Scale < 1920,
            "offer column fits the right safe area");
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }
}

