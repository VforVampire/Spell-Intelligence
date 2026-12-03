using SpellIntelligence;

internal static class EnemyProbeTests
{
    private static readonly EnemyIdentity First = new(12, 13, 14, 2, 0);
    private static readonly EnemyIdentity Second = First with { Health = 15 };
    private static readonly EnemyVitals Valid = new(10, 12, 4, 0, 0);

    internal static void Run()
    {
        var provider = new EnemySnapshotProvider();
        Check(Sample(provider, 0, At(First)) is { Visited: 0, Snapshot.Reason: EnemyReason.NoRun },
            "initial run gate prevents registry reads");
        provider.SetBoundary(10, 1, true);
        EnemyObservation initial = Sample(provider, 10, At(First));
        Check(initial.Snapshot is { Status: EnemyStatus.Available, Vitals.Current: 4, Vitals.CachedContact: 0 },
            "positive HP is eligible with known zero contact damage");
        EnemyObservation partial = Sample(provider, 11, At(First, Valid with { CachedContact = null }));
        Check(partial.Snapshot is { Status: EnemyStatus.Partial, Reason: EnemyReason.MissingContactPayload,
            Vitals.Current: 4, Vitals.CachedContact: null } &&
            partial.Snapshot.EnemyLifecycle == initial.Snapshot.EnemyLifecycle, "missing payload is independent of zero");

        foreach (float invalid in new[] { -1f, float.NaN, float.NegativeInfinity, float.PositiveInfinity })
        {
            foreach (EnemyVitals values in new[]
            {
                Valid with { BaseMax = invalid }, Valid with { EffectiveMax = invalid },
                Valid with { Current = invalid }, Valid with { ConfiguredContact = invalid },
                Valid with { CachedContact = invalid }
            })
                RejectScalar(provider, values, EnemyReason.InvalidScalar);
        }
        RejectScalar(provider, Valid with { EffectiveMax = 0 }, EnemyReason.MaximumUninitialized);
        RejectScalar(provider, Valid with { Current = 13 }, EnemyReason.CurrentExceedsMaximum);

        foreach (EnemyReason reason in new[] { EnemyReason.EnemyMissing, EnemyReason.MissingHitbox,
            EnemyReason.MissingHealth, EnemyReason.NotSpawned, EnemyReason.NotOwned, EnemyReason.NetworkMismatch })
        {
            EnemyObservation selected = Sample(provider, 20, At(First));
            EnemyObservation missed = Sample(provider, 21, new EnemyReading(reason));
            Check(missed.Snapshot is { Reason: EnemyReason.SelectionNotObserved, Identity: null, Vitals: null } &&
                missed.RejectionMask == (1UL << (int)reason), $"clear selection after {reason}");
            Check(Sample(provider, 22, At(First)).Snapshot.EnemyLifecycle > selected.Snapshot.EnemyLifecycle,
                "a gap starts a fresh observed lifecycle");
        }

        EnemyReading zero = At(First, Valid with { Current = 0 });
        Check(Sample(provider, 23, zero) is { Snapshot: { Reason: EnemyReason.ZeroCurrentHp,
            Identity: null, Vitals: null }, ZeroHpCount: 1, FirstZeroHp.Vitals.Current: 0 },
            "selected zero HP is diagnostic only");
        Check(Sample(provider, 24, zero) is { Snapshot.Reason: EnemyReason.NoCandidate, ZeroHpCount: 1 },
            "unselected zero HP cannot become a target");
        EnemySnapshot before = Sample(provider, 25, At(First)).Snapshot;
        var moved = new FakeRegistry(2, index => index == 0 ? At(Second) : At(First));
        EnemySnapshot retained = provider.Sample(26, ref moved).Snapshot;
        Check(retained.Identity == First && retained.EnemyLifecycle == before.EnemyLifecycle,
            "retains eligible target after registry reorder");
        var replacement = new FakeRegistry(2, index => index == 1 ? zero : At(Second, Valid with { Current = 9 }));
        EnemyObservation replaced = provider.Sample(27, ref replacement);
        Check(replaced is { Visited: 2, Snapshot.Vitals.Current: 9, ZeroHpCount: 1 } &&
            replaced.Snapshot.Identity == Second && replaced.Snapshot.EnemyLifecycle > retained.EnemyLifecycle &&
            replaced.FirstZeroHp?.Identity == First, "same-budget replacement does not inherit stale values");
        Check(Sample(provider, 28, new EnemyReading(EnemyReason.None, Second)).Snapshot is
            { Reason: EnemyReason.InvalidScalar, Identity: null, Vitals: null }, "missing health values clear target");
        Check(provider.Clear(29, EnemyReason.InvalidScene) is { Identity: null, Vitals: null },
            "scene gate clears presentation");
        provider.SetBoundary(25, 2, true);
        Check(provider.Snapshot.Identity is null && provider.Snapshot.RunLifecycle == 2, "new run clears immediately");
        Sample(provider, 26, At(First));
        provider.SetBoundary(27, 3, false);
        Check(provider.Snapshot is { Reason: EnemyReason.NoRun, Identity: null, Vitals: null }, "run exit clears");
        Check(Sample(provider, 28, At(First)).Visited == 0, "run exit prevents registry reads");

        provider.SetBoundary(30, 4, true);
        var registry = new FakeRegistry(65, index => index == 64 ? At(First) : new(EnemyReason.DifferentArchetype));
        Check(provider.Sample(30, ref registry) is { Visited: 32, ValidCandidates: 0 }, "first capped scan");
        Check(provider.Sample(31, ref registry) is { Visited: 32, ValidCandidates: 0 }, "second capped scan");
        Check(provider.Sample(32, ref registry) is { Visited: 1, ValidCandidates: 1 }, "cursor reaches later slot");
        Check(provider.Sample(33, ref registry) is { Visited: 1, ValidCandidates: 1 }, "tracking hint");
        Check(registry.Visited.Take(65).SequenceEqual(Enumerable.Range(0, 65)), "no gaps in stable registry");
        var displaced = new FakeRegistry(65, index => index == 0 ? At(Second) : new(EnemyReason.DifferentArchetype));
        EnemyObservation boundedReplacement = provider.Sample(33, ref displaced);
        Check(boundedReplacement.Visited == 32 && boundedReplacement.Snapshot.Identity == Second &&
            displaced.Visited[0] == 64 && displaced.Visited.Distinct().Count() == 32,
            "hint and replacement share one capped traversal");

        var small = new FakeRegistry(3, _ => new(EnemyReason.DifferentIdentity));
        Check(provider.Sample(34, ref small) is { Visited: 3, Snapshot.Reason: EnemyReason.SelectionNotObserved } &&
            small.Visited.Distinct().Count() == 3, "shrinking between observations");
        var tracking = new FakeRegistry(4, index => index == 0 ? At(First) : new(EnemyReason.DifferentIdentity));
        provider.Sample(35, ref tracking);
        var missing = new FakeRegistry(4, _ => new(EnemyReason.DifferentIdentity));
        Check(provider.Sample(36, ref missing).Visited == 4 && missing.Visited.Distinct().Count() == 4,
            "hint consumes budget without repeating slot");
        var changing = new FakeRegistry(2, _ => At(First)) { ShrinkOnCountRead = 2 };
        Check(provider.Sample(37, ref changing) is { Visited: 0, Snapshot.Reason: EnemyReason.RegistryChanged },
            "bounds checked before indexed access");
        changing = new FakeRegistry(2, _ => At(First)) { ShrinkOnCountRead = 3 };
        Check(provider.Sample(38, ref changing) is { Visited: 1, Snapshot.Reason: EnemyReason.RegistryChanged },
            "size change discards unpublished sample");
        var empty = new FakeRegistry(0, _ => throw new InvalidOperationException());
        Check(provider.Sample(39, ref empty) is { Visited: 0, Snapshot.Reason: EnemyReason.NoCandidate },
            "empty registry");
        var absent = new FakeRegistry(null, _ => throw new InvalidOperationException());
        Check(provider.Sample(40, ref absent).Snapshot.Reason == EnemyReason.RegistryUnavailable, "registry absent");

        var clock = new MissionClockProvider();
        var clockRun = new RunIdentity(1, 1);
        clock.Sample(41, () => new(clockRun, 1, ClockReason.Inactive));
        Sample(provider, 41, At(First));
        var throwing = new FakeRegistry(2, index => index == 0 ? At(Second) : throw new InvalidOperationException());
        provider.Sample(41, ref throwing);
        provider.SetBoundary(42, 5, true);
        Check(provider.Snapshot is { Status: EnemyStatus.Faulted, Identity: null } &&
            provider.Sample(42, ref throwing).Snapshot.Reason == EnemyReason.ReadFailed &&
            throwing.Visited.SequenceEqual(new[] { 0, 1 }) &&
            clock.Sample(42, () => new(clockRun, 2, ClockReason.Inactive)).Seconds == 2,
            "fault discards pending replacement, latches enemy and preserves the clock");

        var cadence = new SampleCadence(500);
        Check(cadence.TryTake(0) && !cadence.TryTake(250) && cadence.TryTake(500) &&
            cadence.TryTake(2000) && cadence.Skipped == 2 && !cadence.TryTake(2250), "2 Hz cadence without bursts");
        var diagnostics = new EnemyDiagnostics(string.Empty);
        diagnostics.Record(new(new(initial.Snapshot with { Timestamp = 0, Identity = null }, null, 0, 0, 0),
            null, null, 0, 0, 0, 0), false);
        for (int i = 1; i < 4100; i++)
            diagnostics.Record(new(initial with { Snapshot = initial.Snapshot with { Timestamp = i } },
                clockRun, 500, 4, 1, 0, 0), true);
        using var output = new StringWriter();
        diagnostics.WriteTo(output, initial.Snapshot with { Timestamp = 4100, Reason = EnemyReason.Teardown });
        string[] lines = output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Check(lines[0].Contains("total=4100,overwritten=4", StringComparison.Ordinal) &&
            lines[2].StartsWith("first,0,") && lines[3].StartsWith("first_active,1,") &&
            lines[4].StartsWith("first_selected,1,") && lines[5].StartsWith("sample,4,") &&
            lines[^1].StartsWith("teardown,4100,") && lines.Length == 5 + 4096 + 1, "bounded ring and startup coverage");
        Console.WriteLine("PASS: enemy snapshot gates, scalars, lifecycle, bounded scanning, fault isolation and cadence.");
    }

    private static void RejectScalar(EnemySnapshotProvider provider, EnemyVitals values, EnemyReason reason)
    {
        Sample(provider, 12, At(First));
        Check(Sample(provider, 13, At(First, values)).Snapshot is { Vitals: null, Identity: null } snapshot &&
            snapshot.Reason == reason, $"invalidates scalar {reason}");
    }

    private static EnemyReading At(EnemyIdentity id, EnemyVitals? values = null)
        => new(EnemyReason.None, id, values ?? Valid);

    private static EnemyObservation Sample(EnemySnapshotProvider provider, long now, EnemyReading reading)
    {
        var registry = new FakeRegistry(1, _ => reading);
        return provider.Sample(now, ref registry);
    }

    private static void Check(bool ok, string name)
    {
        if (!ok)
            throw new InvalidOperationException(name);
    }

    private struct FakeRegistry(int? count, Func<int, EnemyReading> read) : IEnemyRegistry
    {
        private int countReads;
        internal int ShrinkOnCountRead { get; init; }
        internal readonly List<int> Visited = [];
        public int? Count => ++countReads == ShrinkOnCountRead ? 0 : count;

        public readonly EnemyReading Read(int index, EnemyIdentity? selected)
        {
            Check(index >= 0 && index < count, "registry bounds");
            Visited.Add(index);
            return read(index);
        }
    }
}
