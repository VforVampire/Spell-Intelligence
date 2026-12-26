extern alias UnityCore;

using Il2CppInterop.Runtime;
using TMPro;
using UnityCore::UnityEngine;

namespace SpellIntelligence;

// Adds one non-interactive label under each offer card's description. It reads player stats and
// never writes to the card's own objects or to gameplay state.
internal sealed class UnityCardText
{
    private const int MissLimit = 8;
    private const int StatLimit = 64;
    private const int ReadLimit = 4;

    private sealed class Entry
    {
        internal TextMeshProUGUI Label = null!;
        internal TMP_Text Description = null!;
        internal IntPtr Item;
        internal UpgradeOffer Offer;
        internal bool HasText;
        internal int Reads;
    }

    private readonly Dictionary<IntPtr, Entry> entries = new();
    private readonly HashSet<string> unexplained = new();
    private readonly Action<string> log;
    private int misses;
    private bool faulted, reported;

    internal UnityCardText(Action<string> log) => this.log = log;

    internal bool Visible { get; set; } = true;

    // True while the cards carry the offers, so the fallback panel stays off.
    internal bool Apply(StorePanel panel, PlayerStats? stats, ReadOnlySpan<UpgradeOffer> offers,
        ReadOnlySpan<IntPtr> items, ReadOnlySpan<OwnedSpell> owned)
    {
        if (faulted || !Visible)
        {
            Clear();
            return false;
        }
        try
        {
            if (Current(offers, items))
            {
                foreach (Entry entry in entries.Values)
                    Position(entry);
                return true;
            }
            Transform parent = panel.cardParent;
            // The Type overload: a generic instantiation may not exist in the IL2CPP build.
            var cards = parent.gameObject.GetComponentsInChildren(Il2CppType.Of<StoreCard>(), false);
            int placed = 0;
            foreach (Component component in cards)
            {
                StoreCard? card = component.TryCast<StoreCard>();
                if (card is null)
                    continue;
                IntPtr item = card.storeItem?.Pointer ?? IntPtr.Zero;
                int slot = -1;
                for (int i = 0; i < items.Length; i++)
                    if (item != IntPtr.Zero && items[i] == item)
                        slot = i;
                if (slot >= 0 && Place(card, item, stats, offers[slot], owned))
                    placed++;
            }
            misses = placed >= offers.Length ? 0 : Math.Min(misses + 1, MissLimit);
            if (!reported && (placed >= offers.Length || misses == MissLimit))
            {
                reported = true;
                log($"Spell Intelligence card text: {placed} of {offers.Length} offers placed on {cards.Length} cards.");
            }
            return misses < MissLimit;
        }
        catch (Exception error)
        {
            faulted = true;
            log($"Spell Intelligence card text disabled ({error.GetType().Name}: {error.Message}).");
            Clear();
            return false;
        }
    }

    internal void Clear()
    {
        if (entries.Count == 0)
            return;
        foreach (Entry entry in entries.Values)
            if (entry.Label)
                UnityCore::UnityEngine.Object.Destroy(entry.Label.gameObject);
        entries.Clear();
    }

    // The cached labels still cover exactly these offers, so the card hierarchy need not be scanned.
    private bool Current(ReadOnlySpan<UpgradeOffer> offers, ReadOnlySpan<IntPtr> items)
    {
        if (offers.Length == 0 || entries.Count != offers.Length)
            return false;
        for (int i = 0; i < items.Length && i < offers.Length; i++)
        {
            bool found = false;
            foreach (Entry entry in entries.Values)
                found |= entry.Item == items[i] && entry.Offer.Equals(offers[i]) && entry.Label && entry.Description &&
                    (entry.HasText || entry.Reads >= ReadLimit);
            if (!found)
                return false;
        }
        return true;
    }

    private bool Place(StoreCard card, IntPtr item, PlayerStats? stats, UpgradeOffer offer, ReadOnlySpan<OwnedSpell> owned)
    {
        if (!entries.TryGetValue(card.Pointer, out Entry? entry) || !entry.Label || !entry.Description)
        {
            TMP_Text? description = Description(card);
            if (description is null || !description)
                return false;
            var holder = new GameObject("SpellIntelligenceCardValue");
            TextMeshProUGUI label = holder.AddComponent(Il2CppType.Of<TextMeshProUGUI>()).Cast<TextMeshProUGUI>();
            label.transform.SetParent(description.transform, false);
            label.raycastTarget = false;
            label.font = description.font;
            label.fontSharedMaterial = description.fontSharedMaterial;
            label.fontSize = description.fontSize;
            label.color = description.color;
            label.alignment = TextAlignmentOptions.Top;
            label.richText = true;
            label.text = string.Empty;
            entry = new Entry { Label = label, Description = description };
            entries[card.Pointer] = entry;
        }
        // A reused card must not keep the previous offer's numbers.
        if (entry.Item != item || !entry.Offer.Equals(offer))
        {
            entry.Item = item;
            entry.Offer = offer;
            entry.HasText = false;
            entry.Reads = 0;
            entry.Label.text = string.Empty;
        }
        if (!entry.HasText && entry.Reads < ReadLimit)
        {
            entry.Reads++;
            if (Text(stats, offer, owned) is string text)
            {
                entry.Label.text = text;
                entry.HasText = true;
            }
        }
        return Position(entry);
    }

    private static bool Position(Entry entry)
    {
        TMP_Text description = entry.Description;
        var bounds = description.textBounds;
        if (!(bounds.size.x > 0 && bounds.size.y > 0))
            return false;
        RectTransform rect = entry.Label.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 1f);
        float size = description.fontSize;
        rect.sizeDelta = new Vector2(description.rectTransform.rect.width, size * 4);
        rect.localPosition = new Vector3(bounds.center.x, bounds.min.y - size * 0.8f, 0);
        return true;
    }

    // One line per stat, so a card that shows only its current value can be explained from the log.
    private void Explain(string key, string detail)
    {
        if (unexplained.Count < 32 && unexplained.Add(key))
            log($"Spell Intelligence card value {key} unconfirmed: {detail}.");
    }

    internal static TMP_Text? Description(StoreCard card)
    {
        var localized = card.TryCast<CharacterImprovementCard>()?.localizedDescription
            ?? card.TryCast<SpellImprovementCard>()?.localizedDescription
            ?? card.TryCast<SpellInfusionCard>()?.localizedDescription;
        return localized?.GetComponent(Il2CppType.Of<TMP_Text>())?.TryCast<TMP_Text>();
    }

    private string? Text(PlayerStats? stats, UpgradeOffer offer, ReadOnlySpan<OwnedSpell> owned)
    {
        if (offer.Kind == UpgradeOfferKind.Infusion)
        {
            foreach (OwnedSpell spell in owned)
                if (spell.Type == offer.Spell && spell.Element is int element &&
                    UpgradeOfferPresentation.ConditionalInfusion(element, offer.Identifier) is int next)
                    return $"Result: <color=#8CF06E>{ElementIntelligence.Name(next)}</color>" +
                        (ElementIntelligence.OfferConfiguration(next) is string effect
                            ? "\n" + effect.Replace("\u2192", "->") : "");
            return null;
        }
        if (stats is null || !float.IsFinite(offer.Amount))
            return null;
        var type = (StatType)offer.Identifier;
        if (offer.Kind == UpgradeOfferKind.SpellStat)
        {
            var spell = (SpellType)offer.Spell;
            var equipped = stats.GetEquippedSpellStats();
            if (equipped is null || !equipped.ContainsKey(spell) || equipped[spell]?.GetStat(type) is not Stat stat)
                return null;
            float current = stats.GetSpellValue(spell, type);
            float plusZero = stats.GetSpellValue(spell, type, 0f), plusAmount = stats.GetSpellValue(spell, type, offer.Amount);
            double? after = UpgradeValues.SpellAfter(current, plusZero, plusAmount, stat.BaseValue,
                (int)stat.StatCalculationType, offer.Amount);
            if (after is null)
                Explain($"spell {offer.Spell} stat {offer.Identifier}", $"current {current}, zero {plusZero}, with {plusAmount}, " +
                    $"base {stat.BaseValue}, mode {(int)stat.StatCalculationType}, amount {offer.Amount}");
            return UpgradeValues.Card(current, after);
        }
        if (offer.Kind != UpgradeOfferKind.CharacterStat)
            return null;

        var list = stats.GetPlayerStats();
        for (int i = 0; list is not null && i < Math.Min(list.Count, StatLimit); i++)
        {
            Stat? stat = list[i];
            if (stat is null || stat.StatType != type)
                continue;
            float current = stats.GetCharacterValue(type);
            if (UpgradeValues.Bonus(current, stat.BaseValue, stat.GetSumOfModifiers(),
                (int)stat.StatCalculationType, offer.Amount) is string bonus)
                return bonus;
            double? after = UpgradeValues.CharacterAfter(current, stat.BaseValue, stat.GetSumOfModifiers(),
                (int)stat.StatCalculationType, offer.Amount);
            if (after is null)
                Explain($"character stat {offer.Identifier}", $"current {current}, base {stat.BaseValue}, " +
                    $"sum {stat.GetSumOfModifiers()}, mode {(int)stat.StatCalculationType}, amount {offer.Amount}");
            string? text = UpgradeValues.Card(current, after);
            return text is not null && type == StatType.Armor && after is double armor && current >= 0
                ? text + "\n" + UpgradeValues.ArmorLine(current, (float)armor) : text;
        }
        return null;
    }
}
