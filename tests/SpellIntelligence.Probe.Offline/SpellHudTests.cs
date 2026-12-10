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
        Check(hud.StatHeading == "Stored base | Phantom Blades" && hud.Stats == "Dmg 320 | Rate 0.5 | Size 1" &&
            hud.Configuration == "Infusion config | Burn x0.33, 3 at 0.5s", "independent stored and configured context");
        string first = hud.Row(0), stats = hud.Stats;
        hud.Apply(snapshot with { Tick = 101 }, roster, SpellStatBatch.Available, 14, values);
        Check(ReferenceEquals(first, hud.Row(0)) && ReferenceEquals(stats, hud.Stats) &&
            hud.IsFresh(102, 2) && !hud.IsFresh(104, 2), "rotation keeps readable focus and applies roster expiry");
        Check(hud.HasFreshStats(104, 4) && !hud.HasFreshStats(105, 4), "rotation does not refresh stored sample age");
        long bytes = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 4096; i++)
            hud.Apply(snapshot, roster, SpellStatBatch.Available, 5, values);
        Check(GC.GetAllocatedBytesForCurrentThread() == bytes, "steady cached rows allocate no managed bytes");

        hud.Apply(snapshot, roster, SpellStatBatch.Changed, 5, values);
        Check(!hud.HasFreshStats(100, 0) && hud.Count == 2, "failed focused stat batch hides only stored values");
        hud.Apply(snapshot, roster, SpellStatBatch.Available, 5,
            [new(0, StoredStatStatus.Duplicate), new(2, StoredStatStatus.Available, 0, 0)]);
        Check(hud.Stats == "Dmg -- | Rate 0 | Size --", "missing and duplicate are distinct from observed zero");
        roster[0] = roster[0] with { Level = 9 };
        hud.Apply(snapshot, roster, SpellStatBatch.Available, 14, values);
        Check(!hud.HasFreshStats(100, 0) && hud.Row(0) == "Phantom Blades L9 | Fire", "upgrade invalidates focused storage");
        hud.Apply(snapshot, roster, SpellStatBatch.Available, 5, values);
        hud.Apply(snapshot with { SceneRun = new(5, 8) }, roster, SpellStatBatch.Available, 14, values);
        Check(!hud.HasFreshStats(100, 0), "scene boundary invalidates focus even with identical roster");
        hud.Apply(snapshot with { Status = SpellReadStatus.OwnerUnavailable }, roster, SpellStatBatch.Available, 5, values);
        Check(hud.Count == 0 && hud.Empty == "Spell roster unavailable", "owner failure clears old roster");
        hud.Apply(snapshot with { Count = 0 }, [], SpellStatBatch.NoRepresentative, null, []);
        Check(hud.Count == 0 && hud.Empty == "No owned spells", "confirmed empty roster differs from unavailable");
        hud.Apply(snapshot with { Count = 1 }, [new(11, 7, 0)], SpellStatBatch.NoRepresentative, null, []);
        Check(hud.Row(0) == "Chthonic Charge L7 | None", "corroborated Mine display name");
        hud.Clear();
        Check(!hud.IsFresh(100, 4) && !hud.HasFreshStats(100, 4), "run exit clears display");

        Check(HudLayout.TryCreate(0, 0, 1920, 1080, 5, out var wide) && wide.ShowSpells &&
            wide.X + HudLayout.SpellOffset > wide.X + 12 + HudLayout.DetailWidth &&
            wide.Y + HudLayout.DetailBottom <= 308, "two-column separation and shortened left footprint");
        Check(HudLayout.TryCreate(0, 0, 340, 360, 5, out var narrow) && narrow.ShowDetails &&
            !narrow.ShowSpells, "small display prioritizes the accepted left panels");
        Check(ElementIntelligence.Name(99) == "Unknown" && ElementIntelligence.ConfigurationLine(99) == "" &&
            ElementIntelligence.ConfigurationLine(16) == "Infusion config | Corruption x2.625", "element fallback and pinned factor");
        Console.WriteLine("PASS: spell HUD ownership, stable focus, expiry, stored provenance and compact layout.");
    }

    private static void Check(bool value, string message)
    {
        if (!value) throw new InvalidOperationException(message);
    }
}
