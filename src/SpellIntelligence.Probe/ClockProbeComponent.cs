extern alias UnityCore;
extern alias UnityImgui;

using System.Diagnostics;
using UnityImgui::UnityEngine;
using BepInEx.Logging;
using UnityCore::UnityEngine;
using UnityCore::UnityEngine.SceneManagement;

namespace SpellIntelligence;

// The pinned BepInEx host registers and owns this IL2CPP component.
public sealed class ClockProbeComponent : MonoBehaviour
{
    private readonly MissionClockPresentation presentation = new();
    private readonly MissionClockHud hud = new();
    private readonly MissionClockProvider provider = new();
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 3) / 4);
    private HudDiagnostics? diagnostics;
    private EnemyProbe? enemyProbe;
    private readonly Func<ClockReading> read = ReadClock;
    private ManualLogSource? log;
    private int unityThread;
    private bool initialized, stopped, hideHud, renderFault;

    public ClockProbeComponent(IntPtr pointer) : base(pointer) { }

    internal void Configure(ManualLogSource logger, HudDiagnostics? recorder, bool hidden, string? enemyDirectory)
    {
        log = logger;
        diagnostics = recorder;
        hideHud = hidden;
        unityThread = Environment.CurrentManagedThreadId;
        if (enemyDirectory is not null)
        {
            try
            {
                enemyProbe = new EnemyProbe(enemyDirectory);
            }
            catch (Exception error)
            {
                logger.LogError($"Enemy probe initialization failed ({error.GetType().Name}).");
            }
        }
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

        ClockSnapshot snapshot;
        if (diagnostics is null)
        {
            snapshot = provider.Sample(now, read);
            presentation.Apply(snapshot);
        }
        else
        {
            long bytesBefore = GC.GetAllocatedBytesForCurrentThread();
            long begin = Stopwatch.GetTimestamp();
            snapshot = provider.Sample(now, read);
            long end = Stopwatch.GetTimestamp();
            long afterSample = GC.GetAllocatedBytesForCurrentThread();
            presentation.Apply(snapshot);
            diagnostics.RecordClock(new(snapshot, end - begin, afterSample - bytesBefore,
                Stopwatch.GetTimestamp() - end, GC.GetAllocatedBytesForCurrentThread() - afterSample));
        }

        if (snapshot.Status == ClockStatus.Faulted)
        {
            stopped = true;
            log.LogError($"Clock probe stopped ({snapshot.Reason}).");
        }
        enemyProbe?.Observe(now, snapshot, provider.ActiveRun);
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

    private void OnGUI()
    {
        if (log is null || stopped || hideHud || renderFault || presentation.Text is not string text ||
            Environment.CurrentManagedThreadId != unityThread)
            return;

        try
        {
            if (Event.current?.type != EventType.Repaint)
                return;

            if (diagnostics is null)
            {
                hud.Draw(text);
                return;
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            long begin = Stopwatch.GetTimestamp();
            hud.Draw(text);
            diagnostics.RecordPaint(new(begin, Stopwatch.GetTimestamp() - begin,
                GC.GetAllocatedBytesForCurrentThread() - before));
        }
        catch (Exception error)
        {
            renderFault = true;
            log.LogError($"Mission time HUD hidden after a rendering error ({error.GetType().Name}).");
        }
    }

    private void OnDestroy()
    {
        stopped = true;
        provider.Clear(Stopwatch.GetTimestamp());
        presentation.Apply(provider.Snapshot);
        if (enemyProbe is not null && Environment.CurrentManagedThreadId == unityThread)
        {
            try
            {
                enemyProbe.Export(Stopwatch.GetTimestamp());
            }
            catch (Exception error)
            {
                log?.LogError($"Enemy diagnostic export failed ({error.GetType().Name}).");
            }
        }
        if (log is null || diagnostics is null)
            return;
        try
        {
            diagnostics.Export(cadence.Skipped);
        }
        catch (Exception error)
        {
            log.LogError($"Clock HUD diagnostic export failed ({error.GetType().Name}).");
        }
    }
}
