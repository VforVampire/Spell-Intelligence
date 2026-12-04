using SpellIntelligence;

internal static class SpellFoundationTests
{
    private static readonly RunIdentity Run = new(8, 19);
    private static readonly SpellOwnerKey Owner = new(11, 12, 13, 0, 91, 92, 93, 14, 94);

    internal static void RunTests()
    {
        RosterTransitions();
        RosterRejections();
        OptionalStats();
        MineStoredStats();
        BoundedDiagnostics();
        Console.WriteLine("PASS: spell roster identity, availability, transitions, optional stored stats and bounded evidence.");
    }

    private static void RosterTransitions()
    {
        var provider = new SpellRosterProvider();
        var source = new Roster([]);
        provider.Sample(1, 1, Run, Owner, ref source);
        Check(provider.Snapshot is { Status: SpellReadStatus.Available, Count: 0, Revision: 1 }, "empty roster is valid");
        source = new Roster([new(0, 1, 0), new(14, 2, 20)]);
        provider.Sample(2, 1, Run, Owner, ref source);
        Check(provider.Snapshot is { Count: 2, Revision: 2 } && provider.Rows[0] == new OwnedSpell(0, 1, 0) &&
            SpellRosterProvider.Label(0) == "Orb" && SpellRosterProvider.Label(14) == "Arrow",
            "valid zero type, no infusion and owner ID");
        source = new Roster([new(14, 3, 5), new(0, 1, 0)]);
        provider.Sample(3, 1, Run, Owner, ref source);
        Check(provider.Snapshot.Revision == 2 && provider.Rows[0].Level == 3 && provider.Rows[0].Element == 5,
            "order alone, level and infusion do not change ownership revision");
        source = new Roster([new(2, 1, 0)]);
        provider.Sample(4, 1, Run, Owner, ref source);
        Check(provider.Snapshot.Revision == 3, "replacement changes membership");
        provider.Sample(5, 1, Run, Owner with { Stats = 24 }, ref source);
        Check(provider.Snapshot.Revision == 4, "replacement stats identity changes revision");
        provider.Boundary(6, 1, new(9, 19));
        Check(provider.Snapshot.Status == SpellReadStatus.OwnerUnavailable && provider.Rows.IsEmpty, "scene clears between scheduled passes");
        provider.Sample(7, 2, Run, Owner, ref source);
        Check(provider.Snapshot.Revision == 5, "a later run starts a new observed revision");
        provider.Boundary(8, 3, null);
        Check(provider.Snapshot.Status == SpellReadStatus.NoRun && provider.Rows.IsEmpty, "run exit clears rows");
        provider.Sample(9, 4, Run, null, ref source);
        Check(provider.Snapshot.Status == SpellReadStatus.OwnerUnavailable && provider.Rows.IsEmpty, "unavailable owner has no rows");
    }

    private static void RosterRejections()
    {
        var provider = new SpellRosterProvider();
        var exactBound = new Roster(Enumerable.Range(0, 8).Select(i => new OwnedSpell(i, 1, 0)).ToArray());
        provider.Sample(1, 1, Run, Owner, ref exactBound);
        Check(provider.Snapshot.Count == 8 && exactBound.Reads == 8, "every slot read at most once");
        var oversized = new Roster(new OwnedSpell[9]);
        provider.Sample(2, 1, Run, Owner, ref oversized);
        Check(provider.Snapshot.Status == SpellReadStatus.Oversized && oversized.Reads == 0, "oversized roster rejected before indexing");
        foreach (var (rows, status) in new (OwnedSpell[], SpellReadStatus)[]
        {
            ([new(2, 1, 0), new(2, 2, 0)], SpellReadStatus.Duplicate),
            ([new(999, 1, 0)], SpellReadStatus.InvalidValue),
            ([new(14, 0, 0)], SpellReadStatus.InvalidValue),
            ([new(14, 1, -1)], SpellReadStatus.InvalidValue),
            ([new(14, 1, 21)], SpellReadStatus.InvalidValue)
        })
        {
            var source = new Roster(rows);
            provider.Sample(3, 1, Run, Owner, ref source);
            Check(provider.Snapshot.Status == status && provider.Rows.IsEmpty, "invalid roster fails closed");
        }
        var changed = new Roster([new(2, 1, 0)]) { ChangeAfterIndex = true };
        provider.Sample(4, 1, Run, Owner, ref changed);
        Check(provider.Snapshot.Status == SpellReadStatus.Changed && provider.Rows.IsEmpty, "post-index count change rejected");
        changed = new Roster([new(2, 1, 0)]) { OwnerChanged = true };
        provider.Sample(5, 1, Run, Owner, ref changed);
        Check(provider.Snapshot.Status == SpellReadStatus.Changed && provider.Rows.IsEmpty, "owner and roster recheck rejected");
        var throws = new Roster([new(2, 1, 0)]) { ThrowIndex = true };
        provider.Sample(6, 1, Run, Owner, ref throws);
        Check(provider.Faulted && provider.Snapshot.Status == SpellReadStatus.Faulted && provider.Rows.IsEmpty,
            "index exception latches only this provider");
        provider.Sample(7, 2, Run, Owner, ref exactBound);
        Check(provider.Snapshot.Status == SpellReadStatus.Faulted && exactBound.Reads == 8, "no reads after roster latch");
    }

    private static void OptionalStats()
    {
        var provider = new SpellRosterProvider();
        var roster = new Roster([new(14, 1, 0), new(2, 1, 0)]);
        provider.Sample(1, 1, Run, Owner, ref roster);
        var optional = new SpellStoredStats();
        var source = new Stats([new(0, 0, 0), new(3, 7, 1), new(3, 8, 1),
            new(12, float.NaN, 1), new(13, 150, 77), new(20, 2, 1), new(999, 2, 0)]);
        optional.Sample(provider.Rows, ref source);
        var observations = optional.Rows.ToArray();
        Check(optional.Type == 14 && source.Reads == 7 && observations.Contains(new(0, StoredStatStatus.Available, 0, 0)) &&
            observations.Contains(new(3, StoredStatStatus.Duplicate)) && observations.Contains(new(2, StoredStatStatus.Missing)) &&
            observations.Contains(new(20, StoredStatStatus.Unsupported)) && observations.Contains(new(12, StoredStatStatus.Invalid)) &&
            observations.Contains(new(13, StoredStatStatus.Invalid)), "stored zero, duplicates, missing, unsupported and invalid mode");
        optional.Sample(provider.Rows, ref source);
        Check(optional.Type == 2 && source.Lookups == 2 && optional.Rows.ToArray().Contains(new(20, StoredStatStatus.Available, 2, 1)),
            "alternating one representative per acquisition");
        var oversized = new Stats(new SpellStatDatum[33]);
        optional.Sample(provider.Rows, ref oversized);
        Check(optional.Status == SpellStatBatch.Oversized && oversized.Reads == 0 && optional.Rows.IsEmpty, "stat scan capped");
        var changed = new Stats([new(0, 1, 0)]) { Changed = true };
        optional.Sample(provider.Rows, ref changed);
        Check(optional.Status == SpellStatBatch.Changed && optional.Rows.IsEmpty, "optional stale data discarded");
        var fault = new Stats([new(0, 1, 0)]) { ThrowIndex = true };
        optional.Sample(provider.Rows, ref fault);
        Check(optional.Status == SpellStatBatch.Faulted && provider.Snapshot.Status == SpellReadStatus.Available &&
            provider.Rows.Length == 2 && optional.Rows.IsEmpty, "optional fault preserves accepted roster");
        optional.Sample(provider.Rows, ref source);
        Check(source.Lookups == 2, "optional fault is latched in isolation");
    }

    private static void MineStoredStats()
    {
        var stored = new SpellStoredStats();
        var reader = new Stats([new(0, 30, 0), new(2, 0.75f, 0), new(6, 1.25f, 2),
            new(12, 10, 1), new(13, 150, 1), new(4, 7, 0), new(20, 3, 1)]);
        OwnedSpell[] roster = [new(11, 6, 6), new(14, 1, 0), new(2, 2, 0)];
        foreach (int expected in new[] { 14, 2, 11, 14 })
        {
            stored.Sample(roster, ref reader);
            Check(stored.Type == expected && stored.Status == SpellStatBatch.Available, "three-family rotation");
        }
        stored.Sample([roster[0]], ref reader);
        var rows = stored.Rows.ToArray();
        Check(stored.Type == 11 && reader.Lookups == 5 &&
            rows.Contains(new(0, StoredStatStatus.Available, 30, 0)) &&
            rows.Contains(new(2, StoredStatStatus.Available, 0.75f, 0)) &&
            rows.Contains(new(6, StoredStatStatus.Available, 1.25f, 2)) &&
            rows.Contains(new(12, StoredStatStatus.Available, 10, 1)) &&
            rows.Contains(new(13, StoredStatStatus.Available, 150, 1)) &&
            rows.Contains(new(4, StoredStatStatus.Unsupported)) && rows.Contains(new(20, StoredStatStatus.Unsupported)),
            "Mine uses the applicable fields and preserves the actual stored base and mode");
        stored.Sample([new(19, 1, 0), new(43, 1, 0)], ref reader);
        Check(stored.Type is null && stored.Status == SpellStatBatch.NoRepresentative && stored.Rows.IsEmpty &&
            reader.Lookups == 5, "retired representative clears and unsupported spell performs no lookup");
        var maximum = new Stats(new SpellStatDatum[32]);
        stored.Sample([roster[0]], ref maximum);
        Check(stored.Status == SpellStatBatch.Available && maximum.Reads == 32, "Mine keeps the established stat-list cap");
    }

    private static void BoundedDiagnostics()
    {
        string root = "external";
        Check(SpellDiagnostics.Destination(root, _ => false) is null &&
            SpellDiagnostics.Destination(root, path => path.EndsWith(SpellDiagnostics.StoredMarker)) is null &&
            SpellDiagnostics.Destination(root, path => path.EndsWith(SpellDiagnostics.Marker)) == Path.Combine(root, "SI-T021"),
            "marker-free and optional-marker-only sessions cannot start the probe");
        var cadence = new SampleCadence(5);
        Check(cadence.TryTake(0) && !cadence.TryTake(4) && cadence.TryTake(5) &&
            cadence.TryTake(20) && cadence.Skipped == 2, "nominal cadence without catch-up");
        var diagnostics = new SpellDiagnostics("");
        var owned = new OwnedSpell[] { new(0, 1, 0) };
        var stat = new StoredSpellStat[] { new(0, StoredStatStatus.Available, 0, 0) };
        for (int i = 0; i <= SpellDiagnostics.SampleCapacity; i++)
            diagnostics.Record(new(new(i, 1, Run, Owner, 1, 1, SpellReadStatus.Available), true, false,
                null, 0, StageB: SpellStatBatch.Available, StoredType: 14), owned, stat);
        using var work = new StringWriter();
        using var roster = new StringWriter();
        using var stored = new StringWriter();
        diagnostics.WriteTo(work, roster, stored);
        Check(work.ToString().Contains("total=1025,overwritten=1") &&
            roster.ToString().Contains("first_populated,0,0,0,Orb,1,0") &&
            stored.ToString().Contains("first_stored,0,14,0,Available,0,0"), "first evidence survives overwrite");
    }

    private static void Check(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private struct Roster(OwnedSpell[] values) : ISpellRosterReader
    {
        internal int Reads;
        internal bool ThrowIndex, ChangeAfterIndex, OwnerChanged;
        public readonly int? Count => ChangeAfterIndex && Reads != 0 ? values.Length - 1 : values.Length;
        public int TypeAt(int index)
        {
            if (ThrowIndex)
                throw new InvalidOperationException();
            Reads++;
            return values[index].Type;
        }
        public readonly int Level(int type) => Array.Find(values, v => v.Type == type).Level;
        public readonly int Element(int type) => Array.Find(values, v => v.Type == type).Element;
        public readonly bool IsCurrent(SpellOwnerKey owner) => !OwnerChanged;
    }

    private struct Stats(SpellStatDatum[] values) : ISpellStatReader
    {
        internal int Reads, Lookups;
        internal bool ThrowIndex, Changed;
        public readonly int? StatCount => values.Length;
        public bool SelectStats(int type)
        {
            Lookups++;
            return true;
        }
        public SpellStatDatum StatAt(int index, int type)
        {
            if (ThrowIndex)
                throw new InvalidOperationException();
            Reads++;
            return values[index];
        }
        public readonly bool StatsStillCurrent(int type) => !Changed;
    }
}
