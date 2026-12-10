using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal sealed class HudDiagnostics
{
    private readonly DiagnosticBuffer<ClockWork> clock = new(8192);
    private readonly DiagnosticBuffer<PaintWork> paint = new(16384);
    private readonly TimingHistogram allPaint = new(), ordinaryPaint = new(), offerPaint = new();
    private readonly long origin = Stopwatch.GetTimestamp();
    private readonly DateTimeOffset startUtc = DateTimeOffset.UtcNow;

    private readonly string directory;

    public HudDiagnostics(string directory) => this.directory = directory;

    public void RecordClock(ClockWork work) => clock.Add(work);
    public void RecordPaint(PaintWork work, bool offersVisible = false)
    {
        bool steady = allPaint.First.HasValue;
        allPaint.Record(work.Timestamp, work.Duration, work.Bytes, steady);
        (offersVisible ? offerPaint : ordinaryPaint).Record(work.Timestamp, work.Duration, work.Bytes, steady);
        paint.Add(work);
    }

    public void Export(long skipped)
    {
        if (clock.Count > 0)
        {
            using StreamWriter writer = Open("clock");
            writer.WriteLine(FormattableString.Invariant($"# start_utc={startUtc:O},total={clock.Total},skipped_intervals={skipped},overwritten={clock.Overwritten}"));
            writer.WriteLine("elapsed_ms,status,lifecycle,seconds,reason,sampling_ms,allocated_bytes,presentation_ms,presentation_allocated_bytes,sections_ms,sections_allocated_bytes");
            for (int i = 0; i < clock.Count; i++)
            {
                ClockWork row = clock.GetRetained(i);
                ClockSnapshot sample = row.Snapshot;
                writer.WriteLine(FormattableString.Invariant($"{Ms(sample.Timestamp - origin):F3},{sample.Status},{sample.Lifecycle},{sample.Seconds?.ToString("R", CultureInfo.InvariantCulture)},{sample.Reason},{Ms(row.Duration):F6},{row.Bytes},{Ms(row.PresentationDuration):F6},{row.PresentationBytes},{Ms(row.SectionDuration):F6},{row.SectionBytes}"));
            }
        }

        if (paint.Count > 0)
        {
            using (StreamWriter summary = Open("paint-full"))
            {
                summary.WriteLine(FormattableString.Invariant($"# ticks_per_second={Stopwatch.Frequency},overflow_bin=1001"));
                summary.WriteLine("cohort,upper_microseconds,count");
                allPaint.Write(summary, "all");
                ordinaryPaint.Write(summary, "ordinary");
                offerPaint.Write(summary, "offers_visible");
            }
            using StreamWriter writer = Open("paint");
            writer.WriteLine(FormattableString.Invariant($"# start_utc={startUtc:O},total={paint.Total},overwritten={paint.Overwritten}"));
            writer.WriteLine("elapsed_ms,render_ms,allocated_bytes");
            for (int i = 0; i < paint.Count; i++)
            {
                PaintWork row = paint.GetRetained(i);
                writer.WriteLine(FormattableString.Invariant($"{Ms(row.Timestamp - origin):F3},{Ms(row.Duration):F6},{row.Bytes}"));
            }
        }
    }

    private StreamWriter Open(string kind)
    {
        string name = FormattableString.Invariant($"si-t006-{kind}-{startUtc:yyyyMMdd-HHmmssfff}.csv");
        return new StreamWriter(new FileStream(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write, FileShare.Read));
    }

    private static double Ms(long ticks) => ticks * 1000d / Stopwatch.Frequency;

    internal readonly record struct ClockWork(ClockSnapshot Snapshot, long Duration, long Bytes,
        long PresentationDuration, long PresentationBytes, long SectionDuration = 0, long SectionBytes = 0);
    internal readonly record struct PaintWork(long Timestamp, long Duration, long Bytes);
}
