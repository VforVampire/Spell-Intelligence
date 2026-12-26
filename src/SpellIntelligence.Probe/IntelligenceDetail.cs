using System.Globalization;
using System.Text;

namespace SpellIntelligence;

internal enum IntelligenceView { Closed, Enemy, Spell, Element, Combat }

internal readonly record struct IntelligenceSelection(IntelligenceView View, int Slot = 0)
{
    private static readonly byte[] spellPrefix = Encoding.ASCII.GetBytes("spell ");
    private static readonly byte[] elementPrefix = Encoding.ASCII.GetBytes("element ");
    private static readonly byte[] combatWord = Encoding.ASCII.GetBytes("combat");

    // An empty open marker retains the original enemy view. A slot is one-based in the file.
    internal static IntelligenceSelection Parse(ReadOnlySpan<byte> content)
    {
        if (content.IsEmpty)
            return new(IntelligenceView.Enemy);
        if (content[^1] == '\n')
            content = content[..^1];
        if (!content.IsEmpty && content[^1] == '\r')
            content = content[..^1];
        if (System.MemoryExtensions.SequenceEqual<byte>(content, combatWord))
            return new(IntelligenceView.Combat);
        if (content.IsEmpty || content[^1] is < (byte)'1' or > (byte)'8')
            return default;
        int slot = content[^1] - (byte)'1';
        if (System.MemoryExtensions.SequenceEqual<byte>(content[..^1], spellPrefix))
            return new(IntelligenceView.Spell, slot);
        return System.MemoryExtensions.SequenceEqual<byte>(content[..^1], elementPrefix) ? new(IntelligenceView.Element, slot) : default;
    }

    internal IntelligenceSelection Next(HudKey key, int spells) => key switch
    {
        HudKey.View => this with { View = (IntelligenceView)(((int)View + 1) % 5) },
        HudKey.Slot when View is IntelligenceView.Spell or IntelligenceView.Element =>
            this with { Slot = (Slot + 1) % Math.Max(spells, 1) },
        _ => this
    };
}

// Panel selection: an explicitly armed external file, overridden by an optional key choice until the file changes.
internal sealed class IntelligenceDetailSwitch
{
    internal const string ArmMarker = "si-t043-intelligence-detail-control";
    internal const string OpenMarker = "si-t043-intelligence-detail-open";
    private readonly long interval;
    private readonly string path;
    private readonly Func<string, IntelligenceSelection> read;
    private long? last;
    private IntelligenceSelection lastRead;
    internal IntelligenceSelection Selection { get; private set; }
    internal bool Open => Selection.View != IntelligenceView.Closed;

    internal IntelligenceDetailSwitch(string path, long interval, Func<string, IntelligenceSelection> read)
        => (this.path, this.interval, this.read) = (path, interval, read);

    internal bool Due(long now) => last is not long previous || now - previous >= interval;

    internal void Sample(long now)
    {
        if (!Due(now))
            return;
        last = now;
        // Only a changed file replaces the selection, so a key choice survives the next read.
        IntelligenceSelection found = read(path);
        if (found != lastRead)
            Selection = lastRead = found;
    }

    internal void Set(IntelligenceSelection selection) => Selection = selection;

    internal static IntelligenceSelection Read(string path)
    {
        if (!File.Exists(path))
            return default;
        try
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            Span<byte> data = stackalloc byte[12];
            int total = 0;
            while (total < data.Length)
            {
                int read = file.Read(data[total..]);
                if (read == 0)
                    return IntelligenceSelection.Parse(data[..total]);
                total += read;
            }
            return default;
        }
        catch (IOException)
        {
            return default;
        }
        catch (UnauthorizedAccessException)
        {
            return default;
        }
    }
}

internal sealed class IntelligenceDetailPresentation
{
    internal const string Heading = "Enemy intelligence | Recent observations";
    internal const string Empty = "No current observations of supported types.";
    internal const string Pending = "Enemy catalog unavailable.";
    internal const string Footer = "Estimate and hits assume ordinary contact,\nno Dodge, shield or healing. Excludes shots,\nspecials, other mitigation. Actual loss differs.";
    internal const string NoEstimate = "Armor-only estimate: unavailable";
    private readonly Row[] rows = new Row[EnemyTypeCatalog.TypeCount];
    private long contextUntil;
    private long armorUntil;
    private readonly string?[] blockRows = new string?[EnemyTypeCatalog.TypeCount];
    private readonly StringBuilder builder = new();
    private string? combined, previousPlaceholder;
    private long combinedUntil;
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
        float current = armor.HasValue && defense.Invulnerable != true ? defense.Current!.Value : 0;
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
            int hits = estimate is { } worst ? Hits(current, worst.Maximum) : 0;
            if (estimate is { } scaled && (row.WithEstimate is null || row.Estimate != estimate || row.Hits != hits))
                row.WithEstimate = row.Observed + "\nArmor-only estimate: " + Format(scaled) +
                    (hits == 0 ? "" : hits > 999 ? " | >999 hits" : hits == 1 ? " | 1 hit" : $" | {hits} hits");
            row.Hits = hits;
            row.Estimate = estimate;
        }
    }

    internal void CacheBlock(long now)
    {
        bool changed = combined is null || previousPlaceholder != Placeholder;
        previousPlaceholder = Placeholder;
        combinedUntil = contextUntil;
        bool any = false;
        for (int i = 0; i < rows.Length; i++)
        {
            string? text = null;
            if (HasRow(i, now))
            {
                any = true;
                bool estimate = HasEstimate(i, now);
                text = Text(i, estimate);
                combinedUntil = Math.Min(combinedUntil, rows[i].ValidBefore);
                if (estimate)
                    combinedUntil = Math.Min(combinedUntil, armorUntil);
            }
            changed |= !ReferenceEquals(text, blockRows[i]);
            blockRows[i] = text;
        }
        if (!changed)
            return;
        builder.Clear().AppendLine(Heading);
        if (!any)
            builder.AppendLine(Placeholder);
        foreach (string? row in blockRows)
            if (row is not null)
                builder.AppendLine(row);
        combined = builder.Append(Footer).ToString();
    }

    internal string? CachedBlock(long now) => IsCurrent(now) && now < combinedUntil ? combined : null;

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

    // Contacts at the highest estimate that would use up current HP; 0 when unknown.
    internal static int Hits(float current, float damage)
    {
        if (!float.IsFinite(current) || current <= 0 || !float.IsFinite(damage) || damage <= 0)
            return 0;
        // The tolerance keeps float rounding from adding a hit to an exact multiple.
        return (int)Math.Min(1000, Math.Max(1, Math.Ceiling((double)current / damage - 1e-4)));
    }

    private static bool ValidRange(EnemyObservedRange? range) => range is { } value &&
        float.IsFinite(value.Minimum) && float.IsFinite(value.Maximum) && value.Minimum >= 0 &&
        value.Maximum >= value.Minimum;

    private static string Format(EnemyObservedRange range) => range.IsSingle ? Number(range.Minimum) :
        $"{Number(range.Minimum)}\u2013{Number(range.Maximum)}";
    private static string Number(float value) => value.ToString("G5", CultureInfo.InvariantCulture);

    private struct Row
    {
        internal EnemyObservedRange Hp;
        internal EnemyObservedRange? Contact, Estimate;
        internal string? Observed, WithoutEstimate, WithEstimate;
        internal long ValidBefore;
        internal int Hits;
    }
}
