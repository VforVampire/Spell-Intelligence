using System.Diagnostics;

namespace SpellIntelligence;

internal sealed class DefenseProbe
{
    private readonly DefenseSnapshotProvider provider = new();
    private readonly SampleCadence cadence = new(Stopwatch.Frequency);
    private readonly DefenseDiagnostics diagnostics;
    private readonly bool enableStats;
    private bool directFault, statFault;
    private long? previous;

    internal DefenseProbe(string directory, bool enableStats)
    {
        diagnostics = new(directory);
        this.enableStats = enableStats;
    }
    internal bool Take(long now) => !directFault && cadence.TryTake(now);

    internal void Observe(long now, bool take, ClockSnapshot clock, RunIdentity? run, RunManager? manager, StartupProfiler? startup)
    {
        bool active = clock.Status == ClockStatus.Available && run.HasValue;
        provider.Boundary(now, clock.Lifecycle, active);
        if (!take)
            return;

        long? interval = previous is long last ? now - last : null;
        previous = now;
        DefenseScan identities = default, actors = default, stats = default;
        GameplayPlayerIdentity? identity = null;
        PlayerHealthContainer? health = null;
        long allocation = GC.GetAllocatedBytesForCurrentThread();
        long begin = Stopwatch.GetTimestamp();
        DefenseDirect direct;
        try
        {
            direct = active && manager is not null
                ? UnityDefenseAcquisition.Read(manager, run!.Value.Scene, ref identities, ref actors, out identity, out health)
                : new(active ? DefenseReason.ManagerUnavailable : DefenseReason.NoRun);
        }
        catch (Exception)
        {
            directFault = true;
            direct = new(DefenseReason.ReadFailed);
        }
        DefenseSnapshot snapshot = provider.Apply(now, direct);
        long directTicks = Stopwatch.GetTimestamp() - begin;
        long directBytes = GC.GetAllocatedBytesForCurrentThread() - allocation;
        long statBegin = 0, statTicks = 0, statBytes = 0;

        if (enableStats && !statFault && identity is not null && health is not null &&
            snapshot.Current.HasValue && snapshot.Maximum.HasValue)
        {
            statBegin = Stopwatch.GetTimestamp();
            long statAllocation = GC.GetAllocatedBytesForCurrentThread();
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
            statTicks = Stopwatch.GetTimestamp() - statBegin;
            statBytes = GC.GetAllocatedBytesForCurrentThread() - statAllocation;
        }
        else if (statFault)
        {
            snapshot = provider.ApplyStats(DefenseStatGate.Faulted,
                new(DefenseStatStatus.Faulted), new(DefenseStatStatus.Faulted));
        }
        diagnostics.Record(new(snapshot, identities, actors, stats, interval, directTicks, statTicks,
            Stopwatch.GetTimestamp() - begin, directBytes, statBytes, cadence.Skipped), active);
        if (startup?.Needs(StartupAnchor.FirstDefenseStats) == true)
        {
            startup.Record(StartupAnchor.FirstDefense, begin, directTicks, directBytes);
            if (active)
                startup.Record(StartupAnchor.FirstActiveDefense, begin, directTicks, directBytes);
            if (snapshot.Armor.Status == DefenseStatStatus.Valid || snapshot.Dodge.Status == DefenseStatStatus.Valid)
                startup.Record(StartupAnchor.FirstDefenseStats, statBegin, statTicks, statBytes);
        }
    }

    internal void Export(long now) => diagnostics.Export(provider.Clear(now, DefenseReason.Teardown));

    private static DefenseValue PreserveConfirmed(DefenseValue value)
        => value.Status is DefenseStatStatus.Valid or DefenseStatStatus.Missing or DefenseStatStatus.Duplicate
            ? value : new(DefenseStatStatus.Faulted);
}
