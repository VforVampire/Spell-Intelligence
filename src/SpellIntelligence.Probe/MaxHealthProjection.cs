namespace SpellIntelligence;

internal readonly record struct MaxHealthProjection(float Before, float After, float FullEhpBefore,
    float FullEhpAfter, float RelativeFullEhp)
{
    internal static bool Supports(UpgradeOffer offer) => offer is
        { Kind: UpgradeOfferKind.CharacterStat, Spell: -1, Identifier: 8, Amount: 100 or 200 or 300 or 400 };

    internal static MaxHealthProjection? Calculate(float armor, float maximumHp, UpgradeOffer offer)
    {
        if (!Supports(offer) || !float.IsFinite(armor) || armor < 0 ||
            !float.IsFinite(maximumHp) || maximumHp <= 0)
            return null;
        float after = maximumHp + offer.Amount;
        float multiplier = DefenseSnapshotProvider.ArmorMultiplier(armor);
        float beforeEhp = maximumHp / multiplier, afterEhp = after / multiplier;
        float relative = (afterEhp - beforeEhp) / beforeEhp;
        return after > maximumHp && float.IsFinite(after) && beforeEhp > 0 &&
            float.IsFinite(beforeEhp) && float.IsFinite(afterEhp) && float.IsFinite(relative)
            ? new(maximumHp, after, beforeEhp, afterEhp, relative) : null;
    }
}
