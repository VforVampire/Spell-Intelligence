namespace SpellIntelligence;

internal enum DefenseReason
{
    None, NoRun, ManagerUnavailable, RegistryUnavailable, RegistryCap, RegistryChanged, OwnerMissing,
    OwnerAmbiguous, OwnerMismatch, SceneMismatch, LinkUnavailable, InvalidIdentity, InvalidHp,
    MaximumUninitialized, CurrentExceedsMaximum, InvalidDepletion, ReadFailed, Teardown
}

internal enum DefenseDepletion { Active, Pending, Depleted }
internal enum DefenseStatStatus { Unavailable, Missing, Duplicate, Valid, Invalid, Faulted }
internal enum DefenseStatKind { Other, Armor, Dodge }
internal enum DefenseStatGate { NotAttempted, Complete, SourceUnavailable, SourceMismatch, ListUnavailable, Cap, Changed, Faulted }
internal readonly record struct DefenseActorKey(int Identity, int Actor, int Health, ulong Owner,
    ulong IdentityNetwork, ulong ActorNetwork, ulong HealthNetwork);
internal readonly record struct DefenseDirect(DefenseReason Reason, DefenseActorKey? Key = null,
    float Current = 0, float Maximum = 0, bool Invulnerable = false, int Depletion = 0);
internal readonly record struct DefenseValue(DefenseStatStatus Status, float? Value = null);
internal readonly record struct ArmorOnly(float Multiplier, float Reduction, float? CurrentEhp, float? FullEhp);
internal readonly record struct DefenseSnapshot(long Tick, long Run, long? Lifecycle, DefenseActorKey? Key,
    DefenseReason Reason, float? Current, float? Maximum, bool? Invulnerable, DefenseDepletion? Depletion,
    DefenseStatGate StatGate, DefenseValue Armor, DefenseValue Dodge, ArmorOnly? Derived);

internal sealed class DefenseSnapshotProvider
{
    private DefenseActorKey? selected;
    private long run;
    private long lifecycle;
    internal DefenseSnapshot Snapshot { get; private set; }

    internal void Boundary(long tick, long currentRun, bool active)
    {
        if (!active || run != currentRun)
        {
            run = currentRun;
            Clear(tick, DefenseReason.NoRun);
        }
    }

    internal DefenseSnapshot Clear(long tick, DefenseReason reason)
    {
        selected = null;
        return Snapshot = new(tick, run, null, null, reason, null, null, null, null, default, default, default, null);
    }

    internal DefenseSnapshot Apply(long tick, DefenseDirect direct)
    {
        if (direct.Key is not DefenseActorKey key)
            return Clear(tick, direct.Reason);
        if (key != selected)
            lifecycle++;
        selected = key;

        float? current = Valid(direct.Current) ? direct.Current : null;
        float? maximum = Valid(direct.Maximum) && direct.Maximum > 0 ? direct.Maximum : null;
        DefenseReason reason = current.HasValue && Valid(direct.Maximum) ? DefenseReason.None : DefenseReason.InvalidHp;
        if (reason == DefenseReason.None && maximum is null)
            reason = DefenseReason.MaximumUninitialized;
        if (current is float hp && maximum is float cap && hp > cap)
        {
            current = null;
            reason = DefenseReason.CurrentExceedsMaximum;
        }
        DefenseDepletion? depletion = direct.Depletion is >= 0 and <= 2 ? (DefenseDepletion)direct.Depletion : null;
        if (depletion is null && reason == DefenseReason.None)
            reason = DefenseReason.InvalidDepletion;
        return Snapshot = new(tick, run, lifecycle, key, reason, current, maximum, direct.Invulnerable,
            depletion, default, default, default, null);
    }

    internal DefenseSnapshot ApplyStats(DefenseStatGate gate, DefenseValue armor, DefenseValue dodge)
    {
        if (Snapshot.Key is null)
            return Snapshot;
        ArmorOnly? isolated = null;
        if (armor is { Status: DefenseStatStatus.Valid, Value: float rating })
        {
            float m = ArmorMultiplier(rating);
            bool live = Snapshot.Reason == DefenseReason.None && Snapshot.Depletion == DefenseDepletion.Active &&
                Snapshot.Current > 0;
            isolated = new(m, 1f - m, live ? Ehp(Snapshot.Current, m) : null,
                live ? Ehp(Snapshot.Maximum, m) : null);
        }
        return Snapshot = Snapshot with { StatGate = gate, Armor = armor, Dodge = dodge, Derived = isolated };
    }

    internal static DefenseValue StatValue(int presence, float value, bool percentage)
    {
        if (presence != 1)
            return new(presence == 0 ? DefenseStatStatus.Missing : DefenseStatStatus.Duplicate);
        if (!Valid(value) || (percentage && value > 100))
            return new(DefenseStatStatus.Invalid, float.IsFinite(value) ? value : null);
        return new(DefenseStatStatus.Valid, value);
    }

    private static float? Ehp(float? hp, float multiplier)
        => hp is float value && float.IsFinite(value / multiplier) ? value / multiplier : null;

    internal static float ArmorMultiplier(float rating) => (1f + 0.007f * rating) / (1f + 0.016f * rating);

    private static bool Valid(float value) => float.IsFinite(value) && value >= 0;
}
