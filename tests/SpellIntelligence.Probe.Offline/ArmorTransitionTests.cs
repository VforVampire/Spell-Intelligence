using System.Globalization;
using SpellIntelligence;

internal static class ArmorTransitionTests
{
    private const long Frequency = 1_000;
    private static readonly SpellOwnerKey Owner = new(1, 2, 3, 4, 5, 6, 7, 8, 9);
    private static readonly UpgradeOffer[] ArmorOffer = { new(UpgradeOfferKind.CharacterStat, -1, 14, 36) };

    internal static void Run()
    {
        var candidate = new ArmorTransitionObservation(Frequency);
        Sample(candidate, 1_000, Defense(900, 100), true);
        Sample(candidate, 1_500, Defense(1_500, 100), true);
        Sample(candidate, 2_000, Defense(1_500, 100), false);
        Check(Rows(candidate).Length == 0, "store close alone yields no Armor outcome");
        Sample(candidate, 2_500, Defense(2_400, 125, hp: 900), false);
        string[] row = Rows(candidate).Single();
        Check(row[0] == "Unassociated" && row[14] == "0" && row[18] == "36" &&
            row[19] == "1000" && row[20] == "1500" && row[21] == "2000" &&
            row[22] == "1500" && row[23] == "2400", "compound identity, candidate and separate sample times");
        Check(row[24] == "100" && row[25] == "125" && row[26] == "25" && row[27] == "0.25" &&
            row[28] == "1000" && row[29] == "900" && Parse(row[36]) > 0 && Parse(row[39]) < 0 &&
            Parse(row[42]) > 0, "observed values and armor-only HP-sensitive derivatives");
        Sample(candidate, 3_000, Defense(3_000, 130), false);
        Check(Rows(candidate).Length == 1, "no repeated outcome after one window");

        candidate = new(Frequency);
        Sample(candidate, 1_000, Defense(1_000, 0), true,
            new[] { ArmorOffer[0], new UpgradeOffer(UpgradeOfferKind.CharacterStat, -1, 14, 16) });
        Sample(candidate, 1_500, Defense(1_500, 15), false);
        Check(Rows(candidate) is [var first, var second] && first[27] == "" && second[14] == "1" &&
            second[0] == "Unassociated", "multiple candidates remain independent and zero relative baseline is undefined");

        foreach (DefenseSnapshot invalid in new[]
        {
            Defense(700, 125),
            Defense(2_000, 125) with { Run = 4 },
            Defense(2_000, 125) with { Lifecycle = 4 },
            Defense(2_000, 125) with { Key = new(1, 2, 3, 4, 5, 6, 90) },
            Defense(2_000, 125) with { StatGate = DefenseStatGate.SourceMismatch },
            Defense(2_000, 125) with { Depletion = DefenseDepletion.Depleted },
            Defense(2_000, 125) with { Reason = DefenseReason.InvalidHp }
        })
        {
            candidate = new(Frequency);
            Sample(candidate, 1_000, Defense(1_000, 100), true);
            Sample(candidate, 2_000, invalid, false);
            Sample(candidate, 2_500, Defense(2_500, 130), false);
            Check(Rows(candidate).Length == 0, "mismatch or invalid defense invalidates the window");
        }
        candidate = new(Frequency);
        Sample(candidate, 1_000, Defense(1_000, 100), true);
        Sample(candidate, 1_500, Defense(1_500, 125), false, state: OfferObservationState.Unavailable);
        Sample(candidate, 2_000, Defense(2_000, 125), false);
        Check(Rows(candidate).Length == 0, "failed offer read is not a close observation");
        Sample(candidate, 2_500, Defense(2_500, 100), true);
        Sample(candidate, 3_000, Defense(2_500, 100), true, new[] { ArmorOffer[0] with { Amount = 16 } });
        Sample(candidate, 3_500, Defense(3_500, 125), false);
        Check(Rows(candidate).Length == 0, "changed descriptors invalidate earlier baseline");
        UpgradeOffer other = new(UpgradeOfferKind.CharacterStat, -1, 8, 100);
        foreach (UpgradeOffer[] changed in new UpgradeOffer[][] { [other, ArmorOffer[0]], [ArmorOffer[0]] })
        {
            candidate = new(Frequency);
            Sample(candidate, 1_000, Defense(1_000, 100), true, [ArmorOffer[0], other]);
            Sample(candidate, 1_500, Defense(1_000, 100), true, changed);
            Sample(candidate, 2_000, Defense(2_000, 125), false);
            Check(Rows(candidate).Length == 0, "order and length changes invalidate the original baseline");
        }
        Sample(candidate, 4_000, Defense(4_000, 100), true);
        Sample(candidate, 7_000, Defense(7_000, 125), false);
        Check(Rows(candidate).Length == 0, "expired attribution window");
        Sample(candidate, 7_500, Defense(7_500, 100), true);
        candidate.Clear();
        Sample(candidate, 8_000, Defense(8_000, 125), false);
        Check(Rows(candidate).Length == 0, "boundary clears pending context");

        candidate = new(Frequency);
        Sample(candidate, 0, Defense(0, 100), true);
        Sample(candidate, 500, Defense(500, 125), false);
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        for (int i = 1; i <= ArmorTransitionObservation.Capacity; i++)
        {
            Sample(candidate, i * 1_000, Defense(i * 1_000, 100), true);
            Sample(candidate, i * 1_000 + 500, Defense(i * 1_000 + 500, 125), false);
        }
        Check(GC.GetAllocatedBytesForCurrentThread() == allocated, "warmed capture allocates no managed memory");
        Check(Rows(candidate).Length == ArmorTransitionObservation.Capacity &&
            Csv(candidate).Contains("candidate_rows=129,overwritten=1,windows_with_baseline=129"),
            "rolling retention reports overwritten rows");
        Console.WriteLine("PASS: coherent Armor transition capture, unassociated candidates, expiry and loss accounting.");
    }

    private static void Sample(ArmorTransitionObservation capture, long tick, DefenseSnapshot snapshot, bool open,
        UpgradeOffer[]? offers = null, OfferObservationState? state = null)
        => capture.Observe(new(tick, 3, new RunIdentity(10, 11), Owner, 1, 1, SpellReadStatus.Available),
            snapshot, state ?? (open ? OfferObservationState.Offers : OfferObservationState.NotOpen),
            open ? offers ?? ArmorOffer : ReadOnlySpan<UpgradeOffer>.Empty);

    private static DefenseSnapshot Defense(long tick, float armor, float hp = 1000)
    {
        float multiplier = (1f + .007f * armor) / (1f + .016f * armor);
        return new(tick, 3, 8, new DefenseActorKey(1, 2, 3, 4, 5, 6, 7), DefenseReason.None,
            hp, 1350, false, DefenseDepletion.Active, DefenseStatGate.Complete,
            new(DefenseStatStatus.Valid, armor), default, new(multiplier, 1 - multiplier, hp / multiplier, 1350 / multiplier));
    }

    private static double Parse(string value) => double.Parse(value, CultureInfo.InvariantCulture);
    private static string[][] Rows(ArmorTransitionObservation capture) =>
        Csv(capture).Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(2).Select(row => row.TrimEnd('\r').Split(',')).ToArray();

    private static string Csv(ArmorTransitionObservation capture)
    {
        using var writer = new StringWriter();
        capture.WriteTo(writer);
        return writer.ToString();
    }

    private static void Check(bool value, string message)
    {
        if (!value)
            throw new InvalidOperationException(message);
    }
}
