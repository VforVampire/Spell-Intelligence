using SpellIntelligence;

internal static class EnemyCatalogTests
{
    internal static void Run()
    {
        RangesAndEligibility();
        ExpiryEvictionAndHistory();
        ScanAndIsolation();
        UnifiedRotation();
        UnifiedInvalidation();
        ExpandedTypes();
        FamilyDiscovery();
        AllIdentifierEncounters();
        Console.WriteLine("PASS: bounded enemy catalog exact-class admission, ranges, freshness, shared visits, isolation and evidence.");
    }

    private static void AllIdentifierEncounters()
    {
        var family = new EnemyFamilyDiagnostics(string.Empty);
        for (int index = 0; index < 3; index++)
        {
            family.ResetWork();
            int start = index * EnemyCatalogAcquisition.VisitLimit;
            int end = Math.Min(start + EnemyCatalogAcquisition.VisitLimit, EnemyFamilyDiagnostics.IdentifierCount);
            for (int id = start; id < end; id++)
            {
                family.CaptureEncounter(id);
                if (id is 2 or 3)
                    family.AddWork(10, 0, rejected: id == 3);
            }
            family.Record(default(EnemyCatalogSnapshot) with { Tick = index + 1 },
                ReadOnlySpan<EnemyDiscoveryReading>.Empty, 100, 20);
        }
        family.ResetWork();
        family.CaptureEncounter(4);
        family.CaptureEncounter(4);
        family.CaptureEncounter(13);
        family.CaptureEncounter(16);
        family.CaptureEncounter(-1);
        family.CaptureEncounter(44);
        family.CaptureEncounter(int.MaxValue);
        family.Record(default(EnemyCatalogSnapshot) with { Tick = 4, Coverage = EnemyDiscoveryCoverage.RegistryChanged },
            ReadOnlySpan<EnemyDiscoveryReading>.Empty, 100, 20);
        family.ResetWork();
        for (int i = 0; i < EnemyCatalogAcquisition.VisitLimit + 1; i++)
            family.CaptureEncounter(16);
        family.Record(default(EnemyCatalogSnapshot) with { Tick = 5 },
            ReadOnlySpan<EnemyDiscoveryReading>.Empty, 100, 20);

        using var csv = new StringWriter();
        family.WriteEncounters(csv);
        string[] lines = csv.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        Check(lines.Length == 46 && Enumerable.Range(0, 44).All(id => lines[id + 1].StartsWith($"{id},")),
            "all 44 verified identifiers have stable CSV rows");
        Check(lines[3] == "2,True,1,1,1,1,1,0,0,0" && lines[4] == "3,True,1,1,1,1,1,1,0,0" &&
            lines[5] == "4,False,3,2,1,4,0,0,0,0" && lines[14] == "13,False,2,2,1,4,0,0,0,0" &&
            lines[17] == "16,False,18,3,2,5,0,0,0,0" && lines[^1] == "unknown,False,3,1,4,4,0,0,0,0",
            "counters separate guard outcomes, deduplicate acquisition counts, bound receipt staging and bucket unknown IDs");
    }

    private static void FamilyDiscovery()
    {
        Check(Enumerable.Range(0, 44).Where(EnemyFamilyDiagnostics.Candidate).SequenceEqual(new[] { 2, 3 }),
            "only the previously reviewed diagnostic candidates can reach additional guards");
        Check(EnemyFamilyDiagnostics.Destination("root", _ => false) is null, "family diagnostics default to disabled");
        var family = new EnemyFamilyDiagnostics(string.Empty);
        var catalog = new EnemyCatalogAcquisition(30);
        var control = new EnemyCatalogAcquisition(30);
        static EnemyDiscoveryReading Standard(int slot) => slot == 0
            ? Read(0, 1, 462, 140, 405) : new(EnemyReason.DifferentArchetype);
        var fixture = new UnifiedRegistry(6, slot => slot switch
        {
            1 => Read(2, 2, 500, 100, null) with { ContactState = EnemyContactState.Faulted },
            2 => new(EnemyReason.Boss, EnemyGate.BossFlag, 3, Receiver: CatalogReceiver.Exact),
            3 => new(EnemyReason.WrongHealthType, EnemyGate.ExactHealthClass, 2),
            4 => Read(3, 4, 600, 0, 2),
            5 => Read(43, 5, 750, 500, 4),
            _ => Standard(slot)
        });
        var baseline = new UnifiedRegistry(6, Standard);
        catalog.Sample(1, 2, 7, true, ref fixture);
        control.Sample(1, 2, 7, true, ref baseline);
        catalog.PublishFamily(family, 60, 20);
        Check(!catalog.Faulted && catalog.Snapshot.Crabling == control.Snapshot.Crabling &&
            catalog.Snapshot.Tripod is { HpCount: 1, ContactCount: 0 } && catalog.Snapshot.Snipjaw.HpCount == 0 &&
            fixture.Visited.SequenceEqual(baseline.Visited) && fixture.Visited.Distinct().Count() == 6,
            "shared scan admits guarded HP independently of optional contact faults or rejected receivers");

        var failure = new UnifiedRegistry(6, slot => slot == 1
            ? new(EnemyReason.ReadFailed, Archetype: 2) : Standard(slot));
        for (int tick = 2; tick <= EnemyFamilyDiagnostics.VisitsPerType + 2; tick++)
        {
            catalog.Sample(tick, 2, 7, true, ref failure);
            catalog.PublishFamily(family, 60, 20);
        }
        family.Latch(2);
        Check(!catalog.Faulted && catalog.Snapshot.Crabling.HpCount == 1,
            "rejected candidate receipts do not prevent other observed types");
        using var timing = new StringWriter();
        using var summary = new StringWriter();
        using var visits = new StringWriter();
        family.WriteTo(timing, summary, visits);
        Check(summary.ToString().Contains("2,67,1,0,1,3,True,ReadFailed,65") &&
            summary.ToString().Contains("3,2,0,0,0,0,False,Boss,1") &&
            summary.ToString().Contains("3,2,0,0,0,0,False,ZeroCurrentHp,1") &&
            visits.ToString().Contains("2,first_eligible,1,2,7,2,102,202,2,Exact,ReceiverValidated,None,100,500,,Faulted") &&
            !visits.ToString().Contains("43,recent"),
            "bounded retention preserves first HP witness, independent contact faults and cumulative rejection reasons");
    }

    private static void UnifiedRotation()
    {
        var acquisition = new EnemyCatalogAcquisition(30);
        var registry = new UnifiedRegistry(35, slot => slot switch
        {
            3 => Read(0, 1, 462, 140, 405),
            7 => Read(2, 2, 300, 100, 200),
            17 => Read(1, 3, 825, 80, null),
            _ => new(EnemyReason.EnemyMissing)
        });
        var visited = new List<int>();
        for (int pass = 0; pass < 3; pass++)
        {
            registry.Visited.Clear();
            acquisition.Sample(pass + 1, 2, 7, true, ref registry);
            Check(registry.Visited.Count == EnemyCatalogAcquisition.VisitLimit &&
                registry.Visited.Count == registry.Visited.Distinct().Count() &&
                acquisition.Snapshot is { PrimaryVisits: 0, SupplementalVisits: 16,
                    Coverage: EnemyDiscoveryCoverage.BoundedPartial } &&
                acquisition.Snapshot.RotationStart == pass * 16, "one bounded rotating pass without target selection");
            visited.AddRange(registry.Visited);
            if (pass == 1)
                Check(acquisition.Snapshot is { Crabling.FreshHpCount: 0, Crabling.HpCount: 1,
                    FleshCrab: { FreshHpCount: 1, ContactCount: 0, EffectiveMaxHp.Minimum: 825 } },
                    "distant supported type acquired with no telemetry and no target-starvation gate");
        }
        Check(visited.Take(35).SequenceEqual(Enumerable.Range(0, 35)) &&
            acquisition.Snapshot.RotationNext == 13, "stable fixture visits all slots before cycling");

        registry.Size = 34;
        registry.Visited.Clear();
        acquisition.Sample(4, 2, 7, true, ref registry);
        Check(acquisition.Snapshot is { CountChanged: true, RotationStart: 13, RotationNext: 29 } &&
            registry.Visited[0] == 13, "between-pass size changes flag uncertainty without restarting the cursor");

        registry.Visited.Clear();
        registry.ChangeDuringRead = true;
        acquisition.Sample(5, 2, 7, true, ref registry);
        Check(acquisition.Snapshot is { Coverage: EnemyDiscoveryCoverage.RegistryChanged, CountChanged: true,
            RotationNext: null, SupplementalVisits: 1, Crabling.HpCount: 0, FleshCrab.HpCount: 0 },
            "mid-pass size change discards staged readings, clears values and claims no scan completion");
        registry.ChangeDuringRead = false;
        registry.Size = 1;
        registry.Visited.Clear();
        acquisition.Sample(6, 2, 7, true, ref registry);
        Check(acquisition.Snapshot is { Coverage: EnemyDiscoveryCoverage.StableCountPass, SupplementalVisits: 1,
            RotationStart: 0, RotationNext: 0 }, "small registry inspected exactly once after recovery");
        registry.Size = 0;
        registry.Visited.Clear();
        acquisition.Sample(7, 2, 7, true, ref registry);
        Check(acquisition.Snapshot is { Coverage: EnemyDiscoveryCoverage.NoUnvisitedSlots, SupplementalVisits: 0 },
            "empty registry produces an empty observation set");
    }

    private static void UnifiedInvalidation()
    {
        var acquisition = new EnemyCatalogAcquisition(3);
        var reading = Read(0, 1, 462, 100, 405);
        var registry = new UnifiedRegistry(1, _ => reading);
        acquisition.Sample(1, 2, 7, true, ref registry);
        Check(acquisition.Snapshot.Crabling is { ValidBefore: 4 }, "published expiry uses the observation timestamp");
        acquisition.Expire(3);
        Check(acquisition.Snapshot.Crabling.HpCount == 1, "retain before deadline");
        acquisition.Expire(4);
        Check(acquisition.Snapshot.Crabling.HpCount == 0, "clear at deadline between acquisitions");
        acquisition.Sample(5, 2, 7, true, ref registry);
        Check(acquisition.Snapshot.Expired == 1, "between-acquisition expiry survives in subsequent telemetry");

        reading = Read(0, 1, 900, 0, 500) with { Identity = new EnemyIdentity(1, 10, 20, 30, 0) };
        acquisition.Sample(6, 2, 7, true, ref registry);
        Check(acquisition.Snapshot.Crabling.HpCount == 0, "compound identity replacement invalidates the old observation");
        reading = Read(1, 2, 825, 825, float.PositiveInfinity);
        acquisition.Sample(7, 2, 7, true, ref registry);
        Check(acquisition.Snapshot.FleshCrab is { HpCount: 1, ContactCount: 0 }, "invalid optional contact does not hide HP");
        acquisition.Boundary(8, 2, 9);
        Check(acquisition.Snapshot.FleshCrab.HpCount == 0, "scene change clears before the next acquisition");
        acquisition.Sample(9, 2, 9, true, ref registry);
        acquisition.Boundary(10, 3, null);
        Check(acquisition.Snapshot is { Coverage: EnemyDiscoveryCoverage.NoRun, Crabling.HpCount: 0, FleshCrab.HpCount: 0 },
            "run exit clears all rows before the next acquisition");

        reading = reading with { ContactState = EnemyContactState.Faulted };
        acquisition.Sample(11, 4, 9, true, ref registry);
        Check(acquisition.Faulted && acquisition.Snapshot is { Coverage: EnemyDiscoveryCoverage.ContactReadFailed,
            FleshCrab.HpCount: 0 }, "guarded contact exception preserves the existing fail-closed latch");
        registry.Visited.Clear();
        reading = Read(0, 3, 462, 30, 405);
        acquisition.Sample(12, 5, 10, true, ref registry);
        Check(registry.Visited.Count == 0 && acquisition.Snapshot is { Coverage: EnemyDiscoveryCoverage.ReadFailed,
            Crabling.HpCount: 0 }, "a later run cannot resume a faulted acquisition");
    }

    private static void ExpandedTypes()
    {
        Check(Enumerable.Range(-1, 46).Where(EnemyTypeCatalog.Allows).SequenceEqual(new[] { 0, 1, 2, 3 }) &&
            EnemyTypeCatalog.Label(4).Length == 0, "catalog admits only the four verified linked prefab identities");
        var acquisition = new EnemyCatalogAcquisition(3);
        var readings = new[]
        {
            Read(2, 1, 1500, 40, 405),
            Read(2, 2, 1800, 100, 420),
            Read(3, 3, 2100, 80, 405),
            Read(3, 4, 1000, 20, 100, CatalogReceiver.Other),
            Read(2, 5, 1000, 50, 100, CatalogReceiver.Unchecked),
            Read(16, 6, 1000, 50, 100),
            Read(43, 7, 1000, 50, 100),
            Read(3, 8, 1000, 50, 100) with { Archetype = 2 }
        };
        var registry = new UnifiedRegistry(readings.Length, slot => readings[slot]);
        acquisition.Sample(1, 1, 7, true, ref registry);
        Check(acquisition.Snapshot is
        {
            Tripod: { Label: "Tripod", HpCount: 2, EffectiveMaxHp: { Minimum: 1500, Maximum: 1800 },
                SourceContact: { Minimum: 405, Maximum: 420 } },
            Snipjaw: { Label: "Snipjaw", HpCount: 1, EffectiveMaxHp.Minimum: 2100 }
        }, "four rows use exact receiver, matching identity and independent range aggregation");

        readings[0] = Read(3, 1, 2300, 500, null) with { Identity = new EnemyIdentity(1, 22, 33, 44, 3) };
        readings[1] = new(EnemyReason.EnemyMissing);
        readings[2] = new(EnemyReason.EnemyMissing);
        acquisition.Sample(2, 1, 7, true, ref registry);
        Check(acquisition.Snapshot is
        {
            Tripod: { HpCount: 1, EffectiveMaxHp.Minimum: 1800 },
            Snipjaw: { HpCount: 2, ContactCount: 1, EffectiveMaxHp.Maximum: 2300 }
        }, "a replacement removes the prior type and does not inherit its contact amount");
        acquisition.Expire(4);
        Check(acquisition.Snapshot is { Tripod.HpCount: 0, Snipjaw: { HpCount: 1, ContactCount: 0 } },
            "unvisited samples expire independently at the deadline");
        acquisition.Boundary(4, 1, 8);
        Check(acquisition.Snapshot is { Tripod.HpCount: 0, Snipjaw.HpCount: 0 }, "scene boundary clears all types");

        using var samples = new StringWriter();
        using var history = new StringWriter();
        var diagnostics = new EnemyCatalogDiagnostics(string.Empty);
        diagnostics.Record(acquisition.Snapshot, 0, 0, false);
        diagnostics.WriteTo(samples, history, acquisition.Catalog);
        Check(samples.ToString().Contains("tripod_hp_min,tripod_hp_max") && samples.ToString().Contains("snipjaw_hp_min,snipjaw_hp_max") &&
            history.ToString().Contains("2,2,2,1,") && history.ToString().Contains("3,2,1,1,"),
            "catalog CSV covers expanded ranges and first witnesses after lifecycle clearing");
    }

    private static void RangesAndEligibility()
    {
        var catalog = new EnemyTypeCatalog(30);
        catalog.Begin(1, 1, 7);
        catalog.Observe(Read(0, 10, 100, 50, 7));
        catalog.Observe(Read(0, 20, 100, 25, 7));
        catalog.Observe(Read(1, 30, 233, 100, 13));
        catalog.Observe(Read(1, 40, 190, 80, 11));
        catalog.Observe(Read(4, 50, 1000, 900, 100));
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

    private struct UnifiedRegistry(int size, Func<int, EnemyDiscoveryReading> read) : IEnemyDiscoveryRegistry, IEnemyRegistry
    {
        internal int Size = size;
        internal bool ChangeDuringRead;
        internal List<int> Visited { get; } = [];
        public readonly int? Count => ChangeDuringRead && Visited.Count != 0 ? Size - 1 : Size;

        public readonly EnemyReading Read(int index, EnemyIdentity? selected)
            => throw new InvalidOperationException("The live catalog must not use target selection.");

        public readonly EnemyDiscoveryReading ReadDiscovery(int index, bool catalogOnly = false)
        {
            Check(catalogOnly, "live registry reads use the exact-class catalog path");
            Visited.Add(index);
            return read(index);
        }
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
