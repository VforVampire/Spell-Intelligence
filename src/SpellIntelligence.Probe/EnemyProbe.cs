using System.Diagnostics;

namespace SpellIntelligence;

internal sealed class EnemyProbe
{
    private readonly EnemySnapshotProvider provider = new();
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 1) / 2);
    private readonly EnemyDiagnostics? diagnostics;
    private EnemyDiscovery? discovery;
    private long? previousSample;

    internal EnemyProbe(string? directory)
        => diagnostics = directory is not null ? new(directory) : null;

    internal EnemySnapshot Snapshot => provider.Snapshot;
    internal void EnableDiscovery(string directory) => discovery = new(directory);

    internal void Observe(long now, ClockSnapshot clock, RunIdentity? run, StartupProfiler? startup)
    {
        if (provider.Snapshot.Status == EnemyStatus.Faulted)
            return;

        bool active = clock.Status == ClockStatus.Available && run.HasValue;
        provider.SetBoundary(now, clock.Lifecycle, active);
        if (!cadence.TryTake(now))
            return;

        long? interval = previousSample is long last ? now - last : null;
        previousSample = now;
        bool profile = startup?.Needs(StartupAnchor.FirstSelectedEnemy) == true;
        EnemyDiscovery? activeDiscovery = discovery is { Enabled: true } ? discovery : null;
        activeDiscovery?.Capture.Reset();
        bool measure = diagnostics is not null || profile || activeDiscovery is not null;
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
                registry = new(Enemy.AllEnemies, run.Value.Scene);
                observation = provider.Sample(now, ref registry, activeDiscovery?.Capture);
            }
        }
        catch (Exception)
        {
            observation = new(provider.Clear(now, EnemyReason.ReadFailed), null, 0, 0, 0);
        }

        if (!measure)
            return;
        long elapsed = Stopwatch.GetTimestamp() - begin;
        var row = new EnemyDiagnosticRow(observation, run, interval, elapsed, registry.ScalarTicks,
            GC.GetAllocatedBytesForCurrentThread() - allocated, cadence.Skipped);
        diagnostics?.Record(row, active);
        if (profile)
        {
            startup!.Record(StartupAnchor.FirstEnemy, begin, elapsed, row.ManagedBytes);
            if (active)
                startup.Record(StartupAnchor.FirstActiveEnemy, begin, elapsed, row.ManagedBytes);
            if (observation.Snapshot.Identity.HasValue)
                startup.Record(StartupAnchor.FirstSelectedEnemy, begin, elapsed, row.ManagedBytes);
        }
        if (activeDiscovery is not null)
        {
            try
            {
                activeDiscovery.Observe(observation, run, ref registry, elapsed, row.ManagedBytes);
            }
            catch (Exception)
            {
                activeDiscovery.Disable();
            }
        }
    }

    internal void Export(long now)
    {
        provider.Clear(now, EnemyReason.Teardown);
        diagnostics?.Export(provider.Snapshot);
    }

    internal void ExportDiscovery() => discovery?.Export();
}
