using System.Diagnostics;
using System.Globalization;

namespace SpellIntelligence;

internal readonly record struct DefenseRow(DefenseSnapshot Snapshot, DefenseScan Identities, DefenseScan Actors,
    DefenseScan Stats, long? Interval, long DirectTicks, long StatTicks, long TotalTicks,
    long DirectBytes, long StatBytes, long Skipped);

internal sealed class DefenseDiagnostics
{
    private readonly string directory;
    private readonly DateTime originUtc = DateTime.UtcNow;
    private readonly long origin = Stopwatch.GetTimestamp();
    private readonly DiagnosticBuffer<DefenseRow> ring = new(2048);
    private DefenseRow? first, active, firstStat, directFault, statFault;

    internal DefenseDiagnostics(string directory) => this.directory = directory;

    internal void Record(DefenseRow row, bool activeRun)
    {
        first ??= row;
        if (activeRun)
            active ??= row;
        if (row.Snapshot.Armor.Status == DefenseStatStatus.Valid || row.Snapshot.Dodge.Status == DefenseStatStatus.Valid)
            firstStat ??= row;
        if (row.Snapshot.Reason == DefenseReason.ReadFailed)
            directFault ??= row;
        if (row.Snapshot.StatGate == DefenseStatGate.Faulted)
            statFault ??= row;
        ring.Add(row);
    }

    internal void Export(DefenseSnapshot teardown)
    {
        string name = $"si-t011-defense-{originUtc:yyyyMMdd-HHmmssfff}-{Environment.ProcessId}.csv";
        using var stream = new FileStream(Path.Combine(directory, name), FileMode.CreateNew, FileAccess.Write);
        using var writer = new StreamWriter(stream);
        WriteTo(writer, teardown);
    }

    internal void WriteTo(TextWriter writer, DefenseSnapshot teardown)
    {
        writer.WriteLine(FormattableString.Invariant(
            $"# ticks_per_second={Stopwatch.Frequency},utc_origin={originUtc:O},origin_tick={origin},total={ring.Total},overwritten={ring.Overwritten}"));
        writer.WriteLine("record,tick,run,lifecycle,reason,identity,actor,health,owner,identity_network,actor_network," +
            "health_network,current_hp,max_hp,invulnerable,depletion,stat_gate,armor_status,armor,dodge_status,dodge," +
            "armor_only_multiplier,armor_only_reduction,armor_only_current_ehp,armor_only_full_health_ehp," +
            "identity_size,identity_visits,actor_size,actor_visits,stat_size,stat_visits,interval_ticks,direct_ticks," +
            "stat_ticks,total_ticks,direct_bytes,stat_bytes,skipped_intervals");
        Write(writer, "first", first);
        Write(writer, "first_active", active);
        Write(writer, "first_stat", firstStat);
        Write(writer, "direct_fault", directFault);
        Write(writer, "stat_fault", statFault);
        for (int index = 0; index < ring.Count; index++)
            Write(writer, "sample", ring.GetRetained(index));
        Write(writer, "teardown", new DefenseRow(teardown, default, default, default, null, 0, 0, 0, 0, 0, 0));
    }

    private static void Write(TextWriter writer, string kind, DefenseRow? row)
    {
        if (row is not DefenseRow work)
            return;
        DefenseSnapshot s = work.Snapshot;
        DefenseActorKey? id = s.Key;
        ArmorOnly? derived = s.Derived;
        writer.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"{kind},{s.Tick},{s.Run},{s.Lifecycle},{s.Reason},{id?.Identity},{id?.Actor},{id?.Health},{id?.Owner},{id?.IdentityNetwork},{id?.ActorNetwork},{id?.HealthNetwork},{s.Current:R},{s.Maximum:R},{s.Invulnerable},{s.Depletion},{s.StatGate},{s.Armor.Status},{s.Armor.Value:R},{s.Dodge.Status},{s.Dodge.Value:R},{derived?.Multiplier:R},{derived?.Reduction:R},{derived?.CurrentEhp:R},{derived?.FullEhp:R},{work.Identities.Size},{work.Identities.Visited},{work.Actors.Size},{work.Actors.Visited},{work.Stats.Size},{work.Stats.Visited},{work.Interval},{work.DirectTicks},{work.StatTicks},{work.TotalTicks},{work.DirectBytes},{work.StatBytes},{work.Skipped}"));
    }
}
