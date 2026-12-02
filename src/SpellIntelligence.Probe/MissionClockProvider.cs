namespace SpellIntelligence;

internal enum ClockStatus { Unavailable, Available, Faulted }
internal enum ClockReason { Inactive, MissingOrDestroyed, InvalidScene, InvalidValue, Regression, ReadFailed }
internal readonly record struct RunIdentity(int Scene, int Instance);
internal readonly record struct ClockReading(RunIdentity? Run, float Seconds, ClockReason Reason);
internal readonly record struct ClockSnapshot(long Timestamp, ClockStatus Status, long Lifecycle, float? Seconds, ClockReason? Reason);

internal sealed class MissionClockProvider
{
    private RunIdentity? activeRun;
    private long lifecycle;
    public ClockSnapshot Snapshot { get; private set; }
    internal RunIdentity? ActiveRun => activeRun;

    public ClockSnapshot Sample(long timestamp, Func<ClockReading> read)
    {
        if (Snapshot.Status == ClockStatus.Faulted)
            return Snapshot;

        float? previous = Snapshot.Seconds;
        Snapshot = new(timestamp, ClockStatus.Unavailable, lifecycle, null, ClockReason.Inactive);
        try
        {
            ClockReading reading = read();
            if (reading.Run != activeRun)
            {
                activeRun = reading.Run;
                lifecycle++;
                previous = null;
            }

            if (reading.Run is null)
                return Snapshot = new(timestamp, ClockStatus.Unavailable, lifecycle, null, reading.Reason);
            if (!float.IsFinite(reading.Seconds) || reading.Seconds < 0)
                return Fault(timestamp, ClockReason.InvalidValue);
            if (previous is float last && reading.Seconds < last)
                return Fault(timestamp, ClockReason.Regression);

            return Snapshot = new(timestamp, ClockStatus.Available, lifecycle, reading.Seconds, null);
        }
        catch (Exception)
        {
            return Fault(timestamp, ClockReason.ReadFailed);
        }
    }

    private ClockSnapshot Fault(long timestamp, ClockReason reason)
    {
        activeRun = null;
        return Snapshot = new(timestamp, ClockStatus.Faulted, lifecycle, null, reason);
    }

    public void Clear(long timestamp)
    {
        if (activeRun is not null)
            lifecycle++;
        activeRun = null;
        Snapshot = new(timestamp, ClockStatus.Unavailable, lifecycle, null, ClockReason.Inactive);
    }
}

internal sealed class SampleCadence
{
    private readonly long intervalTicks;
    private long? lastSample;

    public SampleCadence(long intervalTicks)
    {
        if (intervalTicks <= 0)
            throw new ArgumentOutOfRangeException(nameof(intervalTicks));
        this.intervalTicks = intervalTicks;
    }
    public long Skipped { get; private set; }

    public bool TryTake(long now)
    {
        if (lastSample is long last)
        {
            long elapsed = now - last;
            if (elapsed < intervalTicks)
                return false;

            Skipped += elapsed / intervalTicks - 1;
        }

        lastSample = now;
        return true;
    }
}

internal sealed class DiagnosticBuffer<T>
{
    private readonly T[] rows;

    public DiagnosticBuffer(int capacity)
    {
        rows = new T[capacity];
    }

    public long Total { get; private set; }
    public int Count => (int)Math.Min(rows.Length, Total);
    public long Overwritten => Total - Count;

    public void Add(T row)
    {
        rows[(int)(Total % rows.Length)] = row;
        Total++;
    }

    public T GetRetained(int index)
    {
        if ((uint)index >= (uint)Count)
            throw new ArgumentOutOfRangeException(nameof(index));
        return rows[(int)((Overwritten + index) % rows.Length)];
    }
}
