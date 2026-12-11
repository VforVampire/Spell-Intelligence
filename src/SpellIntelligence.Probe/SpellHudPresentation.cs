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

    private record struct Detail(long? Tick, float? Damage, float? Rate, float? Size, float? RecordedDamage, string? Text);

    internal int Count => count;
    internal string Empty => knownRoster ? "No owned spells" : "Spell roster unavailable";
    internal string Configuration => count > 0 ? ElementIntelligence.ConfigurationLine(owned[0].Element) : "";
    internal string Row(int index) => rows[index];
    internal string Row(int index, long now, long maxAge) =>
        Fresh(details[index].Tick, now, maxAge) ? details[index].Text! : rows[index];
    internal bool IsFresh(long now, long maxAge) => Fresh(tick, now, maxAge);

    private static bool Fresh(long? timestamp, long now, long maxAge) =>
        timestamp is long last && now >= last && now - last <= maxAge;

    internal void Clear()
    {
        count = 0;
        knownRoster = false;
        tick = null;
        context = default;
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
            if (detail.Text is null || detail.Damage != damage || detail.Rate != rate || detail.Size != size ||
                detail.RecordedDamage != recordedDamage)
                detail = new(roster.Tick, damage, rate, size, recordedDamage,
                    $"{rows[i]}\n  {Number(damage)} / {Number(rate)} / {Number(size)}" +
                    (recordedDamage.HasValue ? $" | Recorded dmg {Number(recordedDamage)}" : ""));
            else
                detail.Tick = roster.Tick;
        }
        count = spells.Length;
        knownRoster = true;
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
        _ => SpellRosterProvider.Label(type)
    };
}

