using System.Globalization;
using System.Diagnostics;

namespace SpellIntelligence;

internal enum UpgradeOfferKind { Unsupported, CharacterStat, SpellStat, Infusion }
internal enum OfferProjectionState { NoSupportedOffer, Ineligible, CacheHit, Refreshed }
[Flags]
internal enum SpellProjectionStatus { NoSupportedOffer = 0, BatchUnavailable = 1, OtherTarget = 2, InvalidStat = 4, Ready = 8 }
internal readonly record struct UpgradeOffer(UpgradeOfferKind Kind, int Spell, int Identifier, float Amount);

internal sealed class UpgradeOfferPresentation
{
    internal const int Limit = 4;
    private readonly UpgradeOffer[] previous = new UpgradeOffer[Limit];
    private readonly int[] previousElement = new int[Limit];
    private readonly string[] rows = new string[Limit];
    private readonly bool[] configurationRows = new bool[Limit];
    private readonly string[] blocks = new string[Limit];
    private readonly string[] spellBlocks = new string[Limit];
    // One variant per first successful card slot, plus one for no usable spell gain.
    // Character previews name the sampled spell. Cache them separately by exact type.
    private readonly UpgradeOfferPresentationCache[] variants = new UpgradeOfferPresentationCache[Limit + 1 + SpellRosterProvider.KnownTypeCount];
    private readonly double[] previousGains = new double[(Limit + 1 + SpellRosterProvider.KnownTypeCount) * Limit];
    private long tick;
    private int textCount, rawLines;
    private static readonly long DefenseMaxAge = Stopwatch.Frequency + Stopwatch.Frequency / 4;
    private UpgradeOfferPresentationCache projection;
    private SpellRosterSnapshot projectionRoster;
    private long defenseTick;
    private bool showProjection, showSpell;
    private bool hasDefenseOffer;
    private uint spellOfferSlots, characterOfferSlots;
    internal uint SpellTargets { get; private set; }
    internal SpellProjectionStatus SpellStatus { get; private set; }
    internal OfferProjectionState ProjectionState { get; private set; }
    internal bool ProjectionRefreshed => ProjectionState == OfferProjectionState.Refreshed;
    internal DefenseProjectionStatus DefenseStatus { get; private set; }
    internal string Text { get; private set; } = "";
    internal int Count { get; private set; }
    internal ReadOnlySpan<UpgradeOffer> Observed => previous.AsSpan(0, Count);

    internal void Clear()
    {
        Count = 0;
        showProjection = showSpell = false;
        SpellStatus = SpellProjectionStatus.NoSupportedOffer;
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
                rows[i] = Format(i + 1, offer, element, out configurationRows[i]);
            }
        }
        if (changed)
        {
            Text = offers.Length == 1 ? rows[0] : string.Join("\n", rows, 0, offers.Length);
            textCount = offers.Length;
            rawLines = textCount;
            projection = default;
            Array.Clear(variants);
            hasDefenseOffer = false;
            SpellTargets = spellOfferSlots = characterOfferSlots = 0;
            for (int i = 0; i < offers.Length; i++)
            {
                UpgradeOffer offer = offers[i];
                if (configurationRows[i])
                    rawLines++;
                hasDefenseOffer |= ArmorProjection.Supports(offer) || MaxHealthProjection.Supports(offer);
                if (SpellUpgradeContribution.Supports(offer))
                {
                    SpellTargets |= 1u << offer.Spell;
                    spellOfferSlots |= 1u << i;
                }
                if (SpellUpgradeContribution.SupportsCharacter(offer))
                    characterOfferSlots |= 1u << i;
            }
        }
        showProjection = showSpell = false;
        tick = now;
        Count = offers.Length;
    }

    internal bool OnCards { get; set; }

    internal void UpdateProjection(in SpellRosterSnapshot roster, in DefenseSnapshot defense,
        SpellStatBatch status = SpellStatBatch.Disabled, int? type = null, ReadOnlySpan<StoredSpellStat> stats = default,
        ReadOnlySpan<OwnedSpell> owned = default)
    {
        showProjection = showSpell = false;
        SpellStatus = SpellProjectionStatus.NoSupportedOffer;
        ProjectionState = OfferProjectionState.NoSupportedOffer;
        DefenseStatus = DefenseProjectionStatus.NoSupportedOffer;
        uint contributionSlots = spellOfferSlots | characterOfferSlots;
        if (Count == 0 || tick != roster.Tick || (!hasDefenseOffer && contributionSlots == 0))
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
        int variant = Limit;
        int? characterType = null;
        if (contributionSlots != 0)
        {
            bool available = roster.Status == SpellReadStatus.Available && roster.Owner.HasValue &&
                roster.SceneRun.HasValue && status == SpellStatBatch.Available;
            bool knownSample = available && type is int sampled && SpellRosterProvider.IsKnownType(sampled);
            bool characterAvailable = characterOfferSlots != 0 && knownSample && owned.Length == roster.Count &&
                owned.Length <= SpellRosterProvider.Limit && ContainsType(owned, type.GetValueOrDefault());
            Span<float> bases = stackalloc float[SpellUpgradeContribution.BaseSlots];
            if (knownSample && (characterAvailable || (SpellTargets & (1u << type.GetValueOrDefault())) != 0))
                SpellUpgradeContribution.ReadBases(stats, bases, characterAvailable);
            else
                bases.Fill(float.NaN);

            for (int i = 0; i < Count; i++)
            {
                uint slot = 1u << i;
                if ((contributionSlots & slot) == 0)
                    continue;
                UpgradeOffer offer = previous[i];
                bool character = (characterOfferSlots & slot) != 0;
                float basis = bases[SpellUpgradeContribution.BaseSlot(offer.Identifier)];
                if (!available || (character && !characterAvailable))
                    SpellStatus |= SpellProjectionStatus.BatchUnavailable;
                else if (!character && type != offer.Spell)
                    SpellStatus |= SpellProjectionStatus.OtherTarget;
                else if (!float.IsNaN(basis))
                {
                    gains[i] = offer.Identifier is 12 or 13 ? offer.Amount : SpellUpgradeContribution.Gain(basis, offer.Amount);
                    variant = Math.Min(variant, i);
                    if (character)
                        characterType = type;
                    SpellStatus |= SpellProjectionStatus.Ready;
                }
                else
                    SpellStatus |= SpellProjectionStatus.InvalidStat;
            }
        }
        bool hasGain = variant != Limit;
        if (characterType is int recipient)
            variant = Limit + 1 + recipient;
        ref UpgradeOfferPresentationCache cached = ref variants[variant];
        Span<double> cachedGains = previousGains.AsSpan(variant * Limit, Limit);
        bool refresh = !cached.Initialized || cached.Input != input;
        // Both spans have exactly Limit slots. Equals preserves the unavailable NaN sentinel.
        for (int i = 0; !refresh && i < Limit; i++)
            refresh = !gains[i].Equals(cachedGains[i]);
        if (refresh)
        {
            gains.CopyTo(cachedGains);
            cached = BuildProjection(input, gains, hasGain, characterType);
        }
        projection = cached;
        if (projection.Text is not null || hasGain)
            ProjectionState = refresh ? OfferProjectionState.Refreshed : OfferProjectionState.CacheHit;
        if (input.HasValue && projection.Text is null)
            DefenseStatus = DefenseProjectionStatus.InvalidArithmetic;
        projectionRoster = roster;
        defenseTick = defense.Tick;
        showProjection = projection.Text is not null;
        showSpell = projection.SpellText is not null;
    }

    private static bool ContainsType(ReadOnlySpan<OwnedSpell> owned, int type)
    {
        foreach (OwnedSpell entry in owned)
            if (entry.Type == type)
                return true;
        return false;
    }

    private UpgradeOfferPresentationCache BuildProjection(ArmorProjectionInput? defense, ReadOnlySpan<double> gains,
        bool hasGain, int? characterType)
    {
        const string spellAssumption = "Base and other inputs fixed.";
        int spellLines = rawLines;
        uint contributionSlots = spellOfferSlots | characterOfferSlots;
        if (contributionSlots != 0)
        {
            for (int i = 0; i < Count; i++)
            {
                spellBlocks[i] = rows[i];
                if (!double.IsNaN(gains[i]))
                {
                    UpgradeOffer offer = previous[i];
                    string stat = StatName(offer.Identifier);
                    if ((characterOfferSlots & (1u << i)) != 0 && characterType is int target)
                    {
                        string units = offer.Identifier is 12 or 13 ? " pp" : "";
                        spellBlocks[i] = string.Create(CultureInfo.InvariantCulture,
                            $"{rows[i]}\n   {SpellHudPresentation.DisplayName(target)}: nominal +{gains[i]:G5}{units}");
                    }
                    else
                        spellBlocks[i] = string.Create(CultureInfo.InvariantCulture,
                            $"{rows[i]}\n   Conditional stat gain +{gains[i]:G5} {stat}");
                    spellLines++;
                }
                else if ((contributionSlots & (1u << i)) != 0)
                {
                    spellBlocks[i] += "\n   Conditional gain unavailable";
                    spellLines++;
                }
            }
        }
        string? spellText = contributionSlots == 0 ? null : string.Join("\n", spellBlocks, 0, Count) +
            (hasGain ? "\nNo override. " + spellAssumption : "");
        string? text = null;
        int lines = spellLines;
        if (defense is ArmorProjectionInput input)
        {
            for (int i = 0; i < Count; i++)
            {
                blocks[i] = spellText is not null ? spellBlocks[i] : rows[i];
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
        return new(defense, text, lines + (hasGain ? 3 : 2), spellText, spellLines + (hasGain ? 1 : 0), true);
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
        return Count != 0 && showSpell && projection.SpellText is string spell
            ? (spell, projection.SpellLines) : (Text, Count == 0 ? 0 : rawLines);
    }

    private readonly record struct UpgradeOfferPresentationCache(ArmorProjectionInput? Input, string? Text, int Lines,
        string? SpellText, int SpellLines, bool Initialized);

    private static string Format(int slot, UpgradeOffer offer, int ownedElement, out bool hasConfiguration)
    {
        hasConfiguration = false;
        string target = offer.Spell < 0 ? "Character" : SpellHudPresentation.DisplayName(offer.Spell);
        if (offer.Kind == UpgradeOfferKind.Infusion)
        {
            string offered = ElementIntelligence.Name(offer.Identifier);
            if (!SpellRosterProvider.IsKnownType(offer.Spell) ||
                ConditionalInfusion(ownedElement, offer.Identifier) is not int next)
                return $"{slot}. {target} | Infuse {offered}";

            string? configuration = ElementIntelligence.OfferConfiguration(next);
            hasConfiguration = configuration is not null;
            return hasConfiguration
                ? $"{slot}. {target} | {offered} \u2192 {ElementIntelligence.Name(next)}\n   Config | {configuration}"
                : $"{slot}. {target} | {offered} \u2192 {ElementIntelligence.Name(next)}";
        }
        if (offer.Kind is UpgradeOfferKind.CharacterStat or UpgradeOfferKind.SpellStat &&
            float.IsFinite(offer.Amount) && SpellStoredStats.IsKnownIdentifier(offer.Identifier))
        {
            // A finite Single has at most 39 integral digits. Leave room for its sign and fraction.
            Span<char> input = stackalloc char[48];
            const string format = "+0.###;-0.###;0";
            var culture = CultureInfo.InvariantCulture;
            float amount = offer.Amount;
            int integer = amount is >= -9999 and <= 9999 ? (int)amount : int.MinValue;
            bool formatted;
            int written;
            if (integer == amount && integer != int.MinValue)
            {
                int prefix = integer > 0 ? 1 : 0;
                if (prefix != 0)
                    input[0] = '+';
                formatted = integer.TryFormat(input[prefix..], out written, provider: culture);
                written += prefix;
            }
            else
                formatted = amount.TryFormat(input, out written, format, culture);
            ReadOnlySpan<char> display = formatted ? input[..written] : amount.ToString(format, culture).AsSpan();
            return PublicStatName(offer.Identifier) is string stat
                ? $"{slot}. {target} | {stat} input {display}"
                : $"{slot}. {target} | Stat {offer.Identifier} input {display}";
        }
        return $"{slot}. Other choice";
    }

    private static string StatName(int id) => PublicStatName(id) ?? $"Stat {id}";

    private static string? PublicStatName(int id) => id switch
    {
        0 => "Damage", 1 => "Range", 2 => "Cast rate", 4 => "Lifetime", 6 => "Size",
        7 => "Move Speed", 8 => "Max HP", 9 => "Luck", 11 => "Mana Pull", 12 => "Critical Chance",
        13 => "Critical Damage", 14 => "Armor", 15 => "Dodge", 16 => "Health Regeneration",
        _ => null
    };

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
