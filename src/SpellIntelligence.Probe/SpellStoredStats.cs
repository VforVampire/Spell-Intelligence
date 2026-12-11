namespace SpellIntelligence;

internal enum StoredStatStatus { Available, Duplicate, Invalid, UnknownIdentifier, UnsupportedIdentifier, MissingEntry, UnsupportedReceiver }
internal enum SpellStatBatch { Disabled, PrerequisiteUnavailable, NoRepresentative, Available, Unavailable, Oversized, Changed, Faulted }
internal readonly record struct StoredSpellStat(int? Id, StoredStatStatus Status, float? Base = null, int? Mode = null,
    bool DuplicateIdentifier = false);
internal readonly record struct SpellStatDatum(int? Id, float? Base = null, int? Mode = null, bool UnsupportedReceiver = false);

internal interface ISpellStatReader
{
    int? StatCount { get; }
    float? ReadRecordedDamage() => null;
    bool SelectStats(int type);
    SpellStatDatum StatAt(int index);
    bool StatsStillCurrent(SpellRosterSnapshot roster, int slot, int type);
}

internal sealed class SpellStoredStats
{
    internal const int Limit = 32;
    private const int IdentifierCount = 41;
    internal const ulong KnownIdentifierMask = ((1UL << IdentifierCount) - 1) &
        ~((1UL << 21) | (1UL << 28) | (1UL << 29) | (1UL << 31) | (1UL << 32));

    private readonly StoredSpellStat[] rows = new StoredSpellStat[Limit];
    private (long Run, RunIdentity? SceneRun, SpellOwnerKey? Owner) context;
    private int nextType, nextOfferType, rowCount;
    private uint previousOfferTargets;
    private bool ordinaryDue;
    private bool faulted, damageReadFaulted;
    internal float? RecordedDamage { get; private set; }
    internal ReadOnlySpan<StoredSpellStat> Rows => rows.AsSpan(0, rowCount);
    internal SpellStatBatch Status { get; private set; }
    internal int? Type { get; private set; }
    internal int Visited { get; private set; }
    internal ulong? MissingIdentifierMask { get; private set; }

    internal static bool IsKnownIdentifier(int id) =>
        (uint)id < IdentifierCount && (KnownIdentifierMask & (1UL << id)) != 0;

    internal void Clear()
    {
        context = default;
        nextType = 0;
        ResetOfferRotation();
        ResetObservation();
        Status = faulted ? SpellStatBatch.Faulted : SpellStatBatch.PrerequisiteUnavailable;
    }

    internal void Sample<T>(SpellRosterSnapshot snapshot, ReadOnlySpan<OwnedSpell> roster, ref T reader, uint offerTargets = 0)
        where T : struct, ISpellStatReader
    {
        if (snapshot.Status != SpellReadStatus.Available || !snapshot.SceneRun.HasValue || !snapshot.Owner.HasValue ||
            snapshot.Count != roster.Length || roster.Length > SpellRosterProvider.Limit)
        {
            Clear();
            return;
        }
        ResetObservation();
        if (faulted)
        {
            Status = SpellStatBatch.Faulted;
            return;
        }
        var current = (snapshot.Run, snapshot.SceneRun, snapshot.Owner);
        if (context != current)
        {
            context = current;
            nextType = 0;
            ResetOfferRotation();
        }

        if (roster.Length < 2)
            offerTargets = 0;
        if (offerTargets != previousOfferTargets)
        {
            nextOfferType = 0;
            previousOfferTargets = offerTargets;
        }

        // Reserve the next sample for normal rotation even when the offer set changes.
        int priority = !ordinaryDue && offerTargets != 0 ? ChooseSlot(roster, nextOfferType, offerTargets) : -1;
        int slot = priority >= 0 ? priority : ChooseSlot(roster, nextType, uint.MaxValue);
        ordinaryDue = priority >= 0;
        if (slot < 0)
        {
            Status = SpellStatBatch.NoRepresentative;
            return;
        }
        int type = roster[slot].Type;
        Type = type;
        if (priority >= 0)
            nextOfferType = type + 1;
        else
            nextType = type + 1;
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

            Span<int> firstSlots = stackalloc int[IdentifierCount];
            firstSlots.Fill(-1);
            ulong seen = 0;
            bool allIdentifiersReadable = true;
            for (int i = 0; i < count; i++)
            {
                if (reader.StatCount != count)
                {
                    Status = SpellStatBatch.Changed;
                    return;
                }
                Visited++;
                SpellStatDatum value = reader.StatAt(i);
                if (value.Id is not int id)
                {
                    allIdentifiersReadable = false;
                    rows[i] = new(null, value.UnsupportedReceiver ? StoredStatStatus.UnsupportedReceiver : StoredStatStatus.MissingEntry);
                    continue;
                }

                bool inDomain = (uint)id < IdentifierCount;
                bool known = IsKnownIdentifier(id);
                int first = inDomain ? firstSlots[id] : FindEarlier(i, id);
                if (first >= 0)
                {
                    rows[first] = AsDuplicate(rows[first]);
                    rows[i] = rows[first];
                    continue;
                }
                if (inDomain)
                    firstSlots[id] = i;

                if (known)
                    seen |= 1UL << id;
                rows[i] = !inDomain ? new(id, StoredStatStatus.UnknownIdentifier) :
                    !known ? new(id, StoredStatStatus.UnsupportedIdentifier) :
                    value.Base is float number && float.IsFinite(number) && value.Mode is >= 0 and <= 2
                        ? new(id, StoredStatStatus.Available, number, value.Mode)
                        : new(id, StoredStatStatus.Invalid);
            }

            if (reader.StatCount != count || !reader.StatsStillCurrent(snapshot, slot, type) || reader.StatCount != count)
            {
                Status = SpellStatBatch.Changed;
                return;
            }
            rowCount = count;
            if (allIdentifiersReadable)
                MissingIdentifierMask = KnownIdentifierMask & ~seen;
            Status = SpellStatBatch.Available;
            if (!damageReadFaulted)
            {
                try
                {
                    if (reader.ReadRecordedDamage() is float total && float.IsFinite(total) && total >= 0)
                        RecordedDamage = total;
                }
                catch (Exception)
                {
                    damageReadFaulted = true;
                }
            }
        }
        catch (Exception)
        {
            faulted = true;
            Status = SpellStatBatch.Faulted;
        }
    }

    private static int ChooseSlot(ReadOnlySpan<OwnedSpell> roster, int cursor, uint types)
    {
        int first = -1, next = -1;
        for (int i = 0; i < roster.Length; i++)
        {
            int type = roster[i].Type;
            if (!SpellRosterProvider.IsKnownType(type) || (types & (1u << type)) == 0)
                continue;
            if (first < 0 || roster[first].Type > type)
                first = i;
            if (type >= cursor && (next < 0 || roster[next].Type > type))
                next = i;
        }
        return next >= 0 ? next : first;
    }

    private void ResetOfferRotation()
    {
        previousOfferTargets = 0;
        nextOfferType = 0;
        ordinaryDue = false;
    }

    private void ResetObservation()
    {
        Type = null;
        RecordedDamage = null;
        Visited = 0;
        rowCount = 0;
        MissingIdentifierMask = null;
    }

    private int FindEarlier(int index, int id)
    {
        for (int i = 0; i < index; i++)
            if (rows[i].Id == id)
                return i;
        return -1;
    }

    private static StoredSpellStat AsDuplicate(StoredSpellStat row) => row.Status switch
    {
        StoredStatStatus.UnknownIdentifier or StoredStatStatus.UnsupportedIdentifier => row with { DuplicateIdentifier = true },
        _ => new(row.Id, StoredStatStatus.Duplicate, DuplicateIdentifier: true)
    };
}
