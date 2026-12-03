using System.Diagnostics;

namespace SpellIntelligence;

internal sealed class EnemyProbe
{
    private readonly EnemySnapshotProvider provider = new();
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 1) / 2);
    private readonly EnemyDiagnostics? diagnostics;
    private readonly EnemyDiscovery discovery = new(null, catalogEnabled: true);
    private long? previousSample;

    internal EnemyProbe(string? directory)
        => diagnostics = directory is not null ? new(directory) : null;

    internal EnemySnapshot Snapshot => provider.Snapshot;
    internal EnemyCatalogSnapshot CatalogSnapshot => discovery.CatalogSnapshot!.Value;
    internal void EnableDiscovery(string directory) => discovery.EnableVerbose(directory);
    internal void EnableCatalogDiagnostics(string directory) => discovery.EnableCatalogDiagnostics(directory);

    internal void Observe(long now, ClockSnapshot clock, RunIdentity? run, StartupProfiler? startup)
    {
        bool active = clock.Status == ClockStatus.Available && run.HasValue;
        discovery.Boundary(now, clock.Lifecycle, active ? run?.Scene : null);
        if (provider.Snapshot.Status == EnemyStatus.Faulted)
            return;
        provider.SetBoundary(now, clock.Lifecycle, active);
        if (!cadence.TryTake(now))
            return;

        long? interval = previousSample is long last ? now - last : null;
        previousSample = now;
        bool profile = startup?.Needs(StartupAnchor.FirstSelectedEnemy) == true;
        EnemyDiscovery? activeDiscovery = discovery.Enabled ? discovery : null;
        activeDiscovery?.Capture.Reset();
        bool measure = diagnostics is not null || profile || discovery.MeasuresWork;
        long allocated = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        long begin = measure ? Stopwatch.GetTimestamp() : 0;
        UnityEnemyRegistry registry = default;
        EnemyObservation observation;
        try
        {
            if (!active)
                observation = new(provider.Snapshot, null, 0, 0, 0);
            else if (!UnityEnemyRegistry.IsCurrentScene(run!.Value.Scene))
                observation = new(provider.Clear(now, EnemyReason.InvalidScene), null, 0, 0, 0);
            else
            {
                registry = new(Enemy.AllEnemies, run.Value.Scene, discovery.CatalogEnabled);
                observation = provider.Sample(now, ref registry, activeDiscovery?.Capture);
            }
        }
        catch (Exception)
        {
            observation = new(provider.Clear(now, EnemyReason.ReadFailed), null, 0, 0, 0);
        }

        long elapsed = measure ? Stopwatch.GetTimestamp() - begin : 0;
        long primaryBytes = measure ? GC.GetAllocatedBytesForCurrentThread() - allocated : 0;
        var row = new EnemyDiagnosticRow(observation, run, interval, elapsed, registry.ScalarTicks,
            primaryBytes, cadence.Skipped);
        if (activeDiscovery is not null)
        {
            try
            {
                activeDiscovery.Observe(observation, active ? run : null, ref registry, elapsed, primaryBytes,
                    begin, allocated);
            }
            catch (Exception)
            {
                activeDiscovery.Disable(now, clock.Lifecycle, active ? run?.Scene : null);
            }
        }
        diagnostics?.Record(row, active);
        if (profile)
        {
            startup!.Record(StartupAnchor.FirstEnemy, begin, elapsed, row.ManagedBytes);
            if (active)
                startup.Record(StartupAnchor.FirstActiveEnemy, begin, elapsed, row.ManagedBytes);
            if (observation.Snapshot.Identity.HasValue)
                startup.Record(StartupAnchor.FirstSelectedEnemy, begin, elapsed, row.ManagedBytes);
        }
    }

    internal void Export(long now)
    {
        provider.Clear(now, EnemyReason.Teardown);
        discovery.Boundary(now, provider.Snapshot.RunLifecycle, null);
        diagnostics?.Export(provider.Snapshot);
    }

    internal void ExportDiscovery() => discovery.Export();
    internal void ExportCatalog() => discovery.ExportCatalog();
}
