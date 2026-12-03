using SpellIntelligence;

internal static class StartupProfilerTests
{
    internal static void Run()
    {
        var trace = new StartupProfiler(string.Empty);
        Check(!trace.BeginPaint(false, 1, 2, 3), "non-repaint does not consume a capture");
        trace.Mark(PaintStep.DrawEntry, 4);
        trace.FinishPaint(3, 5, 0, true);
        Check(trace.Begin(StartupAnchor.FirstClock).HasValue, "unseen anchor remains eligible");
        trace.Record(StartupAnchor.FirstClock, 10, 8, 24);
        trace.Record(StartupAnchor.FirstClock, 20, 1, 0);
        Check(!trace.Begin(StartupAnchor.FirstClock).HasValue, "first acquisition retained");
        Check(trace.BeginPaint(true, 25, 28, 31), "first repaint admitted");
        Check(!trace.BeginPaint(true, 25, 28, 31), "nested repaint cannot overwrite attempt");
        trace.Mark(PaintStep.DrawEntry, 33);
        trace.Mark(PaintStep.SafeArea, 38);
        trace.Mark(PaintStep.ColorRestore, 43);
        trace.FinishPaint(31, 45, 256, false);
        for (int n = 1; n < StartupProfiler.PaintLimit; n++)
        {
            Check(trace.BeginPaint(true, 100, 105, 110), "expected bounded repaint admitted");
            trace.Mark(PaintStep.ClockLabel, 120);
            trace.FinishPaint(110, 124, 0, true);
        }
        Check(!trace.WantsPaint && !trace.BeginPaint(true, 200, 205, 210), "four-attempt cap");
        trace.Record(StartupAnchor.FirstDefenseStats, 300, 50, 168);
        using var writer = new StringWriter();
        trace.WriteTo(writer);
        string[] rows = writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Check(rows[0].Contains("paint_attempts=4,paint_limit=4"), "bounded count");
        Check(rows.Contains("anchor,,FirstClock,10,8,24,") && rows.Contains("anchor,,FirstDefenseStats,300,50,168,"),
            "pre-paint and late acquisition retained independently");
        Check(rows.Contains("paint,1,EventGate,25,3,,") && rows.Contains("paint,1,DrawTotal,31,14,256,False"),
            "separate gating and failed attempt retained");
        Check(rows.Contains("step,1,SafeArea,33,5,,") && rows.Contains("step,1,ColorRestore,38,5,,") &&
            !rows.Any(r => r.StartsWith("step,1,ClockLabel,")), "unreached steps remain absent");
        Check(rows.Count(r => r.Contains(",DrawTotal,")) == 4, "no post-cap rows");
        Console.WriteLine("PASS: startup diagnostic gating, bounded retention and timing bookkeeping.");
    }

    private static void Check(bool condition, string name)
    {
        if (!condition)
            throw new InvalidOperationException(name);
    }
}
