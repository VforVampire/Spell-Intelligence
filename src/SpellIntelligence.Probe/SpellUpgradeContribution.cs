namespace SpellIntelligence;

internal static class SpellUpgradeContribution
{
    // Build 27205166 joins enabled ordinary cards to their exact configuration stat entries.
    // See evidence/check_spell_eligibility.py for the serialized tier values and reducer modes.
    internal static bool Supports(UpgradeOffer offer)
    {
        if (offer.Kind != UpgradeOfferKind.SpellStat || !SpellRosterProvider.IsKnownType(offer.Spell))
            return false;

        bool standardAmount = offer.Amount is 10 or 15 or 25 or 35;
        return offer.Identifier switch
        {
            0 or 2 => standardAmount,
            1 when offer.Spell == 23 => offer.Amount is 10 or 15 or 20 or 25,
            1 => offer.Spell is 1 or 13 or 26 && standardAmount,
            4 when offer.Spell == 6 => offer.Amount is 16 or 27 or 38,
            4 => offer.Spell is 2 or 7 or 12 or 16 or 19 or 24 or 25 && standardAmount,
            _ => false
        };
    }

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
