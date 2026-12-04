using System.Diagnostics;

namespace SpellIntelligence;

internal sealed class SpellProbe
{
    private readonly SpellRosterProvider roster = new();
    private readonly SpellStoredStats? stored;
    private readonly SpellDiagnostics diagnostics;
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 1) / 2);
    private long? previous;

    internal SpellProbe(string directory, bool readStored)
    {
        diagnostics = new(directory, readStored);
        if (readStored)
            stored = new();
    }

    internal bool Take(long now) => !roster.Faulted && cadence.TryTake(now);

    internal void Observe(long now, bool take, ClockSnapshot clock, RunIdentity? run, RunManager? receiver,
        bool shared, SharedDefenseRead sharedRead)
    {
        RunIdentity? active = clock.Status == ClockStatus.Available ? run : null;
        bool boundary = roster.Boundary(now, clock.Lifecycle, active);
        if (!take)
        {
            if (boundary)
            {
                stored?.Clear();
                diagnostics.Record(new(roster.Snapshot, false, false, null, cadence.Skipped),
                    roster.Rows, ReadOnlySpan<StoredSpellStat>.Empty);
            }
            return;
        }

        long begin = Stopwatch.GetTimestamp(), bytes = GC.GetAllocatedBytesForCurrentThread();
        var reader = default(UnitySpellAcquisition);
        DefenseOwnerContext? owner = sharedRead.Owner;
        try
        {
            SpellOwnerKey? key = null;
            if (active is RunIdentity current)
            {
                if (!shared && receiver is not null)
                {
                    DefenseScan identities = default, actors = default;
                    UnityDefenseAcquisition.Read(receiver, current.Scene, ref identities, ref actors,
                        out _, out _, out owner);
                }
                if (owner is DefenseOwnerContext source)
                    reader = new(source, current.Scene, out key);
            }
            roster.Sample(now, clock.Lifecycle, active, key, ref reader);
        }
        catch (Exception)
        {
            roster.Fail(now, clock.Lifecycle, active);
        }
        long split = Stopwatch.GetTimestamp(), splitBytes = GC.GetAllocatedBytesForCurrentThread();
        bool stageB = stored is not null && roster.Snapshot.Status == SpellReadStatus.Available;
        if (stageB)
            stored!.Sample(roster.Snapshot, roster.Rows, ref reader);
        else
            stored?.Clear();
        long end = Stopwatch.GetTimestamp(), endBytes = GC.GetAllocatedBytesForCurrentThread();
        diagnostics.Record(new(roster.Snapshot, true, shared, previous is long prior ? now - prior : null,
            cadence.Skipped, split - begin, splitBytes - bytes, stageB ? end - split : 0,
            stageB ? endBytes - splitBytes : 0, end - begin, endBytes - bytes,
            stored is null ? SpellStatBatch.Disabled : stageB ? stored.Status : SpellStatBatch.PrerequisiteUnavailable,
            stageB ? stored!.Type : null, sharedRead.Ticks, sharedRead.Bytes, stageB ? stored!.Visited : 0,
            stageB ? stored!.MissingIdentifierMask : null),
            roster.Rows, stageB ? stored!.Rows : ReadOnlySpan<StoredSpellStat>.Empty);
        previous = now;
    }

    internal void Export() => diagnostics.Export();
}
