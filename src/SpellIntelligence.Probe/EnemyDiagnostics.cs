using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal readonly record struct EnemyDiagnosticRow(EnemyObservation Observation, RunIdentity? Run,
    long? IntervalTicks, long TotalTicks, long ScalarTicks, long ManagedBytes, long Skipped);

internal sealed class EnemyDiagnostics
{
    private readonly string directory;
    private readonly DateTime utcOrigin = DateTime.UtcNow;
    private readonly long origin = Stopwatch.GetTimestamp();
    private readonly DiagnosticBuffer<EnemyDiagnosticRow> rows = new(4096);
    private EnemyDiagnosticRow? first, firstActive, firstSelected, fault;

    internal EnemyDiagnostics(string directory) => this.directory = directory;

    internal void Record(EnemyDiagnosticRow row, bool active)
    {
        first ??= row;
        if (active)
            firstActive ??= row;
        if (row.Observation.Snapshot.Identity.HasValue)
            firstSelected ??= row;
        if (row.Observation.Snapshot.Status == EnemyStatus.Faulted)
            fault ??= row;
        rows.Add(row);
    }

    internal void Export(EnemySnapshot teardown)
    {
        string file = $"si-t009-enemy-{utcOrigin:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}.csv";
        using var stream = new FileStream(Path.Combine(directory, file), FileMode.CreateNew, FileAccess.Write);
        using var writer = new StreamWriter(stream);
        WriteTo(writer, teardown);
    }

    internal void WriteTo(TextWriter writer, EnemySnapshot teardown)
    {
        writer.WriteLine(FormattableString.Invariant(
            $"# ticks_per_second={Stopwatch.Frequency},utc_origin={utcOrigin:O},origin_tick={origin},total={rows.Total},overwritten={rows.Overwritten}"));
        writer.WriteLine("record,timestamp,run_lifecycle,run_scene,run_instance,enemy_lifecycle,status,reason,enemy," +
            "hitbox,health,network,archetype,base_max,effective_max,current,configured_contact,cached_contact," +
            "registry_size,entries_visited,valid_candidates,rejection_mask,interval_ticks,total_ticks,scalar_ticks," +
            "scan_and_gate_ticks,managed_bytes,skipped_intervals,raw_zero_hp_count,raw_zero_hp_reason," +
            "raw_zero_hp_enemy,raw_zero_hp_hitbox,raw_zero_hp_health,raw_zero_hp_network,raw_zero_hp_archetype," +
            "raw_zero_hp_effective_max,raw_zero_hp_current");
        Write(writer, "first", first);
        Write(writer, "first_active", firstActive);
        Write(writer, "first_selected", firstSelected);
        Write(writer, "fault", fault);
        for (int index = 0; index < rows.Count; index++)
            Write(writer, "sample", rows.GetRetained(index));
        Write(writer, "teardown", new(new(teardown, null, 0, 0, 0), null, null, 0, 0, 0, 0));
    }

    private static void Write(TextWriter writer, string kind, EnemyDiagnosticRow? value)
    {
        if (value is not EnemyDiagnosticRow row)
            return;
        EnemyObservation result = row.Observation;
        EnemySnapshot snapshot = result.Snapshot;
        EnemyIdentity? id = snapshot.Identity;
        EnemyVitals? hp = snapshot.Vitals;
        EnemyReading? zero = result.FirstZeroHp;
        EnemyIdentity? zeroId = zero?.Identity;
        EnemyVitals? zeroVitals = zero?.Vitals;
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{kind},{snapshot.Timestamp},{snapshot.RunLifecycle},{row.Run?.Scene},{row.Run?.Instance},{snapshot.EnemyLifecycle},{snapshot.Status},{snapshot.Reason},{id?.Enemy},{id?.Hitbox},{id?.Health},{id?.Network},{id?.Archetype},{hp?.BaseMax:R},{hp?.EffectiveMax:R},{hp?.Current:R},{hp?.ConfiguredContact:R},{hp?.CachedContact:R},{result.RegistrySize},{result.Visited},{result.ValidCandidates},{result.RejectionMask:X},{row.IntervalTicks},{row.TotalTicks},{row.ScalarTicks},{row.TotalTicks - row.ScalarTicks},{row.ManagedBytes},{row.Skipped},{result.ZeroHpCount},{zero?.Reason},{zeroId?.Enemy},{zeroId?.Hitbox},{zeroId?.Health},{zeroId?.Network},{zeroId?.Archetype},{zeroVitals?.EffectiveMax:R},{zeroVitals?.Current:R}"));
    }
}
