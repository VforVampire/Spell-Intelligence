using SpellIntelligence;

var first = new RunIdentity(1, 10);
var second = new RunIdentity(2, 11);
var provider = new MissionClockProvider();
ClockSnapshot Read(long t, RunIdentity? run, float seconds = 0, ClockReason reason = ClockReason.Inactive)
    => provider.Sample(t, () => new(run, seconds, reason));

Check(Read(0, null, reason: ClockReason.MissingOrDestroyed).Status == ClockStatus.Unavailable, "missing instance");
ClockSnapshot zero = Read(1, first);
Check(zero.Status == ClockStatus.Available && zero.Seconds == 0, "valid zero");
Check(Read(2, first, 2).Seconds == 2, "positive");
Check(Read(3, first, 2).Seconds == 2, "frozen");
Check(Read(4, null, reason: ClockReason.InvalidScene).Seconds is null, "invalidated scene");
Check(Read(5, second).Seconds == 0 && provider.Snapshot.Lifecycle > zero.Lifecycle, "new run and fresh zero");
Check(Read(6, first).Status == ClockStatus.Available && provider.Snapshot.Lifecycle > zero.Lifecycle,
    "direct identity transition");
provider.Clear(7);
Check(provider.Snapshot.Status == ClockStatus.Unavailable && provider.Snapshot.Seconds is null, "clear stale snapshot");
foreach (float invalid in new[] { -1f, float.NaN, float.PositiveInfinity, float.NegativeInfinity })
{
    Check(Read(8, first, invalid).Reason == ClockReason.InvalidValue && provider.Snapshot.Seconds is null, "invalid reading");
    provider.Clear(9);
}
Read(10, first, 8);
Check(Read(11, first, 2).Reason == ClockReason.Regression && provider.Snapshot.Seconds is null, "regression");
provider.Clear(12);
Read(12, second, 5);
bool clearedBeforeRead = false;
ClockSnapshot fault = provider.Sample(13, () =>
{
    clearedBeforeRead = provider.Snapshot.Seconds is null;
    throw new InvalidOperationException();
});
Check(clearedBeforeRead, "snapshot cleared before read");
Check(fault.Status == ClockStatus.Faulted && fault.Reason == ClockReason.ReadFailed, "read exception");
bool called = false;
provider.Sample(14, () => { called = true; return new(first, 2, ClockReason.Inactive); });
Check(!called, "fault latch");

var cadence = new SampleCadence(250);
Check(cadence.TryTake(0), "initial sample");
Check(!cadence.TryTake(249) && cadence.TryTake(250), "4 Hz cadence");
Check(cadence.TryTake(1001) && cadence.Skipped == 2, "missed intervals");
Check(!cadence.TryTake(1002) && !cadence.TryTake(1250) && cadence.TryTake(1251), "no catch-up burst");
var ring = new DiagnosticBuffer<int>(3);
Check(ring.Count == 0 && ring.Overwritten == 0, "empty diagnostics");
for (int i = 0; i < 100; i++)
    ring.Add(i);
Check(ring.Total == 100 && ring.Count == 3 && ring.Overwritten == 97, "bounded diagnostics and overwrite count");
Check(ring.GetRetained(0) == 97 && ring.GetRetained(1) == 98 && ring.GetRetained(2) == 99,
    "chronological retained rows");
Console.WriteLine("PASS: clock validity, lifecycle, fault containment, cadence and bounded diagnostic overwrite.");

static void Check(bool ok, string name)
{
    if (!ok) throw new InvalidOperationException(name);
}
