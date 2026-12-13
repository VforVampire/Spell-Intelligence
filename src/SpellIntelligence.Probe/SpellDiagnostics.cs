using System.Diagnostics;

namespace SpellIntelligence;

internal readonly record struct SpellWork(SpellRosterSnapshot Snapshot, bool Sampled, bool SharedOwner,
    long? Interval, long Skipped, long StageATicks = 0, long StageABytes = 0, long StageBTicks = 0,
    long StageBBytes = 0, long TotalTicks = 0, long TotalBytes = 0, SpellStatBatch StageB = SpellStatBatch.Disabled,
    int? StoredType = null, long SharedOwnerTicks = 0, long SharedOwnerBytes = 0, int StageBVisits = 0,
    ulong? MissingStoredIdentifierMask = null, long PresentationTicks = 0, long PresentationBytes = 0,
    long UpgradeTicks = 0, long UpgradeBytes = 0, int UpgradeOffers = 0, bool UpgradeFaulted = false,
    long? OfferReadTicks = null, long? OfferReadBytes = null, long? RawOfferTicks = null, long? RawOfferBytes = null,
    long? ProjectionTicks = null, long? ProjectionBytes = null, bool? ProjectionRefreshed = null,
    OfferProjectionState? ProjectionState = null, DefenseProjectionStatus? DefenseStatus = null,
    SpellProjectionStatus? SpellStatus = null, float? RecordedDamage = null, double? RecordedDamageDelta = null);

internal sealed class SpellDiagnostics
{
    internal const string Marker = "si-t021-spell-roster-diagnostics";
    internal const string StoredMarker = "si-t021-spell-stored-stats";
    internal const int SampleCapacity = 1024;
    private readonly string directory;
    private readonly DateTime utc = DateTime.UtcNow;
    private readonly long origin = Stopwatch.GetTimestamp();
    private readonly TimingHistogram charged = new(), offerCharged = new(), ordinaryCharged = new(), offerWork = new();
    private readonly DiagnosticBuffer<SpellWork> work = new(SampleCapacity);
    private readonly DiagnosticBuffer<OwnedRow> owned = new(SampleCapacity * SpellRosterProvider.Limit);
    private readonly DiagnosticBuffer<StatRow> stats;
    private readonly OwnedSpell[] firstOwned = new OwnedSpell[SpellRosterProvider.Limit];
    private readonly StoredSpellStat[] firstStats;
    private SpellWork? firstActive, firstValid, firstPopulated, firstStored;
    private int firstStatCount;
    private long publicationTicks, publicationBytes;

    internal SpellDiagnostics(string directory, bool readStored)
    {
        this.directory = directory;
        stats = new(readStored ? SampleCapacity * SpellStoredStats.Limit : 0);
        firstStats = readStored ? new StoredSpellStat[SpellStoredStats.Limit] : Array.Empty<StoredSpellStat>();
    }

    internal static string? Destination(string root, Func<string, bool> exists) =>
        exists(Path.Combine(root, Marker)) ? Path.Combine(root, "SI-T032") : null;

    internal void Record(in SpellWork value, ReadOnlySpan<OwnedSpell> rosterRows, ReadOnlySpan<StoredSpellStat> statRows)
    {
        long begin = Stopwatch.GetTimestamp(), bytes = GC.GetAllocatedBytesForCurrentThread();
        work.Add(value);
        SpellRosterSnapshot snapshot = value.Snapshot;
        if (value.Sampled && snapshot.SceneRun.HasValue)
        {
            bool steady = firstActive.HasValue;
            firstActive ??= value;
            long ticks = value.TotalTicks + value.SharedOwnerTicks;
            long bytesUsed = value.TotalBytes + value.SharedOwnerBytes;
            charged.Record(snapshot.Tick, ticks, bytesUsed, steady);
            bool hasOffers = value.UpgradeOffers > 0;
            (hasOffers ? offerCharged : ordinaryCharged).Record(snapshot.Tick, ticks, bytesUsed, steady);
            if (hasOffers)
                offerWork.Record(snapshot.Tick, value.UpgradeTicks, value.UpgradeBytes, steady);
        }
        if (snapshot.Status == SpellReadStatus.Available)
            firstValid ??= value;
        if (!firstPopulated.HasValue && rosterRows.Length != 0)
        {
            firstPopulated = value;
            rosterRows.CopyTo(firstOwned);
        }
        for (int i = 0; i < rosterRows.Length; i++)
            owned.Add(new(snapshot.Tick, i, rosterRows[i]));
        for (int i = 0; i < statRows.Length; i++)
        {
            ref readonly StoredSpellStat row = ref statRows[i];
            if (!firstStored.HasValue && row.Status == StoredStatStatus.Available)
            {
                firstStored = value;
                firstStatCount = statRows.Length;
                statRows.CopyTo(firstStats);
            }
            stats.Add(new(snapshot.Tick, value.StoredType!.Value, i, row));
        }
        publicationTicks += Stopwatch.GetTimestamp() - begin;
        publicationBytes += GC.GetAllocatedBytesForCurrentThread() - bytes;
    }

    internal void Export(ArmorTransitionObservation? armorTransitions)
    {
        string stem = $"si-t042-spell-{utc:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}";
        using var samples = Open(stem + "-work.csv");
        using var roster = Open(stem + "-roster.csv");
        using var stored = Open(stem + "-stored.csv");
        WriteTo(samples, roster, stored);
        using var summary = Open(stem + "-timing-full.csv");
        summary.WriteLine(FormattableString.Invariant($"# ticks_per_second={Stopwatch.Frequency},overflow_bin=1001"));
        summary.WriteLine("cohort,upper_microseconds,count");
        charged.Write(summary, "charged_all");
        ordinaryCharged.Write(summary, "charged_zero_offer");
        offerCharged.Write(summary, "charged_positive_offer");
        offerWork.Write(summary, "upgrade_positive_offer");
        if (armorTransitions is not null)
        {
            using var armor = Open(stem + "-armor-transitions.csv");
            armorTransitions.WriteTo(armor);
        }
    }

    internal void WriteTo(TextWriter samples, TextWriter roster, TextWriter stored)
    {
        Header(samples, work);
        Header(roster, owned);
        Header(stored, stats);
        samples.WriteLine(FormattableString.Invariant($"# publication_ticks={publicationTicks},publication_bytes={publicationBytes}"));
        samples.WriteLine("record,tick,run,scene,run_instance,status,identity,actor,health,owner,identity_net,actor_net,health_net,stats,stats_net,count,revision,sampled,shared_owner,interval_ticks,skipped,stage_a_ticks,stage_a_bytes,stage_b,stored_type,stage_b_ticks,stage_b_bytes,total_ticks,total_bytes,shared_owner_ticks,shared_owner_bytes,charged_total_ticks,charged_total_bytes,stored_visits,missing_stored_identifier_mask,spell_presentation_ticks,spell_presentation_bytes,upgrade_ticks,upgrade_bytes,upgrade_offers,upgrade_faulted,offer_read_ticks,offer_read_bytes,raw_offer_ticks,raw_offer_bytes,projection_ticks,projection_bytes,projection_refreshed,projection_state,defense_projection_status,spell_projection_status,recorded_damage,recorded_damage_delta");
        roster.WriteLine("record,tick,index,type,label,level,infusion");
        stored.WriteLine("record,tick,type,slot,stat,availability,stored_base,calculation_mode,duplicate_identifier");
        WriteWork(samples, "first_active", firstActive);
        WriteWork(samples, "first_valid", firstValid);
        WriteWork(samples, "first_populated", firstPopulated);
        WriteWork(samples, "first_stored", firstStored);
        if (firstPopulated is SpellWork a)
            for (int i = 0; i < a.Snapshot.Count; i++)
                WriteOwned(roster, "first_populated", new(a.Snapshot.Tick, i, firstOwned[i]));
        if (firstStored is SpellWork b)
            for (int i = 0; i < firstStatCount; i++)
                WriteStat(stored, "first_stored", new(b.Snapshot.Tick, b.StoredType!.Value, i, firstStats[i]));
        for (int i = 0; i < work.Count; i++)
            WriteWork(samples, "sample", work.GetRetained(i));
        for (int i = 0; i < owned.Count; i++)
            WriteOwned(roster, "sample", owned.GetRetained(i));
        for (int i = 0; i < stats.Count; i++)
            WriteStat(stored, "sample", stats.GetRetained(i));
    }

    private void Header<T>(TextWriter writer, DiagnosticBuffer<T> buffer) => writer.WriteLine(FormattableString.Invariant(
        $"# ticks_per_second={Stopwatch.Frequency},utc_origin={utc:O},origin_tick={origin},total={buffer.Total},overwritten={buffer.Overwritten}"));

    private StreamWriter Open(string file) => new(new FileStream(Path.Combine(directory, file), FileMode.CreateNew));

    private static void WriteWork(TextWriter writer, string kind, SpellWork? value)
    {
        if (value is not SpellWork w)
            return;
        SpellRosterSnapshot s = w.Snapshot;
        SpellOwnerKey? o = s.Owner;
        writer.WriteLine(FormattableString.Invariant(
            $"{kind},{s.Tick},{s.Run},{s.SceneRun?.Scene},{s.SceneRun?.Instance},{s.Status},{o?.Identity},{o?.Actor},{o?.Health},{o?.Owner},{o?.IdentityNetwork},{o?.ActorNetwork},{o?.HealthNetwork},{o?.Stats},{o?.StatsNetwork},{s.Count},{s.Revision},{w.Sampled},{w.SharedOwner},{w.Interval},{w.Skipped},{w.StageATicks},{w.StageABytes},{w.StageB},{w.StoredType},{w.StageBTicks},{w.StageBBytes},{w.TotalTicks},{w.TotalBytes},{w.SharedOwnerTicks},{w.SharedOwnerBytes},{w.TotalTicks + w.SharedOwnerTicks},{w.TotalBytes + w.SharedOwnerBytes},{w.StageBVisits},{w.MissingStoredIdentifierMask},{w.PresentationTicks},{w.PresentationBytes},{w.UpgradeTicks},{w.UpgradeBytes},{w.UpgradeOffers},{w.UpgradeFaulted},{w.OfferReadTicks},{w.OfferReadBytes},{w.RawOfferTicks},{w.RawOfferBytes},{w.ProjectionTicks},{w.ProjectionBytes},{w.ProjectionRefreshed},{w.ProjectionState},{w.DefenseStatus},\"{w.SpellStatus}\",{w.RecordedDamage},{w.RecordedDamageDelta}"));
    }

    private static void WriteOwned(TextWriter writer, string kind, in OwnedRow row) => writer.WriteLine(FormattableString.Invariant(
        $"{kind},{row.Tick},{row.Index},{row.Value.Type},{SpellRosterProvider.Label(row.Value.Type)},{row.Value.Level},{row.Value.Element}"));

    private static void WriteStat(TextWriter writer, string kind, in StatRow row) => writer.WriteLine(FormattableString.Invariant(
        $"{kind},{row.Tick},{row.Type},{row.Slot},{row.Value.Id},{row.Value.Status},{row.Value.Base:R},{row.Value.Mode},{row.Value.DuplicateIdentifier}"));

    private readonly record struct OwnedRow(long Tick, int Index, OwnedSpell Value);
    private readonly record struct StatRow(long Tick, int Type, int Slot, StoredSpellStat Value);
}
