using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal enum StartupAnchor
{
    AddComponent, Configure, FirstOnGui, FirstEligibleEvent, FirstClock, FirstAvailableClock, FirstAvailablePresentation,
    FirstEnemy, FirstActiveEnemy, FirstSelectedEnemy, FirstDefense, FirstActiveDefense,
    FirstDefenseStats, Count
}

internal enum PaintStep
{
    DrawEntry, SafeArea, Content, Styles, StyleStates, FontAndText, Geometry,
    ColorRead, ColorSet, IdentityLabel, CaptionLabel, ClockLabel, ColorRestore, Count
}

internal sealed class StartupProfiler
{
    internal const int PaintLimit = 4;
    private readonly string directory;
    private readonly DateTime utcOrigin = DateTime.UtcNow;
    private readonly long origin = Stopwatch.GetTimestamp();
    private readonly Measurement?[] anchors = new Measurement?[(int)StartupAnchor.Count];
    private readonly Measurement?[,] steps = new Measurement?[PaintLimit, (int)PaintStep.Count];
    private readonly PaintAttempt[] paints = new PaintAttempt[PaintLimit];
    private int paintCount;
    private long previousMark;
    private bool painting;

    internal StartupProfiler(string directory) => this.directory = directory;
    internal bool WantsPaint => paintCount < PaintLimit;
    internal bool Needs(StartupAnchor anchor) => anchors[(int)anchor] is null;
    internal long? Begin(StartupAnchor anchor) => Needs(anchor) ? Stopwatch.GetTimestamp() : null;

    internal void End(StartupAnchor anchor, long? begin)
    {
        if (begin is long timestamp)
            Record(anchor, timestamp, Stopwatch.GetTimestamp() - timestamp);
    }

    internal void Record(StartupAnchor anchor, long begin, long ticks, long? bytes = null)
        => anchors[(int)anchor] ??= new(begin, ticks, bytes);

    internal bool BeginPaint(bool repaint, long gateBegin, long gateEnd, long drawBegin)
    {
        if (!repaint || !WantsPaint || painting)
            return false;
        paints[paintCount] = new(new(gateBegin, gateEnd - gateBegin, null), default, false);
        previousMark = drawBegin;
        painting = true;
        return true;
    }

    internal void Mark(PaintStep step) => Mark(step, Stopwatch.GetTimestamp());

    internal void Mark(PaintStep step, long end)
    {
        if (!painting)
            return;
        steps[paintCount, (int)step] = new(previousMark, end - previousMark, null);
        previousMark = end;
    }

    internal void FinishPaint(long begin, long end, long bytes, bool returned)
    {
        if (!painting)
            return;
        paints[paintCount] = paints[paintCount] with { Draw = new(begin, end - begin, bytes), Returned = returned };
        paintCount++;
        painting = false;
    }

    internal void Export()
    {
        string name = $"si-t012-startup-{utcOrigin:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}.csv";
        using var stream = new FileStream(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write);
        using var writer = new StreamWriter(stream);
        WriteTo(writer);
    }

    internal void WriteTo(TextWriter writer)
    {
        writer.WriteLine(FormattableString.Invariant(
            $"# ticks_per_second={Stopwatch.Frequency},utc_origin={utcOrigin:O},origin_tick={origin},paint_attempts={paintCount},paint_limit={PaintLimit}"));
        writer.WriteLine("kind,attempt,name,start_tick,duration_ticks,managed_bytes,returned");
        for (int index = 0; index < anchors.Length; index++)
            Write(writer, "anchor", null, ((StartupAnchor)index).ToString(), anchors[index]);
        for (int index = 0; index < paintCount; index++)
        {
            PaintAttempt paint = paints[index];
            Write(writer, "paint", index + 1, "EventGate", paint.Gate);
            Write(writer, "paint", index + 1, "DrawTotal", paint.Draw, paint.Returned);
            for (int step = 0; step < (int)PaintStep.Count; step++)
                Write(writer, "step", index + 1, ((PaintStep)step).ToString(), steps[index, step]);
        }
    }

    private static void Write(TextWriter writer, string kind, int? index, string name,
        Measurement? value, bool? returned = null)
    {
        if (value is Measurement m)
            writer.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{kind},{index},{name},{m.Begin},{m.Ticks},{m.Bytes},{returned}"));
    }

    private readonly record struct Measurement(long Begin, long Ticks, long? Bytes);
    private readonly record struct PaintAttempt(Measurement Gate, Measurement Draw, bool Returned);
}
