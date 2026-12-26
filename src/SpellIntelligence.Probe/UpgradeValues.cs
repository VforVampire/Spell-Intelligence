using System.Globalization;

namespace SpellIntelligence;

// Unity-free checks behind the "now -> after" card text. An after value is offered only when the
// game's own figure and the stat's base and calculation mode agree; otherwise it stays unknown.
internal static class UpgradeValues
{
    // StatCalculationType on build 27205166.
    internal const int PercentAdd = 0, Flat = 1;

    private static double Gain(double basis, int mode, double amount) => mode switch
    {
        PercentAdd => basis * amount / 100,
        Flat => amount,
        _ => double.NaN
    };

    internal static double? CharacterAfter(double current, double basis, double sum, int mode, double amount)
    {
        double expected = mode switch
        {
            PercentAdd => basis * (1 + sum / 100),
            Flat => basis + sum,
            _ => double.NaN
        };
        return Close(current, expected) ? Changed(current, current + Gain(basis, mode, amount)) : null;
    }

    // plusZero and plusAmount are the game's calculation with an extra modifier of 0 and of the offer.
    internal static double? SpellAfter(double current, double plusZero, double plusAmount, double basis, int mode, double amount) =>
        Close(current, plusZero) && Close(plusAmount - plusZero, Gain(basis, mode, amount))
            ? Changed(current, plusAmount) : null;

    private static bool Close(double a, double b) =>
        double.IsFinite(a) && double.IsFinite(b) && Math.Abs(a - b) <= 1e-4 * Math.Max(1, Math.Max(Math.Abs(a), Math.Abs(b)));

    private static double? Changed(double current, double after) =>
        double.IsFinite(after) && !Close(current, after) ? after : null;

    internal static string? Card(double current, double? after)
    {
        if (!double.IsFinite(current))
            return null;
        return after is double next
            ? string.Create(CultureInfo.InvariantCulture,
                $"Now {current:0.###} -> <color=#8CF06E>{next:0.###}</color>\nChange {next - current:+0.###;-0.###}") +
              (current != 0
                  ? string.Create(CultureInfo.InvariantCulture, $" ({(next - current) / Math.Abs(current) * 100:+0.#;-0.#}%)")
                  : "")
            : string.Create(CultureInfo.InvariantCulture, $"Now {current:0.###}");
    }

    // A percent stat with a zero base has no value of its own; only its modifier total means anything.
    internal static string? Bonus(double current, double basis, double sum, int mode, double amount) =>
        mode == PercentAdd && current == 0 && basis == 0 && double.IsFinite(sum) && double.IsFinite(amount) && amount != 0
            ? string.Create(CultureInfo.InvariantCulture,
                $"Bonus now {sum:0.###}% -> <color=#8CF06E>{sum + amount:0.###}%</color>")
            : null;

    internal static string ArmorLine(float before, float after) => string.Create(CultureInfo.InvariantCulture,
        $"Damage reduced {1 - DefenseSnapshotProvider.ArmorMultiplier(before):P1} -> {1 - DefenseSnapshotProvider.ArmorMultiplier(after):P1}");
}
