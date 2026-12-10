using System.Diagnostics;

namespace SpellIntelligence;

// Bin i covers i-1 < duration in microseconds <= i. Zero has its own bin.
internal sealed class TimingHistogram
{
    internal const int LastFiniteBin = 1000;
    private const int Overflow = LastFiniteBin + 1;
    private readonly long[] bins = new long[Overflow + 1];
    internal (long Tick, long Duration, long Bytes)? First { get; private set; }
    internal long Count { get; private set; }
    internal long MaximumTicks { get; private set; }
    internal long TotalBytes { get; private set; }
    internal long NonzeroBytes { get; private set; }
    internal long OverBudget { get; private set; }

    internal void Record(long tick, long duration, long bytes, bool include)
    {
        First ??= (tick, duration, bytes);
        if (!include)
            return;
        long frequency = Stopwatch.Frequency;
        int bin = duration > frequency / 1000 ? Overflow :
            (int)((duration * 1_000_000 + frequency - 1) / frequency);
        bins[bin]++;
        Count++;
        MaximumTicks = Math.Max(MaximumTicks, duration);
        TotalBytes += bytes;
        if (bytes != 0)
            NonzeroBytes++;
        if (bin > 250)
            OverBudget++;
    }

    internal long Bin(int index) => bins[index];

    internal void Write(TextWriter writer, string cohort)
    {
        if (First is not { } first)
            return;
        writer.WriteLine(FormattableString.Invariant(
            $"# cohort={cohort},first_tick={first.Tick},first_duration_ticks={first.Duration},first_bytes={first.Bytes},steady_total={Count},maximum_ticks={MaximumTicks},total_bytes={TotalBytes},nonzero_bytes={NonzeroBytes},over_250_us={OverBudget}"));
        for (int i = 0; i < bins.Length; i++)
            if (bins[i] > 0)
                writer.WriteLine(FormattableString.Invariant($"{cohort},{i},{bins[i]}"));
    }
}
