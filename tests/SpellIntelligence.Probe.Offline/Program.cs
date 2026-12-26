using SpellIntelligence;

if (args is ["--detail-benchmark"])
{
    IntelligenceDetailTests.Benchmark();
    return;
}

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
var display = new MissionClockPresentation();
ClockSnapshot Visible(float time, long epoch = 1) => new(0, ClockStatus.Available, epoch, time, null);
Check(display.Apply(Visible(0)) && display.Text == "00:00", "HUD zero");
string? zeroText = display.Text;
Check(!display.Apply(Visible(0.99f)) && ReferenceEquals(display.Text, zeroText), "no duplicate text update");
Check(display.Apply(Visible(1)) && display.Text == "00:01", "second boundary");
Check(display.Apply(Visible(59.999f)) && display.Text == "00:59", "before minute boundary");
Check(display.Apply(Visible(60)) && display.Text == "01:00", "minute boundary");
Check(display.Apply(Visible(3600)) && display.Text == "60:00", "minutes do not wrap");
Check(display.Apply(Visible(36007.9f)) && display.Text == "600:07", "long duration");

Check(display.Apply(Visible(0)) && display.Apply(Visible(0, 3)) && display.Text == "00:00", "same digits on new lifecycle");
Check(display.Apply(new(0, ClockStatus.Unavailable, 4, 0, ClockReason.Inactive)) && display.Text is null, "unavailable hides stale seconds");
Check(display.Apply(new(0, ClockStatus.Faulted, 4, 0, ClockReason.ReadFailed)) && display.Text is null, "state changes while hidden");
Check(!display.Apply(new(1, ClockStatus.Faulted, 4, null, ClockReason.ReadFailed)), "duplicate hidden state ignored");
foreach (float invalid in new[] { -1f, float.NaN, float.PositiveInfinity, float.NegativeInfinity, float.MaxValue })
{
    display.Apply(Visible(42));
    Check(display.Apply(Visible(invalid)) && display.Text is null, "invalid values cannot render");
}

Console.WriteLine("PASS: provider, cadence, diagnostic overwrite, HUD formatting and presentation state.");
EnemyProbeTests.Run();
EnemyDiscoveryTests.RunTests();
EnemyCatalogTests.Run();
DefenseProbeTests.Run();
StartupProfilerTests.Run();
CombinedHudTests.Run();
IntelligenceDetailTests.RunTests();
SpellIntelligenceDetailTests.Run();
SpellFoundationTests.RunTests();
SpellHudTests.Run();
SessionFeatureTests.Run();
UpgradeOfferTests.Run();
CardValueTests.Run();
ArmorTransitionTests.Run();
var histogram = new TimingHistogram();
long frequency = System.Diagnostics.Stopwatch.Frequency;
long boundary = frequency / 4000;
histogram.Record(11, long.MaxValue, 17, include: false);
long bytesBefore = GC.GetAllocatedBytesForCurrentThread();
for (int i = 0; i < 20_000; i++)
    histogram.Record(12 + i, boundary, 0, include: true);
Check(GC.GetAllocatedBytesForCurrentThread() == bytesBefore, "histogram steady recording allocates no managed memory");
histogram.Record(30000, boundary + 1, 4, include: true);
histogram.Record(30001, frequency, 8, include: true);
Check(histogram.First == (11L, long.MaxValue, 17L) && histogram.Count == 20002 &&
    histogram.Bin(250) == 20000 && histogram.Bin(1001) == 1 &&
    histogram.OverBudget == 2 && histogram.TotalBytes == 12 &&
    histogram.NonzeroBytes == 2 && histogram.MaximumTicks == frequency,
    "first use, retained full-session counts, strict budget threshold and overflow bound");
Console.WriteLine("PASS: bounded full-session timings and independent first-use evidence.");

static void Check(bool ok, string name)
{
    if (!ok) throw new InvalidOperationException(name);
}
