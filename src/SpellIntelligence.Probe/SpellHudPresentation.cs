using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal sealed class SpellHudPresentation
{
    private readonly OwnedSpell[] owned = new OwnedSpell[SpellRosterProvider.Limit];
    private readonly string[] rows = new string[SpellRosterProvider.Limit];
    private readonly Detail[] details = new Detail[SpellRosterProvider.Limit];
    private (long Run, RunIdentity? Scene, SpellOwnerKey? Owner, long Revision) context;
    private long? tick;
    private int count;
    private bool knownRoster;
    private long? shareOldest;
    private bool zeroShareTotal;
    private static readonly long ShareMaxAge = 3 * Stopwatch.Frequency;
    private static readonly long ShareMaxSkew = 2 * Stopwatch.Frequency;
    internal double? RecordedDamageDelta { get; private set; }

    private record struct Detail(long? Tick, float? Damage, float? Rate, float? Size,
        float? RecordedDamage, DamageLabel? Label, string? Text, int? ShareTenths, string? ShareText);

    private readonly record struct DamageLabel(int Tenths, int Unit)
    {
        internal static DamageLabel From(float value)
        {
            if (value >= 1e15f)
                return new(0, 5);
            double scaled = value;
            int unit = 0;
            while (scaled >= 1000)
            {
                scaled /= 1000;
                unit++;
            }
            int tenths = (int)Math.Round(scaled * 10, MidpointRounding.AwayFromZero);
            return tenths < 10000 ? new(tenths, unit) : new(10, unit + 1);
        }

        public override string ToString() => Unit switch
        {
            5 => ">=1,000T",
            0 => (Tenths / 10d).ToString("0.#", CultureInfo.InvariantCulture),
            _ => string.Create(CultureInfo.InvariantCulture, $"{Tenths / 10d:0.#}{" kMBT"[Unit]}")
        };
    }

    internal int Count => count;
    internal string Empty => knownRoster ? "No owned spells" : "Spell roster unavailable";
    internal string Configuration => count > 0 ? ElementIntelligence.ConfigurationLine(owned[0].Element) : "";
    internal string Row(int index) => rows[index];
    internal string Row(int index, long now, long maxAge)
    {
        ref readonly Detail detail = ref details[index];
        if (!Fresh(detail.Tick, now, maxAge))
            return rows[index];
        return Fresh(shareOldest, now, Math.Min(maxAge, ShareMaxAge)) && !zeroShareTotal
            ? detail.ShareText ?? detail.Text! : detail.Text!;
    }

    internal string Header(long now) => count < 2 ? "Spells | Stored base Dmg / Rate / Size" :
        !Fresh(shareOldest, now, ShareMaxAge) ? "Spells | Base Dmg / Rate / Size | Share n/a" :
        zeroShareTotal ? "Spells | Base Dmg / Rate / Size | Zero total" :
        "Spells | Base Dmg / Rate / Size | ~Recorded share";
    internal bool IsFresh(long now, long maxAge) => Fresh(tick, now, maxAge);

    private static bool Fresh(long? timestamp, long now, long maxAge) =>
        timestamp is long last && now >= last && now - last <= maxAge;

    internal void Clear()
    {
        count = 0;
        knownRoster = false;
        tick = null;
        context = default;
        shareOldest = null;
        RecordedDamageDelta = null;
        Array.Clear(details);
    }

    internal void Apply(SpellRosterSnapshot roster, ReadOnlySpan<OwnedSpell> spells, SpellStatBatch status,
        int? type, ReadOnlySpan<StoredSpellStat> stats, float? recordedDamage = null)
    {
        if (roster.Status != SpellReadStatus.Available || !roster.Owner.HasValue || !roster.SceneRun.HasValue ||
            spells.Length != roster.Count || spells.Length > SpellRosterProvider.Limit)
        {
            Clear();
            tick = roster.Tick;
            return;
        }

        tick = roster.Tick;
        RecordedDamageDelta = null;
        recordedDamage = recordedDamage is float total && float.IsFinite(total) && total >= 0 ? total : null;
        var current = (roster.Run, roster.SceneRun, roster.Owner, roster.Revision);
        if (context != current || status is SpellStatBatch.Faulted or SpellStatBatch.PrerequisiteUnavailable)
            Array.Clear(details);
        context = current;
        for (int i = 0; i < spells.Length; i++)
        {
            OwnedSpell spell = spells[i];
            if (rows[i] is null || owned[i] != spell)
            {
                rows[i] = string.Create(CultureInfo.InvariantCulture,
                    $"{DisplayName(spell.Type)} L{spell.Level} | {ElementIntelligence.Name(spell.Element)}");
                owned[i] = spell;
                details[i] = default;
            }

            if (spell.Type != type)
                continue;
            if (status != SpellStatBatch.Available || stats.Length > SpellStoredStats.Limit)
            {
                details[i] = default;
                continue;
            }

            float? damage = Value(stats, 0), rate = Value(stats, 2), size = Value(stats, 6);
            ref Detail detail = ref details[i];
            if (recordedDamage is float observed && detail.RecordedDamage is float prior &&
                Fresh(detail.Tick, roster.Tick, ShareMaxAge) && detail.Tick < roster.Tick)
                RecordedDamageDelta = (double)observed - prior;

            DamageLabel? label = recordedDamage is float value ? DamageLabel.From(value) : null;
            if (detail.Text is null || detail.Damage != damage || detail.Rate != rate || detail.Size != size ||
                detail.Label != label)
                detail = new(roster.Tick, damage, rate, size, recordedDamage, label,
                    $"{rows[i]}\n  {Number(damage)} / {Number(rate)} / {Number(size)}" +
                    (label is DamageLabel display ? $" | Recorded dmg {display}" : ""), null, null);
            else
            {
                detail.Tick = roster.Tick;
                detail.RecordedDamage = recordedDamage;
            }
        }
        count = spells.Length;
        knownRoster = true;
        UpdateShares(roster.Tick);
    }

    private void UpdateShares(long now)
    {
        shareOldest = null;
        if (count < 2)
            return;

        long oldest = now, newest = 0;
        double sum = 0;
        foreach (ref readonly Detail detail in details.AsSpan(0, count))
        {
            if (detail.Tick is not long stamp || !Fresh(stamp, now, ShareMaxAge) || detail.RecordedDamage is not float total)
                return;
            oldest = Math.Min(oldest, stamp);
            newest = Math.Max(newest, stamp);
            sum += total;
        }
        if (newest - oldest > ShareMaxSkew)
            return;

        shareOldest = oldest;
        zeroShareTotal = sum == 0;
        if (zeroShareTotal)
            return;

        foreach (ref Detail detail in details.AsSpan(0, count))
        {
            int tenths = (int)Math.Round(detail.RecordedDamage!.Value * 1000d / sum, MidpointRounding.AwayFromZero);
            if (detail.ShareText is not null && tenths == detail.ShareTenths)
                continue;
            detail.ShareTenths = tenths;
            detail.ShareText = string.Create(CultureInfo.InvariantCulture, $"{detail.Text} (~{tenths / 10d:0.#}%)");
        }
    }

    private static float? Value(ReadOnlySpan<StoredSpellStat> stats, int id)
    {
        float? found = null;
        foreach (ref readonly StoredSpellStat row in stats)
        {
            if (row.Id != id)
                continue;
            if (found.HasValue || row.DuplicateIdentifier || row.Status != StoredStatStatus.Available ||
                row.Base is not float number || !float.IsFinite(number))
                return null;
            found = number;
        }
        return found;
    }

    private static string Number(float? value) => value?.ToString("G4", CultureInfo.InvariantCulture) ?? "--";

    // Use game UI names only for corroborated spell IDs.
    internal static string DisplayName(int type) => type switch
    {
        2 => "Necro Whirl",
        5 => "Phantom Blades",
        6 => "Magic Missile",
        11 => "Chthonic Charge",
        17 => "Talon Slash",
        24 => "Wicked Buzzsaw",
        _ => SpellRosterProvider.Label(type)
    };
}

