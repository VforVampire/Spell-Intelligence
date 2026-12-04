using System.Diagnostics;

namespace SpellIntelligence;

internal readonly record struct SharedDefenseRead(DefenseOwnerContext? Owner, long Ticks, long Bytes);

internal sealed class DefenseProbe
{
    private readonly DefenseSnapshotProvider provider = new();
    private readonly SampleCadence cadence = new(Stopwatch.Frequency);
    private readonly DefenseDiagnostics? diagnostics;
    private bool directFault, statFault;
    private long? previous;

    internal DefenseProbe(string? directory)
        => diagnostics = directory is not null ? new(directory) : null;

    internal DefenseSnapshot Snapshot => provider.Snapshot;
    internal bool Take(long now) => !directFault && cadence.TryTake(now);

    internal SharedDefenseRead Observe(long now, bool take, ClockSnapshot clock, RunIdentity? run,
        RunManager? manager, StartupProfiler? startup, bool measureShared)
    {
        bool active = clock.Status == ClockStatus.Available && run.HasValue;
        provider.Boundary(now, clock.Lifecycle, active);
        if (!take)
            return default;

        long? interval = previous is long last ? now - last : null;
        previous = now;
        DefenseScan identities = default, actors = default, stats = default;
        GameplayPlayerIdentity? identity = null;
        PlayerHealthContainer? health = null;
        DefenseOwnerContext? owner = null;
        bool profile = startup?.Needs(StartupAnchor.FirstDefenseStats) == true;
        bool measure = diagnostics is not null || profile || measureShared;
        long allocation = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        long begin = measure ? Stopwatch.GetTimestamp() : 0;
        DefenseDirect direct;
        try
        {
            direct = active && manager is not null
                ? UnityDefenseAcquisition.Read(manager, run!.Value.Scene, ref identities, ref actors, out identity, out health, out owner)
                : new(active ? DefenseReason.ManagerUnavailable : DefenseReason.NoRun);
        }
        catch (Exception)
        {
            directFault = true;
            direct = new(DefenseReason.ReadFailed);
        }
        DefenseSnapshot snapshot = provider.Apply(now, direct);
        long directTicks = measure ? Stopwatch.GetTimestamp() - begin : 0;
        long directBytes = measure ? GC.GetAllocatedBytesForCurrentThread() - allocation : 0;
        long statBegin = 0, statTicks = 0, statBytes = 0;

        if (!statFault && identity is not null && health is not null &&
            snapshot.Current.HasValue && snapshot.Maximum.HasValue)
        {
            statBegin = measure ? Stopwatch.GetTimestamp() : 0;
            long statAllocation = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
            DefenseValue armor = default, dodge = default;
            DefenseStatGate gate;
            try
            {
                gate = UnityDefenseAcquisition.ReadStats(identity, health, ref stats, ref armor, ref dodge);
            }
            catch (Exception)
            {
                statFault = true;
                gate = DefenseStatGate.Faulted;
                armor = PreserveConfirmed(armor);
                dodge = PreserveConfirmed(dodge);
            }
            snapshot = provider.ApplyStats(gate, armor, dodge);
            if (measure)
            {
                statTicks = Stopwatch.GetTimestamp() - statBegin;
                statBytes = GC.GetAllocatedBytesForCurrentThread() - statAllocation;
            }
        }
        else if (statFault)
        {
            snapshot = provider.ApplyStats(DefenseStatGate.Faulted,
                new(DefenseStatStatus.Faulted), new(DefenseStatStatus.Faulted));
        }
        diagnostics?.Record(new(snapshot, identities, actors, stats, interval, directTicks, statTicks,
            Stopwatch.GetTimestamp() - begin, directBytes, statBytes, cadence.Skipped), active);
        if (profile)
        {
            startup!.Record(StartupAnchor.FirstDefense, begin, directTicks, directBytes);
            if (active)
                startup.Record(StartupAnchor.FirstActiveDefense, begin, directTicks, directBytes);
            if (snapshot.Armor.Status == DefenseStatStatus.Valid || snapshot.Dodge.Status == DefenseStatStatus.Valid)
                startup.Record(StartupAnchor.FirstDefenseStats, statBegin, statTicks, statBytes);
        }
        return new(owner, directTicks, directBytes);
    }

    internal void Export(long now)
    {
        DefenseSnapshot teardown = provider.Clear(now, DefenseReason.Teardown);
        diagnostics?.Export(teardown);
    }

    private static DefenseValue PreserveConfirmed(DefenseValue value)
        => value.Status is DefenseStatStatus.Valid or DefenseStatStatus.Missing or DefenseStatStatus.Duplicate
            ? value : new(DefenseStatStatus.Faulted);
}
