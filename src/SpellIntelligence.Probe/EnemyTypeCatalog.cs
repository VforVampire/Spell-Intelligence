namespace SpellIntelligence;

internal enum CatalogReceiver { Unchecked, Exact, Other, Faulted }

internal readonly record struct EnemyObservedRange(float Minimum, float Maximum)
{
    internal bool IsSingle => Minimum == Maximum;
}

internal readonly record struct EnemyCatalogType(int Archetype, EnemyObservedRange? EffectiveMaxHp = null,
    EnemyObservedRange? SourceContact = null, int HpCount = 0, int ContactCount = 0,
    int FreshHpCount = 0, int FreshContactCount = 0, long? LastObservedTick = null,
    long? ValidBefore = null)
{
    internal string Label => EnemyTypeCatalog.Label(Archetype);
}

internal readonly record struct EnemyCatalogSnapshot(long Tick, long Run, int? Scene, int? RegistrySize,
    int PrimaryVisits, int SupplementalVisits, EnemyDiscoveryCoverage Coverage, int Expired, int Evicted,
    EnemyCatalogType Crabling, EnemyCatalogType FleshCrab, int? RotationStart = null, int? RotationNext = null,
    bool CountChanged = false, EnemyCatalogType Tripod = default, EnemyCatalogType Snipjaw = default)
{
    internal EnemyCatalogType TypeAt(int index) => index switch
    {
        0 => Crabling,
        1 => FleshCrab,
        2 => Tripod,
        3 => Snipjaw,
        _ => throw new ArgumentOutOfRangeException(nameof(index))
    };
}

internal readonly record struct EnemyCatalogWitness(long Tick, long Run, int? Scene, EnemyIdentity Identity,
    float MaxHp, float? Contact);
internal readonly record struct EnemyCatalogHistory(long EligibleObservations, long ContactObservations,
    EnemyCatalogWitness? FirstSuccess);

internal sealed class EnemyTypeCatalog
{
    internal const int Capacity = 128;
    internal const int FreshnessSeconds = 3;
    private readonly Entry[] entries;
    private static readonly string[] Labels = { "Crabling", "FleshCrab", "Tripod", "Snipjaw" };
    internal const int TypeCount = 4;
    private readonly EnemyCatalogHistory[] history = new EnemyCatalogHistory[TypeCount];
    private readonly long freshnessTicks;
    private int count, expired, evicted, expiredBetweenSamples;
    private long tick, run, sequence, nextExpiry = long.MaxValue;
    private int? scene;

    internal EnemyTypeCatalog(long freshnessTicks, int capacity = Capacity)
    {
        if (freshnessTicks <= 0)
            throw new ArgumentOutOfRangeException(nameof(freshnessTicks));
        if (capacity is < 1 or > Capacity)
            throw new ArgumentOutOfRangeException(nameof(capacity));
        this.freshnessTicks = freshnessTicks;
        entries = new Entry[capacity];
    }

    internal static bool Allows(int archetype) => (uint)archetype < TypeCount;
    internal static string Label(int archetype) => Allows(archetype) ? Labels[archetype] : string.Empty;
    internal EnemyCatalogSnapshot Snapshot { get; private set; } =
        new(0, 0, null, null, 0, 0, EnemyDiscoveryCoverage.NoRun, 0, 0, new(0), new(1), Tripod: new(2), Snipjaw: new(3));
    internal EnemyCatalogHistory History(int archetype) => history[archetype];

    internal void Boundary(long now, long lifecycle, int? activeScene)
    {
        if (lifecycle != run || scene != activeScene)
            Clear(now, lifecycle, activeScene,
                activeScene.HasValue ? EnemyDiscoveryCoverage.RegistryUnavailable : EnemyDiscoveryCoverage.NoRun);
    }

    internal void Begin(long now, long lifecycle, int? activeScene)
    {
        Boundary(now, lifecycle, activeScene);
        tick = now;
        expired = expiredBetweenSamples;
        expiredBetweenSamples = evicted = 0;
        RemoveExpired(now);
    }

    internal void Expire(long now)
    {
        if (now < nextExpiry)
            return;
        int before = expired;
        RemoveExpired(now);
        expiredBetweenSamples += expired - before;
        Publish(Snapshot.RegistrySize, Snapshot.PrimaryVisits, Snapshot.SupplementalVisits, Snapshot.Coverage,
            Snapshot.RotationStart, Snapshot.RotationNext, Snapshot.CountChanged);
    }

    private void RemoveExpired(long now)
    {
        for (int i = count - 1; i >= 0; i--)
        {
            if (now - entries[i].Tick < freshnessTicks)
                continue;
            Remove(i);
            expired++;
        }
    }

    internal void Observe(in EnemyDiscoveryReading reading, bool invalidateReplacedIdentity = false)
    {
        if (!scene.HasValue ||
            reading.Identity is not EnemyIdentity key || !Allows(key.Archetype) ||
            reading.Archetype != key.Archetype)
            return;
        bool positivelyIneligible = reading.Receiver == CatalogReceiver.Other ||
            (reading.Reason == EnemyReason.Boss && reading.Gate == EnemyGate.BossFlag) ||
            (reading.Receiver == CatalogReceiver.Exact &&
             reading.Reason is EnemyReason.ZeroCurrentHp or EnemyReason.InvalidScalar or
                 EnemyReason.MaximumUninitialized or EnemyReason.CurrentExceedsMaximum);
        if (reading.Receiver != CatalogReceiver.Exact && !positivelyIneligible)
            return;
        int found = -1;
        for (int i = 0; i < count; i++)
        {
            if (entries[i].Identity.Enemy != key.Enemy)
                continue;
            found = i;
            break;
        }

        if (positivelyIneligible || !reading.EligibleHp || reading.Maximum is not float maximum)
        {
            if (positivelyIneligible && found >= 0 && (invalidateReplacedIdentity || entries[found].Identity == key))
                Remove(found);
            return;
        }

        if (found < 0)
        {
            if (count < entries.Length)
                found = count++;
            else
            {
                found = 0;
                for (int i = 1; i < count; i++)
                    if (entries[i].Sequence < entries[found].Sequence)
                        found = i;
                evicted++;
            }
        }
        float? contact = reading.ContactState == EnemyContactState.Available ? reading.Contact : null;
        entries[found] = new(key, tick, ++sequence, maximum, contact);
        ref EnemyCatalogHistory total = ref history[key.Archetype];
        total = new(total.EligibleObservations + 1, total.ContactObservations + (contact.HasValue ? 1 : 0),
            total.FirstSuccess ?? new EnemyCatalogWitness(tick, run, scene, key, maximum, contact));
    }

    internal void Publish(int? registrySize, int primaryVisits, int supplementalVisits, EnemyDiscoveryCoverage coverage,
        int? rotationStart = null, int? rotationNext = null, bool countChanged = false)
    {
        Span<TypeAccumulator> types = stackalloc TypeAccumulator[TypeCount];
        types.Clear();
        nextExpiry = long.MaxValue;
        for (int i = 0; i < count; i++)
        {
            ref readonly Entry entry = ref entries[i];
            long expiry = entry.Tick + freshnessTicks;
            nextExpiry = Math.Min(nextExpiry, expiry);
            types[entry.Identity.Archetype].Add(entry, tick, expiry);
        }
        Snapshot = new(tick, run, scene, registrySize, primaryVisits, supplementalVisits, coverage, expired, evicted,
            types[0].Row(0), types[1].Row(1), rotationStart, rotationNext, countChanged, types[2].Row(2), types[3].Row(3));
    }

    internal void Clear(long now, long lifecycle, int? activeScene, EnemyDiscoveryCoverage coverage,
        int? registrySize = null, int primaryVisits = 0, int supplementalVisits = 0,
        int? rotationStart = null, bool countChanged = false)
    {
        count = expired = evicted = expiredBetweenSamples = 0;
        tick = now;
        run = lifecycle;
        scene = activeScene;
        Publish(registrySize, primaryVisits, supplementalVisits, coverage, rotationStart,
            countChanged: countChanged || coverage == EnemyDiscoveryCoverage.RegistryChanged);
    }

    private void Remove(int index) => entries[index] = entries[--count];

    private readonly record struct Entry(EnemyIdentity Identity, long Tick, long Sequence, float MaxHp, float? Contact);

    private struct TypeAccumulator
    {
        private float hpMin, hpMax, contactMin, contactMax;
        private int hpCount, contactCount, freshHp, freshContact;
        private long latest, earliestExpiry;

        internal void Add(in Entry entry, long now, long expiry)
        {
            var fresh = entry.Tick == now;
            hpMin = hpCount == 0 ? entry.MaxHp : Math.Min(hpMin, entry.MaxHp);
            hpMax = hpCount == 0 ? entry.MaxHp : Math.Max(hpMax, entry.MaxHp);
            latest = hpCount == 0 ? entry.Tick : Math.Max(latest, entry.Tick);
            earliestExpiry = hpCount == 0 ? expiry : Math.Min(earliestExpiry, expiry);
            hpCount++;
            if (fresh)
                freshHp++;
            if (entry.Contact is not float contact)
                return;
            contactMin = contactCount == 0 ? contact : Math.Min(contactMin, contact);
            contactMax = contactCount == 0 ? contact : Math.Max(contactMax, contact);
            contactCount++;
            if (fresh)
                freshContact++;
        }

        internal readonly EnemyCatalogType Row(int archetype)
            => new(archetype, hpCount > 0 ? new(hpMin, hpMax) : null,
                contactCount > 0 ? new(contactMin, contactMax) : null,
                hpCount, contactCount, freshHp, freshContact, hpCount > 0 ? latest : null,
                hpCount > 0 ? earliestExpiry : null);
    }
}
