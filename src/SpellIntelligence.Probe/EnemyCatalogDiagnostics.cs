using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal sealed class EnemyCatalogDiagnostics
{
    internal const string Marker = "si-t018-enemy-catalog-diagnostics";
    internal const int Capacity = 1024;
    private readonly string directory;
    private readonly DateTime utcOrigin = DateTime.UtcNow;
    private readonly long originTick = Stopwatch.GetTimestamp();
    private readonly DiagnosticBuffer<Work> records = new(Capacity);
    private Work? firstActive;
    private long publicationTicks, publicationBytes;

    internal EnemyCatalogDiagnostics(string directory) => this.directory = directory;

    internal static string? Destination(string root, Func<string, bool> exists)
        => exists(Path.Combine(root, Marker)) ? Path.Combine(root, "SI-T018") : null;

    internal void Record(in EnemyCatalogSnapshot snapshot, long functionalTicks, long functionalBytes, bool verboseDiscovery)
    {
        long allocated = GC.GetAllocatedBytesForCurrentThread();
        long start = Stopwatch.GetTimestamp();
        var row = new Work(snapshot, functionalTicks, functionalBytes, verboseDiscovery);
        if (snapshot.Scene.HasValue)
            firstActive ??= row;
        records.Add(row);
        publicationTicks += Stopwatch.GetTimestamp() - start;
        publicationBytes += GC.GetAllocatedBytesForCurrentThread() - allocated;
    }

    internal void Export(EnemyTypeCatalog catalog)
    {
        string prefix = $"si-t018-catalog-{utcOrigin:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}";
        using var samples = Open(prefix + "-samples.csv");
        using var history = Open(prefix + "-history.csv");
        WriteTo(samples, history, catalog);
    }

    internal void WriteTo(TextWriter samples, TextWriter history, EnemyTypeCatalog catalog)
    {
        samples.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"# ticks_per_second={Stopwatch.Frequency},utc_origin={utcOrigin:O},origin_tick={originTick},total={records.Total},overwritten={records.Overwritten},publication_ticks={publicationTicks},publication_bytes={publicationBytes}"));
        samples.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"# first_active_tick={firstActive?.Snapshot.Tick},first_active_functional_ticks={firstActive?.FunctionalTicks},first_active_functional_bytes={firstActive?.FunctionalBytes}"));
        samples.WriteLine("tick,run,scene,registry_size,primary_visits,supplemental_visits,coverage,expired,evicted,functional_ticks,functional_bytes,verbose_discovery," +
            "crabling_hp_min,crabling_hp_max,crabling_contact_min,crabling_contact_max,crabling_hp_count,crabling_contact_count,crabling_fresh_hp_count,crabling_fresh_contact_count,crabling_latest_tick," +
            "fleshcrab_hp_min,fleshcrab_hp_max,fleshcrab_contact_min,fleshcrab_contact_max,fleshcrab_hp_count,fleshcrab_contact_count,fleshcrab_fresh_hp_count,fleshcrab_fresh_contact_count,fleshcrab_latest_tick," +
            "rotation_start,rotation_next,count_changed," +
            "tripod_hp_min,tripod_hp_max,tripod_contact_min,tripod_contact_max,tripod_hp_count,tripod_contact_count,tripod_fresh_hp_count,tripod_fresh_contact_count,tripod_latest_tick," +
            "snipjaw_hp_min,snipjaw_hp_max,snipjaw_contact_min,snipjaw_contact_max,snipjaw_hp_count,snipjaw_contact_count,snipjaw_fresh_hp_count,snipjaw_fresh_contact_count,snipjaw_latest_tick");
        for (int i = 0; i < records.Count; i++)
        {
            Work row = records.GetRetained(i);
            EnemyCatalogSnapshot s = row.Snapshot;
            samples.Write(string.Create(CultureInfo.InvariantCulture,
                $"{s.Tick},{s.Run},{s.Scene},{s.RegistrySize},{s.PrimaryVisits},{s.SupplementalVisits},{s.Coverage},{s.Expired},{s.Evicted},{row.FunctionalTicks},{row.FunctionalBytes},{row.VerboseDiscovery},"));
            WriteType(samples, s.Crabling);
            samples.Write(',');
            WriteType(samples, s.FleshCrab);
            samples.Write(string.Create(CultureInfo.InvariantCulture,
                $",{s.RotationStart},{s.RotationNext},{s.CountChanged},"));
            WriteType(samples, s.Tripod);
            samples.Write(',');
            WriteType(samples, s.Snipjaw);
            samples.WriteLine();
        }

        history.WriteLine("archetype,eligible_observations,contact_observations,first_tick,first_run,first_scene,first_enemy,first_hitbox,first_health,first_network,first_max_hp,first_source_contact");
        for (int i = 0; i < EnemyTypeCatalog.TypeCount; i++)
        {
            EnemyCatalogHistory total = catalog.History(i);
            EnemyCatalogWitness? first = total.FirstSuccess;
            history.WriteLine(string.Create(CultureInfo.InvariantCulture,
                $"{i},{total.EligibleObservations},{total.ContactObservations},{first?.Tick},{first?.Run},{first?.Scene},{first?.Identity.Enemy},{first?.Identity.Hitbox},{first?.Identity.Health},{first?.Identity.Network},{first?.MaxHp:R},{first?.Contact:R}"));
        }
    }

    private StreamWriter Open(string name)
        => new(new FileStream(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write));

    private static void WriteType(TextWriter writer, EnemyCatalogType row)
        => writer.Write(string.Create(CultureInfo.InvariantCulture,
            $"{row.EffectiveMaxHp?.Minimum:R},{row.EffectiveMaxHp?.Maximum:R},{row.SourceContact?.Minimum:R},{row.SourceContact?.Maximum:R},{row.HpCount},{row.ContactCount},{row.FreshHpCount},{row.FreshContactCount},{row.LastObservedTick}"));

    private readonly record struct Work(EnemyCatalogSnapshot Snapshot, long FunctionalTicks,
        long FunctionalBytes, bool VerboseDiscovery);
}
