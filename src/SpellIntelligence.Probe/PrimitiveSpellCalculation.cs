namespace SpellIntelligence;

internal enum PrimitiveModifierKind { Unknown, Static, Override, MagicCircleBuff }
internal readonly record struct PrimitiveModifier(int Identifier, PrimitiveModifierKind Kind, float Value);
internal readonly record struct PrimitiveBaseStat(float Value, int Mode);

// Complete means the presence or absence of the selected stat and all ordered modifier inputs are established.
internal readonly ref struct PrimitiveStatSource
{
    internal PrimitiveStatSource(bool complete, PrimitiveBaseStat? stat, ReadOnlySpan<PrimitiveModifier> modifiers)
    {
        Complete = complete;
        Stat = stat;
        Modifiers = modifiers;
    }

    internal bool Complete { get; }
    internal PrimitiveBaseStat? Stat { get; }
    internal ReadOnlySpan<PrimitiveModifier> Modifiers { get; }
}

internal static class PrimitiveSpellCalculation
{
    internal const int ModifierLimitPerSource = 32;

    // Offline calculation only. No runtime acquisition supplies these inputs.
    internal static bool TryCalculate(bool ownedSpellEntryConfirmed, int identifier, PrimitiveStatSource spell,
        PrimitiveStatSource character, out float value)
    {
        value = default;
        if (!ownedSpellEntryConfirmed || !SpellStoredStats.IsKnownIdentifier(identifier))
            return false;

        double sum = 0;
        float? firstOverride = null;
        if (!Accumulate(spell, identifier, ref sum, ref firstOverride) ||
            !Accumulate(character, identifier, ref sum, ref firstOverride))
            return false;

        if (firstOverride is float overridden)
        {
            value = overridden;
            return true;
        }
        if ((spell.Stat ?? character.Stat) is not PrimitiveBaseStat stat)
            return true;

        float modifiers = (float)sum;
        if (!float.IsFinite(modifiers))
            return false;
        float result = stat.Mode switch
        {
            0 => stat.Value * (1f + modifiers / 100f),
            1 => stat.Value + modifiers,
            2 => stat.Value * MathF.Pow(1f + modifiers / 100f, 0.5714286f),
            _ => float.NaN
        };
        if (!float.IsFinite(result))
            return false;
        value = result;
        return true;
    }

    private static bool Accumulate(PrimitiveStatSource source, int identifier, ref double sum, ref float? firstOverride)
    {
        if (!source.Complete || source.Modifiers.Length > ModifierLimitPerSource)
            return false;
        if (source.Stat is not PrimitiveBaseStat stat)
            return source.Modifiers.IsEmpty;
        if (stat.Mode is < 0 or > 2 || !float.IsFinite(stat.Value))
            return false;
        foreach (ref readonly PrimitiveModifier modifier in source.Modifiers)
        {
            if (modifier.Identifier != identifier || !float.IsFinite(modifier.Value))
                return false;
            switch (modifier.Kind)
            {
                case PrimitiveModifierKind.Override:
                    firstOverride ??= modifier.Value;
                    break;
                case PrimitiveModifierKind.Static:
                case PrimitiveModifierKind.MagicCircleBuff:
                    sum += modifier.Value;
                    break;
                default:
                    return false;
            }
        }
        return true;
    }
}
