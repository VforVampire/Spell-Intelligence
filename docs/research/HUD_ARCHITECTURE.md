# HUD architecture

## SI-T018 catalog presentation

The Enemy section is headed `Enemy types (observed)`. Crabling and FleshCrab have fixed two-line positions. The first line shows the sampled effective maximum HP and freshness. The second shows optional cached source contact. Equal extrema render as a single number and differing extrema render as a range. A type with no retained evidence displays `no recent observation`.

The Unity-thread update applies the catalog only for the matching clock lifecycle and scene. The presentation caches both lines by visible values. Repaint checks a cached monotonic deadline and uses an empty fallback once any contributing identity reaches expiry. Expiry handling in Update recomputes the remaining extrema. The paint path reads managed presentation data and uses the same label and GUI state bindings. Two additional rows increase the detail height by 36 layout units. Mission Time keeps the existing compact fallback and Defense retains its fields and independent validity. See the [design preview](SI-T018-HUD-PREVIEW.png) and [technical report](../reports/SI-TR-018.md).

## SI-T016 combined presentation

One host-owned component samples the accepted clock, enemy and defense providers and passes primitive snapshots to presentation. The clock's available run lifecycle gates both sections. Independent unavailable values or provider faults clear only affected rows. Formatting runs after acquisition and retains a fixed set of display strings. Native receiver reads remain in the existing adapters. HUD, enemy and defense diagnostic writers are opt-in. Functional sampling and defense statistics are independent of the marker files.

The Repaint path keeps the original mission clock and adds fixed-position Enemy and Defense labels. The new labels share the existing styles and GUI color restoration. Their content is allocated on first use and reused. Reference detail width is 320 safe-area-scaled pixels. Tight safe areas use the mission clock alone. The design preview illustrates layout with sample values. [Preview](SI-T016-HUD-PREVIEW.png) · [SI-TR-016](../reports/SI-TR-016.md)

With HUD diagnostics enabled, the clock export records section formatting elapsed time and managed bytes in `sections_ms` and `sections_allocated_bytes`. The existing paint ring measures the combined draw. Runtime validation compares steady-state paint and enemy acquisition to 0.25 ms p95, with first-use and later outliers reported separately.

## Historical SI-T006 rendering selection

SI-T006-R01 uses Unity IMGUI in the existing BepInEx-owned Unity component. The preserved generated UnityEngine.IMGUIModule 0.0.0.0 matches SHA-256 `f53720eb376e176b703696d19ef187010f888cbd9d302b35fb8a2f35555e59c0`. The `GUI.Label(Rect, GUIContent, GUIStyle)` binding reaches the game's original label code and its native style draw binding. Repaint filtering, safe-area geometry, and content and style initialization use the same bindings as the reviewed renderer. [Method-level verification](../reports/SI-TR-006.md#10-si-t006-r01-correction-and-independent-review-handoff)

The renderer submits three background-free labels on Repaint. It keeps its GUI style and content objects for reuse and restores GUI color in a finally block. The project submits no input controls. Successful rendering, contrast over gameplay, input isolation and actual allocations await an authorized game test.

The compact upper-left position is provisional. Previous game captures showed progress at top center and game indicators toward the right. Keep clear of the extreme upper-left overlay area. The renderer offsets from the safe-area origin, accounts for IMGUI's top-left coordinates, and scales from a 1920×1080 reference with 0.7–1.5 limits. Very small safe areas suppress drawing. Check legibility, overlap and scaling at the observed game resolutions before accepting placement.

## Source responsibilities

| File | Responsibility |
| --- | --- |
| `MissionClockProvider.cs` | Accepted snapshots, cadence, lifecycle/fault state and ring primitive. Its bytes are unchanged. |
| `ClockProbeComponent.cs` | One host-owned component, one concrete binding and one nominal 4 Hz sampling loop. Feeds snapshots to the presentation model. |
| `MissionClockPresentation.cs` | Pure status, lifecycle and display-second comparison. Formats available values only when the displayed second or presentation state changes. |
| `MissionClockHud.cs` | Passive Repaint-only label drawing from cached presentation text. Acquires no gameplay data. |
| `HudDiagnostics.cs` | Optional bounded clock and render measurements with teardown-only CSV export. |
| `ProbePlugin.cs` | Existing host registration and build gate, including the added pinned IMGUI reference. Plugin version 0.2.0. |

The single registered component is attached through the existing BepInEx host. The same acquisition code and conditions remain in its ReadClock method. Presentation and rendering share the Unity thread. On teardown the component clears the snapshot and stops drawing. A managed rendering error hides the HUD with one log message. Probe lifetime, duplicate avoidance and behavior in the actual renderer still require live confirmation.

Nonnegative finite elapsed seconds are truncated to completed seconds and shown as invariant `MM:SS`, with minutes expanding above 59. Unavailable, faulted or unrepresentable values have no display text. A changed lifecycle invalidates the cached state even when the new time has the same digits. Pause and upgrade should display the current valid snapshot as sampled. The HUD has no estimated time, pause label or extrapolation. Result-screen rounding may differ from truncation.

## Build and offline checks

Use SDK 10.0.400, the prior signed Microsoft.NETCore.App.Ref 6.0.36 and all pinned local references. From the repository root, use the already approved non-synchronized SI-T005 build directory. Distinct artifact names preserve SI-T005 binaries and intermediates.

```powershell
$b = Join-Path $env:LOCALAPPDATA 'SpellIntelligence/Bootstrap'
$work = Join-Path $b 'SI-T005'
$env:DOTNET_CLI_HOME = Join-Path $work 'cli'
$env:NUGET_PACKAGES = Join-Path $work 'packages'
$env:NUGET_HTTP_CACHE_PATH = Join-Path $work 'http-cache'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$core = Join-Path $b 'Package/BepInExPack/BepInEx/core'
$interop = Join-Path $b 'Spell Intelligence - Bootstrap/interop'
$out = Join-Path $work 'artifacts'
$feed = Join-Path $work 'feed'
$probe = 'src/SpellIntelligence.Probe/SpellIntelligence.Probe.csproj'
$test = 'tests/SpellIntelligence.Probe.Offline/SpellIntelligence.Probe.Offline.csproj'
$pn = '-p:ArtifactsProjectName=SpellIntelligence.Probe.SI-T006-R01'
$tn = '-p:ArtifactsProjectName=SpellIntelligence.Probe.Offline.SI-T006-R01'
dotnet restore $probe --source $feed --artifacts-path $out $pn
dotnet build $probe -c Release --no-restore --artifacts-path $out $pn "-p:LoaderCore=$core" "-p:GameInterop=$interop"
dotnet restore $test --source $feed --artifacts-path $out $tn
dotnet build $test -c Release --no-restore --artifacts-path $out $tn
dotnet (Join-Path $out 'bin/SpellIntelligence.Probe.Offline.SI-T006-R01/release/SpellIntelligence.Probe.Offline.dll')
```

## Measurement and runtime plan

Normal HUD initialization allocates no diagnostic rings. For an authorized instrumented run, place `si-t006-hud-diagnostics` in the existing external SI-T005 directory before launch. Only authorized test runs may add this marker. A second optional marker `si-t006-hud-hidden` suppresses drawing while retaining the same provider and presentation calculation. Initial runtime acceptance can use one visible session with two solo missions. A matched hidden session requires separate authorization. Hidden is a modded baseline.

At teardown, diagnostics export at most 8,192 clock and 16,384 paint rows per buffer with explicit overwrite counts. Clock rows have UTC origin, elapsed time, status, lifecycle, seconds, sample work and presentation work. Paint rows time the draw after the Repaint filter and record managed-thread allocations. This excludes other IMGUI events and engine frame cost. Separate startup and first paint from steady state. Use timestamp differences for actual clock cadence. Report both buffer retention and missed intervals. For any whole-frame comparison use independent frame timing and matched visible/hidden conditions. A single measurement establishes neither total frame impact nor statistical equivalence.

After independent review and separate deployment/launch approval, use only the pinned loader and this plugin. The proposed archive inventory has 230 game files, the same six temporary root additions and the same no-regeneration config as SI-T005. Replace the SI-T005 plugin entry with the reviewed HUD build. Recheck source, build, cache marker, all 176 interop hashes, live process state and collisions. Record phase timestamps separately and preserve sanitized HUD screenshots for main menu, missions, pause, upgrade and reset. Compare a synchronized native in-run clock if available or use summary endpoints with the existing limitation.

Pause on a critical loader/render/binding error, unexpected I/O, worsening serialization or gameplay/input interference. After approved exit, preserve approved diagnostics and remove only inventoried additions and identified test output. Verify original root and both game binaries. External references and prior evidence remain in place.

## Observed compatibility failure

The original HUD hid itself after a recorded NotSupportedException while provider sampling continued. No successful paint rows were exported. Offline inspection found the reviewed DrawTexture overload reaches an unstripping-failure stub in the pinned module. The historical log records the exception type only. The R01 build removes that call and awaits independent management review and runtime validation. [Runtime evidence and rollback](../reports/SI-TR-006.md#5-controlled-runtime-test-and-failure)
