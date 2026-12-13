using System.Text;
using SpellIntelligence;

internal static class SpellIntelligenceDetailTests
{
    internal static void Run()
    {
        static IntelligenceSelection Parse(string text) => IntelligenceSelection.Parse(Encoding.ASCII.GetBytes(text));
        Check(Parse("") == new IntelligenceSelection(IntelligenceView.Enemy) &&
            Parse("spell 1\r\n") == new IntelligenceSelection(IntelligenceView.Spell, 0) &&
            Parse("element 8\n") == new IntelligenceSelection(IntelligenceView.Element, 7) &&
            Parse("element 0") == default && Parse("spell 9") == default &&
            Parse("spell 1 spell 2") == default && Parse(" spell 1") == default, "exclusive bounded selection");

        var run = new RunIdentity(7, 13);
        var clock = new ClockSnapshot(100, ClockStatus.Available, 2, 9, null);
        var roster = new SpellRosterSnapshot(100, 2, run, new(1, 2, 3, 0, 4, 4, 4, 5, 4),
            2, 1, SpellReadStatus.Available);
        OwnedSpell[] owned = { new(8, 3, 2), new(9, 1, 9) };
        StoredSpellStat[] stats =
        {
            new(0, StoredStatStatus.Available, 85, 0), new(2, StoredStatStatus.Available, .25f, 0),
            new(1, StoredStatStatus.Available, 7, 0), new(6, StoredStatStatus.Available, 3, 0),
            new(4, StoredStatStatus.Available, 0, 0), new(20, StoredStatStatus.Available, 2.5f, 1),
            new(12, StoredStatStatus.Available, 10, 1), new(13, StoredStatStatus.Available, 150, 1),
            new(40, StoredStatStatus.Available, 777, 1),
        };
        var view = new SpellIntelligenceDetail();
        var selection = new IntelligenceSelection(IntelligenceView.Spell);
        void Apply(long now, SpellRosterSnapshot snapshot, int? type = 8, SpellStatBatch status = SpellStatBatch.Available)
            => view.Apply(now, clock, run, selection, snapshot, owned, status, type, stats, 150);
        Apply(100, roster);
        string shown = view.Primary!;
        Check(shown.Contains("Stored base values") && shown.Contains("Size: 3 | PercentAdd") &&
            shown.Contains("Cast Rate: 0.25 | PercentAdd") && shown.Contains("Lifetime: 0 | PercentAdd") &&
            shown.Contains("Projectiles: 2.5 | Flat") && shown.Contains("Critical Chance: 10% | Flat") &&
            shown.Contains("Critical Damage: 150% | Flat") && !shown.Contains("777"), "raw fields, observed modes, no emitted-count inference");
        Apply(101, roster with { Tick = 101 });
        Check(ReferenceEquals(shown, view.Primary), "unchanged Stage B payload retains prepared string");
        Apply(105, roster with { Tick = 105 }, type: 9);
        Check(view.HasStats(105, 10) && !view.HasStats(111, 10), "rotating other spell cannot refresh selected batch");
        Check(!view.IsCurrent(255), "roster expires independently at its deadline");
        stats[3] = new(6, StoredStatStatus.Available, 3, 2);
        stats[4] = new(4, StoredStatStatus.Invalid);
        stats[8] = new(20, StoredStatStatus.Available, 72, 1);
        Apply(112, roster with { Tick = 112 });
        Check(view.Primary!.Contains("Size: 3 | PercentAddLogarithmic") &&
            !view.Primary.Contains("Lifetime") && !view.Primary.Contains("Projectiles"), "stored actual mode, invalid and duplicate fields");
        Apply(113, roster with { Tick = 113 }, status: SpellStatBatch.Unavailable);
        Check(!view.HasStats(113, 10), "failed selected batch cannot retain stale data");
        Apply(114, roster with { Tick = 114, SceneRun = new(8, 13) });
        Check(!view.IsCurrent(114), "scene mismatch clears roster");
        Apply(115, roster with { Tick = 115 }, type: 9);
        Check(!view.HasStats(115, 10), "new context waits for selected batch");

        selection = new(IntelligenceView.Element, 1);
        Apply(116, roster with { Tick = 116 });
        Check(view.Fallback.Contains("Hex Bomb") && view.Fallback.Contains("Acid + Lightning") &&
            view.Fallback.Contains("Ricochet resistance input 0.25"), "element view uses selected owned infusion and mixed configuration");
        string element = view.Fallback;
        Apply(117, roster with { Tick = 117 });
        Check(ReferenceEquals(view.Fallback, element) && !view.IsCurrent(267), "cached and expiring infusion projection");
        owned[1] = owned[1] with { Element = 0 };
        Apply(118, roster with { Tick = 118 });
        Check(view.Fallback.Contains("No owned infusion") && !view.Fallback.Contains("Ricochet"), "infusion changes invalidate old text");
        Check(ElementDetailConfiguration.Describe(2).Contains("x0.33 / x0.45") &&
            ElementDetailConfiguration.Describe(16).Contains("x1.5 / x2.625") &&
            ElementDetailConfiguration.Describe(20).Contains("behavior mode 0") &&
            ElementDetailConfiguration.Describe(127).Contains("unavailable"), "supported comparisons and unknown configuration");
        for (int i = 1; i <= 20; i++)
            Check(ElementDetailConfiguration.Describe(i).Contains("Configured inputs only") &&
                ElementDetailConfiguration.Describe(i).Split('\n').Length <= 7, "twenty bounded configuration summaries");
        Console.WriteLine("PASS: spell and element selection, snapshots, modes, expiry and configuration summaries.");
    }

    private static void Check(bool condition, string name)
    {
        if (!condition)
            throw new InvalidOperationException(name);
    }
}
