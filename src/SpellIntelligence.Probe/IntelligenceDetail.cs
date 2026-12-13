using System.Globalization;

namespace SpellIntelligence;

// An explicitly armed external file is the only activation input.
internal sealed class IntelligenceDetailSwitch
{
    internal const string ArmMarker = "si-t042-intelligence-detail-control";
    internal const string OpenMarker = "si-t042-intelligence-detail-open";
    private readonly long interval;
    private readonly string path;
    private readonly Func<string, bool> exists;
    private long? last;
    internal bool Open { get; private set; }

    internal IntelligenceDetailSwitch(string path, long interval, Func<string, bool> exists)
        => (this.path, this.interval, this.exists) = (path, interval, exists);

    internal void Sample(long now)
    {
        if (last is long previous && now - previous < interval)
            return;
        last = now;
        Open = exists(path);
    }
}

internal sealed class IntelligenceDetailPresentation
{
    internal const string Heading = "Enemy intelligence | Recent observations";
    internal const string Empty = "No current observations of supported types.";
    internal const string Pending = "Enemy catalog unavailable.";
    internal const string Footer = "Contact estimate assumes ordinary contact.\nExcludes Dodge, projectiles, special attacks\nand other mitigation. Actual HP loss can differ.";
    internal const string NoEstimate = "Armor-only estimate: unavailable";
    private readonly Row[] rows = new Row[EnemyTypeCatalog.TypeCount];
    private long contextUntil;
    private long armorUntil;
    internal bool Active { get; private set; }
    internal string Placeholder { get; private set; } = Pending;

    internal void Clear()
    {
        Active = false;
        contextUntil = armorUntil = 0;
    }

    internal void Apply(long now, ClockSnapshot clock, RunIdentity? run, EnemyCatalogSnapshot? catalog,
        DefenseSnapshot defense, SpellRosterSnapshot roster, long maxOwnerAge, long maxContextAge)
    {
        if (clock.Status != ClockStatus.Available || run is not RunIdentity active ||
            clock.Timestamp > now || now - clock.Timestamp >= maxContextAge)
        {
            Clear();
            return;
        }
        Active = true;
        contextUntil = clock.Timestamp + maxContextAge;
        bool hasCatalog = catalog is { } snapshot && snapshot.Run == clock.Lifecycle && snapshot.Scene == active.Scene &&
            snapshot.Coverage is EnemyDiscoveryCoverage.StableCountPass or EnemyDiscoveryCoverage.BoundedPartial;
        Placeholder = hasCatalog ? Empty : Pending;

        // Require both independently guarded local-player snapshots to agree on the full owner tuple.
        float? armor = CompatibleArmor(now, clock.Lifecycle, active, defense, roster, maxOwnerAge);
        armorUntil = armor.HasValue ? Math.Min(defense.Tick, roster.Tick) + maxOwnerAge : 0;
        for (int i = 0; i < rows.Length; i++)
        {
            EnemyCatalogType sample = hasCatalog ? catalog!.Value.TypeAt(i) : default;
            ref Row row = ref rows[i];
            row.ValidBefore = sample.HpCount > 0 && sample.ValidBefore > now &&
                ValidRange(sample.EffectiveMaxHp) && sample.EffectiveMaxHp!.Value.Minimum > 0
                ? sample.ValidBefore.Value : 0;
            if (row.ValidBefore == 0)
                continue;
            EnemyObservedRange hp = sample.EffectiveMaxHp!.Value;
            EnemyObservedRange? contact = sample.ContactCount > 0 && ValidRange(sample.SourceContact)
                ? sample.SourceContact : null;
            EnemyObservedRange? estimate = contact is { } source && armor is float rating
                ? Estimate(source, rating) : null;
            if (row.WithoutEstimate is null || row.Hp != hp || row.Contact != contact)
            {
                row.Hp = hp;
                row.Contact = contact;
                row.Observed = $"{EnemyTypeCatalog.Label(i)} | Max HP {Format(hp)}\n" +
                    $"Source contact: {(contact is { } value ? Format(value) : "unavailable")}";
                row.WithoutEstimate = row.Observed + "\n" + NoEstimate;
                row.WithEstimate = null;
            }
            if (estimate is { } scaled && (row.WithEstimate is null || row.Estimate != estimate))
                row.WithEstimate = row.Observed + "\nArmor-only estimate: " + Format(scaled);
            row.Estimate = estimate;
        }
    }

    internal bool IsCurrent(long now) => Active && now < contextUntil;
    internal bool HasRow(int index, long now) => IsCurrent(now) && now < rows[index].ValidBefore;
    internal bool HasEstimate(int index, long now) => HasRow(index, now) && now < armorUntil && rows[index].Estimate.HasValue;
    internal string? Text(int index, bool estimate) => estimate ? rows[index].WithEstimate : rows[index].WithoutEstimate;

    private static float? CompatibleArmor(long now, long lifecycle, RunIdentity run, DefenseSnapshot defense,
        SpellRosterSnapshot roster, long maxAge)
    {
        if (roster.SceneRun != run || roster.Run != lifecycle || defense.Run != lifecycle ||
            roster.Status != SpellReadStatus.Available || roster.Owner is not SpellOwnerKey owner ||
            defense.Key != new DefenseActorKey(owner.Identity, owner.Actor, owner.Health, owner.Owner,
                owner.IdentityNetwork, owner.ActorNetwork, owner.HealthNetwork) ||
            defense.Lifecycle is null || defense.Reason != DefenseReason.None ||
            defense.Depletion != DefenseDepletion.Active || defense.Current is not > 0 ||
            defense.StatGate != DefenseStatGate.Complete || defense.Armor is not { Status: DefenseStatStatus.Valid, Value: float rating } ||
            !float.IsFinite(rating) || rating < 0 || defense.Tick > now || roster.Tick > now ||
            now - defense.Tick >= maxAge || now - roster.Tick >= maxAge)
            return null;
        return rating;
    }

    internal static EnemyObservedRange? Estimate(EnemyObservedRange source, float armor)
    {
        if (!ValidRange(source) || !float.IsFinite(armor) || armor < 0)
            return null;
        float multiplier = DefenseSnapshotProvider.ArmorMultiplier(armor);
        var result = new EnemyObservedRange(source.Minimum * multiplier, source.Maximum * multiplier);
        return multiplier > 0 && ValidRange(result) ? result : null;
    }

    private static bool ValidRange(EnemyObservedRange? range) => range is { } value &&
        float.IsFinite(value.Minimum) && float.IsFinite(value.Maximum) && value.Minimum >= 0 &&
        value.Maximum >= value.Minimum;

    private static string Format(EnemyObservedRange range) => range.IsSingle ? Number(range.Minimum) :
        $"{Number(range.Minimum)}–{Number(range.Maximum)}";
    private static string Number(float value) => value.ToString("G5", CultureInfo.InvariantCulture);

    private struct Row
    {
        internal EnemyObservedRange Hp;
        internal EnemyObservedRange? Contact, Estimate;
        internal string? Observed, WithoutEstimate, WithEstimate;
        internal long ValidBefore;
    }
}
