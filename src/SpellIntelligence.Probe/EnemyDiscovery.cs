using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal enum EnemyGate
{
    NotRead, EnemyObject, Archetype, EnemyScene, EnemySpawn, EnemyOwner, Hitbox, LinkedHealth,
    HealthCast, ExactHealthClass, LinkedScene, LinkedSpawn, LinkedOwner, Network, Identity, BossFlag, ReceiverValidated
}

internal enum EnemyContactState { NotRead, Available, Missing, Invalid, Faulted }
internal enum EnemyDiscoveryCoverage
{
    NoRun, InvalidScene, RegistryUnavailable, RegistryChanged, TargetFault, TargetBudgetExhausted,
    NoUnvisitedSlots, Scanned, ReadFailed, ContactReadFailed, CatalogClassReadFailed,
    BoundedPartial, StableCountPass
}

internal readonly record struct EnemyDiscoveryReading(EnemyReason Reason, EnemyGate Gate = EnemyGate.NotRead,
    int? Archetype = null, EnemyIdentity? Identity = null, float? Current = null, float? Maximum = null,
    float? Contact = null, EnemyContactState ContactState = EnemyContactState.NotRead,
    CatalogReceiver Receiver = CatalogReceiver.Unchecked)
{
    internal bool EligibleHp => Reason == EnemyReason.None && Gate == EnemyGate.ReceiverValidated;

    internal static EnemyDiscoveryReading FromTarget(EnemyReading reading)
    {
        if (reading.Reason != EnemyReason.None)
            return FromHealth(reading, null, null);
        EnemyDiscoveryReading result = FromHealth(reading, reading.Vitals?.Current, reading.Vitals?.EffectiveMax);
        return result.EligibleHp ? result.WithContact(reading.Vitals?.CachedContact) : result;
    }

    internal static EnemyDiscoveryReading FromHealth(EnemyReading reading, float? current, float? maximum)
    {
        EnemyReason reason = reading.Reason;
        if (reason == EnemyReason.None)
        {
            if (reading.Identity is not EnemyIdentity key || key.Enemy == 0 || key.Hitbox == 0 || key.Health == 0)
                reason = EnemyReason.InvalidIdentity;
            else if (current is not float hp || maximum is not float max ||
                !float.IsFinite(hp) || !float.IsFinite(max) || hp < 0 || max < 0)
                reason = EnemyReason.InvalidScalar;
            else if (max == 0)
                reason = EnemyReason.MaximumUninitialized;
            else if (hp > max)
                reason = EnemyReason.CurrentExceedsMaximum;
            else if (hp == 0)
                reason = EnemyReason.ZeroCurrentHp;
        }
        return new(reason, reading.Gate, reading.ObservedArchetype ?? reading.Identity?.Archetype,
            reading.Identity, current, maximum, Receiver: reading.Receiver);
    }

    internal EnemyDiscoveryReading WithContact(float? value)
        => value is not float contact ? this with { ContactState = EnemyContactState.Missing }
            : float.IsFinite(contact) && contact >= 0
                ? this with { Contact = contact, ContactState = EnemyContactState.Available }
                : this with { ContactState = EnemyContactState.Invalid };
}

internal readonly record struct EnemyIndexedReading(int Index, EnemyReading Reading);

internal sealed class EnemyVisitCapture
{
    private readonly EnemyIndexedReading[] rows = new EnemyIndexedReading[EnemySnapshotProvider.VisitLimit];
    internal int Count { get; private set; }
    internal bool KeepDiagnosticReads { get; set; }
    internal bool CatalogClassFault { get; private set; }
    internal ReadOnlySpan<EnemyIndexedReading> Visits => rows.AsSpan(0, Count);

    internal void Reset()
    {
        Count = 0;
        CatalogClassFault = false;
    }
    internal void Attempt(int index) => rows[Count++] = new(index, new(EnemyReason.ReadFailed));
    internal void Complete(EnemyReading reading)
    {
        CatalogClassFault |= reading.Receiver == CatalogReceiver.Faulted;
        if (KeepDiagnosticReads || reading.Receiver is CatalogReceiver.Exact or CatalogReceiver.Other ||
            reading.Reason == EnemyReason.Boss)
            rows[Count - 1] = rows[Count - 1] with { Reading = reading };
    }

    internal bool Contains(int index)
    {
        foreach (EnemyIndexedReading visit in Visits)
            if (visit.Index == index)
                return true;
        return false;
    }
}

internal interface IEnemyDiscoveryRegistry
{
    int? Count { get; }
    EnemyDiscoveryReading ReadDiscovery(int index, bool catalogOnly = false);
}

internal readonly record struct EnemyDiscoveryVisit(long Tick, long Run, int Index, bool Supplemental,
    EnemyDiscoveryCoverage Coverage, EnemyDiscoveryReading Reading);
internal readonly record struct EnemyDiscoverySample(long Tick, long Run, int? Scene, int? RegistrySize,
    int PrimaryVisits, int SupplementalVisits, EnemyDiscoveryCoverage Coverage, long PrimaryTicks,
    long SupplementalTicks, long PrimaryBytes, long SupplementalBytes);

internal sealed class EnemyDiscovery
{
    internal const string Marker = "si-t017-r01-enemy-discovery";
    internal const int SampleCapacity = 1024;
    internal const int VisitCapacity = 4096;
    internal const int CatalogSupplementalLimit = 8;
    private DateTime originUtc;
    private long origin;
    private string? directory;
    private DiagnosticBuffer<EnemyDiscoverySample>? samples;
    private DiagnosticBuffer<EnemyDiscoveryVisit>? visits;
    private readonly EnemyTypeCatalog? catalog;
    private EnemyCatalogDiagnostics? catalogDiagnostics;
    private readonly EnemyDiscoveryVisit[] supplemental = new EnemyDiscoveryVisit[EnemySnapshotProvider.VisitLimit];
    private int cursor;
    private long? lastRun;
    private int? lastScene;

    internal EnemyDiscovery(string? directory, bool catalogEnabled = false, long? freshnessTicks = null)
    {
        if (catalogEnabled)
            catalog = new(freshnessTicks ?? Stopwatch.Frequency * EnemyTypeCatalog.FreshnessSeconds);
        if (directory is not null)
            EnableVerbose(directory);
    }

    internal EnemyVisitCapture Capture { get; } = new();
    internal bool Enabled { get; private set; } = true;
    internal bool CatalogEnabled => Enabled && catalog is not null;
    internal bool MeasuresWork => Enabled && (samples is not null || catalogDiagnostics is not null);
    internal EnemyCatalogSnapshot? CatalogSnapshot => catalog?.Snapshot;

    internal void EnableVerbose(string path)
    {
        originUtc = DateTime.UtcNow;
        origin = Stopwatch.GetTimestamp();
        samples = new(SampleCapacity);
        visits = new(VisitCapacity);
        Capture.KeepDiagnosticReads = true;
        directory = path;
    }

    internal void EnableCatalogDiagnostics(string path) => catalogDiagnostics = new(path);

    internal void Boundary(long now, long lifecycle, int? activeScene) => catalog?.Boundary(now, lifecycle, activeScene);

    internal void Disable(long tick, long run, int? scene)
    {
        Enabled = false;
        catalog?.Clear(tick, run, scene, EnemyDiscoveryCoverage.ReadFailed);
    }

    internal static bool Allows(int archetype) => archetype is 0 or 1 or 2 or 3;
    internal static string? Destination(string root, Func<string, bool> exists)
        => exists(Path.Combine(root, Marker)) ? Path.Combine(root, "SI-T017-R01") : null;

    internal void Observe<T>(EnemyObservation target, RunIdentity? run, ref T registry, long primaryTicks,
        long primaryBytes, long functionalStart = 0, long functionalBytes = 0)
        where T : struct, IEnemyDiscoveryRegistry
    {
        if (!Enabled)
            return;

        long tick = target.Snapshot.Timestamp;
        long lifecycle = target.Snapshot.RunLifecycle;
        int? scene = run?.Scene;
        if (!scene.HasValue || scene != lastScene || lifecycle != lastRun)
            cursor = 0;
        lastRun = lifecycle;
        lastScene = scene;

        EnemyDiscoveryCoverage coverage = Capture.CatalogClassFault
            ? EnemyDiscoveryCoverage.CatalogClassReadFailed : InitialCoverage(target);
        bool verbose = samples is not null;
        long allocated = verbose ? GC.GetAllocatedBytesForCurrentThread() : 0;
        long started = verbose ? Stopwatch.GetTimestamp() : 0;
        int scanned = 0;
        if (coverage == EnemyDiscoveryCoverage.Scanned && target.RegistrySize is int count)
        {
            try
            {
                coverage = Scan(tick, lifecycle, count, ref registry, ref scanned, !verbose);
            }
            catch (Exception)
            {
                coverage = EnemyDiscoveryCoverage.ReadFailed;
            }
        }
        long elapsed = verbose ? Stopwatch.GetTimestamp() - started : 0;
        long bytes = verbose ? GC.GetAllocatedBytesForCurrentThread() - allocated : 0;
        if (coverage is EnemyDiscoveryCoverage.ReadFailed or EnemyDiscoveryCoverage.ContactReadFailed
            or EnemyDiscoveryCoverage.CatalogClassReadFailed or EnemyDiscoveryCoverage.TargetFault)
            Enabled = false;
        if (coverage is EnemyDiscoveryCoverage.RegistryChanged or EnemyDiscoveryCoverage.RegistryUnavailable
            or EnemyDiscoveryCoverage.InvalidScene)
            cursor = 0;

        if (catalog is not null)
        {
            UpdateCatalog(tick, lifecycle, scene, target.RegistrySize, scanned, coverage);
            if (catalogDiagnostics is not null)
            {
                long end = Stopwatch.GetTimestamp();
                long used = GC.GetAllocatedBytesForCurrentThread() - functionalBytes;
                catalogDiagnostics.Record(catalog.Snapshot, end - functionalStart, used, verbose);
            }
        }
        if (!verbose)
            return;
        foreach (EnemyIndexedReading visit in Capture.Visits)
            visits!.Add(new(tick, lifecycle, visit.Index, false, coverage, EnemyDiscoveryReading.FromTarget(visit.Reading)));
        for (int i = 0; i < scanned; i++)
            visits!.Add(supplemental[i] with { Coverage = coverage });
        samples!.Add(new(tick, lifecycle, scene, target.RegistrySize, Capture.Count, scanned, coverage,
            primaryTicks, elapsed, primaryBytes, bytes));
    }

    private void UpdateCatalog(long tick, long lifecycle, int? scene, int? registrySize, int scanned,
        EnemyDiscoveryCoverage coverage)
    {
        if (coverage is not (EnemyDiscoveryCoverage.Scanned or EnemyDiscoveryCoverage.NoUnvisitedSlots
            or EnemyDiscoveryCoverage.TargetBudgetExhausted))
        {
            catalog!.Clear(tick, lifecycle, scene, coverage, registrySize, Capture.Count, scanned);
            return;
        }
        catalog!.Begin(tick, lifecycle, scene);
        foreach (EnemyIndexedReading reading in Capture.Visits)
            if (reading.Reading.Receiver is CatalogReceiver.Exact or CatalogReceiver.Other ||
                reading.Reading.Reason == EnemyReason.Boss)
                catalog.Observe(EnemyDiscoveryReading.FromTarget(reading.Reading));
        for (int i = 0; i < scanned; i++)
            catalog.Observe(supplemental[i].Reading);
        catalog.Publish(registrySize, Capture.Count, scanned, coverage);
    }

    private EnemyDiscoveryCoverage InitialCoverage(EnemyObservation target)
    {
        if (target.Snapshot.Status == EnemyStatus.Faulted)
            return EnemyDiscoveryCoverage.TargetFault;
        switch (target.Snapshot.Reason)
        {
            case EnemyReason.NoRun: return EnemyDiscoveryCoverage.NoRun;
            case EnemyReason.InvalidScene: return EnemyDiscoveryCoverage.InvalidScene;
            case EnemyReason.RegistryChanged: return EnemyDiscoveryCoverage.RegistryChanged;
        }
        if (target.RegistrySize is not int count || count < 0)
            return EnemyDiscoveryCoverage.RegistryUnavailable;
        if (Capture.Count == EnemySnapshotProvider.VisitLimit)
            return EnemyDiscoveryCoverage.TargetBudgetExhausted;
        return Capture.Count >= count ? EnemyDiscoveryCoverage.NoUnvisitedSlots : EnemyDiscoveryCoverage.Scanned;
    }

    private EnemyDiscoveryCoverage Scan<T>(long tick, long run, int count, ref T registry, ref int scanned, bool catalogOnly)
        where T : struct, IEnemyDiscoveryRegistry
    {
        int limit = Math.Min(count, EnemySnapshotProvider.VisitLimit) - Capture.Count;
        if (catalogOnly)
            limit = Math.Min(limit, CatalogSupplementalLimit);
        cursor %= count;
        while (scanned < limit)
        {
            int index = cursor;
            cursor = index + 1 == count ? 0 : index + 1;
            if (Capture.Contains(index))
                continue;
            if (registry.Count != count)
                return EnemyDiscoveryCoverage.RegistryChanged;

            int slot = scanned++;
            supplemental[slot] = new(tick, run, index, true, default, new(EnemyReason.ReadFailed));
            EnemyDiscoveryReading reading = registry.ReadDiscovery(index, catalogOnly);
            supplemental[slot] = supplemental[slot] with { Reading = reading };
            if (reading.ContactState == EnemyContactState.Faulted)
                return EnemyDiscoveryCoverage.ContactReadFailed;
        }
        return registry.Count == count ? EnemyDiscoveryCoverage.Scanned : EnemyDiscoveryCoverage.RegistryChanged;
    }

    internal void Export()
    {
        if (directory is null)
            return;
        string prefix = $"si-t017-r01-enemy-{originUtc:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}";
        using var sampleWriter = new StreamWriter(new FileStream(Path.Combine(directory, prefix + "-samples.csv"),
            FileMode.CreateNew, FileAccess.Write));
        using var visitWriter = new StreamWriter(new FileStream(Path.Combine(directory, prefix + "-visits.csv"),
            FileMode.CreateNew, FileAccess.Write));
        WriteTo(sampleWriter, visitWriter);
    }

    internal void WriteTo(TextWriter sampleWriter, TextWriter visitWriter)
    {
        if (samples is null || visits is null)
            return;
        WriteMetadata(sampleWriter, samples.Total, samples.Overwritten);
        sampleWriter.WriteLine("tick,run,scene,registry_size,primary_visits,supplemental_visits,coverage,primary_ticks,supplemental_ticks,primary_bytes,supplemental_bytes");
        for (int i = 0; i < samples.Count; i++)
        {
            EnemyDiscoverySample row = samples.GetRetained(i);
            sampleWriter.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{row.Tick},{row.Run},{row.Scene},{row.RegistrySize},{row.PrimaryVisits},{row.SupplementalVisits},{row.Coverage},{row.PrimaryTicks},{row.SupplementalTicks},{row.PrimaryBytes},{row.SupplementalBytes}"));
        }
        WriteMetadata(visitWriter, visits.Total, visits.Overwritten);
        visitWriter.WriteLine("tick,run,index,supplemental,coverage,archetype,gate,reason,enemy,hitbox,health,network,current_hp,effective_max_hp,contact,contact_state");
        for (int i = 0; i < visits.Count; i++)
        {
            EnemyDiscoveryVisit row = visits.GetRetained(i);
            EnemyDiscoveryReading r = row.Reading;
            EnemyIdentity? key = r.Identity;
            visitWriter.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{row.Tick},{row.Run},{row.Index},{row.Supplemental},{row.Coverage},{r.Archetype},{r.Gate},{r.Reason},{key?.Enemy},{key?.Hitbox},{key?.Health},{key?.Network},{r.Current:R},{r.Maximum:R},{r.Contact:R},{r.ContactState}"));
        }
    }

    internal void ExportCatalog() => catalogDiagnostics?.Export(catalog!);

    private void WriteMetadata(TextWriter writer, long total, long overwritten)
        => writer.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"# ticks_per_second={Stopwatch.Frequency},utc_origin={originUtc:O},origin_tick={origin},total={total},overwritten={overwritten}"));
}
