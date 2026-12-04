using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal sealed class EnemyFamilyDiagnostics
{
    internal const string Marker = "si-t019-r01-enemy-family-diagnostics";
    internal const int VisitsPerType = 64;
    private const int TypeCount = 4;
    internal const int IdentifierCount = 44;
    private readonly Encounter[] encounters = new Encounter[IdentifierCount + 1];
    private readonly Receipt[] staged = new Receipt[EnemyCatalogAcquisition.VisitLimit];
    private int stagedCount, currentReceipt = -1;
    private readonly Evidence[] types = { new(), new(), new(), new() };
    private readonly DiagnosticBuffer<Work> work = new(1024);
    private readonly string directory;
    private readonly long origin = Stopwatch.GetTimestamp();
    private readonly DateTime utc = DateTime.UtcNow;
    internal bool PublicationFailed { get; private set; }
    internal long GuardTicks { get; private set; }
    internal long GuardBytes { get; private set; }
    internal int GuardReads { get; private set; }

    internal EnemyFamilyDiagnostics(string directory) => this.directory = directory;
    internal static bool Candidate(int id) => id is 2 or 3;
    internal static string? Destination(string root, Func<string, bool> exists)
        => exists(Path.Combine(root, Marker)) ? Path.Combine(root, "SI-T019-R01") : null;

    internal bool MayRead(int id) => Candidate(id) && !PublicationFailed && !types[id].ReadFault;
    internal void Latch(int id) => types[id].ReadFault = true;
    internal void ResetWork()
        => (GuardTicks, GuardBytes, GuardReads, stagedCount, currentReceipt) = (0, 0, 0, 0, -1);

    internal void CaptureEncounter(int id)
    {
        currentReceipt = -1;
        if (PublicationFailed || stagedCount == staged.Length)
            return;
        currentReceipt = stagedCount++;
        staged[currentReceipt] = new((uint)id < IdentifierCount ? id : IdentifierCount, false, false);
    }

    internal void AddWork(long ticks, long bytes, bool rejected)
    {
        GuardTicks += ticks;
        GuardBytes += bytes;
        GuardReads++;
        if (currentReceipt >= 0)
            staged[currentReceipt] = staged[currentReceipt] with { Attempted = true, Rejected = rejected };
    }

    internal void Record(EnemyCatalogSnapshot snapshot, ReadOnlySpan<EnemyDiscoveryReading> readings,
        long augmentedTicks, long augmentedBytes)
    {
        if (PublicationFailed)
            return;
        long start = Stopwatch.GetTimestamp(), allocated = GC.GetAllocatedBytesForCurrentThread();
        try
        {
            for (int i = 0; i < stagedCount; i++)
            {
                ref readonly Receipt receipt = ref staged[i];
                ref Encounter count = ref encounters[receipt.Bucket];
                if (count.Visits == 0)
                    count.First = snapshot.Tick;
                if (count.Visits == 0 || count.Last != snapshot.Tick)
                    count.Acquisitions++;
                count.Visits++;
                count.Last = snapshot.Tick;
                if (receipt.Attempted)
                    count.Attempted++;
                if (receipt.Rejected)
                    count.Rejected++;
            }
            foreach (ref readonly EnemyDiscoveryReading reading in readings)
            {
                if (reading.Archetype is not int id || id < 0 || id >= TypeCount)
                    continue;
                Evidence type = types[id];
                var visit = new Visit(snapshot.Tick, snapshot.Run, snapshot.Scene, reading);
                type.Retained.Add(visit);
                type.Reasons[(int)reading.Reason]++;
                if (reading.ContactState == EnemyContactState.Faulted)
                    type.ContactFaults++;
                if (reading.EligibleHp && reading.Receiver == CatalogReceiver.Exact)
                {
                    type.Eligible++;
                    if (reading.ContactState == EnemyContactState.Available)
                        type.Contact++;
                    type.First ??= visit;
                }
            }
            work.Add(new(snapshot.Tick, snapshot.Run, snapshot.Scene, snapshot.SupplementalVisits, snapshot.Coverage,
                GuardReads, GuardTicks, GuardBytes, augmentedTicks, augmentedBytes,
                Stopwatch.GetTimestamp() - start, GC.GetAllocatedBytesForCurrentThread() - allocated));
        }
        catch (Exception)
        {
            PublicationFailed = true;
        }
    }

    internal void Export()
    {
        string stem = $"si-t019-r01-family-{utc:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}";
        using var timing = Open(stem + "-work.csv");
        using var summary = Open(stem + "-summary.csv");
        using var visits = Open(stem + "-visits.csv");
        using var identifiers = Open(stem + "-encounters.csv");
        WriteTo(timing, summary, visits);
        WriteEncounters(identifiers);
    }

    internal void WriteEncounters(TextWriter writer)
    {
        writer.WriteLine("archetype,diagnostic_candidate,encounters,acquisitions,first_tick,last_tick,guard_attempted,guard_rejected,stable_eligible_hp,stable_optional_contact");
        for (int id = 0; id < encounters.Length; id++)
        {
            ref readonly Encounter e = ref encounters[id];
            string label = id == IdentifierCount ? "unknown" : id.ToString(CultureInfo.InvariantCulture);
            Evidence? evidence = id < TypeCount ? types[id] : null;
            writer.WriteLine(FormattableString.Invariant(
                $"{label},{Candidate(id)},{e.Visits},{e.Acquisitions},{e.First},{e.Last},{e.Attempted},{e.Rejected},{evidence?.Eligible ?? 0},{evidence?.Contact ?? 0}"));
        }
    }

    internal void WriteTo(TextWriter timing, TextWriter summary, TextWriter visits)
    {
        timing.WriteLine(FormattableString.Invariant(
            $"# ticks_per_second={Stopwatch.Frequency},origin_tick={origin},utc_origin={utc:O},total={work.Total},overwritten={work.Overwritten},publication_failed={PublicationFailed}"));
        timing.WriteLine("tick,run,scene,slots,coverage,guard_reads,guard_ticks,guard_bytes,augmented_ticks,augmented_bytes,publication_ticks,publication_bytes");
        for (int i = 0; i < work.Count; i++)
        {
            Work w = work.GetRetained(i);
            timing.WriteLine(FormattableString.Invariant(
                $"{w.Tick},{w.Run},{w.Scene},{w.Slots},{w.Coverage},{w.Reads},{w.GuardTicks},{w.GuardBytes},{w.Ticks},{w.Bytes},{w.PublishTicks},{w.PublishBytes}"));
        }
        summary.WriteLine("archetype,visits,eligible,contact_available,contact_faults,overwritten,guard_latched,reason,reason_count");
        visits.WriteLine("archetype,record,tick,run,scene,enemy,hitbox,health,network,receiver,gate,reason,current_hp,max_hp,source_contact,contact_state");
        for (int id = 0; id < TypeCount; id++)
        {
            Evidence e = types[id];
            for (int reason = 0; reason < e.Reasons.Length; reason++)
                summary.WriteLine(FormattableString.Invariant(
                    $"{id},{e.Retained.Total},{e.Eligible},{e.Contact},{e.ContactFaults},{e.Retained.Overwritten},{e.ReadFault},{(EnemyReason)reason},{e.Reasons[reason]}"));
            if (e.First is Visit first)
                WriteVisit(visits, id, "first_eligible", first);
            for (int i = 0; i < e.Retained.Count; i++)
                WriteVisit(visits, id, "recent", e.Retained.GetRetained(i));
        }
    }

    private StreamWriter Open(string name) => new(new FileStream(Path.Combine(directory, name), FileMode.CreateNew));
    private static void WriteVisit(TextWriter writer, int id, string kind, in Visit visit)
    {
        EnemyDiscoveryReading r = visit.Reading;
        writer.WriteLine(FormattableString.Invariant(
            $"{id},{kind},{visit.Tick},{visit.Run},{visit.Scene},{r.Identity?.Enemy},{r.Identity?.Hitbox},{r.Identity?.Health},{r.Identity?.Network},{r.Receiver},{r.Gate},{r.Reason},{r.Current:R},{r.Maximum:R},{r.Contact:R},{r.ContactState}"));
    }

    private sealed class Evidence
    {
        internal readonly DiagnosticBuffer<Visit> Retained = new(VisitsPerType);
        internal readonly long[] Reasons = new long[(int)EnemyReason.ZeroCurrentHp + 1];
        internal Visit? First;
        internal long Eligible, Contact, ContactFaults;
        internal bool ReadFault;
    }

    private readonly record struct Visit(long Tick, long Run, int? Scene, EnemyDiscoveryReading Reading);
    private readonly record struct Receipt(int Bucket, bool Attempted, bool Rejected);
    private struct Encounter
    {
        internal long Visits, Acquisitions, Attempted, Rejected;
        internal long? First, Last;
    }
    private readonly record struct Work(long Tick, long Run, int? Scene, int Slots, EnemyDiscoveryCoverage Coverage,
        int Reads, long GuardTicks, long GuardBytes, long Ticks, long Bytes, long PublishTicks, long PublishBytes);
}
