using SpellIntelligence;

internal static class EnemyCatalogTests
{
    internal static void Run()
    {
        RangesAndEligibility();
        ExpiryEvictionAndHistory();
        ScanAndIsolation();
        Console.WriteLine("PASS: bounded enemy catalog exact-class admission, ranges, freshness, shared visits, isolation and evidence.");
    }

    private static void RangesAndEligibility()
    {
        var catalog = new EnemyTypeCatalog(30);
        catalog.Begin(1, 1, 7);
        catalog.Observe(Read(0, 10, 100, 50, 7));
        catalog.Observe(Read(0, 20, 100, 25, 7));
        catalog.Observe(Read(1, 30, 233, 100, 13));
        catalog.Observe(Read(1, 40, 190, 80, 11));
        catalog.Observe(Read(2, 50, 1000, 900, 100));
        catalog.Observe(Read(1, 60, 1000, 900, 100, CatalogReceiver.Unchecked));
        catalog.Observe(Read(0, 70, 300, 100, 5, CatalogReceiver.Other));
        Publish(catalog);
        Check(catalog.Snapshot.Crabling is { Label: "Crabling", HpCount: 2, ContactCount: 2,
                FreshHpCount: 2, EffectiveMaxHp: { IsSingle: true, Minimum: 100 }, SourceContact: { IsSingle: true } },
            "equal extrema collapse across supported observations");
        Check(catalog.Snapshot.FleshCrab is { Label: "FleshCrab", HpCount: 2,
                EffectiveMaxHp: { Minimum: 190, Maximum: 233 }, SourceContact: { Minimum: 11, Maximum: 13 } },
            "two types remain separate and unsupported or unconfirmed receivers are excluded");

        catalog.Begin(2, 1, 7);
        catalog.Observe(Read(0, 10, 100, 1, float.NaN));
        catalog.Observe(Read(1, 30, 197, 99, null));
        Publish(catalog);
        Check(catalog.Snapshot.Crabling is { EffectiveMaxHp: { IsSingle: true, Minimum: 100 },
                HpCount: 2, ContactCount: 1, FreshHpCount: 1, FreshContactCount: 0, LastObservedTick: 2 },
            "changing current HP and invalid contact leave valid maximum HP evidence intact");
        Check(catalog.Snapshot.FleshCrab is { EffectiveMaxHp: { Maximum: 197 },
            SourceContact: { IsSingle: true, Minimum: 11 }, ContactCount: 1 }, "update removes obsolete extrema");

        catalog.Begin(3, 1, 7);
        catalog.Observe(Read(1, 40, 190, 0, 11));
        catalog.Observe(Read(0, 10, 100, 1, null, CatalogReceiver.Other));
        var newLink = Read(0, 20, 63, 40, 0);
        catalog.Observe(newLink with { Identity = new EnemyIdentity(20, 1020, 2020, 3020, 0) });
        Publish(catalog);
        Check(catalog.Snapshot.FleshCrab is { HpCount: 1, ContactCount: 0, EffectiveMaxHp: { Minimum: 197, IsSingle: true } },
            "zero HP removes the positively invalidated identity and its contact evidence");
        Check(catalog.Snapshot.Crabling is { HpCount: 1, ContactCount: 1, EffectiveMaxHp: { Minimum: 63, IsSingle: true },
            SourceContact: { Minimum: 0, IsSingle: true } },
            "known receiver mismatch removes the old key and a confirmed new link supersedes its predecessor");
    }

    private static void ExpiryEvictionAndHistory()
    {
        var catalog = new EnemyTypeCatalog(3, 2);
        catalog.Begin(10, 1, 7);
        catalog.Observe(Read(0, 1, 1000, 50, 100));
        catalog.Observe(Read(0, 2, 200, 60, 8));
        catalog.Observe(Read(1, 3, 350, 80, 10));
        Publish(catalog);
        Check(catalog.Snapshot is { Evicted: 1, Crabling: { HpCount: 1, EffectiveMaxHp.Minimum: 200 } },
            "capacity and deterministic eviction remove oldest inserted tie");
        catalog.Begin(12, 1, 7);
        catalog.Observe(Read(0, 2, 210, 50, 6));
        Publish(catalog);
        Check(catalog.Snapshot.FleshCrab is { HpCount: 1, FreshHpCount: 0, LastObservedTick: 10 },
            "unvisited identity is recent through the freshness window");
        catalog.Begin(13, 1, 7);
        Publish(catalog);
        Check(catalog.Snapshot is { Expired: 1, FleshCrab.HpCount: 0, Crabling.HpCount: 1 },
            "expiry removes the row at the exact deadline");

        var logs = new EnemyCatalogDiagnostics(string.Empty);
        for (int i = 0; i < EnemyCatalogDiagnostics.Capacity + 1; i++)
            logs.Record(catalog.Snapshot, 8, 0, false);
        catalog.Boundary(14, 2, null);
        using var samples = new StringWriter();
        using var history = new StringWriter();
        logs.WriteTo(samples, history, catalog);
        Check(catalog.Snapshot is { Crabling.HpCount: 0, FleshCrab.HpCount: 0 } &&
            samples.ToString().Contains("total=1025,overwritten=1") &&
            history.ToString().Contains("0,3,3,10,1,7,1,101,201,1,1000,100") &&
            history.ToString().Contains("1,1,1,10,1,7,3,103,203,3,350,10"),
            "first successes and cumulative evidence survive clearing and telemetry overwrite");
    }

    private static void ScanAndIsolation()
    {
        var combined = new EnemyDiscovery(null, catalogEnabled: true, freshnessTicks: 3);
        Check(!combined.MeasuresWork &&
            EnemyCatalogDiagnostics.Destination("root", _ => false) is null, "catalog works independently of diagnostic markers");
        var provider = new EnemySnapshotProvider();
        var baseline = new EnemySnapshotProvider();
        provider.SetBoundary(1, 1, true);
        baseline.SetBoundary(1, 1, true);
        var source = new Registry(65, true);
        var plain = new Registry(65, true);
        var run = new RunIdentity(3, 6);
        for (int tick = 1; tick <= 2; tick++)
        {
            combined.Capture.Reset();
            source.Primary.Clear();
            source.Extras.Clear();
            plain.Primary.Clear();
            var selected = provider.Sample(tick, ref source, combined.Capture);
            Check(selected == baseline.Sample(tick, ref plain) && source.Primary.SequenceEqual(plain.Primary),
                "primary read order and target are unchanged");
            combined.Observe(selected, run, ref source, 0, 0);
            Check(source.Extras.Count == EnemyDiscovery.CatalogSupplementalLimit &&
                source.Extras[0] == (tick == 1 ? 1 : 9) && !source.Extras.Intersect(source.Primary).Any(),
                "production rotation uses distinct residual visits in catalog-only mode");
            Check(combined.CatalogSnapshot is { Crabling.FreshHpCount: 1, FleshCrab.FreshHpCount: 8 },
                "primary exact-class evidence is reused and supplemental FleshCrab is published");
        }
        combined.Capture.Reset();
        source = new Registry(65, false);
        var sample = provider.Sample(3, ref source, combined.Capture);
        combined.Observe(sample, run, ref source, 0, 0);
        Check(source.Extras.Count == 0 && combined.CatalogSnapshot is { PrimaryVisits: 32, SupplementalVisits: 0,
                Coverage: EnemyDiscoveryCoverage.TargetBudgetExhausted, FleshCrab.FreshHpCount: 0, FleshCrab.HpCount: 16 },
            "budget starvation preserves recent evidence while publishing no fresh supplemental readings");

        combined.Boundary(4, 2, 9);
        Check(combined.CatalogSnapshot is { Scene: 9, Run: 2, FleshCrab.HpCount: 0 }, "scene and run transition clear immediately");
        provider.SetBoundary(4, 2, true);
        source = new Registry(65, true) { ChangeCount = true };
        combined.Capture.Reset();
        sample = provider.Sample(4, ref source, combined.Capture);
        combined.Observe(sample, new RunIdentity(9, 6), ref source, 0, 0);
        Check(combined.CatalogSnapshot is { Coverage: EnemyDiscoveryCoverage.RegistryChanged, FleshCrab.HpCount: 0 } &&
             provider.Snapshot.Status == EnemyStatus.Available, "unstable supplemental view clears catalog only");

        combined.Capture.Reset();
        source = new Registry(65, true) { ThrowExtra = true };
        sample = provider.Sample(5, ref source, combined.Capture);
        combined.Observe(sample, new RunIdentity(9, 6), ref source, 0, 0);
        Check(!combined.Enabled && combined.CatalogSnapshot is { Coverage: EnemyDiscoveryCoverage.ReadFailed,
                Crabling.HpCount: 0 } && provider.Snapshot == sample.Snapshot,
            "managed supplemental acquisition fault fails closed without invalidating primary");
        combined.Boundary(6, 3, null);
        Check(combined.CatalogSnapshot is { Scene: null, Run: 3, Crabling.HpCount: 0 }, "exit clears catalog context");

        var attestation = new EnemyDiscovery(null, catalogEnabled: true);
        source = new Registry(65, true) { FailAttestation = true };
        sample = provider.Sample(7, ref source, attestation.Capture);
        attestation.Observe(sample, new RunIdentity(9, 6), ref source, 0, 0);
        Check(!attestation.Enabled && attestation.CatalogSnapshot is { Coverage: EnemyDiscoveryCoverage.CatalogClassReadFailed } &&
              provider.Snapshot.Status == EnemyStatus.Available && source.Extras.Count == 0,
            "attestation failure never changes a completed target selection");
    }

    private static EnemyDiscoveryReading Read(int archetype, int enemy, float max, float current, float? contact,
        CatalogReceiver receiver = CatalogReceiver.Exact)
    {
        var raw = new EnemyReading(EnemyReason.None, new(enemy, enemy + 100, enemy + 200, (ulong)enemy, archetype),
            ObservedArchetype: archetype, Gate: EnemyGate.ReceiverValidated, Receiver: receiver);
        return EnemyDiscoveryReading.FromHealth(raw, current, max).WithContact(contact);
    }

    private static void Publish(EnemyTypeCatalog catalog)
        => catalog.Publish(null, 0, 0, EnemyDiscoveryCoverage.Scanned);

    private static void Check(bool ok, string name)
    {
        if (!ok)
            throw new InvalidOperationException(name);
    }

    private struct Registry(int count, bool hasTarget) : IEnemyRegistry, IEnemyDiscoveryRegistry
    {
        internal List<int> Primary { get; } = [];
        internal List<int> Extras { get; } = [];
        internal bool ChangeCount;
        internal bool ThrowExtra;
        internal bool FailAttestation;
        public readonly int? Count => ChangeCount && Extras.Count > 0 ? count - 1 : count;

        public readonly EnemyReading Read(int index, EnemyIdentity? selected)
        {
            Primary.Add(index);
            return hasTarget && index == 0
                ? new(EnemyReason.None, new(1, 3, 6, 5, 0), new(20, 100, 50, 3, 5), 0,
                    EnemyGate.ReceiverValidated, FailAttestation ? CatalogReceiver.Faulted : CatalogReceiver.Exact)
                : new(EnemyReason.DifferentArchetype);
        }

        public readonly EnemyDiscoveryReading ReadDiscovery(int index, bool catalogOnly = false)
        {
            Check(catalogOnly, "marker-free path uses the production whitelist");
            Extras.Add(index);
            if (ThrowExtra)
                throw new InvalidOperationException();
            return EnemyCatalogTests.Read(1, 1000 + index, 200, 100, 8);
        }
    }
}
