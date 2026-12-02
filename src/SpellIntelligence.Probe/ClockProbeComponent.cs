extern alias UnityCore;

using System.Diagnostics;
using System.Globalization;
using BepInEx.Logging;
using UnityCore::UnityEngine;
using UnityCore::UnityEngine.SceneManagement;

namespace SpellIntelligence;

// The pinned BepInEx host registers and owns this IL2CPP component.
public sealed class ClockProbeComponent : MonoBehaviour
{
    private const int Capacity = 8192;
    private readonly MissionClockProvider provider = new();
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 3) / 4);
    private readonly DiagnosticBuffer<Sample> buffer = new(Capacity);
    private readonly Func<ClockReading> read = ReadClock;
    private ManualLogSource? log;
    private int unityThread;
    private bool initialized, stopped;
    private long origin;
    private DateTimeOffset startUtc;

    public ClockProbeComponent(IntPtr pointer) : base(pointer) { }

    internal void Configure(ManualLogSource logger)
    {
        log = logger;
        unityThread = Environment.CurrentManagedThreadId;
    }

    private void Update()
    {
        if (log is null || stopped)
            return;

        if (Environment.CurrentManagedThreadId != unityThread)
        {
            stopped = true;
            log.LogError("Clock probe disabled after a Unity-thread mismatch.");
            return;
        }

        if (!initialized)
        {
            try
            {
                if (Application.unityVersion != "6000.0.74f1")
                    throw new InvalidOperationException();
                origin = Stopwatch.GetTimestamp();
                startUtc = DateTimeOffset.UtcNow;
                initialized = true;
            }
            catch (Exception error)
            {
                stopped = true;
                log.LogError($"Clock probe disabled during Unity version validation ({error.GetType().Name}).");
                return;
            }
        }

        long now = Stopwatch.GetTimestamp();
        if (!cadence.TryTake(now))
            return;

        long bytesBefore = GC.GetAllocatedBytesForCurrentThread();
        long begin = Stopwatch.GetTimestamp();
        ClockSnapshot snapshot = provider.Sample(now, read);
        long duration = Stopwatch.GetTimestamp() - begin;
        long bytes = GC.GetAllocatedBytesForCurrentThread() - bytesBefore;
        buffer.Add(new(snapshot, duration, bytes));

        if (snapshot.Status == ClockStatus.Faulted)
        {
            stopped = true;
            log.LogError($"Clock probe stopped ({snapshot.Reason}).");
        }
    }

    private static ClockReading ReadClock()
    {
        RunManager? manager = NetworkSingleton<RunManager>.Instance;
        if (manager is null || !manager)
            return new(null, 0, ClockReason.MissingOrDestroyed);

        Scene owner = manager.gameObject.scene;
        Scene active = SceneManager.GetActiveScene();
        if (!owner.IsValid() || !owner.isLoaded || owner.handle != active.handle)
            return new(null, 0, ClockReason.InvalidScene);
        if (!manager.isActiveAndEnabled || !manager.IsSpawned || !manager.runHasStarted)
            return new(null, 0, ClockReason.Inactive);

        GameplayEndManager? ending = NetworkSingleton<GameplayEndManager>.Instance;
        if (ending is null || !ending || !ending.IsSpawned ||
            ending.gameObject.scene.handle != owner.handle || ending.IsEndingRun)
            return new(null, 0, ClockReason.Inactive);

        var run = new RunIdentity(owner.handle, manager.GetInstanceID());
        return new(run, manager.GetCurrentRunTimeInSeconds(), ClockReason.Inactive);
    }

    private void OnDestroy()
    {
        stopped = true;
        provider.Clear(Stopwatch.GetTimestamp());
        if (log is null || buffer.Count == 0)
            return;

        try
        {
            string root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SpellIntelligence", "Bootstrap", "SI-T005");
            string path = Path.Combine(root, $"probe-{startUtc:yyyyMMdd-HHmmssfff}.csv");
            using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
            using var writer = new StreamWriter(stream);
            writer.WriteLine(FormattableString.Invariant($"# start_utc={startUtc:O},total={buffer.Total},skipped_intervals={cadence.Skipped},overwritten={buffer.Overwritten}"));
            writer.WriteLine("elapsed_ms,status,lifecycle,seconds,reason,sampling_ms,allocated_bytes");
            for (int i = 0; i < buffer.Count; i++)
            {
                Sample row = buffer.GetRetained(i);
                ClockSnapshot sample = row.Snapshot;
                double elapsed = (sample.Timestamp - origin) * 1000d / Stopwatch.Frequency;
                double duration = row.Duration * 1000d / Stopwatch.Frequency;
                writer.WriteLine(FormattableString.Invariant($"{elapsed:F3},{sample.Status},{sample.Lifecycle},{sample.Seconds?.ToString("R", CultureInfo.InvariantCulture)},{sample.Reason},{duration:F6},{row.AllocatedBytes}"));
            }
        }
        catch (Exception error)
        {
            log.LogError($"Clock probe export failed ({error.GetType().Name}).");
        }
    }

    private readonly record struct Sample(ClockSnapshot Snapshot, long Duration, long AllocatedBytes);
}
