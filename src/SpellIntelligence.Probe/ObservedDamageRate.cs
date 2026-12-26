using System.Globalization;
using System.Text;
using Label = SpellIntelligence.SpellHudPresentation.DamageLabel;

namespace SpellIntelligence;

// Change of the game's recorded damage counter per mission-clock second. Not a native DPS value.
internal sealed class ObservedDamageRate
{
    internal const float Window = 15, MinSpan = 5, MaxStale = 6;
    private const int Capacity = 32; // Window at the 2 Hz spell cadence.
    private const int Slots = SpellRosterProvider.Limit;
    private readonly (float Second, float Total)[] samples = new (float, float)[Slots * Capacity];
    private readonly int[] head = new int[Slots], size = new int[Slots], types = new int[Slots];
    private readonly Label?[] shown = new Label?[Slots + 1];
    private readonly string[] shownText = new string[Slots + 1];
    private readonly StringBuilder builder = new();
    private (long Run, RunIdentity? Scene, SpellOwnerKey? Owner) context;
    private int shownCount;

    internal string? Text { get; private set; }
    internal int Lines { get; private set; }
    internal double? Total { get; private set; } // Unrounded; only while every spell has a rate.

    internal void Clear()
    {
        Array.Clear(size);
        context = default;
        Text = null;
        Total = null;
        Lines = shownCount = 0;
    }

    internal void Observe(in SpellRosterSnapshot roster, ReadOnlySpan<OwnedSpell> spells, int? type, float? total,
        float? seconds)
    {
        if (roster.Status != SpellReadStatus.Available || spells.Length is 0 or > Slots ||
            seconds is not float now || !float.IsFinite(now))
        {
            Clear();
            return;
        }
        // Level and roster revision are deliberately absent: the counter continues across upgrades.
        var current = (roster.Run, roster.SceneRun, roster.Owner);
        if (context != current)
        {
            Clear();
            context = current;
        }

        bool changed = shownCount != spells.Length;
        double sum = 0;
        int valid = 0;
        for (int i = 0; i < spells.Length; i++)
        {
            if (types[i] != spells[i].Type)
            {
                types[i] = spells[i].Type;
                size[i] = 0;
                changed = true;
            }
            if (spells[i].Type == type && total is float value && float.IsFinite(value) && value >= 0)
                Add(i, now, value);
            double? rate = Rate(i, now);
            if (rate is double found)
            {
                sum += found;
                valid++;
            }
            changed |= Update(i, rate);
        }
        Total = valid == spells.Length ? sum : null;
        changed |= Update(Slots, Total);
        if (!changed)
            return;

        shownCount = spells.Length;
        builder.Clear().Append("Observed DPS | recorded dmg, last ").Append((int)Window).Append(" s");
        for (int i = 0; i < spells.Length; i++)
            builder.Append('\n').Append(SpellHudPresentation.DisplayName(spells[i].Type)).Append("  ")
                .Append(shownText[i]);
        if (spells.Length > 1)
            builder.Append("\nTotal  ").Append(shownText[Slots]);
        Lines = spells.Length + (spells.Length > 1 ? 2 : 1);
        Text = builder.ToString();
    }

    private bool Update(int index, double? rate)
    {
        Label? label = rate is double value ? Label.From((float)TwoDigits(value)) : null;
        if (shownText[index] is not null && shown[index] == label)
            return false;
        shown[index] = label;
        shownText[index] = label is Label found ? "~" + found.ToString() : "--";
        return true;
    }

    // A few samples per window do not justify more precision, and coarse values rebuild the text less often.
    private static double TwoDigits(double value)
    {
        if (value <= 0)
            return 0;
        double step = Math.Pow(10, Math.Floor(Math.Log10(value)) - 1);
        return Math.Round(value / step, MidpointRounding.AwayFromZero) * step;
    }

    private void Add(int slot, float second, float total)
    {
        if (size[slot] > 0)
        {
            ref var newest = ref At(slot, size[slot] - 1);
            // A lower counter or a rewound clock breaks continuity; restart instead of guessing why.
            if (total < newest.Total || second < newest.Second)
                size[slot] = 0;
            else if (second == newest.Second)
            {
                // Paused clock: keep one sample per second value so the window does not dilute.
                newest.Total = total;
                return;
            }
        }
        if (size[slot] == Capacity)
        {
            head[slot] = (head[slot] + 1) % Capacity;
            size[slot]--;
        }
        At(slot, size[slot]++) = (second, total);
    }

    private double? Rate(int slot, float now)
    {
        while (size[slot] > 0 && now - At(slot, 0).Second > Window)
        {
            head[slot] = (head[slot] + 1) % Capacity;
            size[slot]--;
        }
        if (size[slot] < 2)
            return null;
        var oldest = At(slot, 0);
        var newest = At(slot, size[slot] - 1);
        float span = newest.Second - oldest.Second;
        return span >= MinSpan && now - newest.Second <= MaxStale
            ? ((double)newest.Total - oldest.Total) / span : null;
    }

    private ref (float Second, float Total) At(int slot, int index) =>
        ref samples[slot * Capacity + (head[slot] + index) % Capacity];
}
