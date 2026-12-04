using System.Diagnostics;

namespace SpellIntelligence;

// The live path reads each visited slot once. The individual selector is available independently.
internal sealed class EnemyCatalogAcquisition
{
    internal const int VisitLimit = 16;
    private readonly EnemyDiscoveryReading[] readings = new EnemyDiscoveryReading[VisitLimit];
    private readonly EnemyTypeCatalog catalog;
    private int cursor;
    private int? previousSize;
    private bool faulted;

    internal EnemyCatalogAcquisition(long? freshnessTicks = null)
        => catalog = new(freshnessTicks ?? Stopwatch.Frequency * EnemyTypeCatalog.FreshnessSeconds);

    internal EnemyCatalogSnapshot Snapshot => catalog.Snapshot;
    internal EnemyTypeCatalog Catalog => catalog;
    internal bool Faulted => faulted;

    internal void Boundary(long now, long run, int? scene)
    {
        if (Snapshot.Run != run || Snapshot.Scene != scene || !scene.HasValue)
            ResetRotation();
        catalog.Boundary(now, run, scene);
    }

    internal void Expire(long now) => catalog.Expire(now);

    internal void Sample<T>(long now, long run, int? scene, bool validScene, ref T registry)
        where T : struct, IEnemyDiscoveryRegistry
    {
        Boundary(now, run, scene);
        if (faulted || !scene.HasValue || !validScene)
        {
            Clear(now, run, scene, !scene.HasValue ? EnemyDiscoveryCoverage.NoRun :
                faulted ? EnemyDiscoveryCoverage.ReadFailed : EnemyDiscoveryCoverage.InvalidScene);
            return;
        }

        int visited = 0;
        int start = 0;
        int? size = null;
        try
        {
            size = registry.Count;
            if (size is not int count || count < 0)
            {
                Clear(now, run, scene, EnemyDiscoveryCoverage.RegistryUnavailable, size);
                return;
            }
            bool countChanged = previousSize.HasValue && previousSize != count;
            cursor = count == 0 ? 0 : cursor % count;
            start = cursor;
            int limit = Math.Min(count, VisitLimit);
            for (; visited < limit;)
            {
                if (registry.Count != count)
                    break;
                int slot = cursor;
                cursor = slot + 1 == count ? 0 : slot + 1;
                EnemyDiscoveryReading reading = registry.ReadDiscovery(slot, catalogOnly: true);
                readings[visited++] = reading;
                if (reading.ContactState == EnemyContactState.Faulted &&
                    !(reading.Archetype is int id && EnemyFamilyDiagnostics.Candidate(id)))
                {
                    Fail(now, run, scene, EnemyDiscoveryCoverage.ContactReadFailed, count, visited, start);
                    return;
                }
            }
            if (visited != limit || registry.Count != count)
            {
                Clear(now, run, scene, EnemyDiscoveryCoverage.RegistryChanged, size, visited, start);
                return;
            }
            if (count == 0)
            {
                catalog.Clear(now, run, scene, EnemyDiscoveryCoverage.NoUnvisitedSlots, size,
                    rotationStart: start, countChanged: countChanged);
                previousSize = count;
                return;
            }
            previousSize = count;
            catalog.Begin(now, run, scene);
            for (int i = 0; i < visited; i++)
                catalog.Observe(readings[i], invalidateReplacedIdentity: true);
            catalog.Publish(size, 0, visited,
                visited < count ? EnemyDiscoveryCoverage.BoundedPartial : EnemyDiscoveryCoverage.StableCountPass,
                start, cursor, countChanged);
        }
        catch (Exception)
        {
            Fail(now, run, scene, EnemyDiscoveryCoverage.ReadFailed, size, visited, start);
        }
    }

    internal void PublishFamily(EnemyFamilyDiagnostics family, long ticks, long bytes)
    {
        EnemyCatalogSnapshot snapshot = Snapshot;
        bool stable = snapshot.Coverage is EnemyDiscoveryCoverage.BoundedPartial or EnemyDiscoveryCoverage.StableCountPass;
        family.Record(snapshot, readings.AsSpan(0, stable ? snapshot.SupplementalVisits : 0), ticks, bytes);
    }

    internal void Fail(long now, long run, int? scene, EnemyDiscoveryCoverage coverage = EnemyDiscoveryCoverage.ReadFailed,
        int? size = null, int visited = 0, int? start = null)
    {
        faulted = true;
        Clear(now, run, scene, coverage, size, visited, start);
    }

    private void Clear(long now, long run, int? scene, EnemyDiscoveryCoverage coverage, int? size = null,
        int visited = 0, int? start = null)
    {
        ResetRotation();
        catalog.Clear(now, run, scene, coverage, size, 0, visited, start);
    }

    private void ResetRotation()
    {
        cursor = 0;
        previousSize = null;
    }
}
