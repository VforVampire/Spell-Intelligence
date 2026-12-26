using System.Globalization;
using SpellIntelligence;

internal static class CombinedHudTests
{
    internal static void Run()
    {
        var display = new CombinedHudPresentation();
        var clock = new ClockSnapshot(1, ClockStatus.Available, 7, 25, null);
        var run = new RunIdentity(2, 4);
        var enemy = new EnemyCatalogSnapshot(1, 7, 2, 2, 0, 2,
            EnemyDiscoveryCoverage.StableCountPass, 0, 0,
            new(0, new(462, 462), new(405, 405), 1, 1, 1, 1, 1, 10),
            new(1, new(825, 900), null, 2, 0, 0, 0, 0, 9));
        var defense = new DefenseSnapshot(0, 7, 1, new(5, 6, 7, 0, 8, 8, 8), DefenseReason.None,
            877, 1350, false, DefenseDepletion.Active, DefenseStatGate.Complete,
            new(DefenseStatStatus.Valid, 112), new(DefenseStatStatus.Valid, 20),
            new(0.64f, 0.36f, 1370.3125f, 2109.375f));

        var originalCulture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            display.Apply(clock, run, enemy, defense);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
        Check(display.EnemyTypeDetails(0, 1) == ("<color=#FFD27A>Crabling</color>\n  HP 462", "   Base hit 405") &&
            display.EnemyTypeDetails(1, 1) == ("<color=#FFD27A>FleshCrab</color>  <color=#9AA4B2>(older)</color>\n  HP 825-900", ""),
            "stable two-type order, range formatting and optional source contact");
        Check(display.PlayerHealth == "HP <color=#8CF06E>877 / 1,350</color>  (65%)" && display.PlayerStats == "Armor 112   Dodge 20%" &&
            display.ArmorReduction == "Armor blocks 36% of damage" &&
            display.CurrentEhp == "Effective HP 1,370.3 (armor only)", "independent health and labeled armor-only values");
        string enemyText = display.EnemyTypeDetails(0, 1).Health, statText = display.PlayerStats, reductionText = display.ArmorReduction;
        display.Apply(clock with { Timestamp = 2 }, run, enemy with { Tick = 2 }, defense with { Tick = 2, Current = 900 });
        Check(ReferenceEquals(enemyText, display.EnemyTypeDetails(0, 1).Health) && ReferenceEquals(statText, display.PlayerStats) &&
            ReferenceEquals(reductionText, display.ArmorReduction) && display.PlayerHealth == "HP <color=#8CF06E>900 / 1,350</color>  (67%)",
            "timestamps and unrelated fields do not reformat cached text");

        display.Apply(clock, run, enemy, defense);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int index = 0; index < 4096; index++)
            display.Apply(clock, run, enemy, defense);
        Check(GC.GetAllocatedBytesForCurrentThread() == before, "stable presentation has no managed allocations");

        var replacement = enemy with
        {
            Crabling = enemy.Crabling with { SourceContact = null, ContactCount = 0, FreshContactCount = 0 },
            FleshCrab = enemy.FleshCrab with { FreshHpCount = 1, SourceContact = new(1.5f, 3.75f), ContactCount = 2 }
        };
        Check(display.EnemyTypeText(0, 9) == "<color=#FFD27A>Crabling</color>\n  HP 462   Base hit 405" &&
            display.EnemyTypeText(1, 9) == "FleshCrab | no recent observation" &&
            display.DefenseText.Contains("877 / 1,350"),
            "grouped text preserves separate enemy deadlines");
        display.Apply(clock, run, replacement, defense with { Dodge = new(DefenseStatStatus.Invalid, 200) });
        Check(display.EnemyTypeDetails(0, 1) == ("<color=#FFD27A>Crabling</color>\n  HP 462", "") &&
            display.EnemyTypeDetails(1, 1) == ("<color=#FFD27A>FleshCrab</color>\n  HP 825-900", "   Base hit 1.5-3.8"),
            "optional contact and mixed freshness remain independent");
        Check(display.PlayerStats == "Armor 112" && display.ArmorReduction == "Armor blocks 36% of damage",
            "invalid Dodge does not hide valid Armor");
        display.Apply(clock, run, enemy, defense with { Armor = new(DefenseStatStatus.Missing) });
        Check(display.PlayerStats == "Dodge 20%" && display.ArmorReduction == ""
            && display.CurrentEhp == "", "missing Armor suppresses its derived values");
        display.Apply(clock, run, enemy, defense with { Depletion = DefenseDepletion.Pending });
        Check(display.ArmorReduction == "Armor blocks 36% of damage" && display.CurrentEhp == "",
            "depletion suppresses current EHP independently");

        foreach (float invalid in new[] { 0f, -1f, float.NaN, float.PositiveInfinity, 463f })
        {
            display.Apply(clock, run, enemy with { Crabling = enemy.Crabling with { EffectiveMaxHp = new(invalid, 462) } }, defense);
            Check(display.EnemyTypeDetails(0, 1) == ("Crabling | no recent observation", "") &&
                display.PlayerHealth.Contains("877 / 1,350"), "invalid range isolates the affected type");
        }
        display.Apply(clock, run, enemy, defense);
        Check(display.EnemyTypeDetails(1, 9) == ("FleshCrab | no recent observation", "") &&
            display.EnemyTypeDetails(0, 9).Contact == "   Base hit 405" && display.EnemyTypeDetails(0, 10).Contact.Length == 0,
            "paint expiry guard masks the affected cached row even between updates");
        display.Apply(clock, run, enemy with { Coverage = EnemyDiscoveryCoverage.ReadFailed }, defense);
        Check(display.EnemyTypeDetails(0, 1).Health == "Crabling | no recent observation" &&
            display.PlayerStats == "Armor 112   Dodge 20%", "catalog fault leaves defense available");
        display.Apply(clock, run, enemy with { Scene = 6 }, defense);
        Check(display.EnemyTypeDetails(0, 1).Health == "Crabling | no recent observation", "same-run scene mismatch clears the catalog");
        display.Apply(clock, run, enemy, defense with { StatGate = DefenseStatGate.Faulted });
        Check(display.EnemyTypeDetails(0, 1).Health == "<color=#FFD27A>Crabling</color>\n  HP 462" && display.PlayerHealth.Contains("877 / 1,350") &&
            display.PlayerStats == "" && display.CurrentEhp == "",
            "optional stat fault keeps the current direct health reading");
        display.Apply(clock, run, enemy, defense with { Reason = DefenseReason.ReadFailed });
        Check(display.EnemyTypeDetails(0, 1).Health == "<color=#FFD27A>Crabling</color>\n  HP 462" && display.PlayerHealth == "",
            "defense fault leaves enemy available");
        display.Apply(clock with { Lifecycle = 8 }, new RunIdentity(3, 4), enemy, defense);
        Check(display.EnemyTypeDetails(0, 1).Health == "Crabling | no recent observation" && display.PlayerHealth == "",
            "scene lifecycle does not combine previous snapshots");
        display.Apply(clock, run, enemy, defense);
        display.Apply(clock with { Status = ClockStatus.Unavailable }, null, enemy, defense);
        Check(display.EnemyTypeDetails(0, 1).Health == "Crabling | no recent observation" && display.PlayerHealth == "" &&
            display.PlayerStats == "" && display.DefenseText == CombinedHudPresentation.NoDefense, "run exit clears previously visible rows");

        ExpandedEnemyDisplay(display, clock, run, enemy, defense);

        Check(HudTelemetry.Read(_ => false) == default, "no marker means no export or hiding");
        Check(HudTelemetry.Read(name => name == "si-t006-hud-hidden") == default, "hidden requires HUD diagnostics");
        Check(HudTelemetry.Read(name => name == "si-t011-defense-stats") == default, "legacy stat marker is no longer a functional gate");
        Check(HudTelemetry.Read(name => name is "si-t009-enemy-diagnostics" or "si-t011-defense-diagnostics") ==
            new HudTelemetry(false, false, true, true, false), "providers' export markers remain independent");
        Check(HudTelemetry.Read(_ => true) == new HudTelemetry(true, true, true, true, true), "enabled export modes");

        foreach (var (width, height, scale) in new[] { (1280, 720, 0.7f), (1920, 1080, 1f), (3840, 2160, 1.5f) })
        {
            Check(HudLayout.TryCreate(20, 30, width, height, 5, out var layout) &&
                layout.Scale == scale && layout.ShowDetails &&
                layout.X == 20 + 12 * scale && layout.Y == 30 + 58 * scale &&
                layout.Y + HudLayout.DetailBottom * scale <= 30 + height &&
                layout.X + (HudLayout.DetailWidth + 12) * scale <= 20 + width, "safe-area fit and scale");
        }
        foreach (var (width, height) in new (float, float)[]
            { (1280, 720), (1920, 1080), (2560, 1440), (3440, 1440), (800, 300), (340, 360), (230, 140) })
        {
            bool laid = HudLayout.TryCreate(20, 30, width, height, 5, out var classic);
            laid &= HudLayout.TryCreate(20, 30, width, height, 5, out var side, HudPreset.Right);
            float s = side.Scale;
            float columns = side.ShowSpells ? HudLayout.SpellOffset + HudLayout.SpellWidth
                : side.ShowDetails ? HudLayout.DetailWidth + 12 : side.MissionWidth / s;
            float bottom = side.ShowSpells ? HudLayout.SpellBottom
                : side.ShowIntelligence ? HudLayout.IntelligenceBottom : side.ShowDetails ? HudLayout.DetailBottom : 0;
            Check(laid && Math.Abs(side.X + columns * s - (20 + width - 12 * s)) < 0.01f && side.X >= 20 &&
                side.Y + bottom * s <= 30 + height && side.Y > classic.Y, "right preset stays inside the safe area");
            Check(!side.ShowSpells || side.OfferOffset == HudLayout.SpellOffset, "right offers share the spell column");
            Check(classic.X == 20 + 12 * classic.Scale && classic.Y == 30 + 58 * classic.Scale &&
                classic.OfferOffset == width / classic.Scale - HudLayout.SpellWidth - 24, "classic preset unchanged");
        }

        Check(HudLayout.TryCreate(0, 0, 230, 140, 5, out var compact) && !compact.ShowDetails,
            "limited safe area preserves the mission clock");
        Check(!HudLayout.TryCreate(0, 0, 140, 90, 5, out _), "very small safe area suppresses drawing");
        Check(HudLayout.Dock(8, 4, 640, 164, 2) == (-36f, 662f, 244f) && HudLayout.DockMultiplier(2) == 4,
            "docked frame reaches the screen edge");
        Check(HudLayout.Docks(32, 2) && !HudLayout.Docks(1300, 1), "only a panel at the left edge docks");
        Console.WriteLine("PASS: combined HUD field validity, lifecycle, caching, export markers and safe-area layout.");
    }

    private static void ExpandedEnemyDisplay(CombinedHudPresentation display, ClockSnapshot clock, RunIdentity run,
        EnemyCatalogSnapshot enemy, DefenseSnapshot defense)
    {
        enemy = enemy with
        {
            Tripod = new(2, new(1200, 1500), new(240, 405), 2, 2, 1, 1, 2, 5),
            Snipjaw = new(3, new(2100, 2100), null, 1, 0, 1, 0, 2, 7)
        };
        display.Apply(clock, run, enemy, defense);
        var (first, second) = display.EnemyText(2);
        Check(first == "<color=#FFD27A>Snipjaw</color>\n  HP 2,100" &&
            second == "<color=#FFD27A>Tripod</color>\n  HP 1,200-1,500   Base hit 240-405",
            "the two latest types fit the existing rows and ties favor higher archetype IDs");
        Check(display.EnemyText(5) == (first, display.EnemyTypeText(0, 5)) &&
            display.EnemyText(7) == (display.EnemyTypeText(0, 7), display.EnemyTypeText(1, 7)) &&
            display.EnemyText(10) == (CombinedHudPresentation.NoEnemy, string.Empty),
            "expired rows are replaced by still-current types without rebuilding strings");
        display.Apply(clock, run, enemy, defense);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int index = 0; index < 4096; index++)
        {
            display.Apply(clock, run, enemy, defense);
            _ = display.EnemyText(2);
            _ = display.EnemyText(7);
        }
        Check(GC.GetAllocatedBytesForCurrentThread() == before, "four-type cached update and paint lookup are allocation-free");
        display.Apply(clock, run, enemy with { Coverage = EnemyDiscoveryCoverage.RegistryChanged }, defense);
        Check(display.EnemyText(2) == (CombinedHudPresentation.NoEnemy, string.Empty), "unstable registry cannot show a cached row");
    }

    private static void Check(bool ok, string name)
    {
        if (!ok)
            throw new InvalidOperationException(name);
    }
}
