using System.Globalization;
using SpellIntelligence;

internal static class SpellHudTests
{
    internal static void Run()
    {
        var hud = new SpellHudPresentation();
        var snapshot = new SpellRosterSnapshot(100, 1, new(4, 7),
            new(11, 12, 13, 0, 21, 22, 23, 14, 24), 2, 1, SpellReadStatus.Available);
        OwnedSpell[] roster = { new(5, 8, 1), new(14, 3, 12) };
        StoredSpellStat[] values = { new(0, StoredStatStatus.Available, 320, 0),
            new(2, StoredStatStatus.Available, 0.5f, 0), new(6, StoredStatStatus.Available, 1, 2) };

        CultureInfo old = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            hud.Apply(snapshot, roster, SpellStatBatch.Available, 5, values);
        }
        finally { CultureInfo.CurrentCulture = old; }
        Check(hud.Count == 2 && hud.Row(0) == "Phantom Blades L8 | Fire" && hud.Row(1) == "Arrow L3 | Fire + Ice",
            "owned display identity and composition");
        Check(hud.Row(0, 100, 4).EndsWith("320 / 0.5 / 1") &&
            hud.Configuration == "Infusion config | Burn x0.33, 3 at 0.5s", "independent stored and configured context");
        string first = hud.Row(0, 100, 4);
        hud.Apply(snapshot with { Tick = 101 }, roster, SpellStatBatch.Available, 14, values);
        Check(ReferenceEquals(first, hud.Row(0, 101, 4)) && hud.Row(1, 101, 4).EndsWith("320 / 0.5 / 1") &&
            hud.IsFresh(102, 2) && !hud.IsFresh(104, 2), "rotation populates second spell without relabeling first");
        Check(hud.Row(0, 105, 4) == hud.Row(0) && hud.Row(1, 105, 4) != hud.Row(1), "independent expiration");
        hud.Apply(snapshot with { Tick = 101 }, roster, SpellStatBatch.Available, 5, values);
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 4096; i++)
            hud.Apply(snapshot with { Tick = 101 }, roster, SpellStatBatch.Available, 5, values);
        Check(GC.GetAllocatedBytesForCurrentThread() == bytes, "steady cached rows allocate no managed bytes");

        hud.Apply(snapshot, roster, SpellStatBatch.Changed, 5, values);
        Check(hud.Row(0, 101, 4) == hud.Row(0) && hud.Row(1, 101, 4) != hud.Row(1),
            "failed focused batch clears only its slot");
        hud.Apply(snapshot, roster, SpellStatBatch.Available, 5,
            [new(0, StoredStatStatus.Duplicate), new(2, StoredStatStatus.Available, 0, 0)]);
        Check(hud.Row(0, 100, 0).EndsWith("-- / 0 / --"), "missing and duplicate differ from observed zero");
        roster[0] = roster[0] with { Level = 9 };
        hud.Apply(snapshot, roster, SpellStatBatch.Available, 14, values);
        Check(hud.Row(0, 100, 0) == "Phantom Blades L9 | Fire", "upgrade invalidates focused storage");
        hud.Apply(snapshot, roster, SpellStatBatch.Available, 5, values);
        hud.Apply(snapshot with { SceneRun = new(5, 8) }, roster, SpellStatBatch.Available, 14, values);
        Check(hud.Row(0, 100, 0) == hud.Row(0), "scene boundary invalidates same roster");
        hud.Apply(snapshot with { Status = SpellReadStatus.OwnerUnavailable }, roster, SpellStatBatch.Available, 5, values);
        Check(hud.Count == 0 && hud.Empty == "Spell roster unavailable", "owner failure clears old roster");
        hud.Apply(snapshot with { Count = 0 }, [], SpellStatBatch.NoRepresentative, null, []);
        Check(hud.Count == 0 && hud.Empty == "No owned spells", "confirmed empty roster differs from unavailable");
        hud.Apply(snapshot with { Count = 1 }, [new(11, 7, 0)], SpellStatBatch.NoRepresentative, null, []);
        Check(hud.Row(0) == "Chthonic Charge L7 | None", "corroborated Mine display name");
        hud.Clear();
        Check(!hud.IsFresh(100, 4), "run exit clears display");

        Check(HudLayout.TryCreate(0, 0, 1920, 1080, 5, out var wide) && wide.ShowSpells &&
            wide.X + HudLayout.SpellOffset > wide.X + 12 + HudLayout.DetailWidth &&
            wide.Y + HudLayout.DetailBottom <= 308, "two-column separation and shortened left footprint");
        Check(HudLayout.TryCreate(0, 0, 340, 360, 5, out var narrow) && narrow.ShowDetails &&
            !narrow.ShowSpells, "small display prioritizes the accepted left panels");
        Check(ElementIntelligence.Name(99) == "Unknown" && ElementIntelligence.ConfigurationLine(99) == "" &&
            ElementIntelligence.ConfigurationLine(16) == "Infusion config | Corruption x2.625", "element fallback and pinned factor");
        CheckRecordedShares();
        CheckCachedMultilineRows();
        Console.WriteLine("PASS: spell HUD ownership, independent stored detail freshness and compact layout.");
    }

    private static void CheckRecordedShares()
    {
        long second = System.Diagnostics.Stopwatch.Frequency;
        var hud = new SpellHudPresentation();
        var owner = new SpellOwnerKey(11, 12, 13, 0, 21, 22, 23, 14, 24);
        var snapshot = new SpellRosterSnapshot(5 * second, 1, new(4, 7), owner, 2, 1, SpellReadStatus.Available);
        OwnedSpell[] spells = [new(17, 4, 0), new(24, 2, 0)];
        StoredSpellStat[] values = [new(0, StoredStatStatus.Available, 138, 0)];
        hud.Apply(snapshot, spells, SpellStatBatch.Available, 17, values, 0);
        Check(hud.Header(snapshot.Tick).Contains("Share n/a") &&
            hud.Row(0, snapshot.Tick, 0).EndsWith("Recorded dmg 0"), "missing spell cannot shrink denominator");
        snapshot = snapshot with { Tick = 6 * second };
        hud.Apply(snapshot, spells, SpellStatBatch.Available, 24, values, 0);
        Check(hud.Header(snapshot.Tick).Contains("Zero total") &&
            hud.Row(1, snapshot.Tick, second).StartsWith("Wicked Buzzsaw"), "zero total and build-matched name");
        hud.Apply(snapshot, spells, SpellStatBatch.Available, 17, values, 25879);
        Check(hud.Row(0, snapshot.Tick, second).EndsWith("Recorded dmg 25.9k (~100%)") &&
            hud.Row(1, snapshot.Tick, second).EndsWith("Recorded dmg 0 (~0%)"),
            "qualified zero counts in a nonzero total");
        hud.Apply(snapshot with { Tick = snapshot.Tick + 1 }, spells, SpellStatBatch.Available, 17, values, 25693.14f);
        Check(hud.RecordedDamageDelta == (double)25693.14f - 25879, "signed decline is retained");
        hud.Apply(snapshot with { Tick = snapshot.Tick + 2 }, spells, SpellStatBatch.Available, 17, values, 33507.434f);
        string display = hud.Row(0, snapshot.Tick + 2, second);
        hud.Apply(snapshot with { Tick = snapshot.Tick + 3 }, spells, SpellStatBatch.Available, 17, values, 33508);
        Check(ReferenceEquals(display, hud.Row(0, snapshot.Tick + 3, second)) && display.Contains("33.5k"),
            "unchanged formatted counter and share reuse text");
        hud.Apply(snapshot with { Tick = snapshot.Tick + 4 }, spells, SpellStatBatch.Available, 24, values, 386);
        hud.Apply(snapshot with { Tick = snapshot.Tick + 5 }, spells, SpellStatBatch.Available, 24, values, 385.504f);
        Check(hud.RecordedDamageDelta == (double)385.504f - 386 &&
            hud.Row(1, snapshot.Tick + 5, second).Contains("(~1.1%)"), "second decline and approximate share");
        string shared = hud.Row(1, snapshot.Tick + 5, 5 * second);
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 4096; i++)
            hud.Apply(snapshot with { Tick = snapshot.Tick + 5 }, spells, SpellStatBatch.Available, 24, values, 385.504f);
        Check(GC.GetAllocatedBytesForCurrentThread() == bytes, "unchanged share and total allocate no text");
        string expired = hud.Row(1, snapshot.Tick + 3 * second + 6, 5 * second);
        Check(shared != expired && expired.EndsWith("Recorded dmg 385.5") &&
            hud.Header(snapshot.Tick + 3 * second + 6).Contains("Share n/a"), "shares expire at paint independently of totals");

        long next = snapshot.Tick + 2 * second + 4;
        hud.Apply(snapshot with { Tick = next }, spells, SpellStatBatch.Available, 24, values, 400);
        Check(hud.Header(next).Contains("Share n/a"), "fresh samples exceeding skew cannot be compared");
        hud.Apply(snapshot with { Tick = next, Owner = owner with { Stats = 999 } }, spells,
            SpellStatBatch.Available, 17, values, 10);
        Check(hud.RecordedDamageDelta is null && hud.Header(next).Contains("Share n/a"),
            "owner change invalidates prior counters");
        var current = snapshot with { Tick = next, Owner = owner with { Stats = 999 }, Revision = 2 };
        hud.Apply(current, spells, SpellStatBatch.Available, 24, values, 20);
        Check(hud.Header(next).Contains("Share n/a"), "new roster revision requires a full resample");
        hud.Apply(current, spells, SpellStatBatch.Available, 17, values, 10);
        Check(hud.Header(next).Contains("~Recorded share"), "both compatible counters qualify");
        hud.Apply(current, spells, SpellStatBatch.Available, 24, values, float.PositiveInfinity);
        Check(hud.Header(next).Contains("Share n/a") && !hud.Row(1, next, second).Contains("Recorded dmg"),
            "unavailable current counter clears its slot and denominator");
        hud.Apply(current, spells, SpellStatBatch.Available, 24, values, 20);
        spells[0] = spells[0] with { Level = 5 };
        hud.Apply(current, spells, SpellStatBatch.Available, 24, values, 20);
        Check(hud.Header(next).Contains("Share n/a"), "changed spell level invalidates held sample");
        hud.Clear();
        Check(hud.Count == 0 && hud.RecordedDamageDelta is null, "run exit clears analytics");
    }

    private static void CheckCachedMultilineRows()
    {
        long second = System.Diagnostics.Stopwatch.Frequency;
        var hud = new SpellHudPresentation();
        var roster = new SpellRosterSnapshot(10 * second, 1, new(4, 7),
            new(11, 12, 13, 0, 21, 22, 23, 14, 24), SpellRosterProvider.Limit, 1, SpellReadStatus.Available);
        OwnedSpell[] spells = Enumerable.Range(0, SpellRosterProvider.Limit).Select(i => new OwnedSpell(i, 1, 1)).ToArray();
        StoredSpellStat[] stats = [new(0, StoredStatStatus.Available, 138, 0)];
        for (int i = 0; i < spells.Length; i++)
            hud.Apply(roster, spells, SpellStatBatch.Available, i, stats, 500 + i);
        string block = hud.CachedRows(roster.Tick)!;
        Check(block.Split('\n').Length == 2 * SpellRosterProvider.Limit &&
            block.Split('\n').Where((_, i) => i % 2 == 0).SequenceEqual(spells.Select((_, i) => hud.Row(i))) &&
            block.Contains("~12.") && HudLayout.SpellRowsTop + HudLayout.SpellRowHeight * spells.Length + 20 <= HudLayout.SpellBottom,
            "maximum roster block includes all rows and leaves room for infusion text");
        hud.Apply(roster, spells, SpellStatBatch.Available, spells.Length - 1, stats, 507);
        Check(ReferenceEquals(block, hud.CachedRows(roster.Tick)), "unchanged combined text is reused");
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 4096; i++)
        {
            hud.Apply(roster, spells, SpellStatBatch.Available, spells.Length - 1, stats, 507);
            _ = hud.CachedRows(roster.Tick);
        }
        Check(GC.GetAllocatedBytesForCurrentThread() == bytes, "steady cache preparation and paint selection allocate nothing");
        long shareExpired = roster.Tick + 3 * second + 1;
        Check(hud.CachedRows(shareExpired) is null && hud.Row(0, shareExpired, 5 * second).Contains("Recorded dmg") &&
            !hud.Row(0, shareExpired, 5 * second).Contains("(~"), "share expires before stored detail");

        long next = roster.Tick + 4 * second;
        hud.Apply(roster with { Tick = next }, spells, SpellStatBatch.Available, 1, stats, 510);
        Check(hud.CachedRows(next) is not null && hud.CachedRows(roster.Tick + 5 * second + 1) is null &&
            hud.Row(0, roster.Tick + 5 * second + 1, 5 * second) == hud.Row(0) &&
            hud.Row(1, roster.Tick + 5 * second + 1, 5 * second) != hud.Row(1), "fallback preserves independent detail expiry");
        hud.Apply(roster with { Tick = next + 1 }, spells, SpellStatBatch.Available, 0, stats, 500, prepareBlock: false);
        Check(hud.CachedRows(next + 1) is null && hud.Row(0, next + 1, 5 * second).Contains("Recorded dmg"),
            "skip block preparation while offers are shown, preserve row fallback");
        hud.Apply(roster with { Tick = next + 2, Revision = 2 }, spells, SpellStatBatch.Available, 1, stats, 510);
        string newBlock = hud.CachedRows(next + 2)!;
        Check(newBlock.StartsWith(hud.Row(0) + "\n\n") && CountOccurrences(newBlock, "Recorded dmg") == 1,
            "missing rows reserve spacing and prior revision contributes no details");
        hud.Clear();
        Check(hud.CachedRows(next + 2) is null, "clear prevents drawing any prior block");
    }

    private static int CountOccurrences(string text, string value) =>
        text.Split(value, StringSplitOptions.None).Length - 1;

    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }
}

