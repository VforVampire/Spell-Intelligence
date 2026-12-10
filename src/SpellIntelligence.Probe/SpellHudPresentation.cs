using System.Globalization;

namespace SpellIntelligence;

internal sealed class SpellHudPresentation
{
    private readonly OwnedSpell[] owned = new OwnedSpell[SpellRosterProvider.Limit];
    private readonly string[] rows = new string[SpellRosterProvider.Limit];
    private OwnedSpell? representative;
    private (long Run, RunIdentity? Scene, SpellOwnerKey? Owner, long Revision) context;
    private (float? Damage, float? Rate, float? Size) bases;
    private long? tick, statTick;
    private int count;
    private bool knownRoster;

    internal int Count => count;
    internal string Empty => knownRoster ? "No owned spells" : "Spell roster unavailable";
    internal string StatHeading { get; private set; } = "Stored base stats unavailable";
    internal string Stats { get; private set; } = "";
    internal string Configuration => count > 0 ? ElementIntelligence.ConfigurationLine(owned[0].Element) : "";
    internal string Row(int index) => rows[index];
    internal bool IsFresh(long now, long maxAge) => tick is long last && now >= last && now - last <= maxAge;
    internal bool HasFreshStats(long now, long maxAge) =>
        statTick is long last && now >= last && now - last <= maxAge;

    internal void Clear()
    {
        tick = null;
        count = 0;
        knownRoster = false;
        SetStats(null, default, null);
    }

    internal void Apply(SpellRosterSnapshot roster, ReadOnlySpan<OwnedSpell> spells, SpellStatBatch status,
        int? type, ReadOnlySpan<StoredSpellStat> stats)
    {
        tick = roster.Tick;
        if (roster.Status != SpellReadStatus.Available || !roster.Owner.HasValue || !roster.SceneRun.HasValue ||
            spells.Length != roster.Count || spells.Length > SpellRosterProvider.Limit)
        {
            count = 0;
            knownRoster = false;
            SetStats(null, default, null);
            return;
        }

        for (int i = 0; i < spells.Length; i++)
        {
            OwnedSpell spell = spells[i];
            if (rows[i] is null || owned[i] != spell)
            {
                rows[i] = string.Create(CultureInfo.InvariantCulture,
                    $"{DisplayName(spell.Type)} L{spell.Level} | {ElementIntelligence.Name(spell.Element)}");
                owned[i] = spell;
            }
        }
        count = spells.Length;
        knownRoster = true;
        // The first roster entry anchors the UI while Stage B continues sampling every owned spell.
        var current = (roster.Run, roster.SceneRun, roster.Owner, roster.Revision);
        OwnedSpell? chosen = count > 0 ? spells[0] : null;
        if (context != current || representative != chosen)
            SetStats(chosen, default, null);
        context = current;
        if (!chosen.HasValue || status is SpellStatBatch.Faulted or SpellStatBatch.PrerequisiteUnavailable)
        {
            SetStats(chosen, default, null);
            return;
        }
        if (chosen.Value.Type != type)
            return;

        if (status == SpellStatBatch.Available && stats.Length <= SpellStoredStats.Limit)
            SetStats(chosen, (Value(stats, 0), Value(stats, 2), Value(stats, 6)), roster.Tick);
        else
            SetStats(chosen, default, null);
    }

    private void SetStats(OwnedSpell? spell, (float? Damage, float? Rate, float? Size) values, long? updated)
    {
        statTick = updated;
        if (representative == spell && bases == values)
            return;
        representative = spell;
        bases = values;
        StatHeading = spell.HasValue
            ? "Stored base | " + DisplayName(spell.Value.Type)
            : "Stored base stats unavailable";
        Stats = spell.HasValue
            ? $"Dmg {Number(values.Damage)} | Rate {Number(values.Rate)} | Size {Number(values.Size)}"
            : "";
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

    // Use a native UI name where the pinned-build roster-to-UI mapping has been corroborated.
    private static string DisplayName(int type) => type switch
    {
        5 => "Phantom Blades",
        11 => "Chthonic Charge",
        _ => SpellRosterProvider.Label(type)
    };
}
