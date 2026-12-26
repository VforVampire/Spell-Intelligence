using System.Diagnostics;

namespace SpellIntelligence;

internal sealed class SpellProbe
{
    private readonly SpellRosterProvider roster = new();
    private readonly SpellStoredStats stored = new();
    private readonly SpellDiagnostics? diagnostics;
    private readonly bool exportStored;
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 1) / 2);
    private long? previous;
    private bool exportFault;
    private ObservedDamageRate? rate;
    internal CombatSummary? Combat { get; private set; }
    private readonly UnityUpgradeObservation? upgrades;
    private readonly ArmorTransitionObservation? armorTransitions;
    internal UpgradeOfferPresentation? Offers => upgrades?.Presentation;
    internal void UseCards(UnityCardText cards)
    {
        if (upgrades is not null)
            upgrades.Cards = cards;
    }
    internal SpellHudPresentation Presentation { get; } = new();
    internal SpellRosterSnapshot Snapshot => roster.Snapshot;
    internal ReadOnlySpan<OwnedSpell> Owned => roster.Rows;
    internal SpellStatBatch DetailBatch => stored.Status;
    internal int? DetailType => stored.Type;
    internal ReadOnlySpan<StoredSpellStat> DetailStats => stored.Rows;
    internal bool Measuring => diagnostics is not null && !exportFault;

    internal SpellProbe(string? directory, bool exportStored, bool observeUpgrades,
        bool observedRate = false, bool combat = false)
    {
        this.exportStored = exportStored;
        if (observedRate || combat)
            rate = new();
        if (observedRate)
            Presentation.Rate = rate;
        if (combat)
            Combat = new();
        if (observeUpgrades)
            upgrades = new();
        if (directory is not null)
        {
            diagnostics = new(directory, exportStored);
            if (observeUpgrades)
                armorTransitions = new(Stopwatch.Frequency);
        }
    }

    internal bool Take(long now) => !roster.Faulted && cadence.TryTake(now);

    internal void Observe(long now, bool take, ClockSnapshot clock, RunIdentity? run, RunManager? receiver,
        bool shared, SharedDefenseRead sharedRead, DefenseSnapshot defense = default)
    {
        RunIdentity? active = clock.Status == ClockStatus.Available ? run : null;
        bool boundary = roster.Boundary(now, clock.Lifecycle, active);
        if (boundary)
            armorTransitions?.Clear();
        if (!take)
        {
            Offers?.InvalidateProjection(now, defense);
            if (boundary)
            {
                stored.Clear();
                Presentation.Clear();
                Offers?.Clear();
                Record(new(roster.Snapshot, false, false, null, cadence.Skipped), false);
            }
            return;
        }

        bool measure = Measuring;
        long begin = measure ? Stopwatch.GetTimestamp() : 0;
        long bytes = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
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
        long split = measure ? Stopwatch.GetTimestamp() : 0;
        long splitBytes = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        // Observe this sample's offers before choosing the one Stage B target.
        upgrades?.Observe(roster.Snapshot, receiver, roster.Rows, measure);
        long rawEnd = measure ? Stopwatch.GetTimestamp() : 0;
        long rawEndBytes = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        bool splitOffer = measure && upgrades?.State == OfferObservationState.Offers;
        uint offerTargets = upgrades?.State == OfferObservationState.Offers ? upgrades.Presentation.SpellTargets : 0;
        bool stageB = roster.Snapshot.Status == SpellReadStatus.Available;
        if (stageB)
            stored.Sample(roster.Snapshot, roster.Rows, ref reader, offerTargets);
        else
            stored.Clear();
        long statEnd = measure ? Stopwatch.GetTimestamp() : 0;
        long statBytes = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        Presentation.Apply(roster.Snapshot, roster.Rows, stored.Status, stored.Type, stored.Rows, stored.RecordedDamage,
            prepareBlock: upgrades?.State != OfferObservationState.Offers);
        try
        {
            rate?.Observe(roster.Snapshot, roster.Rows, stored.Type, stored.RecordedDamage, clock.Seconds);
        }
        catch (Exception)
        {
            Presentation.Rate = rate = null;
        }
        try
        {
            if (Combat is { } summary)
            {
                summary.Enter(active);
                if (active is not null && roster.Snapshot.Status == SpellReadStatus.Available)
                    summary.Damage(stored.Type, stored.RecordedDamage, clock.Seconds, rate?.Total);
                summary.Health(defense);
            }
        }
        catch (Exception)
        {
            Combat = null;
        }
        long projected = measure ? Stopwatch.GetTimestamp() : 0;
        long projectedBytes = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        Offers?.UpdateProjection(roster.Snapshot, defense, stored.Status, stored.Type, stored.Rows, roster.Rows);
        long projectionEnd = splitOffer ? Stopwatch.GetTimestamp() : 0;
        long projectionEndBytes = splitOffer ? GC.GetAllocatedBytesForCurrentThread() : 0;
        if (armorTransitions is not null && upgrades is not null)
            armorTransitions.Observe(roster.Snapshot, defense, upgrades.State, upgrades.Presentation.Observed);
        if (measure)
        {
            long end = Stopwatch.GetTimestamp(), endBytes = GC.GetAllocatedBytesForCurrentThread();
            Record(new(roster.Snapshot, true, shared, previous is long prior ? now - prior : null,
                cadence.Skipped, split - begin, splitBytes - bytes, stageB ? statEnd - rawEnd : 0,
                stageB ? statBytes - rawEndBytes : 0, end - begin, endBytes - bytes,
                stageB ? stored.Status : SpellStatBatch.PrerequisiteUnavailable, stageB ? stored.Type : null,
                sharedRead.Ticks, sharedRead.Bytes, stageB ? stored.Visited : 0,
                stageB ? stored.MissingIdentifierMask : null, projected - statEnd, projectedBytes - statBytes,
                upgrades is null ? 0 : (rawEnd - split) + (end - projected),
                upgrades is null ? 0 : (rawEndBytes - splitBytes) + (endBytes - projectedBytes),
                Offers?.Count ?? 0, upgrades?.Faulted == true,
                splitOffer ? upgrades!.ReadEnd - split : null,
                splitOffer ? upgrades!.ReadEndBytes - splitBytes : null,
                splitOffer ? rawEnd - upgrades!.ReadEnd : null,
                splitOffer ? rawEndBytes - upgrades!.ReadEndBytes : null,
                splitOffer ? projectionEnd - projected : null,
                splitOffer ? projectionEndBytes - projectedBytes : null,
                splitOffer ? Offers!.ProjectionRefreshed : null,
                splitOffer ? Offers!.ProjectionState : null,
                splitOffer ? Offers!.DefenseStatus : null,
                splitOffer ? Offers!.SpellStatus : null, stored.RecordedDamage, Presentation.RecordedDamageDelta), stageB);
            previous = now;
        }
    }

    private void Record(in SpellWork work, bool stageB)
    {
        if (diagnostics is null || exportFault)
            return;
        try
        {
            diagnostics.Record(work, roster.Rows, stageB && exportStored ? stored.Rows : ReadOnlySpan<StoredSpellStat>.Empty);
        }
        catch (Exception)
        {
            exportFault = true;
        }
    }

    internal void Export() => diagnostics?.Export(armorTransitions);
}
