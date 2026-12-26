using System.Diagnostics;
using System.Globalization;
using SpellIntelligence;

internal static class IntelligenceDetailTests
{
    private static readonly RunIdentity Run = new(7, 11);
    private static readonly ClockSnapshot Clock = new(100, ClockStatus.Available, 3, 12, null);
    private static readonly DefenseSnapshot Defense = new(99, 3, 2, new(1, 2, 3, 0, 6, 6, 6), DefenseReason.None,
        900, 1350, false, DefenseDepletion.Active, DefenseStatGate.Complete, new(DefenseStatStatus.Valid, 112),
        new(DefenseStatStatus.Valid, 20), null);
    private static readonly SpellRosterSnapshot Roster = new(100, 3, Run, new(1, 2, 3, 0, 6, 6, 6, 4, 6),
        2, 1, SpellReadStatus.Available);
    private static readonly EnemyCatalogSnapshot Catalog = new(100, 3, 7, 32, 0, 16,
        EnemyDiscoveryCoverage.BoundedPartial, 0, 0,
        new(0, new(462, 465), new(390, 405), 2, 2, ValidBefore: 260),
        new(1, new(825, 825), null, 1, 0, ValidBefore: 290),
        Tripod: new(2, new(900, 1000), new(405, 405), 2, 1, ValidBefore: 240),
        Snipjaw: new(3, new(1200, 1200), new(0, 0), 1, 1, ValidBefore: 270));

    internal static void RunTests()
    {
        bool file = false;
        int calls = 0;
        var toggle = new IntelligenceDetailSwitch("control", 100, path => { Check(path == "control", "only named marker"); calls++; return file ? new(IntelligenceView.Enemy) : default; });
        Check(!toggle.Open && calls == 0, "initial state is closed");
        toggle.Sample(0);
        file = true;
        toggle.Sample(99);
        Check(!toggle.Open && calls == 1, "polling is bounded");
        toggle.Sample(100);
        Check(toggle.Open && calls == 2, "user opens externally");
        file = false;
        toggle.Sample(800);
        Check(!toggle.Open && calls == 3, "user closes without a catch-up poll burst");

        var display = new IntelligenceDetailPresentation();
        Apply(display);
        for (int i = 0; i < EnemyTypeCatalog.TypeCount; i++)
            Check(display.HasRow(i, 100), "all four valid types are available");
        Check(display.Text(0, true)!.Contains("Source contact: 390\u2013405\nArmor-only estimate: 249.2\u2013258.78"),
            "source and conditional estimate are independently labeled");
        Check(!display.HasEstimate(1, 100) && display.Text(1, false)!.Contains("Source contact: unavailable"),
            "missing contact preserves observed HP");
        Check(display.HasEstimate(3, 100) && display.Text(3, true)!.EndsWith(": 0"), "zero source is valid");
        Check(!display.HasEstimate(0, 249) && display.HasRow(0, 249) && !display.HasRow(2, 240),
            "armor and each enemy row expire independently at exclusive deadlines");
        Check(!display.IsCurrent(350), "clock context has an independent deadline");

        display.Apply(100, Clock, Run, Catalog with { Scene = 9 }, Defense, Roster, 150, 250);
        Check(!display.HasRow(0, 100) && display.Placeholder == IntelligenceDetailPresentation.Pending, "scene mismatch suppresses catalog data");
        display.Apply(100, Clock, Run, Catalog with { Crabling = new(0), FleshCrab = new(1), Tripod = new(2), Snipjaw = new(3) },
            Defense, Roster, 150, 250);
        Check(display.Placeholder == IntelligenceDetailPresentation.Empty && !display.HasRow(0, 100), "empty supported catalog has explicit wording");
        foreach (var defense in new[] { Defense with { Run = 4 }, Defense with { Key = new(1, 2, 3, 9, 6, 6, 6) },
                     Defense with { Tick = 101 }, Defense with { Armor = new(DefenseStatStatus.Valid, float.NaN) },
                     Defense with { StatGate = DefenseStatGate.Faulted }, Defense with { Depletion = DefenseDepletion.Depleted } })
        {
            display.Apply(100, Clock, Run, Catalog, defense, Roster, 150, 250);
            Check(display.HasRow(0, 100) && !display.HasEstimate(0, 100), "invalid or mismatched player context suppresses estimate only");
        }
        display.Apply(100, Clock, Run, Catalog, Defense, Roster with { Tick = 0 }, 100, 250);
        Check(!display.HasEstimate(0, 100), "spell owner freshness expires");
        display.Apply(100, Clock with { Status = ClockStatus.Unavailable }, null, Catalog, Defense, Roster, 150, 250);
        Check(!display.Active && !display.HasRow(0, 100), "run exit clears detail visibility");
        Apply(display);
        display.CacheBlock(100);
        string? block = display.CachedBlock(100);
        Check(block is not null && block.Contains("Snipjaw") && block.Contains("Armor-only estimate: 0"), "combined full selected enemy panel");
        display.CacheBlock(101);
        Check(ReferenceEquals(block, display.CachedBlock(101)) && display.CachedBlock(240) is null &&
            display.HasRow(0, 240), "combined block invalidates at earliest deadline and unaffected fallback survives");
        var armorDeadline = Roster with { Tick = 95 };
        display.Apply(100, Clock, Run, Catalog, Defense, armorDeadline, 100, 250);
        display.CacheBlock(100);
        Check(display.CachedBlock(195) is null && display.HasRow(0, 195) && !display.HasEstimate(0, 195),
            "independent armor expiry forces safer fallback without dropping enemy HP");
        display.Clear();
        Check(!display.Active && !display.HasEstimate(0, 100), "closing the panel masks prepared estimates");

        Apply(display);
        Check(display.Text(0, true)!.EndsWith(" | 4 hits"), "hits follow the highest estimate");
        display.Apply(100, Clock, Run, Catalog, Defense with { Current = 200 }, Roster, 150, 250);
        Check(display.Text(0, true)!.EndsWith(" | 1 hit"), "hits change when only current HP drops");
        display.Apply(100, Clock, Run, Catalog, Defense with { Invulnerable = true }, Roster, 150, 250);
        Check(display.HasEstimate(0, 100) && !display.Text(0, true)!.Contains(" hit"), "invulnerability hides hits only");

        const float A = 112;
        float m = (1f + 0.007f * A) / (1f + 0.016f * A);
        Check(IntelligenceDetailPresentation.Estimate(new(390, 405), A) == new EnemyObservedRange(390f * m, 405f * m),
            "separate Float32 ratio and multiplication at both range endpoints");
        Check(IntelligenceDetailPresentation.Estimate(new(10, 20), 0) == new EnemyObservedRange(10, 20) &&
            IntelligenceDetailPresentation.Estimate(new(20, 10), 112) is null &&
            IntelligenceDetailPresentation.Estimate(new(float.PositiveInfinity, float.PositiveInfinity), 112) is null &&
            IntelligenceDetailPresentation.Estimate(new(10, 20), -1) is null, "exact zero armor and invalid arithmetic inputs");

        Check(HudLayout.TryCreate(0, 0, 1280, 720, 5, out var standard) && standard.ShowIntelligence &&
            standard.Y + HudLayout.IntelligenceBottom * standard.Scale <= 720 &&
            HudLayout.IntelligenceTop > HudLayout.DetailBottom &&
            HudLayout.TryCreate(0, 0, 800, 300, 5, out var shallow) && shallow.ShowDetails && !shallow.ShowIntelligence,
            "four rows fit a standard safe area and shallow layouts preserve compact sections");

        Apply(display);
        string? cached = display.Text(0, true);
        long before = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 0; i < 4096; i++)
        {
            Apply(display);
            _ = Select(display);
        }
        Check(GC.GetAllocatedBytesForCurrentThread() == before && ReferenceEquals(cached, display.Text(0, true)),
            "unchanged managed preparation and paint selection allocate no bytes");

        string output = Path.Combine(Path.GetTempPath(), "si-t042-" + Guid.NewGuid());
        Directory.CreateDirectory(output);
        try
        {
            var telemetry = new HudDiagnostics(output);
            telemetry.RecordPaint(new(1, 150, 2), false);
            telemetry.RecordPaint(new(2, 200, 3), true, new(true, 50, 0));
            telemetry.RecordIntelligencePreparation(1, 9, 0, false);
            telemetry.RecordIntelligencePreparation(2, 35, 4, true);
            string selectorPath = Path.Combine(output, "selector");
            Check(IntelligenceDetailSwitch.Read(selectorPath) == default, "missing control is closed");
            File.WriteAllBytes(selectorPath, Array.Empty<byte>());
            Check(IntelligenceDetailSwitch.Read(selectorPath) == new IntelligenceSelection(IntelligenceView.Enemy), "empty file opens enemies");
            File.WriteAllText(selectorPath, "element 4\r\n");
            Check(IntelligenceDetailSwitch.Read(selectorPath) == new IntelligenceSelection(IntelligenceView.Element, 3), "bounded CRLF selector");
            File.WriteAllText(selectorPath, "element 4          ");
            Check(IntelligenceDetailSwitch.Read(selectorPath) == default, "oversized control is closed");
            telemetry.Export(0);
            string full = File.ReadAllText(Directory.GetFiles(output, "*paint-full-*.csv").Single());
            string detail = File.ReadAllText(Directory.GetFiles(output, "*paint-detail-full-*.csv").Single());
            Check(full.Contains("cohort=all,first_tick=1,first_duration_ticks=150,first_bytes=2,steady_total=1") &&
                full.Contains("cohort=offers_visible,first_tick=2,first_duration_ticks=200,first_bytes=3,steady_total=1") &&
                !full.Contains("detail_visible_full_paint") &&
                detail.Contains("cohort=detail_visible_full_paint,first_tick=2,first_duration_ticks=200,first_bytes=3,steady_total=1") &&
                detail.Contains("cohort=isolated_detail_draw,first_tick=2,first_duration_ticks=50,first_bytes=0,steady_total=0") &&
                detail.Contains("cohort=detail_open_preparation,first_tick=2,first_duration_ticks=35,first_bytes=4,steady_total=0"),
                "detail timing stays separately attributed with existing cohorts and first-use rules intact");
        }
        finally
        {
            foreach (string filePath in Directory.GetFiles(output))
                File.Delete(filePath);
            Directory.Delete(output);
        }
        Console.WriteLine("PASS: passive detail activation, context, freshness, layout, cached rows and timing boundaries.");
    }

    internal static void Benchmark()
    {
        var display = new IntelligenceDetailPresentation();
        const int iterations = 100_000;
        for (int i = 0; i < 30_000; i++)
        {
            Apply(display);
            display.CacheBlock(100);
            _ = display.CachedBlock(100);
        }
        for (int repeat = 0; repeat < 5; repeat++)
        {
            long bytes = GC.GetAllocatedBytesForCurrentThread(), start = Stopwatch.GetTimestamp();
            for (int i = 0; i < iterations; i++)
            {
                Apply(display);
                display.CacheBlock(100);
            }
            long elapsed = Stopwatch.GetTimestamp() - start, preparationBytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
            bytes = GC.GetAllocatedBytesForCurrentThread();
            start = Stopwatch.GetTimestamp();
            int selected = 0;
            for (int i = 0; i < iterations; i++)
                selected += display.CachedBlock(100)!.Length;
            long draw = Stopwatch.GetTimestamp() - start, selectionBytes = GC.GetAllocatedBytesForCurrentThread() - bytes;
            Check(selected > 0, "consume paint selection result");
            Console.WriteLine(FormattableString.Invariant($"{elapsed * 1e9 / Stopwatch.Frequency / iterations:F1},{preparationBytes},{draw * 1e9 / Stopwatch.Frequency / iterations:F1},{selectionBytes}"));
        }
    }

    private static void Apply(IntelligenceDetailPresentation display) =>
        display.Apply(100, Clock, Run, Catalog, Defense, Roster, 150, 250);

    private static int Select(IntelligenceDetailPresentation display)
    {
        int chars = 0;
        for (int i = 0; i < EnemyTypeCatalog.TypeCount; i++)
            if (display.HasRow(i, 100))
                chars += display.Text(i, display.HasEstimate(i, 100))!.Length;
        return chars;
    }

    private static void Check(bool condition, string name)
    {
        if (!condition)
            throw new InvalidOperationException(name);
    }
}
