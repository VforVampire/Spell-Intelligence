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
    private readonly CombinedHudPresentation sections = new();
    private readonly MissionClockHud hud = new();
    private readonly MissionClockProvider provider = new();
    private readonly SampleCadence cadence = new((Stopwatch.Frequency + 3) / 4);
    private HudDiagnostics? diagnostics;
    private IntelligenceDetailSwitch? intelligenceSwitch;
    private IntelligenceDetailPresentation? intelligence;
    private SpellIntelligenceDetail? spellIntelligence;
    private IntelligenceView activeDetail;
    private long detailUntil;
    private EnemyProbe? enemyProbe;
    private DefenseProbe? defenseProbe;
    private SpellProbe? spellProbe;
    internal StartupProfiler? Startup;
    private readonly Func<ClockReading> read = ReadClock;
    private ManualLogSource? log;
    private int unityThread;
    private HudHotkeys? hotkeys;
    private bool userHidden;
    private UnityCardText? cards;
    private bool initialized, stopped, hideHud, renderFault, spellDiagnosticsFault;

    public ClockProbeComponent(IntPtr pointer) : base(pointer) { }

    internal void Configure(ManualLogSource logger, HudDiagnostics? recorder, bool hidden,
        string? defenseDirectory, string? catalogDirectory, string? familyDirectory,
        string? spellDirectory, bool readStoredSpells, bool observeUpgrades, string? detailControl, HudPreset preset,
        float hudScale, bool keys, bool observedRate, HudSections shown, float offsetX, float offsetY, float panelOpacity,
        bool gameStyle)
    {
        log = logger;
        hud.Preset = preset;
        hud.UserScale = hudScale;
        hud.Shown = shown;
        hud.Offset = (offsetX, offsetY);
        hud.PanelOpacity = float.IsFinite(panelOpacity) ? Math.Clamp(panelOpacity, 0, 1) : 0;
        diagnostics = recorder;
        hideHud = hidden;
        if (keys && !hidden)
            hotkeys = HudHotkeys.Native();
        if ((detailControl is not null || keys) && !hidden)
        {
            intelligenceSwitch = new(detailControl ?? string.Empty, Stopwatch.Frequency,
                detailControl is null ? static _ => default : IntelligenceDetailSwitch.Read);
            intelligence = new();
            spellIntelligence = new();
        }
        unityThread = Environment.CurrentManagedThreadId;
        try
        {
            enemyProbe = new EnemyProbe();
        }
        catch (Exception error)
        {
            logger.LogError($"Enemy probe initialization failed ({error.GetType().Name}).");
        }
        if (catalogDirectory is not null)
        {
            try
            {
                enemyProbe?.EnableCatalogDiagnostics(catalogDirectory);
            }
            catch (Exception error)
            {
                logger.LogError($"Enemy catalog diagnostic initialization failed ({error.GetType().Name}).");
            }
        }
        if (familyDirectory is not null)
        {
            try
            {
                enemyProbe?.EnableFamilyDiagnostics(familyDirectory);
            }
            catch (Exception error)
            {
                logger.LogError($"Enemy family diagnostic initialization failed ({error.GetType().Name}).");
            }
        }
        try
        {
            defenseProbe = new DefenseProbe(defenseDirectory);
        }
        catch (Exception error)
        {
            logger.LogError($"Defense probe initialization failed ({error.GetType().Name}).");
        }
        try
        {
            spellProbe = new SpellProbe(spellDirectory, readStoredSpells, observeUpgrades, observedRate,
                intelligenceSwitch is not null);
            if (gameStyle && !hidden)
            {
                hud.Skin = new GameSkin(logger.LogInfo);
                cards = new UnityCardText(logger.LogInfo);
                spellProbe.UseCards(cards);
            }
        }
        catch (Exception error)
        {
            logger.LogError($"Spell probe initialization failed ({error.GetType().Name}).");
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

        if (hotkeys is not null)
            PollHotkeys();

        long now = Stopwatch.GetTimestamp();
        if (!cadence.TryTake(now))
            return;

        bool takeDefense = defenseProbe?.Take(now) == true;
        bool takeSpell = !spellDiagnosticsFault && spellProbe?.Take(now) == true;
        bool useReceiver = takeDefense || takeSpell;
        ClockSnapshot snapshot;
        HudDiagnostics.ClockWork clockWork = default;
        RunManager? receiver = null;
        bool profileClock = Startup is not null && Startup.Needs(StartupAnchor.FirstAvailableClock);
        if (diagnostics is null && !profileClock)
        {
            snapshot = useReceiver ? SampleWithReceiver(now, out receiver) : provider.Sample(now, read);
            presentation.Apply(snapshot);
        }
        else
        {
            long bytesBefore = GC.GetAllocatedBytesForCurrentThread();
            long begin = Stopwatch.GetTimestamp();
            snapshot = useReceiver ? SampleWithReceiver(now, out receiver) : provider.Sample(now, read);
            long end = Stopwatch.GetTimestamp();
            long afterSample = GC.GetAllocatedBytesForCurrentThread();
            presentation.Apply(snapshot);
            long presentationEnd = Stopwatch.GetTimestamp();
            long presentationBytes = GC.GetAllocatedBytesForCurrentThread() - afterSample;
            clockWork = new(snapshot, end - begin, afterSample - bytesBefore,
                presentationEnd - end, presentationBytes);
            if (profileClock)
            {
                Startup!.Record(StartupAnchor.FirstClock, begin, end - begin, afterSample - bytesBefore);
                if (snapshot.Status == ClockStatus.Available)
                {
                    Startup.Record(StartupAnchor.FirstAvailableClock, begin, end - begin, afterSample - bytesBefore);
                    Startup.Record(StartupAnchor.FirstAvailablePresentation, end, presentationEnd - end, presentationBytes);
                }
            }
        }

        if (snapshot.Status == ClockStatus.Faulted)
        {
            stopped = true;
            log.LogError($"Clock probe stopped ({snapshot.Reason}).");
        }
        RunIdentity? run = provider.ActiveRun;
        enemyProbe?.Observe(now, snapshot, run, Startup);
        bool measureShared = takeSpell && spellProbe?.Measuring == true;
        SharedDefenseRead shared = defenseProbe?.Observe(now, takeDefense, snapshot, run, receiver, Startup, measureShared) ?? default;
        if (spellProbe is not null && !spellDiagnosticsFault)
        {
            try
            {
                spellProbe.Observe(now, takeSpell, snapshot, run, receiver, takeDefense, shared,
                    defenseProbe?.Snapshot ?? default);
            }
            catch (Exception error)
            {
                spellDiagnosticsFault = true;
                spellProbe.Presentation.Clear();
                spellProbe.Offers?.Clear();
                log.LogError($"Spell diagnostics disabled ({error.GetType().Name}).");
            }
        }
        if (diagnostics is null)
        {
            sections.Apply(snapshot, run, enemyProbe?.Snapshot, defenseProbe?.Snapshot ?? default);
        }
        else
        {
            long allocated = GC.GetAllocatedBytesForCurrentThread();
            long begin = Stopwatch.GetTimestamp();
            sections.Apply(snapshot, run, enemyProbe?.Snapshot, defenseProbe?.Snapshot ?? default);
            diagnostics.RecordClock(clockWork with
            {
                SectionDuration = Stopwatch.GetTimestamp() - begin,
                SectionBytes = GC.GetAllocatedBytesForCurrentThread() - allocated
            });
        }
        if (intelligenceSwitch is { } control && (control.Open || control.Due(now)))
            PrepareIntelligence(now, snapshot, run);
    }

    private void PollHotkeys()
    {
        try
        {
            HudKey key = hotkeys!.Poll();
            if (key == HudKey.Hide)
                userHidden = !userHidden;
            else if (key != HudKey.None && intelligenceSwitch is { } control)
            {
                control.Set(control.Selection.Next(key, spellProbe?.Owned.Length ?? 0));
                // Hide the old panel now; the next sample prepares the new one.
                activeDetail = IntelligenceView.Closed;
            }
        }
        catch (Exception error)
        {
            hotkeys = null;
            userHidden = false;
            log?.LogError($"HUD hotkeys disabled ({error.GetType().Name}).");
        }
    }

    private void PrepareIntelligence(long now, ClockSnapshot clock, RunIdentity? run)
    {
        bool measure = diagnostics is not null;
        long bytes = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        long begin = measure ? Stopwatch.GetTimestamp() : 0;
        try
        {
            intelligenceSwitch!.Sample(now);
            IntelligenceSelection selection = intelligenceSwitch.Selection;
            activeDetail = IntelligenceView.Closed;
            if (selection.View != IntelligenceView.Closed &&
                clock.Status == ClockStatus.Available && run is RunIdentity active && clock.Timestamp <= now)
            {
                long ownerAge = Stopwatch.Frequency + Stopwatch.Frequency / 2;
                long clockAge = 3 * Stopwatch.Frequency / 4;
                detailUntil = clock.Timestamp + clockAge;
                if (now < detailUntil)
                {
                    SpellProbe? spell = spellDiagnosticsFault ? null : spellProbe;
                    if (selection.View == IntelligenceView.Enemy)
                    {
                        spellIntelligence!.Clear();
                        intelligence!.Apply(now, clock, run, enemyProbe?.Snapshot, defenseProbe?.Snapshot ?? default,
                            spell?.Snapshot ?? default, ownerAge, clockAge);
                        intelligence.CacheBlock(now);
                        hud.PrepareIntelligence(intelligence, now);
                    }
                    else if (selection.View == IntelligenceView.Combat)
                    {
                        intelligence!.Clear();
                        spellIntelligence!.Clear();
                        hud.PrepareCombat(spell?.Combat?.Text());
                    }
                    else
                    {
                        intelligence!.Clear();
                        spellIntelligence!.Apply(now, clock, active, selection, spell?.Snapshot ?? default,
                            spell is null ? default : spell.Owned, spell?.DetailBatch ?? SpellStatBatch.PrerequisiteUnavailable,
                            spell?.DetailType, spell is null ? default : spell.DetailStats, ownerAge);
                        hud.PrepareIntelligence(spellIntelligence);
                    }
                    activeDetail = selection.View;
                }
            }
            if (activeDetail == IntelligenceView.Closed)
            {
                intelligence!.Clear();
                spellIntelligence!.Clear();
            }
        }
        catch (Exception error)
        {
            DisableIntelligence(error);
        }
        if (measure)
            diagnostics!.RecordIntelligencePreparation(now, Stopwatch.GetTimestamp() - begin,
                GC.GetAllocatedBytesForCurrentThread() - bytes, activeDetail != IntelligenceView.Closed);
    }

    private HudDiagnostics.DetailPaint DrawIntelligence(HudLayout layout)
    {
        if (activeDetail == IntelligenceView.Closed || !layout.ShowIntelligence)
            return default;
        long now = Stopwatch.GetTimestamp();
        if (now >= detailUntil)
            return default;
        bool measure = diagnostics is not null;
        long allocated = measure ? GC.GetAllocatedBytesForCurrentThread() : 0;
        long begin = measure ? Stopwatch.GetTimestamp() : 0;
        IntelligenceView visible = activeDetail;
        try
        {
            if (visible == IntelligenceView.Enemy)
                hud.DrawIntelligence(layout, intelligence!, now);
            else if (visible == IntelligenceView.Combat)
                hud.DrawCombat(layout);
            else
                hud.DrawIntelligence(layout, spellIntelligence!, visible, now);
        }
        catch (Exception error)
        {
            DisableIntelligence(error);
        }
        // A frame with a partial panel still belongs to the visible workload.
        return new(true, measure ? Stopwatch.GetTimestamp() - begin : 0,
            measure ? GC.GetAllocatedBytesForCurrentThread() - allocated : 0, visible);
    }

    private void DisableIntelligence(Exception error)
    {
        activeDetail = IntelligenceView.Closed;
        intelligence = null;
        spellIntelligence = null;
        intelligenceSwitch = null;
        log?.LogError($"Intelligence detail disabled ({error.GetType().Name}).");
    }

    private ClockSnapshot SampleWithReceiver(long now, out RunManager? receiver)
    {
        RunManager? current = null;
        ClockSnapshot snapshot = provider.Sample(now, () => ReadClock(out current));
        receiver = current;
        return snapshot;
    }

    private static ClockReading ReadClock() => ReadClock(out _);

    private static ClockReading ReadClock(out RunManager? receiver)
    {
        receiver = null;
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
        receiver = manager;
        return new(run, manager.GetCurrentRunTimeInSeconds(), ClockReason.Inactive);
    }

    private void OnGUI()
    {
        StartupProfiler? profiler = Startup;
        if (profiler is not null && Environment.CurrentManagedThreadId == unityThread && profiler.Needs(StartupAnchor.FirstOnGui))
            profiler.Record(StartupAnchor.FirstOnGui, Stopwatch.GetTimestamp(), 0);

        if (Environment.CurrentManagedThreadId != unityThread)
            return;
        if (cards is not null)
            cards.Visible = !userHidden && !renderFault;
        if (log is null || stopped || hideHud || userHidden || renderFault || presentation.Text is not string text)
        {
            hud.Skin?.Hide();
            return;
        }

        try
        {
            bool profileGate = profiler?.WantsPaint == true;
            long gateBegin = profileGate ? Stopwatch.GetTimestamp() : 0;
            bool repaint = Event.current?.type == EventType.Repaint;
            long gateEnd = profileGate ? Stopwatch.GetTimestamp() : 0;
            if (profileGate)
                profiler!.Record(StartupAnchor.FirstEligibleEvent, gateBegin, gateEnd - gateBegin);
            if (!repaint)
                return;
            hud.Skin?.Begin();

            if (!profileGate)
            {
                if (diagnostics is null)
                {
                    hud.Draw(text, sections, spellProbe?.Presentation, spellProbe?.Offers, out HudLayout bareLayout);
                    DrawIntelligence(bareLayout);
                    return;
                }

                long beforePaint = GC.GetAllocatedBytesForCurrentThread();
                long paintBegin = Stopwatch.GetTimestamp();
                bool offersVisible = hud.Draw(text, sections, spellProbe?.Presentation, spellProbe?.Offers, out HudLayout layout);
                HudDiagnostics.DetailPaint extra = DrawIntelligence(layout);
                diagnostics.RecordPaint(new(paintBegin, Stopwatch.GetTimestamp() - paintBegin,
                    GC.GetAllocatedBytesForCurrentThread() - beforePaint), offersVisible, extra);
                return;
            }

            long before = GC.GetAllocatedBytesForCurrentThread();
            long begin = Stopwatch.GetTimestamp();
            bool detail = profiler!.BeginPaint(repaint, gateBegin, gateEnd, begin);
            bool returned = false, profileOffersVisible = false;
            HudDiagnostics.DetailPaint profileExtra = default;
            try
            {
                profileOffersVisible = hud.Draw(text, sections, spellProbe?.Presentation, spellProbe?.Offers,
                    out HudLayout profileLayout, detail ? profiler : null);
                profileExtra = DrawIntelligence(profileLayout);
                returned = true;
            }
            finally
            {
                long end = Stopwatch.GetTimestamp();
                long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
                if (detail)
                    profiler!.FinishPaint(begin, end, allocated, returned);
                if (returned)
                    diagnostics?.RecordPaint(new(begin, end - begin, allocated), profileOffersVisible, profileExtra);
            }
        }
        catch (Exception error)
        {
            renderFault = true;
            log.LogError($"Spell Intelligence HUD hidden after a rendering error ({error.GetType().Name}).");
        }
        finally
        {
            // Non-repaint events return before Begin, so only a repaint may retire unused slots.
            if (Event.current?.type == EventType.Repaint)
                hud.Skin?.End();
        }
    }

    private void OnDestroy()
    {
        stopped = true;
        provider.Clear(Stopwatch.GetTimestamp());
        presentation.Apply(provider.Snapshot);
        sections.Apply(provider.Snapshot, null, default, default);
        if (Startup is not null && Environment.CurrentManagedThreadId == unityThread)
        {
            try
            {
                Startup.Export();
            }
            catch (Exception error)
            {
                log?.LogError($"Startup diagnostic export failed ({error.GetType().Name}).");
            }
        }
        if (enemyProbe is not null && Environment.CurrentManagedThreadId == unityThread)
        {
            try
            {
                enemyProbe.Export();
            }
            catch (Exception error)
            {
                log?.LogError($"Enemy catalog export failed ({error.GetType().Name}).");
            }
            try
            {
                enemyProbe.ExportFamily();
            }
            catch (Exception error)
            {
                log?.LogError($"Enemy family export failed ({error.GetType().Name}).");
            }
        }
        if (defenseProbe is not null && Environment.CurrentManagedThreadId == unityThread)
        {
            try
            {
                defenseProbe.Export(Stopwatch.GetTimestamp());
            }
            catch (Exception error)
            {
                log?.LogError($"Defense diagnostic export failed ({error.GetType().Name}).");
            }
        }
        if (spellProbe is not null && Environment.CurrentManagedThreadId == unityThread)
        {
            try
            {
                spellProbe.Observe(provider.Snapshot.Timestamp, false, provider.Snapshot, null, null, false, default);
                spellProbe.Export();
            }
            catch (Exception error)
            {
                log?.LogError($"Spell diagnostic export failed ({error.GetType().Name}).");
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
