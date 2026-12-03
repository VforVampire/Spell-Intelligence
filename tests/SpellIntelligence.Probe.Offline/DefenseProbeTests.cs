using SpellIntelligence;

internal static class DefenseProbeTests
{
    internal static void Run()
    {
        var first = new object();
        var list = new FakeList<object?>([null, first], 2);
        DefenseScan scan = default;
        Check(DefenseSelection.Unique<object, FakeList<object?>>(ref list, ref scan, out var selected) ==
            DefenseReason.None && ReferenceEquals(selected, first) && scan.Visited == 2, "unique owned object");
        list = new([first, new object()], 2);
        scan = default;
        Check(DefenseSelection.Unique<object, FakeList<object?>>(ref list, ref scan, out selected) ==
            DefenseReason.OwnerAmbiguous && selected is null, "ambiguous owner");
        list = new([first], 9);
        scan = default;
        Check(DefenseSelection.Unique<object, FakeList<object?>>(ref list, ref scan, out selected) ==
            DefenseReason.RegistryCap && selected is null && scan.Visited == 0, "unverified uniqueness above cap");
        list = new([first, null], 2, 3);
        scan = default;
        Check(DefenseSelection.Unique<object, FakeList<object?>>(ref list, ref scan, out selected) ==
            DefenseReason.RegistryChanged && selected is null && scan.Visited == 1, "incomplete owner scan");

        var stats = new FakeList<DefenseStatKind>([DefenseStatKind.Armor, DefenseStatKind.Armor, DefenseStatKind.Other], 3);
        scan = default;
        Check(DefenseSelection.Presence(ref stats, ref scan, out int armorN, out int dodgeN) ==
            DefenseStatGate.Complete && armorN == 2 && dodgeN == 0 && scan.Visited == 3, "independent stat multiplicity");
        Check(DefenseSnapshotProvider.StatValue(armorN, 0, false).Status == DefenseStatStatus.Duplicate &&
            DefenseSnapshotProvider.StatValue(dodgeN, 0, true).Status == DefenseStatStatus.Missing, "missing and duplicate differ from zero");
        stats = new([], 129);
        scan = default;
        Check(DefenseSelection.Presence(ref stats, ref scan, out _, out _) == DefenseStatGate.Cap &&
            scan.Visited == 0, "stat cap prevents partial presence");
        stats = new([DefenseStatKind.Dodge], 1, 3);
        Check(DefenseSelection.Presence(ref stats, ref scan, out _, out _) == DefenseStatGate.Changed,
            "final count check");

        var provider = new DefenseSnapshotProvider();
        var key = new DefenseActorKey(10, 20, 30, 0, 1, 2, 2);
        provider.Boundary(1, 1, true);
        DefenseSnapshot direct = provider.Apply(1, new(DefenseReason.None, key, 50, 100));
        Check(direct.Key == key && direct.Current == 50 && direct.Maximum == 100 && direct.Lifecycle == 1,
            "separate identity and actor network objects");
        DefenseValue zeroArmor = DefenseSnapshotProvider.StatValue(1, 0, false);
        DefenseValue zeroDodge = DefenseSnapshotProvider.StatValue(1, 0, true);
        Check(zeroArmor.Status == DefenseStatStatus.Valid && zeroDodge.Status == DefenseStatStatus.Valid &&
            provider.ApplyStats(DefenseStatGate.Complete, zeroArmor, zeroDodge).Derived == new ArmorOnly(1, 0, 50, 100),
            "valid zero stats and identity armor multiplier");
        DefenseValue armor = DefenseSnapshotProvider.StatValue(1, 100, false);
        DefenseSnapshot full = provider.ApplyStats(DefenseStatGate.Complete, armor, zeroDodge);
        Check(full.Derived is ArmorOnly values && Math.Abs(values.Multiplier - 1.7f / 2.6f) < 0.00001f &&
            Math.Abs(values.Reduction - 0.346154f) < 0.00001f &&
            values.FullEhp == 2 * values.CurrentEhp, "armor reduction and distinct current/full EHP");
        Check(provider.ApplyStats(DefenseStatGate.Complete,
            DefenseSnapshotProvider.StatValue(1, float.MaxValue, false), zeroDodge).Derived is { Multiplier: > 0.43f and < 0.44f },
            "finite upper armor boundary");
        foreach (float value in new[] { -1, float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            Check(DefenseSnapshotProvider.StatValue(1, value, false).Status == DefenseStatStatus.Invalid, "invalid armor");
        Check(DefenseSnapshotProvider.StatValue(1, 101, true) == new DefenseValue(DefenseStatStatus.Invalid, 101),
            "out-of-domain dodge retained as invalid");
        Check(provider.ApplyStats(DefenseStatGate.Faulted, new(DefenseStatStatus.Faulted), zeroDodge) is
            { Current: 50, Maximum: 100, Derived: null, Dodge.Status: DefenseStatStatus.Valid }, "optional fault isolation");
        Check(provider.Apply(2, new(DefenseReason.None, key, float.NaN, 100)) is
            { Current: null, Maximum: 100, StatGate: DefenseStatGate.NotAttempted, Derived: null }, "partial direct HP");
        Check(provider.Apply(3, new(DefenseReason.None, key, 20, 0)).Reason == DefenseReason.MaximumUninitialized,
            "uninitialized max HP");
        Check(provider.Apply(4, new(DefenseReason.None, key, 102, 100)).Reason == DefenseReason.CurrentExceedsMaximum,
            "inconsistent current HP");
        foreach (int state in new[] { 0, 1, 2, 99 })
        {
            provider.Apply(5, new(DefenseReason.None, key, state == 0 ? 0 : 50, 100, false, state));
            Check(provider.ApplyStats(DefenseStatGate.Complete, armor, zeroDodge).Derived is
                { CurrentEhp: null, FullEhp: null }, "zero, depleted, pending and unknown states suppress EHP");
        }
        var replacement = key with { Actor = 21, ActorNetwork = 3 };
        Check(provider.Apply(6, new(DefenseReason.None, replacement, 20, 100)).Lifecycle == 2, "actor replacement");
        Check(provider.Apply(7, new(DefenseReason.LinkUnavailable)) is
            { Key: null, Current: null, Armor.Value: null, Lifecycle: null }, "linkage clears stale fields");
        Check(provider.Apply(8, new(DefenseReason.None, replacement, 20, 100)).Lifecycle == 3, "new observation after gap");
        provider.Boundary(9, 2, false);
        Check(provider.Snapshot is { Key: null, Current: null, Derived: null, Reason: DefenseReason.NoRun }, "run exit");

        var cadence = new SampleCadence(1000);
        Check(cadence.TryTake(0) && !cadence.TryTake(999) && cadence.TryTake(1000) &&
            cadence.TryTake(3500) && cadence.Skipped == 1 && !cadence.TryTake(4499), "nominal 1 Hz");
        var diagnostics = new DefenseDiagnostics(string.Empty);
        diagnostics.Record(new(direct with { Tick = 0 }, default, default, default, null, 0, 0, 0, 0, 0, 0), false);
        for (int i = 1; i <= 2050; i++)
            diagnostics.Record(new(full with { Tick = i }, default, default, default, 1000, 1, 1, 2, 0, 0, 0), true);
        using var writer = new StringWriter();
        diagnostics.WriteTo(writer, provider.Clear(2051, DefenseReason.Teardown));
        string[] lines = writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Check(lines[0].Contains("total=2051,overwritten=3") && lines[2].StartsWith("first,0,") &&
            lines[3].StartsWith("first_active,1,") && lines[4].StartsWith("first_stat,1,") &&
            lines[5].StartsWith("sample,3,") && lines[^1].StartsWith("teardown,2051,") &&
            lines.Length == 5 + 2048 + 1, "bounded diagnostics preserve anchors and teardown");
        Console.WriteLine("PASS: defense selection, bounds, lifecycle, stat validation, armor and diagnostic retention.");
    }

    private static void Check(bool passed, string name)
    {
        if (!passed)
            throw new InvalidOperationException(name);
    }

    private struct FakeList<T>(T[] values, int? size, int changeOnCount = -1) : IDefenseList<T>
    {
        private int countReads;
        public int? Count => ++countReads == changeOnCount ? 0 : size;
        public readonly T At(int index) => values[index];
    }
}
