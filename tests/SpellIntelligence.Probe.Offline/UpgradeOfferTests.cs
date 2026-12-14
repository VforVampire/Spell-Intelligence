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
        Check(hud.Count == 3 && hud.Row(0).Contains("Acid \u2192 Acid + Fire\n   Config | Burn input x0.33, Acid 3s") &&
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
        CheckSpellEligibility();
        CheckRotatingPresentation();
        CheckBatchedUpgradeInputs();
        CheckMaximumOfferLayout();
        CheckInfusionConfiguration();
        CheckRawFormatting();
        CheckCharacterContributions();
        Console.WriteLine("PASS: bounded and expiring upgrade offers, raw stat inputs and conditional infusion identity.");
    }

    private static void CheckCharacterContributions()
    {
        const long now = 120;
        var hud = new UpgradeOfferPresentation();
        UpgradeOffer[] cards =
        [
            new(UpgradeOfferKind.CharacterStat, -1, 0, 5),
            new(UpgradeOfferKind.CharacterStat, -1, 2, 9),
            new(UpgradeOfferKind.CharacterStat, -1, 12, 6),
            new(UpgradeOfferKind.CharacterStat, -1, 13, 20)
        ];
        OwnedSpell[] owned = [new(17, 3, 0), new(9, 2, 0)];
        var roster = new SpellRosterSnapshot(now, 1, new(2, 3),
            new(1, 2, 3, 4, 5, 6, 7, 8, 9), 2, 1, SpellReadStatus.Available);
        StoredSpellStat[] stats =
        [
            new(0, StoredStatStatus.Available, 138, 0),
            new(2, StoredStatStatus.Available, .75f, 0),
            new(12, StoredStatStatus.Available, 10, 1),
            new(13, StoredStatStatus.Available, 150, 1)
        ];
        hud.Apply(now, cards, owned);
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, stats, owned);
        var (text, lines) = hud.Display(now);
        Check(text.Contains("Talon Slash: nominal +6.9") && text.Contains("nominal +0.0675") &&
            text.Contains("nominal +6 pp") && text.Contains("nominal +20 pp") &&
            !text.Contains("Hex Bomb") && lines == text.Split('\n').Length && hud.SpellTargets == 0,
            $"character preview: {lines} lines, targets {hud.SpellTargets}. {text}");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 9, stats, owned);
        Check(hud.Display(now).Text.Contains("Hex Bomb") && !hud.Display(now).Text.Contains("Talon Slash"),
            "equal gains for different spells use distinct cache keys");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, stats, owned);
        Check(ReferenceEquals(text, hud.Display(now).Text) && hud.ProjectionState == OfferProjectionState.CacheHit,
            "rotated recipient reuses cached presentation");
        stats[2] = stats[2] with { Mode = 0 };
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, stats, owned);
        Check(!hud.Display(now).Text.Contains("nominal +6 pp") && hud.Display(now).Text.Contains("Conditional gain unavailable"),
            "wrong reducer mode invalidates the relevant row");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 15, stats, owned);
        Check(!hud.Display(now).Text.Contains("nominal"), "unowned sample never inherits cached gains");
        hud.UpdateProjection(roster with { Tick = now + 1 }, default, SpellStatBatch.Available, 17, stats, owned);
        Check(!hud.Display(now + 1).Text.Contains("nominal"), "mismatched snapshot falls back to raw offers");
        Check(!SpellUpgradeContribution.SupportsCharacter(cards[0] with { Amount = 6 }) &&
            !SpellUpgradeContribution.SupportsCharacter(cards[0] with { Spell = 17 }) &&
            !SpellUpgradeContribution.SupportsCharacter(cards[0] with { Identifier = 20 }) &&
            !SpellUpgradeContribution.SupportsCharacter(cards[0] with { Identifier = 6, Amount = 12 }),
            "unverified tiers, wrong target class and projectile or logarithmic cards remain raw");
    }

    private static void CheckInfusionConfiguration()
    {
        int[] cores = [1, 3, 6, 10, 15];
        int[,] pairs =
        {
            { 2, 5, 8, 12, 17 },
            { 5, 4, 9, 14, 18 },
            { 8, 9, 7, 13, 19 },
            { 12, 14, 13, 11, 20 },
            { 17, 18, 19, 20, 16 }
        };
        for (int i = 0; i < cores.Length; i++)
        {
            Check(UpgradeOfferPresentation.ConditionalInfusion(0, cores[i]) == cores[i] &&
                ElementIntelligence.OfferConfiguration(cores[i]) is not null, "uninfused core result");
            for (int j = 0; j < cores.Length; j++)
                Check(UpgradeOfferPresentation.ConditionalInfusion(cores[i], cores[j]) == pairs[i, j] &&
                    ElementIntelligence.OfferConfiguration(pairs[i, j]) is not null, "ordered core pair result");
        }
        Check(ElementIntelligence.OfferConfiguration(0) is null && ElementIntelligence.OfferConfiguration(99) is null,
            "unknown and uninfused results carry no configuration");

        const long now = 120;
        var hud = new UpgradeOfferPresentation();
        UpgradeOffer fire = new(UpgradeOfferKind.Infusion, 15, 1, 0);
        OwnedSpell[] owned = [new(15, 3, 1)];
        UpgradeOffer[] cards =
        [
            fire, new(UpgradeOfferKind.SpellStat, 15, 0, 10),
            new(UpgradeOfferKind.CharacterStat, -1, 14, 26), new(UpgradeOfferKind.CharacterStat, -1, 8, 100)
        ];
        var roster = new SpellRosterSnapshot(now, 1, new(2, 3),
            new(1, 2, 3, 4, 5, 6, 7, 8, 9), 1, 1, SpellReadStatus.Available);
        var defense = new DefenseSnapshot(now, 1, 1, new(1, 2, 3, 4, 5, 6, 7), DefenseReason.None,
            550, 1350, false, DefenseDepletion.Active, DefenseStatGate.Complete,
            new(DefenseStatStatus.Valid, 112), default, null);
        StoredSpellStat[] stats = [new(0, StoredStatStatus.Available, 118.5f, 0)];
        hud.Apply(now, cards, owned);
        Check(hud.Display(now).Lines == 5 &&
            hud.Row(0).Contains("Vengeful Sprout | Fire \u2192 Double Fire\n   Config | Burn x0.33 \u2192 x0.45, 3 \u2192 5 at 0.5s"),
            "configured Fire comparison and shared public recipient");
        hud.UpdateProjection(roster, defense, SpellStatBatch.Available, 15, stats);
        var (text, lines) = hud.Display(now);
        Check(lines == text.Split('\n').Length && text.Contains("+11.85 Damage") &&
            text.Contains("Conditional Max HP") && text.Contains("Conditional Armor") &&
            HudLayout.SpellRowsTop + lines * HudLayout.OfferLineHeight <= HudLayout.SpellBottom,
            "configuration rows preserve mixed projection geometry and semantics");
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1024; i++)
        {
            hud.Apply(now, cards, owned);
            hud.UpdateProjection(roster, defense, SpellStatBatch.Available, 15, stats);
        }
        Check(bytes == GC.GetAllocatedBytesForCurrentThread() && ReferenceEquals(text, hud.Display(now).Text),
            "unchanged mixed elemental offers allocate no text");
        Check(hud.Display(now + System.Diagnostics.Stopwatch.Frequency * 2).Lines == 7 &&
            hud.Display(now + System.Diagnostics.Stopwatch.Frequency * 2).Text.Contains("Config | Burn"),
            "defense expiry leaves the independently qualified spell presentation and infusion row");
        owned[0] = owned[0] with { Element = 2 };
        hud.Apply(now, cards, owned);
        Check(hud.Display(now).Lines == 4 && hud.Row(0).EndsWith("Infuse Fire"), "double input is unsupported");
        hud.Apply(now, [fire], [new(17, 1, 1)]);
        Check(hud.Display(now).Lines == 1 && !hud.Text.Contains("Config"), "non-owned target shows no configuration");
        hud.Apply(now, [fire with { Identifier = 4 }], [new(15, 3, 1)]);
        Check(hud.Display(now).Lines == 1 && !hud.Text.Contains("Config"), "non-core offer shows no configuration");
        hud.Apply(now, [fire with { Identifier = 15 }], [new(15, 3, 15)]);
        Check(hud.Display(now).Lines == 2 && hud.Text.Contains("Corruption x1.5 \u2192 x2.625") &&
            !hud.IsFresh(now + 2, 1), "conditional Dark comparison follows ordinary offer expiry");
        hud.Clear();
        Check(hud.Display(now).Lines == 0, "closing clears elemental offer visibility");
    }

    private static void CheckRawFormatting()
    {
        var hud = new UpgradeOfferPresentation();
        UpgradeOffer[] offers = [new(UpgradeOfferKind.SpellStat, 9, 10, 1.25f)];
        var culture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
            hud.Apply(1, offers, []);
            Check(hud.Text == "1. Hex Bomb | Stat 10 input +1.25", "public name and invariant fractional input");
            offers[0] = offers[0] with { Amount = -1.25f };
            hud.Apply(2, offers, []);
            Check(hud.Text == "1. Hex Bomb | Stat 10 input -1.25", "negative fallback input");
            offers[0] = offers[0] with { Amount = 0 };
            hud.Apply(3, offers, []);
            Check(hud.Text == "1. Hex Bomb | Stat 10 input 0", "zero fallback input");
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = culture; }

        void Refresh(int i)
        {
            offers[0] = offers[0] with { Amount = (i & 1) == 0 ? 1.25f : -1.25f };
            hud.Apply(i, offers, []);
        }
        Refresh(0);
        Refresh(1);
        string reference = hud.Text;
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1024; i++)
            GC.KeepAlive(new string(reference.AsSpan()));
        long oneStringPerRefresh = GC.GetAllocatedBytesForCurrentThread() - before;
        before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1024; i++)
            Refresh(i);
        long refreshBytes = GC.GetAllocatedBytesForCurrentThread() - before;
        Check(refreshBytes == oneStringPerRefresh,
            $"single-row fallback refresh allocated {refreshBytes} bytes, expected {oneStringPerRefresh}");
        before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 1024; i++)
            hud.Apply(i, offers, []);
        Check(GC.GetAllocatedBytesForCurrentThread() == before, "unchanged raw offers allocate nothing");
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

        UpgradeOffer slash = new(UpgradeOfferKind.SpellStat, 17, 0, 10);
        StoredSpellStat damage = new(0, StoredStatStatus.Available, 138, 0);
        var inputs = new[] { damage };
        foreach (var (amount, expected) in new[] { (10f, 13.8), (15f, 20.7), (25f, 34.5), (35f, 48.3) })
            Check(SpellUpgradeContribution.Calculate(slash with { Amount = amount }, SpellStatBatch.Available, 17, inputs) == expected,
                "ordinary Talon Slash raw Damage points scale the stored PercentAdd base");
        Check(SpellUpgradeContribution.Calculate(slash with { Identifier = 2 }, SpellStatBatch.Available, 17,
                [new(2, StoredStatStatus.Available, .75f, 0)]) == .075 &&
            SpellUpgradeContribution.Calculate(slash with { Identifier = 6 }, SpellStatBatch.Available, 17,
                [new(6, StoredStatStatus.Available, 3, 2)]) is null, "linear FireRate supported and logarithmic Size unavailable");
        Check(SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Available, 17,
                [damage with { Base = 0 }]) == 0 &&
            SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Unavailable, 17, inputs) is null &&
            SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Available, 5, inputs) is null &&
            SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Available, 17, [damage, damage]) is null &&
            SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Available, 17, [damage, default]) is null &&
            SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Available, 17, [damage with { Mode = 1 }]) is null &&
            SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Available, 17, [damage with { Mode = 2 }]) is null &&
            SpellUpgradeContribution.Calculate(slash, SpellStatBatch.Available, 17, [damage with { Base = float.NaN }]) is null &&
            SpellUpgradeContribution.Calculate(slash with { Identifier = 2 }, SpellStatBatch.Available, 17, inputs) is null &&
            SpellUpgradeContribution.Calculate(slash with { Kind = UpgradeOfferKind.CharacterStat }, SpellStatBatch.Available, 17, inputs) is null,
            "unavailable, mismatched, ambiguous and unsupported spell inputs remain raw");
        hud.Apply(roster.Tick, [slash, offer, maxHp], []);
        hud.UpdateProjection(roster, defense, SpellStatBatch.Available, 17, inputs);
        string mixed = hud.Display(roster.Tick).Text;
        Check(hud.ProjectionState == OfferProjectionState.Refreshed &&
            mixed.Contains("Talon Slash") && mixed.Contains("Conditional stat gain +13.8 Damage") &&
            mixed.Contains("Conditional Max HP") && mixed.Contains("Conditional Armor") &&
            mixed.Contains("No override") && mixed.Contains("Base and other inputs fixed."),
            "mixed projections have independent inputs and clear assumptions");
        hud.Apply(roster.Tick, [slash, offer, maxHp], []);
        hud.UpdateProjection(roster, defense, SpellStatBatch.Available, 17, inputs);
        Check(hud.ProjectionState == OfferProjectionState.CacheHit &&
            ReferenceEquals(mixed, hud.Display(roster.Tick).Text), "actual cache hit reuses mixed text");
        hud.InvalidateProjection(roster.Tick + 1, defense with { Tick = roster.Tick + 1, Run = 2 });
        var spellOnly = hud.Display(roster.Tick + 1).Text;
        Check(spellOnly.Contains("Conditional stat gain +13.8 Damage") && !spellOnly.Contains("Conditional Armor") &&
            !spellOnly.Contains("Conditional Max HP"), "defense invalidation preserves independent spell result");
        hud.UpdateProjection(roster, defense with { Tick = 1 }, SpellStatBatch.Available, 5, inputs);
        Check(hud.DefenseStatus == DefenseProjectionStatus.Stale && hud.ProjectionState == OfferProjectionState.Ineligible &&
            hud.Display(roster.Tick).Text.Contains("Conditional gain unavailable") &&
            hud.SpellStatus == SpellProjectionStatus.OtherTarget, "stale defense and rotated spell downgrade to raw offers");
        hud.Clear();
        Check(hud.Display(roster.Tick).Lines == 0, "lifecycle closes all projection variants");
    }

    private static void CheckSpellEligibility()
    {
        int admitted = 0;
        for (int spell = 0; spell < 27; spell++)
        for (int stat = 0; stat <= 40; stat++)
        {
            float[] amounts = (spell, stat) switch
            {
                (_, 0 or 2) => [10, 15, 25, 35],
                (23, 1) => [10, 15, 20, 25],
                (1 or 13 or 26, 1) => [10, 15, 25, 35],
                (6, 4) => [16, 27, 38],
                (2 or 7 or 12 or 16 or 19 or 24 or 25, 4) => [10, 15, 25, 35],
                _ => []
            };
            if (amounts.Length > 0)
                admitted++;
            StoredSpellStat[] stats = [new(stat, StoredStatStatus.Available, 100, 0)];
            for (int amount = -1; amount <= 51; amount++)
            {
                var offer = new UpgradeOffer(UpgradeOfferKind.SpellStat, spell, stat, amount);
                bool supported = amounts.Contains(amount);
                Check(SpellUpgradeContribution.Supports(offer) == supported &&
                    SpellUpgradeContribution.Calculate(offer, SpellStatBatch.Available, spell, stats) ==
                        (supported ? (double?)amount : null), $"matrix type {spell}, stat {stat}, input {amount}");
            }
        }
        Check(admitted == 66, "66 pairs in the pinned eligibility matrix");
        foreach (float bad in new[] { float.NaN, float.PositiveInfinity, 10.01f })
            Check(!SpellUpgradeContribution.Supports(new(UpgradeOfferKind.SpellStat, 0, 0, bad)), "invalid offer amount");
        foreach (int bad in new[] { -1, 27, int.MaxValue })
            Check(!SpellUpgradeContribution.Supports(new(UpgradeOfferKind.SpellStat, bad, 0, 10)), "unknown target");
        Check(!SpellUpgradeContribution.Supports(new(UpgradeOfferKind.Infusion, 0, 0, 10)), "exact ordinary card kind");
    }

    private static void CheckRotatingPresentation()
    {
        var hud = new UpgradeOfferPresentation();
        var roster = new SpellRosterSnapshot(100, 1, new(2, 3), new(1, 2, 3, 4, 5, 6, 7, 8, 9),
            3, 1, SpellReadStatus.Available);
        UpgradeOffer[] cards = [new(UpgradeOfferKind.SpellStat, 1, 1, 15),
            new(UpgradeOfferKind.SpellStat, 2, 4, 25), new(UpgradeOfferKind.SpellStat, 5, 6, 25)];
        OwnedSpell[] owned = [new(1, 1, 0), new(2, 2, 0), new(5, 1, 0)];
        hud.Apply(roster.Tick, cards, owned);
        Check(hud.SpellTargets == ((1u << 1) | (1u << 2)), "only eligible offers prioritize a target");
        Check(!hud.Display(roster.Tick).Text.Contains("gain"), "apply does not publish stale projections");
        StoredSpellStat range = new(1, StoredStatStatus.Available, 8, 0);
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 1, [range]);
        string first = hud.Display(roster.Tick).Text;
        Check(first.Contains("+1.2 Range") && first.Contains("gain unavailable") &&
            hud.SpellStatus == (SpellProjectionStatus.Ready | SpellProjectionStatus.OtherTarget),
            "show only the same-update spell contribution");
        roster = roster with { Tick = 101 };
        hud.Apply(roster.Tick, cards, owned);
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 2, [new(4, StoredStatStatus.Available, 1.5f, 0)]);
        string second = hud.Display(roster.Tick).Text;
        Check(second.Contains("+0.375 Lifetime") && !second.Contains("+1.2 Range"), "rotate to the new sample");
        roster = roster with { Tick = 102 };
        hud.Apply(roster.Tick, cards, owned);
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 1, [range]);
        Check(hud.ProjectionState == OfferProjectionState.CacheHit && ReferenceEquals(first, hud.Display(roster.Tick).Text),
            "revisited target reuses rendered text after fresh calculation");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 1, [range with { Mode = 1 }]);
        Check(hud.ProjectionState == OfferProjectionState.Ineligible &&
            hud.SpellStatus == (SpellProjectionStatus.InvalidStat | SpellProjectionStatus.OtherTarget) &&
            !hud.Display(roster.Tick).Text.Contains("+1.2 Range"), "mode rejection suppresses cached value");
        hud.UpdateProjection(roster with { Tick = 103 }, default, SpellStatBatch.Available, 1, [range]);
        Check(hud.Display(103).Text == hud.Text, "mismatched update tick hides projection text");
        hud.Clear();
        Check(hud.Display(103).Lines == 0, "closed panel clears visibility");
    }

    private static void CheckBatchedUpgradeInputs()
    {
        UpgradeOffer[] cards = [new(UpgradeOfferKind.SpellStat, 17, 0, 10),
            new(UpgradeOfferKind.SpellStat, 17, 0, 15), new(UpgradeOfferKind.SpellStat, 17, 2, 15),
            new(UpgradeOfferKind.SpellStat, 17, 6, 15)];
        StoredSpellStat[] stats = [new(0, StoredStatStatus.Available, 138, 0),
            new(2, StoredStatStatus.Available, .75f, 0)];
        var roster = new SpellRosterSnapshot(100, 1, new(2, 3), new(1, 2, 3, 4, 5, 6, 7, 8, 9),
            1, 1, SpellReadStatus.Available);
        OwnedSpell[] owned = [new(17, 4, 0)];
        var hud = new UpgradeOfferPresentation();
        hud.Apply(roster.Tick, cards, owned);
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, stats);
        string text = hud.Display(roster.Tick).Text;
        Check(text.Contains("+13.8 Damage") && text.Contains("+20.7 Damage") &&
            text.Contains("+0.1125 Cast rate") && !text.Contains("gain +0 Size"), "one batch supports repeated stat cards");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, stats);
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 4096; i++)
        {
            hud.Apply(roster.Tick, cards, owned);
            hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, stats);
        }
        Check(GC.GetAllocatedBytesForCurrentThread() == bytes && hud.ProjectionState == OfferProjectionState.CacheHit &&
            ReferenceEquals(text, hud.Display(roster.Tick).Text), "stable positive offer allocates no managed text");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, [stats[0], stats[1] with { Base = .875f }]);
        Check(hud.ProjectionState == OfferProjectionState.Refreshed &&
            hud.Display(roster.Tick).Text.Contains("+0.13125 Cast rate"), "a later changed gain refreshes the same variant");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, [stats[0]]);
        Check(hud.ProjectionState == OfferProjectionState.Refreshed &&
            !hud.Display(roster.Tick).Text.Contains("+0.13125"), "a later unavailable gain replaces the previous number");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, [stats[0]]);
        Check(hud.ProjectionState == OfferProjectionState.CacheHit, "equal NaN slots reuse the cached variant");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, [stats[0], stats[0], stats[1]]);
        text = hud.Display(roster.Tick).Text;
        Check(!text.Contains("gain +13.8") && text.Contains("+0.1125 Cast rate") &&
            hud.SpellStatus == (SpellProjectionStatus.InvalidStat | SpellProjectionStatus.Ready),
            "a duplicate invalidates only that stat");
        hud.UpdateProjection(roster, default, SpellStatBatch.Available, 17, [stats[0], stats[1], default]);
        Check(hud.ProjectionState == OfferProjectionState.Ineligible &&
            !hud.Display(roster.Tick).Text.Contains("Conditional stat gain"),
            "unreadable identifier fails the entire batch");
    }

    private static void CheckMaximumOfferLayout()
    {
        var hud = new UpgradeOfferPresentation();
        var cards = new UpgradeOffer[UpgradeOfferPresentation.Limit];
        Array.Fill(cards, new UpgradeOffer(UpgradeOfferKind.CharacterStat, -1, 14, 16));
        long now = System.Diagnostics.Stopwatch.Frequency;
        var roster = new SpellRosterSnapshot(now, 1, new(2, 3),
            new(1, 2, 3, 4, 5, 6, 7, 8, 9), 0, 1, SpellReadStatus.Available);
        var defense = new DefenseSnapshot(now, 1, 1, new(1, 2, 3, 4, 5, 6, 7), DefenseReason.None,
            550, 1350, false, DefenseDepletion.Active, DefenseStatGate.Complete,
            new(DefenseStatStatus.Valid, 100), default, null);
        hud.Apply(now, cards, []);
        hud.UpdateProjection(roster, defense);
        var (text, lines) = hud.Display(now);
        Check(lines == 18 && text.Split('\n').Length == lines &&
            HudLayout.SpellRowsTop + lines * HudLayout.OfferLineHeight <= HudLayout.SpellBottom,
            "four projected Armor offers fit the bounded right-edge geometry");
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }
}

