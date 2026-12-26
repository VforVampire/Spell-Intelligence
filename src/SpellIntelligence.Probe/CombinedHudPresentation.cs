using System.Globalization;

namespace SpellIntelligence;

internal sealed class CombinedHudPresentation
{
    private readonly TypeRow[] types = new TypeRow[EnemyTypeCatalog.TypeCount];
    private readonly int[] displayOrder = new int[EnemyTypeCatalog.TypeCount];

    internal CombinedHudPresentation()
    {
        for (int i = 0; i < types.Length; i++)
            types[i] = new(EnemyTypeCatalog.Label(i));
    }
    private (float Current, float Maximum)? playerHp;
    private float? armor, dodge, reduction, currentEhp;

    internal (string Health, string Contact) EnemyTypeDetails(int index, long now) => types[index].At(now);
    internal string EnemyTypeText(int index, long now) => types[index].TextAt(now);

    internal (string First, string Second) EnemyText(long now)
    {
        string? first = null;
        foreach (int index in displayOrder)
        {
            TypeRow row = types[index];
            if (!row.IsCurrent(now))
                continue;
            if (first is not null)
                return (first, row.TextAt(now));
            first = row.TextAt(now);
        }
        return (first ?? NoEnemy, string.Empty);
    }

    internal const string NoEnemy = "No enemies seen recently", NoDefense = "No data yet";

    // A line without a reading is empty and left out, so the panel never shows placeholders.
    internal string DefenseText { get; private set; } = NoDefense;
    internal string PlayerHealth { get; private set; } = "";
    internal string PlayerStats { get; private set; } = "";
    internal string ArmorReduction { get; private set; } = "";
    internal string CurrentEhp { get; private set; } = "";

    internal void Apply(ClockSnapshot clock, RunIdentity? run, EnemyCatalogSnapshot? enemy, DefenseSnapshot defense)
    {
        bool inRun = clock.Status == ClockStatus.Available && run.HasValue;
        bool hasCatalog = inRun && enemy is { } catalog && catalog.Run == clock.Lifecycle &&
            catalog.Scene == run!.Value.Scene &&
            catalog.Coverage is EnemyDiscoveryCoverage.BoundedPartial or EnemyDiscoveryCoverage.StableCountPass;
        UpdateEnemies(hasCatalog ? enemy : null, clock.Timestamp);

        bool hasDefense = inRun && defense.Run == clock.Lifecycle && defense.Lifecycle.HasValue &&
            defense.Key.HasValue && defense.Reason == DefenseReason.None &&
            defense.Current is float current && defense.Maximum is float maximum && ValidHp(current, maximum);
        UpdateDefense(hasDefense ? defense : default, hasDefense);
    }

    private void UpdateEnemies(EnemyCatalogSnapshot? catalog, long now)
    {
        for (int i = 0; i < types.Length; i++)
        {
            EnemyCatalogType row = catalog?.TypeAt(i) ?? default;
            types[i].Apply(row, now);
            int position = i;
            // Sort newest first, favoring the less commonly shown types on tied acquisition ticks.
            while (position > 0 && types[displayOrder[position - 1]].LastObserved <= types[i].LastObserved)
            {
                displayOrder[position] = displayOrder[position - 1];
                position--;
            }
            displayOrder[position] = i;
        }
    }

    private sealed class TypeRow
    {
        private readonly string label, empty;
        private string? healthText, contactText, combined;
        private EnemyObservedRange? hp, contact;
        private string? freshness;
        private long? validBefore;
        internal long LastObserved { get; private set; } = long.MinValue;
        internal bool IsCurrent(long now) => validBefore > now;

        internal TypeRow(string label)
        {
            this.label = label;
            empty = label + " | no recent observation";
        }

        internal void Apply(in EnemyCatalogType row, long now)
        {
            EnemyObservedRange? nextHp = row.ValidBefore > now && row.HpCount > 0 &&
                ValidRange(row.EffectiveMaxHp) && row.EffectiveMaxHp!.Value.Minimum > 0 ? row.EffectiveMaxHp : null;
            validBefore = nextHp.HasValue ? row.ValidBefore : null;
            LastObserved = nextHp.HasValue ? row.LastObservedTick ?? long.MinValue : long.MinValue;
            if (!nextHp.HasValue)
                return;

            EnemyObservedRange? nextContact = row.ContactCount > 0 && ValidRange(row.SourceContact) ? row.SourceContact : null;
            string status = row.FreshHpCount <= 0 ? "recent" :
                row.FreshHpCount < row.HpCount || (nextContact.HasValue && row.FreshContactCount < row.ContactCount)
                    ? "fresh + recent" : "fresh";
            bool changed = hp != nextHp || freshness != status || contactText is null || contact != nextContact;
            if (hp != nextHp || freshness != status)
            {
                hp = nextHp;
                freshness = status;
                string older = status == "recent" ? "  <color=#9AA4B2>(older)</color>" : "";
                healthText = $"<color=#FFD27A>{label}</color>{older}\n  HP {Range(nextHp.Value)}";
            }
            if (contactText is null || contact != nextContact)
            {
                contact = nextContact;
                contactText = contact is { } value ? "   Base hit " + Range(value) : "";
            }
            if (changed)
                combined = healthText + contactText;
        }

        // The paint path only reads cached text. At a deadline it hides the entire affected row
        // until Update can recompute the ranges from surviving identities.
        internal (string Health, string Contact) At(long now) =>
            IsCurrent(now) ? (healthText!, contactText!) : (empty, string.Empty);

        internal string TextAt(long now) => IsCurrent(now) ? combined! : empty;

        private static bool ValidRange(EnemyObservedRange? range) => range is { } value &&
            float.IsFinite(value.Minimum) && float.IsFinite(value.Maximum) &&
            value.Minimum >= 0 && value.Maximum >= value.Minimum;

        private static string Range(EnemyObservedRange range) =>
            range.IsSingle ? Number(range.Minimum) : $"{Number(range.Minimum)}-{Number(range.Maximum)}";
    }

    private void UpdateDefense(DefenseSnapshot defense, bool hasDefense)
    {
        string oldHealth = PlayerHealth, oldStats = PlayerStats, oldReduction = ArmorReduction, oldEhp = CurrentEhp;
        (float Current, float Maximum)? health = hasDefense ? (defense.Current!.Value, defense.Maximum!.Value) : null;
        if (playerHp != health)
        {
            playerHp = health;
            PlayerHealth = health is { } value ? Health(value.Current, value.Maximum) : "";
        }

        bool complete = hasDefense && defense.StatGate == DefenseStatGate.Complete;
        float? nextArmor = complete ? Stat(defense.Armor) : null;
        float? nextDodge = complete ? Stat(defense.Dodge) : null;
        if (nextDodge > 100)
            nextDodge = null;
        if (armor != nextArmor || dodge != nextDodge)
        {
            armor = nextArmor;
            dodge = nextDodge;
            string armorText = armor.HasValue ? "Armor " + Number(armor) : "";
            string dodgeText = dodge.HasValue ? "Dodge " + Number(dodge) + "%" : "";
            PlayerStats = armorText.Length != 0 && dodgeText.Length != 0 ? armorText + "   " + dodgeText : armorText + dodgeText;
        }

        ArmorOnly? isolated = nextArmor.HasValue ? defense.Derived : null;
        float? nextReduction = isolated is { Reduction: >= 0 and <= 1 } valueDerived
            ? valueDerived.Reduction * 100f : null;
        float? nextEhp = isolated.HasValue && defense.Depletion == DefenseDepletion.Active && defense.Current > 0
            ? Nonnegative(isolated.Value.CurrentEhp) : null;
        if (reduction != nextReduction)
        {
            reduction = nextReduction;
            ArmorReduction = reduction.HasValue ? "Armor blocks " + Number(reduction) + "% of damage" : "";
        }
        if (currentEhp != nextEhp)
        {
            currentEhp = nextEhp;
            CurrentEhp = currentEhp.HasValue ? "Effective HP " + Number(currentEhp) + " (armor only)" : "";
        }
        if (!ReferenceEquals(oldHealth, PlayerHealth) || !ReferenceEquals(oldStats, PlayerStats) ||
            !ReferenceEquals(oldReduction, ArmorReduction) || !ReferenceEquals(oldEhp, CurrentEhp))
        {
            string text = "";
            foreach (string line in new[] { PlayerHealth, PlayerStats, ArmorReduction, CurrentEhp })
                if (line.Length != 0)
                    text = text.Length == 0 ? line : text + "\n" + line;
            DefenseText = text.Length != 0 ? text : NoDefense;
        }
    }

    private static string Health(float current, float maximum)
    {
        float share = current / maximum;
        string color = share > 0.6f ? "8CF06E" : share > 0.3f ? "FFD24A" : "FF6B5E";
        return string.Create(CultureInfo.InvariantCulture,
            $"HP <color=#{color}>{current:#,0.#} / {maximum:#,0.#}</color>  ({share * 100:0}%)");
    }

    private static float? Stat(DefenseValue value) => value.Status == DefenseStatStatus.Valid ? Nonnegative(value.Value) : null;
    private static bool ValidHp(float current, float maximum)
        => float.IsFinite(current) && float.IsFinite(maximum) && current >= 0 && maximum > 0 && current <= maximum;
    private static float? Nonnegative(float? value) => value is float n && float.IsFinite(n) && n >= 0 ? n : null;
    private static string Number(float? value) => value?.ToString("#,0.#", CultureInfo.InvariantCulture) ?? "--";
}
