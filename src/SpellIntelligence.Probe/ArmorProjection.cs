namespace SpellIntelligence;

internal readonly record struct ArmorProjectionInput(float Armor, float MaximumHp, long Lifecycle);
internal enum DefenseProjectionStatus { NoSupportedOffer, IdentityUnavailable, IdentityMismatch, Stale, InvalidDefense, InvalidArithmetic, Ready }

internal readonly record struct ArmorProjection(float Before, float After, float ReductionBefore, float ReductionAfter,
    float ReductionPoints, float FullEhpBefore, float FullEhpAfter, float RelativeFullEhp)
{
    internal static bool Supports(UpgradeOffer offer) => offer is
        { Kind: UpgradeOfferKind.CharacterStat, Spell: -1, Identifier: 14, Amount: 16 or 26 or 36 or 50 };

    internal static ArmorProjectionInput? Input(in SpellRosterSnapshot roster, in DefenseSnapshot defense, long maxAge)
        => Input(roster, defense, maxAge, out _);

    internal static ArmorProjectionInput? Input(in SpellRosterSnapshot roster, in DefenseSnapshot defense, long maxAge,
        out DefenseProjectionStatus status)
    {
        status = DefenseProjectionStatus.IdentityUnavailable;
        if (roster.Status != SpellReadStatus.Available || roster.SceneRun is null ||
            roster.Owner is not SpellOwnerKey owner || defense.Lifecycle is not long lifecycle || defense.Key is null)
            return null;
        status = DefenseProjectionStatus.IdentityMismatch;
        if (defense.Run != roster.Run || defense.Key != new DefenseActorKey(owner.Identity,
                owner.Actor, owner.Health, owner.Owner, owner.IdentityNetwork, owner.ActorNetwork, owner.HealthNetwork))
            return null;
        status = DefenseProjectionStatus.Stale;
        if (defense.Tick > roster.Tick || roster.Tick - defense.Tick > maxAge)
            return null;
        status = DefenseProjectionStatus.InvalidDefense;
        if (defense.Reason != DefenseReason.None ||
            defense.Depletion != DefenseDepletion.Active || defense.StatGate != DefenseStatGate.Complete ||
            defense.Armor is not { Status: DefenseStatStatus.Valid, Value: float armor } ||
            defense.Current is not > 0 || defense.Maximum is not float maximum)
            return null;
        status = DefenseProjectionStatus.Ready;
        return new(armor, maximum, lifecycle);
    }

    internal static ArmorProjection? Calculate(float armor, float maximumHp, UpgradeOffer offer)
    {
        if (!Supports(offer) || !float.IsFinite(armor) || armor < 0 ||
            !float.IsFinite(maximumHp) || maximumHp <= 0)
            return null;
        float after = armor + offer.Amount;
        if (!float.IsFinite(after) || after <= armor)
            return null;
        float beforeMultiplier = DefenseSnapshotProvider.ArmorMultiplier(armor);
        float afterMultiplier = DefenseSnapshotProvider.ArmorMultiplier(after);
        float fullBefore = maximumHp / beforeMultiplier, fullAfter = maximumHp / afterMultiplier;
        float relative = (fullAfter - fullBefore) / fullBefore;
        if (!float.IsFinite(fullBefore) || !float.IsFinite(fullAfter) || !float.IsFinite(relative) ||
            fullBefore <= 0 || fullAfter < fullBefore)
            return null;
        float beforeReduction = 1f - beforeMultiplier, afterReduction = 1f - afterMultiplier;
        return new(armor, after, beforeReduction, afterReduction, 100f * (afterReduction - beforeReduction),
            fullBefore, fullAfter, relative);
    }
}
