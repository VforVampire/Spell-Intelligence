namespace SpellIntelligence;

internal enum EnemyStatus { Unavailable, Partial, Available, Faulted }
internal enum EnemyReason
{
    None, NoRun, InvalidScene, RegistryUnavailable, RegistryChanged, NoCandidate, SelectionNotObserved,
    EnemyMissing, DifferentArchetype, MissingHitbox, MissingHealth, WrongHealthType, NotSpawned,
    NotOwned, NetworkMismatch, InvalidIdentity, DifferentIdentity, Boss, InvalidScalar,
    MaximumUninitialized, CurrentExceedsMaximum, MissingContactPayload, ReadFailed, Teardown
}

internal readonly record struct EnemyIdentity(int Enemy, int Hitbox, int Health, ulong Network, int Archetype);
internal readonly record struct EnemyVitals(float BaseMax, float EffectiveMax, float Current,
    float ConfiguredContact, float? CachedContact);
internal readonly record struct EnemyReading(EnemyReason Reason, EnemyIdentity? Identity = null,
    EnemyVitals? Vitals = null);
internal readonly record struct EnemySnapshot(long Timestamp, long RunLifecycle, long? EnemyLifecycle,
    EnemyStatus Status, EnemyReason Reason, EnemyIdentity? Identity, EnemyVitals? Vitals);
internal readonly record struct EnemyObservation(EnemySnapshot Snapshot, int? RegistrySize, int Visited,
    int ValidCandidates, ulong RejectionMask);

internal interface IEnemyRegistry
{
    int? Count { get; }
    EnemyReading Read(int index, EnemyIdentity? selected);
}

internal sealed class EnemySnapshotProvider
{
    internal const int VisitLimit = 32;
    private long runLifecycle;
    private long enemyLifecycle;
    private int cursor;
    private int lastIndex;
    private bool runAvailable;
    private EnemyIdentity? selected;
    internal EnemySnapshot Snapshot { get; private set; } =
        new(0, 0, null, EnemyStatus.Unavailable, EnemyReason.NoRun, null, null);

    internal void SetBoundary(long now, long run, bool available)
    {
        if (Snapshot.Status == EnemyStatus.Faulted || (runLifecycle == run && runAvailable && available))
            return;
        runLifecycle = run;
        runAvailable = available;
        cursor = 0;
        Clear(now, available ? EnemyReason.NoCandidate : EnemyReason.NoRun);
    }

    internal EnemySnapshot Clear(long now, EnemyReason reason)
    {
        selected = null;
        EnemyStatus status = reason == EnemyReason.ReadFailed ? EnemyStatus.Faulted : EnemyStatus.Unavailable;
        return Snapshot = new(now, runLifecycle, null, status, reason, null, null);
    }

    internal EnemyObservation Sample<T>(long now, ref T registry) where T : struct, IEnemyRegistry
    {
        if (Snapshot.Status == EnemyStatus.Faulted)
            return new(Snapshot, null, 0, 0, 0);
        if (!runAvailable)
            return new(Clear(now, EnemyReason.NoRun), null, 0, 0, 0);
        try
        {
            return ReadRegistry(now, ref registry);
        }
        catch (Exception)
        {
            return new(Clear(now, EnemyReason.ReadFailed), null, 0, 0, 0);
        }
    }

    private EnemyObservation ReadRegistry<T>(long now, ref T registry) where T : struct, IEnemyRegistry
    {
        int? rawCount = registry.Count;
        if (rawCount is not int count || count < 0)
            return new(Clear(now, EnemyReason.RegistryUnavailable), rawCount, 0, 0, 0);

        EnemyIdentity? tracking = selected;
        int hint = tracking.HasValue && (uint)lastIndex < (uint)count ? lastIndex : -1;
        int visited = 0;
        ulong reasons = 0;
        int index = count == 0 ? 0 : cursor % count;
        bool tryHint = hint >= 0;
        int remaining = Math.Min(count, VisitLimit);
        while (visited < remaining)
        {
            int current = index;
            if (tryHint)
            {
                current = hint;
                tryHint = false;
            }
            else
            {
                index = index + 1 == count ? 0 : index + 1;
                cursor = index;
                if (current == hint)
                    continue;
            }

            // Refuse observations across detected mutations. The adapter only indexes after this check.
            if (registry.Count != count)
                return new(Clear(now, EnemyReason.RegistryChanged), count, visited, 0, reasons);
            visited++;
            EnemyReading reading = registry.Read(current, tracking);
            EnemyReason reason = reading.Reason;
            if (reason == EnemyReason.None)
            {
                if (reading.Identity is not EnemyIdentity identity ||
                    (tracking.HasValue && tracking.Value != identity))
                {
                    reason = EnemyReason.DifferentIdentity;
                }
                else
                {
                    reason = Validate(reading.Vitals);
                    if (reason is EnemyReason.None or EnemyReason.MissingContactPayload)
                    {
                        if (registry.Count != count)
                            return new(Clear(now, EnemyReason.RegistryChanged), count, visited, 0, reasons);
                        if (!tracking.HasValue)
                            enemyLifecycle++;
                        selected = identity;
                        lastIndex = current;
                        var status = reason == EnemyReason.None ? EnemyStatus.Available : EnemyStatus.Partial;
                        Snapshot = new(now, runLifecycle, enemyLifecycle, status, reason, identity, reading.Vitals);
                        return new(Snapshot, count, visited, 1, reasons);
                    }

                    if (tracking.HasValue)
                        return new(Clear(now, reason), count, visited, 0, reasons | Mask(reason));
                }
            }
            reasons |= Mask(reason);
        }

        EnemyReason missing = tracking.HasValue ? EnemyReason.SelectionNotObserved : EnemyReason.NoCandidate;
        return new(Clear(now, missing), count, visited, 0, reasons);
    }

    private static ulong Mask(EnemyReason reason) => 1UL << (int)reason;

    private static EnemyReason Validate(EnemyVitals? reading)
    {
        if (reading is not EnemyVitals values || !Valid(values.BaseMax) || !Valid(values.EffectiveMax) ||
            !Valid(values.Current) || !Valid(values.ConfiguredContact) ||
            (values.CachedContact is float cached && !Valid(cached)))
            return EnemyReason.InvalidScalar;
        if (values.EffectiveMax == 0)
            return EnemyReason.MaximumUninitialized;
        if (values.Current > values.EffectiveMax)
            return EnemyReason.CurrentExceedsMaximum;
        return values.CachedContact.HasValue ? EnemyReason.None : EnemyReason.MissingContactPayload;
    }

    private static bool Valid(float value) => float.IsFinite(value) && value >= 0;
}
