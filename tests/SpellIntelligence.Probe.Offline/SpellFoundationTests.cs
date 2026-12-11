using SpellIntelligence;

internal static class SpellFoundationTests
{
    private static readonly RunIdentity Run = new(8, 19);
    private static readonly SpellOwnerKey Owner = new(11, 12, 13, 0, 91, 92, 93, 14, 94);

    internal static void RunTests()
    {
        RosterTransitions();
        RosterRejections();
        GeneralizedStats();
        PrimitiveCalculation();
        PrimitiveSourceBoundaries();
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

    private static void GeneralizedStats()
    {
        var provider = new SpellRosterProvider();
        var roster = new Roster([new(26, 1, 0), new(5, 1, 0), new(0, 2, 0)]);
        provider.Sample(1, 1, Run, Owner, ref roster);
        var optional = new SpellStoredStats();
        var source = new Stats([new(14, 10, 1), new(6, 1.25f, 2), new(40, 0, 1), new(0, 2, 0), new(0, 5, 0),
            new(12, float.NaN, 1), new(13, 150, 99), new(21), new(99), new(99)]);
        foreach (int expected in new[] { 0, 5, 26, 0 })
        {
            optional.Sample(provider.Snapshot, provider.Rows, ref source);
            Check(optional.Type == expected && optional.Status == SpellStatBatch.Available &&
                source.LastType == expected && source.LastSlot == (expected == 0 ? 2 : expected == 5 ? 1 : 0),
                "rotation follows numeric IDs independent of roster order");
        }

        var rows = optional.Rows.ToArray();
        Check(rows.Contains(new(14, StoredStatStatus.Available, 10, 1)) &&
            rows.Contains(new(6, StoredStatStatus.Available, 1.25f, 2)) &&
            rows.Contains(new(40, StoredStatStatus.Available, 0, 1)) &&
            rows.Count(x => x == new StoredSpellStat(0, StoredStatStatus.Duplicate, DuplicateIdentifier: true)) == 2 &&
            rows.Contains(new(12, StoredStatStatus.Invalid)) && rows.Contains(new(13, StoredStatStatus.Invalid)) &&
            rows.Contains(new(21, StoredStatStatus.UnsupportedIdentifier)) &&
            rows.Count(x => x == new StoredSpellStat(99, StoredStatStatus.UnknownIdentifier, DuplicateIdentifier: true)) == 2 &&
            optional.MissingIdentifierMask is ulong mask && (mask & (1UL << 2)) != 0 &&
            (mask & ((1UL << 0) | (1UL << 12) | (1UL << 21))) == 0,
            "raw stored fields ignore mechanic inference; distinguish known absence, malformed values and duplicates");

        var changedRoster = new Roster([new(26, 2, 0), new(0, 2, 0), new(5, 1, 0)]);
        provider.Sample(2, 1, Run, Owner, ref changedRoster);
        optional.Sample(provider.Snapshot, provider.Rows, ref source);
        Check(optional.Type == 5 && source.LastSlot == 2, "reordering does not restart selection and rechecks the new native slot");

        var unreadable = new Stats([default, new(null, UnsupportedReceiver: true), new(2, 1, 0)]);
        optional.Sample(provider.Snapshot, provider.Rows, ref unreadable);
        Check(optional.Type == 26 && optional.MissingIdentifierMask is null &&
            optional.Rows[0].Status == StoredStatStatus.MissingEntry &&
            optional.Rows[1].Status == StoredStatStatus.UnsupportedReceiver,
            "absence is inconclusive when an entry cannot be read");
        var emptyList = new Stats([]);
        optional.Sample(provider.Snapshot, provider.Rows, ref emptyList);
        Check(optional.Status == SpellStatBatch.Available && optional.Visited == 0 && optional.Rows.IsEmpty &&
            optional.MissingIdentifierMask == SpellStoredStats.KnownIdentifierMask, "verified empty stat list");

        provider.Boundary(3, 2, null);
        optional.Sample(provider.Snapshot, provider.Rows, ref source);
        Check(optional.Type is null && optional.Rows.IsEmpty && optional.MissingIdentifierMask is null &&
            optional.Status == SpellStatBatch.PrerequisiteUnavailable, "run exit invalidates retained observation");
        var maximum = new Stats(Enumerable.Range(0, 32).Select(i => new SpellStatDatum(i, 1, 0)).ToArray());
        provider.Sample(4, 3, Run, Owner, ref changedRoster);
        optional.Sample(provider.Snapshot, provider.Rows, ref maximum);
        Check(optional.Type == 0 && optional.Visited == 32 && maximum.Reads == 32 && optional.Rows.Length == 32,
            "new run resets rotation and observes exactly 32 slots");
        var oversized = new Stats(new SpellStatDatum[33]);
        optional.Sample(provider.Snapshot, provider.Rows, ref oversized);
        Check(optional.Status == SpellStatBatch.Oversized && oversized.Reads == 0 && optional.Rows.IsEmpty, "list cap");
        var changed = new Stats([new(0, 1, 0)]) { Changed = true };
        optional.Sample(provider.Snapshot, provider.Rows, ref changed);
        Check(optional.Status == SpellStatBatch.Changed && optional.Rows.IsEmpty && optional.Visited == 1, "guard rejects stale batch");
        changed = new Stats([new(0, 1, 0), new(2, 2, 0)]) { CountChanges = true };
        optional.Sample(provider.Snapshot, provider.Rows, ref changed);
        Check(optional.Status == SpellStatBatch.Changed && optional.Rows.IsEmpty && optional.Visited == 1, "list changed mid-read");
        var fault = new Stats([new(0, 1, 0)]) { ThrowIndex = true };
        optional.Sample(provider.Snapshot, provider.Rows, ref fault);
        Check(optional.Status == SpellStatBatch.Faulted && provider.Snapshot.Status == SpellReadStatus.Available &&
            provider.Rows.Length == 3 && optional.Rows.IsEmpty, "Stage B faults leave Stage A intact");
        optional.Clear();
        optional.Sample(provider.Snapshot, provider.Rows, ref fault);
        Check(fault.Lookups == 1, "Stage B fault survives lifecycle clearing");

        var all = new SpellStoredStats();
        var available = new Stats([new(0, 1, 0)]);
        for (int type = 0; type < 27; type++)
        {
            var single = new Roster([new(type, 1, 0)]);
            provider.Sample(5 + type, 3, Run, Owner, ref single);
            all.Sample(provider.Snapshot, provider.Rows, ref available);
            Check(all.Type == type && all.Rows[0].Status == StoredStatStatus.Available, "generalized known ownership");
        }
        roster = new Roster([]);
        provider.Sample(40, 3, Run, Owner, ref roster);
        all.Sample(provider.Snapshot, provider.Rows, ref available);
        Check(all.Status == SpellStatBatch.NoRepresentative && available.Lookups == 27, "empty roster performs no lookup");

        var rotating = new SpellStoredStats();
        var counted = new Stats([new(0, 1, 0)]);
        var four = new Roster([new(0, 1, 0), new(2, 1, 0), new(5, 1, 0), new(17, 1, 0)]);
        uint targets = (1u << 5) | (1u << 17);
        int[] sequence = [5, 0, 17, 2, 5, 5, 17, 17];
        for (int i = 0; i < sequence.Length; i++)
        {
            provider.Sample(50 + i, 3, Run, Owner, ref four);
            rotating.Sample(provider.Snapshot, provider.Rows, ref counted, targets);
            Check(rotating.Type == sequence[i] && counted.Lookups == i + 1, "one lookup with fair target and ordinary rotation");
        }
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted, 1u << 17);
        Check(rotating.Type == 17, "updated offer set can prioritize a different owned target");
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted, 1u << 5);
        Check(rotating.Type == 0, "offer changes cannot steal the reserved ordinary sample");
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted, 1u << 26);
        Check(rotating.Type == 2, "unowned target cannot select a receiver");
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
        Check(rotating.Type == 5, "closed offers resume the preserved ordinary cursor");
        rotating.Clear();
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
        Check(rotating.Type == 0, "clear resets both rotation cursors");

        counted.Damage = 175;
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
        Check(rotating.RecordedDamage == 175, "validated current receiver exposes the recorded total");
        counted.Changed = true;
        int before = counted.DamageReads;
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
        Check(rotating.RecordedDamage is null && counted.DamageReads == before, "changed receiver is never read");
        counted.Changed = false;
        foreach (float bad in new[] { -1f, float.NaN, float.PositiveInfinity })
        {
            counted.Damage = bad;
            rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
            Check(rotating.RecordedDamage is null && rotating.Status == SpellStatBatch.Available,
                "invalid counter leaves stored stats available");
        }
        counted.Damage = 0;
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
        Check(rotating.RecordedDamage == 0, "zero is an observed counter");
        counted.ThrowDamage = true;
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
        Check(rotating.RecordedDamage is null && rotating.Status == SpellStatBatch.Available, "fault isolates counter");
        before = counted.DamageReads;
        rotating.Clear();
        rotating.Sample(provider.Snapshot, provider.Rows, ref counted);
        Check(rotating.RecordedDamage is null && counted.DamageReads == before, "counter fault survives clear");
    }

    private static void PrimitiveCalculation()
    {
        const int id = 0;
        const PrimitiveModifierKind ordinary = PrimitiveModifierKind.Static;
        const PrimitiveModifierKind replace = PrimitiveModifierKind.Override;
        var absent = new PrimitiveStatSource(true, null, []);
        var characterFlat = new PrimitiveStatSource(true, new(900, 1), [new(id, ordinary, 10)]);
        Check(PrimitiveSpellCalculation.TryCalculate(true, id, absent, absent, out float value) && value == 0 &&
            PrimitiveSpellCalculation.TryCalculate(true, id, absent, characterFlat, out value) && value == 910 &&
            !PrimitiveSpellCalculation.TryCalculate(false, id, absent, absent, out _), "missing field and dictionary-key cases");
        var percent = new PrimitiveStatSource(true, new(20, 0), [new(id, PrimitiveModifierKind.MagicCircleBuff, 15)]);
        Check(PrimitiveSpellCalculation.TryCalculate(true, id, percent, characterFlat, out value) && value == 25,
            "spell base and mode win while the character modifier is appended");
        var logarithmic = new PrimitiveStatSource(true, new(2, 2), [new(id, ordinary, 100)]);
        Check(PrimitiveSpellCalculation.TryCalculate(true, id, logarithmic, absent, out value) &&
            MathF.Abs(value - 2.9719887f) < 0.000002f, "verified power mode");
        var overrideSpell = new PrimitiveStatSource(true, new(90, 0), [new(id, ordinary, 100), new(id, replace, 8), new(id, replace, 9)]);
        var overrideCharacter = new PrimitiveStatSource(true, new(110, 1), [new(id, replace, 6)]);
        Check(PrimitiveSpellCalculation.TryCalculate(true, id, overrideSpell, overrideCharacter, out value) && value == 8,
            "first spell override bypasses arithmetic and later overrides");
        Check(PrimitiveSpellCalculation.TryCalculate(true, id, percent, overrideCharacter, out value) && value == 6,
            "character override wins when there is no spell override");
        var doubleSum = new PrimitiveStatSource(true, new(0, 1), [new(id, ordinary, 16777216), new(id, ordinary, 1),
            new(id, ordinary, -16777216)]);
        Check(PrimitiveSpellCalculation.TryCalculate(true, id, doubleSum, absent, out value) && value == 1,
            "Single inputs accumulate in Double before narrowing");
        var large = new PrimitiveStatSource(true, new(0, 1), [new(id, ordinary, 1e30f), new(id, ordinary, 1)]);
        var cancel = new PrimitiveStatSource(true, new(500, 1), [new(id, ordinary, -1e30f)]);
        Check(PrimitiveSpellCalculation.TryCalculate(true, id, large, cancel, out value) && value == 0,
            "append character values to the ordered sequence rather than rearranging terms");

        var unknown = new PrimitiveStatSource(true, new(1, 0), [new(id, PrimitiveModifierKind.Unknown, 7)]);
        var missingInputs = new PrimitiveStatSource(false, null, []);
        var wrongStat = new PrimitiveStatSource(true, new(1, 0), [new(2, ordinary, 7)]);
        var invalid = new PrimitiveStatSource(true, new(1, 2), [new(id, ordinary, -150)]);
        var unsupportedMode = new PrimitiveStatSource(true, new(1, 4), []);
        var oversized = new PrimitiveStatSource(true, new(1, 0), new PrimitiveModifier[33]);
        Check(!PrimitiveSpellCalculation.TryCalculate(true, id, overrideSpell, unknown, out _) &&
            !PrimitiveSpellCalculation.TryCalculate(true, id, overrideSpell, missingInputs, out _) &&
            !PrimitiveSpellCalculation.TryCalculate(true, id, wrongStat, absent, out _) &&
            !PrimitiveSpellCalculation.TryCalculate(true, id, invalid, absent, out _) &&
            !PrimitiveSpellCalculation.TryCalculate(true, id, unsupportedMode, absent, out _) &&
            !PrimitiveSpellCalculation.TryCalculate(true, id, oversized, absent, out _),
            "incomplete, unresolved, out-of-domain and oversized input fail closed");
    }

    private static void PrimitiveSourceBoundaries()
    {
        const int damage = 0;
        var flat = new PrimitiveBaseStat(10, 1);
        var empty = new PrimitiveStatSource(true, flat, []);
        var unavailable = new PrimitiveStatSource(false, flat, []);
        var absent = new PrimitiveStatSource(true, null, []);
        Check(PrimitiveSpellCalculation.TryCalculate(true, damage, empty, absent, out float result) && result == 10 &&
            !PrimitiveSpellCalculation.TryCalculate(true, damage, unavailable, absent, out _),
            "a confirmed empty list supplies its base while an unreadable list supplies no result");

        var spell = new PrimitiveModifier[32];
        var character = new PrimitiveModifier[32];
        Array.Fill(spell, new(damage, PrimitiveModifierKind.Static, 1));
        Array.Fill(character, new(damage, PrimitiveModifierKind.MagicCircleBuff, 2));
        Check(PrimitiveSpellCalculation.TryCalculate(true, damage, new(true, flat, spell), new(true, flat, character),
            out result) && result == 106, "both sources accept their full limits without deduplicating equal scalars");

        spell[^1] = new(damage, PrimitiveModifierKind.Override, 8);
        character[0] = new(damage, PrimitiveModifierKind.Override, 6);
        Check(PrimitiveSpellCalculation.TryCalculate(true, damage, new(true, flat, spell), new(true, flat, character),
            out result) && result == 8, "the last spell modifier precedes the first character modifier");
        character[^1] = new(damage, PrimitiveModifierKind.Static, float.PositiveInfinity);
        Check(!PrimitiveSpellCalculation.TryCalculate(true, damage, new(true, flat, spell), new(true, flat, character),
            out _), "a late non-finite value invalidates an otherwise resolved override");
        Check(!PrimitiveSpellCalculation.TryCalculate(true, damage, new(true, null, spell), absent, out _),
            "a missing stat cannot supply an orphaned modifier sequence");
        Check(!PrimitiveSpellCalculation.TryCalculate(true, damage, empty, new(true, flat, new PrimitiveModifier[33]),
            out _), "the character source also rejects a list above the per-source limit");
    }

    private static void BoundedDiagnostics()
    {
        string root = "external";
        Check(SpellDiagnostics.Destination(root, _ => false) is null &&
            SpellDiagnostics.Destination(root, path => path.EndsWith(SpellDiagnostics.StoredMarker)) is null &&
            SpellDiagnostics.Destination(root, path => path.EndsWith(SpellDiagnostics.Marker)) == Path.Combine(root, "SI-T032"),
            "marker-free and optional-marker-only sessions cannot start the probe");
        var cadence = new SampleCadence(5);
        Check(cadence.TryTake(0) && !cadence.TryTake(4) && cadence.TryTake(5) &&
            cadence.TryTake(20) && cadence.Skipped == 2, "nominal cadence without catch-up");
        var diagnostics = new SpellDiagnostics("", true);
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
            stored.ToString().Contains("first_stored,0,14,0,0,Available,0,0,False"), "first evidence survives overwrite");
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
        internal int Reads, Lookups, LastType, LastSlot;
        internal bool ThrowIndex, Changed, CountChanges, ThrowDamage;
        internal float? Damage;
        internal int DamageReads;
        public float? ReadRecordedDamage()
        {
            DamageReads++;
            if (ThrowDamage)
                throw new InvalidOperationException();
            return Damage;
        }
        public readonly int? StatCount => CountChanges && Reads != 0 ? values.Length - 1 : values.Length;
        public bool SelectStats(int type)
        {
            Lookups++;
            LastType = type;
            return true;
        }
        public SpellStatDatum StatAt(int index)
        {
            if (ThrowIndex)
                throw new InvalidOperationException();
            Reads++;
            return values[index];
        }
        public bool StatsStillCurrent(SpellRosterSnapshot roster, int slot, int type)
        {
            LastSlot = slot;
            return !Changed && roster.Count > slot && type == LastType;
        }
    }
}
