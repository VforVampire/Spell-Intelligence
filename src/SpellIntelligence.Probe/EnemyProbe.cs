using System.Diagnostics;

namespace SpellIntelligence;

internal sealed class EnemyProbe
{
    private readonly EnemyCatalogAcquisition acquisition = new();
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 1) / 2);
    private EnemyCatalogDiagnostics? diagnostics;
    private EnemyFamilyDiagnostics? family;

    internal EnemyCatalogSnapshot Snapshot => acquisition.Snapshot;
    internal void EnableCatalogDiagnostics(string directory) => diagnostics = new(directory);
    internal void EnableFamilyDiagnostics(string directory) => family = new(directory);

    internal void Observe(long now, ClockSnapshot clock, RunIdentity? run, StartupProfiler? startup)
    {
        int? scene = clock.Status == ClockStatus.Available ? run?.Scene : null;
        if (!cadence.TryTake(now))
        {
            acquisition.Boundary(now, clock.Lifecycle, scene);
            acquisition.Expire(now);
            return;
        }

        bool profile = startup?.Needs(StartupAnchor.FirstActiveEnemy) == true;
        bool measure = profile || diagnostics is not null || family is not null;
        family?.ResetWork();
        long allocated = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        long begin = measure ? Stopwatch.GetTimestamp() : 0;
        try
        {
            UnityEnemyRegistry registry = default;
            bool validScene = !acquisition.Faulted && scene is int handle && UnityEnemyRegistry.IsCurrentScene(handle);
            if (validScene)
                registry = new(Enemy.AllEnemies, scene!.Value, false, family);
            acquisition.Sample(now, clock.Lifecycle, scene, validScene, ref registry);
        }
        catch (Exception)
        {
            acquisition.Fail(now, clock.Lifecycle, scene);
        }

        if (!measure)
            return;
        long elapsed = Stopwatch.GetTimestamp() - begin;
        long bytes = GC.GetAllocatedBytesForCurrentThread() - allocated;
        diagnostics?.Record(Snapshot, elapsed, bytes, family is not null);
        if (family is not null)
            acquisition.PublishFamily(family, elapsed, bytes);
        if (profile)
        {
            startup!.Record(StartupAnchor.FirstEnemy, begin, elapsed, bytes);
            if (scene.HasValue)
                startup.Record(StartupAnchor.FirstActiveEnemy, begin, elapsed, bytes);
        }
    }

    internal void Export() => diagnostics?.Export(acquisition.Catalog);
    internal void ExportFamily() => family?.Export();
}
