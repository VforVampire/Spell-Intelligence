using System.Globalization;
using System.Text;

namespace SpellIntelligence;

internal sealed class SpellIntelligenceDetail
{
    private const string Unavailable = "Stored base stats unavailable.";
    private static readonly int[] ids = { 0, 2, 1, 6, 4, 20, 12, 13 };
    private static readonly string[] names =
        { "Damage", "Cast Rate", "Range", "Size", "Lifetime", "Projectiles", "Critical Chance", "Critical Damage" };
    private static readonly string[] modes = { "PercentAdd", "Flat", "PercentAddLogarithmic" };
    private readonly StoredSpellStat[] values = new StoredSpellStat[ids.Length];
    private readonly StoredSpellStat[] last = new StoredSpellStat[ids.Length];
    private readonly StringBuilder text = new();
    private (long Run, RunIdentity? Scene, SpellOwnerKey? Owner, long Revision, IntelligenceSelection Selection, OwnedSpell Spell) context;
    private long? batchTick;
    private long rosterUntil;
    private string? prepared;
    internal string Fallback { get; private set; } = "";
    internal string? Primary => prepared;

    internal void Clear()
    {
        context = default;
        rosterUntil = 0;
        batchTick = null;
        prepared = null;
    }

    internal void Apply(long now, ClockSnapshot clock, RunIdentity run, IntelligenceSelection selection,
        SpellRosterSnapshot roster, ReadOnlySpan<OwnedSpell> owned, SpellStatBatch status,
        int? type, ReadOnlySpan<StoredSpellStat> stats, long maxRosterAge)
    {
        if (roster.Status != SpellReadStatus.Available || roster.Run != clock.Lifecycle || roster.SceneRun != run ||
            !roster.Owner.HasValue || roster.Count != owned.Length || owned.Length > SpellRosterProvider.Limit ||
            roster.Tick > now || now - roster.Tick >= maxRosterAge || (uint)selection.Slot >= (uint)owned.Length)
        {
            Clear();
            Fallback = selection.View == IntelligenceView.Spell
                ? "Spell intelligence\nSelected owned spell unavailable." : "Element intelligence\nSelected owned spell unavailable.";
            return;
        }

        rosterUntil = roster.Tick + maxRosterAge;
        OwnedSpell selected = owned[selection.Slot];
        var next = (roster.Run, roster.SceneRun, roster.Owner, roster.Revision, selection, selected);
        if (context != next)
        {
            context = next;
            batchTick = null;
            prepared = null;
            string name = SpellHudPresentation.DisplayName(selected.Type);
            if (selection.View == IntelligenceView.Element)
                Fallback = $"Element intelligence | Slot {selection.Slot + 1}\n{name} L{selected.Level}\n" +
                    $"Owned infusion: {ElementIntelligence.Name(selected.Element)}\n" +
                    ElementDetailConfiguration.Describe(selected.Element);
            else
                Fallback = $"Spell intelligence | Slot {selection.Slot + 1}\n{name} L{selected.Level}\n" + Unavailable;
        }

        if (selection.View != IntelligenceView.Spell)
            return;
        if (status is SpellStatBatch.Faulted or SpellStatBatch.PrerequisiteUnavailable)
        {
            batchTick = null;
            return;
        }
        if (type != selected.Type)
            return;
        if (status != SpellStatBatch.Available || stats.Length > SpellStoredStats.Limit)
        {
            batchTick = null;
            return;
        }
        if (batchTick == roster.Tick)
            return;

        Select(stats);
        bool changed = prepared is null;
        for (int i = 0; i < values.Length; i++)
            changed |= values[i] != last[i];
        batchTick = roster.Tick;
        if (!changed)
            return;
        values.CopyTo(last, 0);
        text.Clear().Append("Spell intelligence | Slot ").Append(selection.Slot + 1).Append('\n')
            .Append(SpellHudPresentation.DisplayName(selected.Type)).Append(" L").Append(selected.Level)
            .Append("\nStored base values | Calculation mode");
        bool any = false;
        for (int i = 0; i < last.Length; i++)
        {
            StoredSpellStat stat = last[i];
            if (stat is not { Base: float value, Mode: int mode })
                continue;
            any = true;
            text.Append('\n').Append(names[i]).Append(": ").Append(value.ToString("R", CultureInfo.InvariantCulture));
            if (ids[i] is 12 or 13)
                text.Append('%');
            text.Append(" | ").Append(modes[mode]);
        }
        prepared = any ? text.ToString() : Fallback;
    }

    internal bool IsCurrent(long now) => now < rosterUntil;
    internal bool HasStats(long now, long maxStatAge) =>
        IsCurrent(now) && batchTick is long tick && now >= tick && now - tick < maxStatAge;

    private void Select(ReadOnlySpan<StoredSpellStat> stats)
    {
        Array.Clear(values);
        uint seen = 0;
        foreach (StoredSpellStat stat in stats)
        {
            int index = Array.IndexOf(ids, stat.Id ?? -1);
            if (index < 0)
                continue;
            uint bit = 1u << index;
            if ((seen & bit) != 0 || stat.DuplicateIdentifier ||
                stat is not { Status: StoredStatStatus.Available, Base: float value, Mode: >= 0 and <= 2 } ||
                !float.IsFinite(value))
                values[index] = default;
            else
                values[index] = stat;
            seen |= bit;
        }
    }
}
