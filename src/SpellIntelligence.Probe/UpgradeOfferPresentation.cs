using System.Globalization;
using System.Diagnostics;

namespace SpellIntelligence;

internal enum UpgradeOfferKind { Unsupported, CharacterStat, SpellStat, Infusion }
internal enum OfferProjectionState { NoSupportedOffer, Ineligible, CacheHit, Refreshed }
internal readonly record struct UpgradeOffer(UpgradeOfferKind Kind, int Spell, int Identifier, float Amount);

internal sealed class UpgradeOfferPresentation
{
    internal const int Limit = 4;
    private readonly UpgradeOffer[] previous = new UpgradeOffer[Limit];
    private readonly int[] previousElement = new int[Limit];
    private readonly string[] rows = new string[Limit];
    private readonly string[] blocks = new string[Limit];
    private readonly string[] spellBlocks = new string[Limit];
    private readonly double[] previousGains = new double[Limit];
    private long tick;
    private int textCount;
    private static readonly long DefenseMaxAge = Stopwatch.Frequency + Stopwatch.Frequency / 4;
    private UpgradeOfferPresentationCache projection;
    private SpellRosterSnapshot projectionRoster;
    private long defenseTick;
    private bool showProjection;
    private bool hasDefenseOffer, hasSpellOffer;
    internal OfferProjectionState ProjectionState { get; private set; }
    internal bool ProjectionRefreshed => ProjectionState == OfferProjectionState.Refreshed;
    internal DefenseProjectionStatus DefenseStatus { get; private set; }
    internal string Text { get; private set; } = "";
    internal int Count { get; private set; }
    internal ReadOnlySpan<UpgradeOffer> Observed => previous.AsSpan(0, Count);

    internal void Clear()
    {
        Count = 0;
        showProjection = false;
    }

    internal bool IsFresh(long now, long age) => Count > 0 && now >= tick && now - tick <= age;
    internal string Row(int index) => rows[index];

    internal void Apply(long now, ReadOnlySpan<UpgradeOffer> offers, ReadOnlySpan<OwnedSpell> owned)
    {
        if (offers.IsEmpty || offers.Length > Limit)
        {
            Clear();
            return;
        }
        bool changed = textCount != offers.Length;
        for (int i = 0; i < offers.Length; i++)
        {
            UpgradeOffer offer = offers[i];
            int element = -1;
            if (offer.Kind == UpgradeOfferKind.Infusion)
                foreach (OwnedSpell spell in owned)
                    if (spell.Type == offer.Spell)
                        element = spell.Element;
            if (rows[i] is null || previous[i] != offer || previousElement[i] != element)
            {
                previous[i] = offer;
                previousElement[i] = element;
                changed = true;
                rows[i] = Format(i + 1, offer, element);
            }
        }
        if (changed)
        {
            Text = string.Join("\n", rows, 0, offers.Length);
            textCount = offers.Length;
            projection = default;
            Array.Fill(previousGains, double.NaN);
            hasDefenseOffer = hasSpellOffer = false;
            foreach (UpgradeOffer offer in offers)
            {
                hasDefenseOffer |= ArmorProjection.Supports(offer) || MaxHealthProjection.Supports(offer);
                hasSpellOffer |= SpellUpgradeContribution.Supports(offer);
            }
        }
        showProjection = false;
        tick = now;
        Count = offers.Length;
    }

    internal void UpdateProjection(in SpellRosterSnapshot roster, in DefenseSnapshot defense,
        SpellStatBatch status = SpellStatBatch.Disabled, int? type = null, ReadOnlySpan<StoredSpellStat> stats = default)
    {
        showProjection = false;
        ProjectionState = OfferProjectionState.NoSupportedOffer;
        DefenseStatus = DefenseProjectionStatus.NoSupportedOffer;
        if (Count == 0 || tick != roster.Tick || (!hasDefenseOffer && !hasSpellOffer))
            return;
        ProjectionState = OfferProjectionState.Ineligible;
        ArmorProjectionInput? input = null;
        if (hasDefenseOffer)
        {
            input = ArmorProjection.Input(roster, defense, DefenseMaxAge, out DefenseProjectionStatus reason);
            DefenseStatus = reason;
        }
        Span<double> gains = stackalloc double[Limit];
        gains.Fill(double.NaN);
        bool hasGain = false;
        if (hasSpellOffer && roster.Status == SpellReadStatus.Available && roster.Owner.HasValue && roster.SceneRun.HasValue)
        {
            for (int i = 0; i < Count; i++)
                if (SpellUpgradeContribution.Calculate(previous[i], status, type, stats) is double gain)
                {
                    gains[i] = gain;
                    hasGain = true;
                }
        }
        if (projection.Input != input || !System.MemoryExtensions.SequenceEqual(gains, previousGains.AsSpan()))
        {
            gains.CopyTo(previousGains);
            RefreshProjection(input, gains, hasGain);
            if (projection.Text is not null || projection.SpellText is not null)
                ProjectionState = OfferProjectionState.Refreshed;
        }
        else if (projection.Text is not null || projection.SpellText is not null)
            ProjectionState = OfferProjectionState.CacheHit;
        if (input.HasValue && projection.Text is null)
            DefenseStatus = DefenseProjectionStatus.InvalidArithmetic;
        projectionRoster = roster;
        defenseTick = defense.Tick;
        showProjection = projection.Text is not null;
    }

    private void RefreshProjection(ArmorProjectionInput? defense, ReadOnlySpan<double> gains, bool hasGain)
    {
        const string spellAssumption = "Base and other inputs fixed.";
        int spellLines = Count;
        if (hasGain)
        {
            for (int i = 0; i < Count; i++)
            {
                spellBlocks[i] = rows[i];
                if (!double.IsNaN(gains[i]))
                {
                    string stat = previous[i].Identifier == 0 ? "Damage" : "Cast rate";
                    spellBlocks[i] = string.Create(CultureInfo.InvariantCulture,
                        $"{rows[i]}\n   Conditional stat gain +{gains[i]:G5} {stat}");
                    spellLines++;
                }
            }
        }
        string? spellText = hasGain ? string.Join("\n", spellBlocks, 0, Count) +
            "\nNo override. " + spellAssumption : null;
        string? text = null;
        int lines = spellLines;
        if (defense is ArmorProjectionInput input)
        {
            for (int i = 0; i < Count; i++)
            {
                blocks[i] = hasGain ? spellBlocks[i] : rows[i];
                if (MaxHealthProjection.Calculate(input.Armor, input.MaximumHp, previous[i]) is MaxHealthProjection hp)
                {
                    blocks[i] = string.Create(CultureInfo.InvariantCulture,
                        $"{rows[i]}\n   Conditional Max HP {hp.Before:0.##} \u2192 {hp.After:0.##}\n   Full HP EHP {hp.FullEhpBefore:0} \u2192 {hp.FullEhpAfter:0} (+{hp.RelativeFullEhp:P2})");
                    lines += 2;
                    continue;
                }
                if (ArmorProjection.Calculate(input.Armor, input.MaximumHp, previous[i]) is not ArmorProjection p)
                    continue;
                blocks[i] = string.Create(CultureInfo.InvariantCulture,
                    $"{rows[i]}\n   Conditional Armor {p.Before:0.##} \u2192 {p.After:0.##}\n   Reduction {p.ReductionBefore:P2} \u2192 {p.ReductionAfter:P2} (+{p.ReductionPoints:0.00} pp)\n   Full HP EHP {p.FullEhpBefore:0} \u2192 {p.FullEhpAfter:0} (+{p.RelativeFullEhp:P2})");
                lines += 3;
            }
            if (lines > spellLines)
                text = string.Join("\n", blocks, 0, Count) +
                    "\nNo override. Other stat inputs fixed.\nArmor holds HP fixed. No healing forecast." +
                    (hasGain ? "\n" + spellAssumption : "");
        }
        projection = new(defense, text, lines + (hasGain ? 3 : 2), spellText, spellLines + 1);
    }

    internal void InvalidateProjection(long now, in DefenseSnapshot defense)
    {
        if (showProjection && defense.Tick != defenseTick &&
            ArmorProjection.Input(projectionRoster with { Tick = now }, defense, DefenseMaxAge) != projection.Input)
            showProjection = false;
    }

    internal (string Text, int Lines) Display(long now)
    {
        if (Count != 0 && showProjection && now >= defenseTick && now - defenseTick <= DefenseMaxAge &&
            projection.Text is string text)
            return (text, projection.Lines);
        return Count != 0 && projection.SpellText is string spell ? (spell, projection.SpellLines) : (Text, Count);
    }

    private readonly record struct UpgradeOfferPresentationCache(ArmorProjectionInput? Input, string? Text, int Lines,
        string? SpellText, int SpellLines);

    private static string Format(int slot, UpgradeOffer offer, int ownedElement)
    {
        string target = offer.Spell < 0 ? "Character" : SpellHudPresentation.DisplayName(offer.Spell);
        if (offer.Kind == UpgradeOfferKind.Infusion)
        {
            string offered = ElementIntelligence.Name(offer.Identifier);
            return ConditionalInfusion(ownedElement, offer.Identifier) is int next
                ? $"{slot}. {target} | {offered} \u2192 {ElementIntelligence.Name(next)}"
                : $"{slot}. {target} | Infuse {offered}";
        }
        if (offer.Kind is UpgradeOfferKind.CharacterStat or UpgradeOfferKind.SpellStat &&
            float.IsFinite(offer.Amount) && SpellStoredStats.IsKnownIdentifier(offer.Identifier))
        {
            string stat = offer.Identifier switch
            {
                0 => "Damage", 2 => "Cast rate", 6 => "Size", 7 => "Move Speed", 8 => "Max HP",
                9 => "Luck", 12 => "Critical Chance",
                14 => "Armor", 15 => "Dodge", 16 => "Health Regeneration",
                _ => $"Stat {offer.Identifier}"
            };
            return string.Create(CultureInfo.InvariantCulture, $"{slot}. {target} | {stat} input {offer.Amount:+0.###;-0.###;0}");
        }
        return $"{slot}. Other choice";
    }

    // Scope the counterfactual to the chosen core infusion and the current owned element.
    // The observed choice supplies applicability. Combined states have no inferred result.
    internal static int? ConditionalInfusion(int owned, int offered)
    {
        if (!IsCore(offered))
            return null;
        if (owned == 0)
            return offered;
        return (Math.Min(owned, offered), Math.Max(owned, offered)) switch
        {
            (1, 1) => 2, (1, 3) => 5, (1, 6) => 8, (1, 10) => 12, (1, 15) => 17,
            (3, 3) => 4, (3, 6) => 9, (3, 10) => 14, (3, 15) => 18,
            (6, 6) => 7, (6, 10) => 13, (6, 15) => 19,
            (10, 10) => 11, (10, 15) => 20, (15, 15) => 16,
            _ => null
        };
    }

    internal static bool IsCore(int id) => id is 1 or 3 or 6 or 10 or 15;
}
