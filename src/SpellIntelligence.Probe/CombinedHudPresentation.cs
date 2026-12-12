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
        return (first ?? "No recent observation", string.Empty);
    }

    internal string DefenseText { get; private set; } = "Player HP: --\nArmor: -- | Dodge: --\nArmor-only reduction: --\nArmor-only current EHP: --";
    internal string PlayerHealth { get; private set; } = "Player HP: --";
    internal string PlayerStats { get; private set; } = "Armor: -- | Dodge: --";
    internal string ArmorReduction { get; private set; } = "Armor-only reduction: --";
    internal string CurrentEhp { get; private set; } = "Armor-only current EHP: --";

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
                healthText = $"{label} | Max HP {Range(nextHp.Value)} [{status}]";
            }
            if (contactText is null || contact != nextContact)
            {
                contact = nextContact;
                contactText = "Source contact: " + (contact is { } value ? Range(value) : "--");
            }
            if (changed)
                combined = healthText + "\n" + contactText;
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
            PlayerHealth = health is { } value
                ? string.Create(CultureInfo.InvariantCulture, $"Player HP: {value.Current:G5} / {value.Maximum:G5}")
                : "Player HP: --";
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
            PlayerStats = $"Armor: {Number(armor)} | Dodge: {WithUnit(dodge, "%")}";
        }

        ArmorOnly? isolated = nextArmor.HasValue ? defense.Derived : null;
        float? nextReduction = isolated is { Reduction: >= 0 and <= 1 } valueDerived
            ? valueDerived.Reduction * 100f : null;
        float? nextEhp = isolated.HasValue && defense.Depletion == DefenseDepletion.Active && defense.Current > 0
            ? Nonnegative(isolated.Value.CurrentEhp) : null;
        if (reduction != nextReduction)
        {
            reduction = nextReduction;
            ArmorReduction = "Armor-only reduction: " + WithUnit(reduction, "%");
        }
        if (currentEhp != nextEhp)
        {
            currentEhp = nextEhp;
            CurrentEhp = "Armor-only current EHP: " + WithUnit(currentEhp, " HP");
        }
        if (!ReferenceEquals(oldHealth, PlayerHealth) || !ReferenceEquals(oldStats, PlayerStats) ||
            !ReferenceEquals(oldReduction, ArmorReduction) || !ReferenceEquals(oldEhp, CurrentEhp))
            DefenseText = $"{PlayerHealth}\n{PlayerStats}\n{ArmorReduction}\n{CurrentEhp}";
    }

    private static float? Stat(DefenseValue value) => value.Status == DefenseStatStatus.Valid ? Nonnegative(value.Value) : null;
    private static bool ValidHp(float current, float maximum)
        => float.IsFinite(current) && float.IsFinite(maximum) && current >= 0 && maximum > 0 && current <= maximum;
    private static float? Nonnegative(float? value) => value is float n && float.IsFinite(n) && n >= 0 ? n : null;
    private static string Number(float? value) => value?.ToString("G5", CultureInfo.InvariantCulture) ?? "--";
    private static string WithUnit(float? value, string unit) => value.HasValue ? Number(value) + unit : "--";
}
