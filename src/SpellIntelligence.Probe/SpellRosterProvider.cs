namespace SpellIntelligence;

internal enum SpellReadStatus
{
    Available, NoRun, OwnerUnavailable, RosterUnavailable, Oversized, Duplicate, InvalidValue, Changed, Faulted
}

internal readonly record struct SpellOwnerKey(int Identity, int Actor, int Health, ulong Owner,
    ulong IdentityNetwork, ulong ActorNetwork, ulong HealthNetwork, int Stats, ulong StatsNetwork);
internal readonly record struct OwnedSpell(int Type, int Level, int Element);
internal readonly record struct SpellRosterSnapshot(long Tick, long Run, RunIdentity? SceneRun,
    SpellOwnerKey? Owner, int Count, long Revision, SpellReadStatus Status);

internal interface ISpellRosterReader
{
    int? Count { get; }
    int TypeAt(int index);
    int Level(int type);
    int Element(int type);
    bool IsCurrent(SpellOwnerKey owner);
}

internal sealed class SpellRosterProvider
{
    internal const int Limit = 8;
    private static readonly string[] labels =
    {
        "Orb", "Boomerang", "EnergyZone", "Laser", "Proximity", "Shotgun", "Rifle", "Smg", "Trail",
        "BombLauncher", "FallingStar", "Mine", "Fence", "Beam", "Arrow", "Plant", "Summon", "Slash",
        "Meteor", "Book", "Bell", "Clap", "Dice", "Splinter", "Sawblade", "Turret", "Fist"
    };
    private readonly OwnedSpell[] rows = new OwnedSpell[Limit];
    private long revision;
    private uint membership;
    internal SpellRosterSnapshot Snapshot { get; private set; } = new(0, 0, null, null, 0, 0, SpellReadStatus.NoRun);
    internal ReadOnlySpan<OwnedSpell> Rows => rows.AsSpan(0, Snapshot.Count);
    internal bool Faulted { get; private set; }
    internal static bool IsKnownType(int type) => (uint)type < labels.Length;
    internal static int KnownTypeCount => labels.Length;
    internal static string Label(int type) => IsKnownType(type) ? labels[type] : "Unknown";

    internal bool Boundary(long now, long run, RunIdentity? sceneRun)
    {
        if (Snapshot.Run == run && Snapshot.SceneRun == sceneRun)
            return false;
        Clear(now, run, sceneRun, sceneRun.HasValue ? SpellReadStatus.OwnerUnavailable : SpellReadStatus.NoRun);
        return true;
    }

    internal void Sample<T>(long now, long run, RunIdentity? sceneRun, SpellOwnerKey? owner, ref T reader)
        where T : struct, ISpellRosterReader
    {
        Boundary(now, run, sceneRun);
        if (!sceneRun.HasValue || Faulted || !owner.HasValue)
        {
            Clear(now, run, sceneRun, !sceneRun.HasValue ? SpellReadStatus.NoRun :
                Faulted ? SpellReadStatus.Faulted : SpellReadStatus.OwnerUnavailable);
            return;
        }
        try
        {
            if (reader.Count is not int count || count < 0)
            {
                Clear(now, run, sceneRun, SpellReadStatus.RosterUnavailable);
                return;
            }
            if (count > Limit)
            {
                Clear(now, run, sceneRun, SpellReadStatus.Oversized);
                return;
            }
            uint seen = 0;
            for (int i = 0; i < count; i++)
            {
                if (reader.Count != count)
                {
                    Clear(now, run, sceneRun, SpellReadStatus.Changed);
                    return;
                }
                int type = reader.TypeAt(i);
                if (!IsKnownType(type))
                {
                    Clear(now, run, sceneRun, SpellReadStatus.InvalidValue);
                    return;
                }
                uint flag = 1u << type;
                if ((seen & flag) != 0)
                {
                    Clear(now, run, sceneRun, SpellReadStatus.Duplicate);
                    return;
                }
                seen |= flag;
                rows[i] = new(type, reader.Level(type), reader.Element(type));
                if (rows[i].Level < 1 || (uint)rows[i].Element > 20)
                {
                    Clear(now, run, sceneRun, SpellReadStatus.InvalidValue);
                    return;
                }
            }
            if (reader.Count != count || !reader.IsCurrent(owner.Value))
            {
                Clear(now, run, sceneRun, SpellReadStatus.Changed);
                return;
            }
            if (Snapshot.Status != SpellReadStatus.Available || Snapshot.Owner != owner || seen != membership)
                revision++;
            membership = seen;
            Snapshot = new(now, run, sceneRun, owner, count, revision, SpellReadStatus.Available);
        }
        catch (Exception)
        {
            Fail(now, run, sceneRun);
        }
    }

    internal void Fail(long now, long run, RunIdentity? sceneRun)
    {
        Faulted = true;
        Clear(now, run, sceneRun, SpellReadStatus.Faulted);
    }

    private void Clear(long now, long run, RunIdentity? sceneRun, SpellReadStatus reason)
    {
        membership = 0;
        Snapshot = new(now, run, sceneRun, null, 0, revision, reason);
    }
}
