namespace SpellIntelligence;

internal static class SpellUpgradeContribution
{
    // SlashDamage and SlashFireRate on build 27205166, ordinary SpellImprovementItem only.
    internal static bool Supports(UpgradeOffer offer) => offer is
        { Kind: UpgradeOfferKind.SpellStat, Spell: 17, Identifier: 0 or 2, Amount: 10 or 15 or 25 or 35 };

    internal static double? Calculate(UpgradeOffer offer, SpellStatBatch status, int? type,
        ReadOnlySpan<StoredSpellStat> stats)
    {
        if (!Supports(offer) || status != SpellStatBatch.Available || type != offer.Spell ||
            stats.Length > SpellStoredStats.Limit)
            return null;
        double? gain = null;
        foreach (ref readonly StoredSpellStat row in stats)
        {
            // A missing identifier leaves the batch unable to rule out an ambiguous target row.
            if (!row.Id.HasValue)
                return null;
            if (row.Id != offer.Identifier)
                continue;
            if (gain.HasValue || row.DuplicateIdentifier || row.Status != StoredStatStatus.Available ||
                row.Mode != 0 || row.Base is not float number || !float.IsFinite(number) || number < 0)
                return null;
            gain = (double)number * offer.Amount / 100;
        }
        return gain;
    }
}
