using System.Globalization;

namespace SpellIntelligence;

internal sealed class CombinedHudPresentation
{
    // The pinned build's admitted EnemyType.Crabling value.
    private const int CrablingArchetype = 0;
    private (float Current, float Maximum)? enemyHp, playerHp;
    private float? contact, armor, dodge, reduction, currentEhp;

    internal string EnemyHealth { get; private set; } = "Target unavailable";
    internal string EnemyContact { get; private set; } = "Source contact: --";
    internal string PlayerHealth { get; private set; } = "Player HP: --";
    internal string PlayerStats { get; private set; } = "Armor: -- | Dodge: --";
    internal string ArmorReduction { get; private set; } = "Armor-only reduction: --";
    internal string CurrentEhp { get; private set; } = "Armor-only current EHP: --";

    internal void Apply(ClockSnapshot clock, RunIdentity? run, EnemySnapshot enemy, DefenseSnapshot defense)
    {
        bool inRun = clock.Status == ClockStatus.Available && run.HasValue;
        EnemyVitals? selected = inRun && enemy.RunLifecycle == clock.Lifecycle &&
            enemy.EnemyLifecycle.HasValue &&
            (enemy.Status is EnemyStatus.Available or EnemyStatus.Partial) &&
            enemy.Identity is { Archetype: CrablingArchetype } &&
            enemy.Vitals is EnemyVitals hp && hp.Current > 0 && ValidHp(hp.Current, hp.EffectiveMax)
            ? hp : null;
        UpdateEnemy(selected);

        bool hasDefense = inRun && defense.Run == clock.Lifecycle && defense.Lifecycle.HasValue &&
            defense.Key.HasValue && defense.Reason == DefenseReason.None &&
            defense.Current is float current && defense.Maximum is float maximum && ValidHp(current, maximum);
        UpdateDefense(hasDefense ? defense : default, hasDefense);
    }

    private void UpdateEnemy(EnemyVitals? selected)
    {
        (float Current, float Maximum)? health = selected is EnemyVitals hp ? (hp.Current, hp.EffectiveMax) : null;
        if (enemyHp != health)
        {
            enemyHp = health;
            EnemyHealth = health is { } value
                ? string.Create(CultureInfo.InvariantCulture, $"Crabling | HP {value.Current:G5} / {value.Maximum:G5}")
                : "Target unavailable";
        }
        float? nextContact = Nonnegative(selected?.CachedContact);
        if (contact != nextContact)
        {
            contact = nextContact;
            EnemyContact = "Source contact: " + WithUnit(contact, " damage");
        }
    }

    private void UpdateDefense(DefenseSnapshot defense, bool hasDefense)
    {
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
    }

    private static float? Stat(DefenseValue value) => value.Status == DefenseStatStatus.Valid ? Nonnegative(value.Value) : null;
    private static bool ValidHp(float current, float maximum)
        => float.IsFinite(current) && float.IsFinite(maximum) && current >= 0 && maximum > 0 && current <= maximum;
    private static float? Nonnegative(float? value) => value is float n && float.IsFinite(n) && n >= 0 ? n : null;
    private static string Number(float? value) => value?.ToString("G5", CultureInfo.InvariantCulture) ?? "--";
    private static string WithUnit(float? value, string unit) => value.HasValue ? Number(value) + unit : "--";
}
