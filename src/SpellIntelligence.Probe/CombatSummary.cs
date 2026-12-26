using System.Globalization;
using System.Text;
using Label = SpellIntelligence.SpellHudPresentation.DamageLabel;

namespace SpellIntelligence;

// In-memory run totals from samples already taken. Nothing is written to disk.
internal sealed class CombatSummary
{
    internal const string Heading = "Combat | recorded damage, this run";
    private const float MinTime = 5;
    private const int Slots = SpellRosterProvider.Limit;
    private readonly Spell[] spells = new Spell[Slots];
    private readonly StringBuilder builder = new();
    private RunIdentity? run;
    private (long Run, DefenseActorKey Key)? healthContext;
    private (float Current, float Maximum) health;
    private double peak, lost;
    private int count;
    private bool changed = true;
    private string? text, previous;

    // A null or unchanged identity keeps the totals, so a brief loss of the roster or clock loses nothing.
    internal void Enter(RunIdentity? current)
    {
        if (current is null || current == run)
            return;
        if (run is not null && (count > 0 || lost > 0))
            previous = "Previous run\n" + $"Recorded {Number(TotalGain())} | peak {Rate(peak)}\n" +
                $"HP lost (lower bound) {Number(lost)}";
        run = current;
        Array.Clear(spells);
        count = 0;
        peak = lost = 0;
        healthContext = null;
        changed = true;
    }

    internal void Damage(int? type, float? total, float? seconds, double? totalRate)
    {
        if (totalRate is double rate && rate > peak)
        {
            peak = rate;
            changed = true;
        }
        if (run is null || type is not int id || total is not float value || !float.IsFinite(value) || value < 0 ||
            seconds is not float now || !float.IsFinite(now))
            return;
        int index = 0;
        while (index < count && spells[index].Type != id)
            index++;
        if (index == count)
        {
            if (count == Slots)
                return;
            spells[count++] = new() { Type = id, Second = now, Total = value };
            changed = true;
            return;
        }
        ref Spell spell = ref spells[index];
        // A lower counter or rewound clock is a break in continuity: skip that pair.
        if (value >= spell.Total && now >= spell.Second && (value != spell.Total || now != spell.Second))
        {
            spell.Gain += (double)value - spell.Total;
            spell.Time += (double)now - spell.Second;
            changed = true;
        }
        spell.Second = now;
        spell.Total = value;
    }

    internal void Health(in DefenseSnapshot defense)
    {
        if (run is null || defense.Reason != DefenseReason.None || defense.Key is not DefenseActorKey key ||
            defense.Current is not float current || !float.IsFinite(current) || current < 0 ||
            defense.Maximum is not float maximum || !float.IsFinite(maximum))
            return;
        // Only drops between samples count, and a changed maximum is not treated as damage.
        if (healthContext == (defense.Run, key) && maximum == health.Maximum && current < health.Current)
        {
            lost += (double)health.Current - current;
            changed = true;
        }
        healthContext = (defense.Run, key);
        health = (current, maximum);
    }

    internal string Text()
    {
        if (!changed && text is not null)
            return text;
        changed = false;
        builder.Clear().Append(Heading);
        if (count == 0)
            builder.Append("\nNo recorded damage sampled yet.");
        for (int i = 0; i < count; i++)
        {
            ref readonly Spell spell = ref spells[i];
            builder.Append('\n').Append(SpellHudPresentation.DisplayName(spell.Type)).Append("  ")
                .Append(Number(spell.Gain)).Append("  avg ")
                .Append(spell.Time >= MinTime ? Rate(spell.Gain / spell.Time) : "--");
        }
        if (count > 1)
            builder.Append("\nTotal  ").Append(Number(TotalGain()));
        builder.Append("\nPeak total, 15 s window  ").Append(Rate(peak))
            .Append("\nHP lost (lower bound)  ").Append(Number(lost));
        if (previous is not null)
            builder.Append('\n').Append(previous);
        return text = builder.ToString();
    }

    private double TotalGain()
    {
        double sum = 0;
        for (int i = 0; i < count; i++)
            sum += spells[i].Gain;
        return sum;
    }

    private static string Number(double value) => Label.From((float)value).ToString();
    private static string Rate(double value) => value > 0 ? string.Create(CultureInfo.InvariantCulture, $"~{Number(value)}/s") : "--";

    private struct Spell
    {
        internal int Type;
        internal float Second, Total;
        internal double Gain, Time;
    }
}
