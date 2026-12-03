using SpellIntelligence;

internal static class EnemyDiscoveryTests
{
    private static readonly RunIdentity Run = new(3, 5);
    private static readonly EnemyReading Target = new(EnemyReason.None, new(1, 2, 3, 4, 0),
        new(100, 200, 50, 5, null), 0, EnemyGate.ReceiverValidated);
    private static readonly EnemyReading Unsupported = new(EnemyReason.DifferentArchetype,
        ObservedArchetype: 42, Gate: EnemyGate.Archetype);

    internal static void RunTests()
    {
        GateAndScalars();
        RotationAndIsolation();
        Retention();
        Console.WriteLine("PASS: discovery opt-in, guarded values, shared scan budget, rotation, isolation and bounded exports.");
    }

    private static void GateAndScalars()
    {
        string root = Path.GetFullPath("external");
        Check(EnemyDiscovery.Destination(root, _ => false) is null &&
            EnemyDiscovery.Destination(root, path => path == Path.Combine(root, EnemyDiscovery.Marker)) ==
            Path.Combine(root, "SI-T017-R01"), "discovery marker gates only its dedicated directory");
        Check(Enumerable.Range(0, 44).Where(EnemyDiscovery.Allows).SequenceEqual(new[] { 0, 1, 2, 3 }) &&
              !EnemyDiscovery.Allows(-1) && !EnemyDiscovery.Allows(44), "explicit four-type diagnostic scope");
        EnemyDiscoveryReading health = EnemyDiscoveryReading.FromTarget(Target);
        Check(health is { EligibleHp: true, Current: 50, Maximum: 200, ContactState: EnemyContactState.Missing },
            "optional contact does not gate positive materialized HP");
        Check(health.WithContact(float.NaN) is { EligibleHp: true, Contact: null, ContactState: EnemyContactState.Invalid }
            && health.WithContact(0) is { EligibleHp: true, Contact: 0, ContactState: EnemyContactState.Available },
            "invalid contact and valid zero contact are distinct");
        Check(EnemyDiscoveryReading.FromHealth(Target, 0, 200) is { Reason: EnemyReason.ZeroCurrentHp, EligibleHp: false }
            && EnemyDiscoveryReading.FromHealth(Target, 201, 200).Reason == EnemyReason.CurrentExceedsMaximum
            && EnemyDiscoveryReading.FromHealth(Target, 1, float.PositiveInfinity).Reason == EnemyReason.InvalidScalar
            && EnemyDiscoveryReading.FromHealth(Target, float.NaN, 10).Reason == EnemyReason.InvalidScalar
            && EnemyDiscoveryReading.FromHealth(Target, 1, 0).Reason == EnemyReason.MaximumUninitialized,
            "positive finite and consistent health gate");
        Check(EnemyDiscoveryReading.FromTarget(new(EnemyReason.WrongHealthType, ObservedArchetype: 2,
            Gate: EnemyGate.ExactHealthClass)) is { EligibleHp: false, Maximum: null, Archetype: 2, Gate: EnemyGate.ExactHealthClass },
            "exceptional receiver rejection retains its diagnostic stage");
    }

    private static void RotationAndIsolation()
    {
        var accepted = new EnemySnapshotProvider();
        var plain = new EnemySnapshotProvider();
        accepted.SetBoundary(1, 1, true);
        plain.SetBoundary(1, 1, true);
        var discovery = new EnemyDiscovery(string.Empty);
        var registry = new Registry(70, 3);
        var baseline = new Registry(70, 3);
        for (int tick = 1; tick <= 3; tick++)
        {
            registry.Primary.Clear();
            registry.Extra.Clear();
            baseline.Primary.Clear();
            discovery.Capture.Reset();
            EnemyObservation expected = plain.Sample(tick, ref baseline);
            EnemyObservation observed = accepted.Sample(tick, ref registry, discovery.Capture);
            discovery.Observe(observed, Run, ref registry, 0, 0);
            Check(expected == observed && registry.Primary.SequenceEqual(baseline.Primary),
                "discovery leaves accepted read order, stopping point and snapshot intact");
            Check(registry.Primary.Concat(registry.Extra).Distinct().Count() == 32 &&
                registry.Primary.Count + registry.Extra.Count == 32, "single shared budget without revisits");
            Check(registry.Extra[0] == (tick == 1 ? 4 : tick == 2 ? 32 : 63), "separate deterministic rotating cursor");
        }

        registry.Primary.Clear();
        registry.Extra.Clear();
        discovery.Capture.Reset();
        registry.ThrowOnExtra = true;
        EnemyObservation retained = accepted.Sample(4, ref registry, discovery.Capture);
        discovery.Observe(retained, Run, ref registry, 0, 0);
        Check(!discovery.Enabled && accepted.Snapshot == retained.Snapshot && accepted.Snapshot.Identity == Target.Identity,
            "supplemental failure disables only discovery");
        Check(Export(discovery).Samples.Contains("ReadFailed") && Export(discovery).Visits.Contains(",ReadFailed,"),
            "fault preserves a rejected attempted visit and coverage status");

        var unstable = new EnemyDiscovery(string.Empty);
        registry = new Registry(70, 3) { ChangeAfterExtra = true };
        retained = accepted.Sample(5, ref registry, unstable.Capture);
        unstable.Observe(retained, Run, ref registry, 0, 0);
        Check(unstable.Enabled && accepted.Snapshot == retained.Snapshot &&
              Export(unstable).Visits.Contains("RegistryChanged"), "unstable scan identifies unusable batch without changing target");

        var faultedContact = new EnemyDiscovery(string.Empty);
        registry = new Registry(70, 3) { FailContact = true };
        retained = accepted.Sample(6, ref registry, faultedContact.Capture);
        faultedContact.Observe(retained, Run, ref registry, 0, 0);
        Check(!faultedContact.Enabled && accepted.Snapshot == retained.Snapshot &&
              Export(faultedContact).Visits.Contains(",50,200,,Faulted"), "optional read exception preserves raw health evidence");

        var starved = new EnemyDiscovery(string.Empty);
        registry = new Registry(70, -1);
        retained = accepted.Sample(7, ref registry, starved.Capture);
        starved.Observe(retained, Run, ref registry, 0, 0);
        Check(registry.Primary.Count == 32 && registry.Extra.Count == 0 &&
            Export(starved).Samples.Contains(",32,0,TargetBudgetExhausted,"), "full target budget records starvation");

        var reset = new EnemyDiscovery(string.Empty);
        registry = new Registry(70, 3);
        retained = accepted.Sample(8, ref registry, reset.Capture);
        reset.Observe(retained, Run, ref registry, 0, 0);
        reset.Capture.Reset();
        accepted.SetBoundary(9, 2, false);
        retained = accepted.Sample(9, ref registry, reset.Capture);
        reset.Observe(retained, null, ref registry, 0, 0);
        Check(Export(reset).Samples.Contains(",0,0,NoRun,"), "run exit performs no reads");
        reset.Capture.Reset();
        registry = new Registry(70, 3);
        accepted.SetBoundary(10, 3, true);
        retained = accepted.Sample(10, ref registry, reset.Capture);
        reset.Observe(retained, new RunIdentity(4, 5), ref registry, 0, 0);
        Check(registry.Extra[0] == 4, "new scene and run reset supplemental cursor");
    }

    private static void Retention()
    {
        var discovery = new EnemyDiscovery(string.Empty);
        var provider = new EnemySnapshotProvider();
        provider.SetBoundary(1, 1, true);
        var registry = new Registry(70, 0);
        for (int tick = 1; tick <= EnemyDiscovery.SampleCapacity + 2; tick++)
        {
            discovery.Capture.Reset();
            registry.Primary.Clear();
            registry.Extra.Clear();
            EnemyObservation observation = provider.Sample(tick, ref registry, discovery.Capture);
            discovery.Observe(observation, Run, ref registry, 0, 0);
        }
        var csv = Export(discovery);
        int observations = EnemyDiscovery.SampleCapacity + 2;
        Check(csv.Samples.Contains($"total={observations},overwritten=2") &&
            csv.Samples.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length == EnemyDiscovery.SampleCapacity + 2,
            "bounded sample export reports overwrite");
        Check(csv.Visits.Contains($"total={observations * 32},overwritten={observations * 32 - EnemyDiscovery.VisitCapacity}") &&
            csv.Visits.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length == EnemyDiscovery.VisitCapacity + 2,
            "bounded visit export reports overwrite");
    }

    private static (string Samples, string Visits) Export(EnemyDiscovery discovery)
    {
        using var samples = new StringWriter();
        using var visits = new StringWriter();
        discovery.WriteTo(samples, visits);
        return (samples.ToString(), visits.ToString());
    }

    private static void Check(bool ok, string label)
    {
        if (!ok)
            throw new InvalidOperationException(label);
    }

    private struct Registry(int count, int targetIndex) : IEnemyRegistry, IEnemyDiscoveryRegistry
    {
        internal List<int> Primary { get; } = [];
        internal List<int> Extra { get; } = [];
        internal bool ThrowOnExtra;
        internal bool ChangeAfterExtra;
        internal bool FailContact;
        public readonly int? Count => ChangeAfterExtra && Extra.Count > 0 ? count - 1 : count;
        public readonly EnemyReading Read(int index, EnemyIdentity? selected)
        {
            Primary.Add(index);
            return index == targetIndex ? Target : Unsupported;
        }

        public readonly EnemyDiscoveryReading ReadDiscovery(int index, bool catalogOnly = false)
        {
            Extra.Add(index);
            if (ThrowOnExtra)
                throw new InvalidOperationException();
            var reading = EnemyDiscoveryReading.FromTarget(Target with
            {
                Identity = new EnemyIdentity(index + 100, index + 200, index + 300, (ulong)index, 1),
                ObservedArchetype = 1
            });
            return FailContact ? reading with { ContactState = EnemyContactState.Faulted } : reading;
        }
    }
}
