namespace SpellIntelligence;

internal enum StoredStatStatus { Unsupported, Missing, Available, Duplicate, Invalid }
internal enum SpellStatBatch { Disabled, PrerequisiteUnavailable, NoRepresentative, Available, Unavailable, Oversized, Changed, Faulted }
internal readonly record struct StoredSpellStat(int Id, StoredStatStatus Status, float? Base = null, int? Mode = null);
internal readonly record struct SpellStatDatum(int Id, float? Base = null, int? Mode = null);

internal interface ISpellStatReader
{
    int? StatCount { get; }
    bool SelectStats(int type);
    SpellStatDatum StatAt(int index, int type);
    bool StatsStillCurrent(int type);
}

internal sealed class SpellStoredStats
{
    internal const int Limit = 32;
    internal const int RowCount = 10;
    private const int EnergyZone = 2;
    private const int Arrow = 14;
    private static readonly int[] ids = { 0, 1, 2, 3, 4, 5, 6, 12, 13, 20 };
    private readonly StoredSpellStat[] rows = new StoredSpellStat[ids.Length];
    internal ReadOnlySpan<StoredSpellStat> Rows => Status == SpellStatBatch.Available ? rows : ReadOnlySpan<StoredSpellStat>.Empty;
    internal SpellStatBatch Status { get; private set; }
    internal int? Type { get; private set; }
    private bool faulted, nextEnergy;

    internal static bool Applies(int spell, int stat) => spell switch
    {
        EnergyZone => stat is 0 or 2 or 4 or 5 or 6 or 12 or 13 or 20,
        Arrow => stat is 0 or 2 or 3 or 12 or 13,
        _ => false
    };

    internal void Sample<T>(ReadOnlySpan<OwnedSpell> roster, ref T reader) where T : struct, ISpellStatReader
    {
        Type = null;
        if (faulted)
        {
            Status = SpellStatBatch.Faulted;
            return;
        }
        bool arrow = false, energy = false;
        foreach (OwnedSpell spell in roster)
        {
            arrow |= spell.Type == Arrow;
            energy |= spell.Type == EnergyZone;
        }
        if (!arrow && !energy)
        {
            Status = SpellStatBatch.NoRepresentative;
            return;
        }
        int type = energy && (!arrow || nextEnergy) ? EnergyZone : Arrow;
        Type = type;
        nextEnergy = type == Arrow;
        try
        {
            if (!reader.SelectStats(type) || reader.StatCount is not int count || count < 0)
            {
                Status = SpellStatBatch.Unavailable;
                return;
            }
            if (count > Limit)
            {
                Status = SpellStatBatch.Oversized;
                return;
            }
            for (int i = 0; i < ids.Length; i++)
                rows[i] = new(ids[i], Applies(type, ids[i]) ? StoredStatStatus.Missing : StoredStatStatus.Unsupported);
            for (int i = 0; i < count; i++)
            {
                if (reader.StatCount != count)
                {
                    Status = SpellStatBatch.Changed;
                    return;
                }
                SpellStatDatum value = reader.StatAt(i, type);
                if (!Applies(type, value.Id))
                    continue;
                int slot = Array.IndexOf(ids, value.Id);
                StoredStatStatus status = rows[slot].Status != StoredStatStatus.Missing ? StoredStatStatus.Duplicate :
                    value.Base is float number && float.IsFinite(number) && value.Mode is >= 0 and <= 2
                        ? StoredStatStatus.Available : StoredStatStatus.Invalid;
                rows[slot] = status == StoredStatStatus.Available ? new(value.Id, status, value.Base, value.Mode)
                    : new(value.Id, status);
            }
            Status = reader.StatCount == count && reader.StatsStillCurrent(type)
                ? SpellStatBatch.Available : SpellStatBatch.Changed;
        }
        catch (Exception)
        {
            faulted = true;
            Status = SpellStatBatch.Faulted;
        }
    }
}
