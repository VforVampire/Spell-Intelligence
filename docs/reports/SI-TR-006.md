# SI-TR-006 | First Functional HUD & Mission Clock Presentation

2026-12-02 · Phase 1 to Phase 2 transition · **ACCEPTED — SI-AR-006, 96/100 SCOPED**

## 1. Summary and previous milestone

SI-AR-005 accepted SI-T005 at 96/100 for the tested solo scope. SI-CR-005 is the separate 93/100 source review. The reviewed SI-T005 milestone is local commit `7f0822a5db260721e4f1957c30a7414f0405f284`, parent `ad3f958d37ddb424cc73e655a5ce5c1287296ed9`, with message `feat: validate read-only mission clock provider`.

Both retained SI-T005 hashes matched and all 1,570 samples were verified. The accepted evidence remains scoped. AC-06 is partial for continuous in-run absolute accuracy. The final 43-sample plateau and three sample-cost spikes have no established cause. [Prior validation and acceptance](../research/RUNTIME_CLOCK_VALIDATION.md)

SI-CR-006 completed independent source review at 94/100. The owner approved controlled temporary deployment and rollback. The single authorized launch reached the first solo mission, where the renderer failed closed. Test stopped and rollback was verified.

## 2. Environment and architecture

The game is Steam app 2904000 build 27031902, Windows x64 IL2CPP, Unity 6000.0.74f1. GameAssembly and metadata SHA-256 values matched the previous evidence. All 176 preserved interop files and the generation marker matched their records. The relevant loader assemblies matched archive inventory. The pinned environment is BepInEx 6.0.0-be.788, Il2CppInterop 1.5.3, packaged .NET 6.0.7 and SDK 10.0.400. The local signed targeting package and loader archive hashes matched. Neither new dependencies nor external build locations were needed.

The HUD uses passive IMGUI drawing in the established host-owned component. It is hidden for unavailable and faulted snapshots. It shows whole elapsed seconds in non-wrapping MM:SS and refreshes formatted text when the display or lifecycle changes. Top-left placement and scale are provisional pending runtime review. The accepted MissionClockProvider.cs is byte-identical, with SHA-256 `4938d2b4c59127860fd70eabfc58af8b28d5b446cb4e8c8010aba1451bde0eb3`. The concrete ReadClock acquisition body is also unchanged. The renderer has no gameplay binding. [Architecture and performance plan](../research/HUD_ARCHITECTURE.md)

## 3. Offline verification

The Release net6.0 plugin and net10.0 offline runner each built with 0 warnings and 0 errors using the approved local feed. Deterministic tests passed for existing validity, lifecycle, cadence, fault and diagnostic overwrite coverage. New checks passed for zero, second/minute transitions, durations above 59 minutes, duplicate updates, same digits on a new lifecycle, hidden and faulted transitions, and invalid or unrepresentable values.

Compiled identity `SpellIntelligence.Probe, Version=0.2.0.0, Culture=neutral, PublicKeyToken=null`, BepInEx plugin version 0.2.0. DLL size 28,672 bytes. SHA-256 `ac2b3f0a530b869649c0b3c7f3e5024abd873b4ad59718a13da560419f1a5b67`. No native imports. All 74 distinct framework member keys matched against the packaged .NET 6.0.7 implementation metadata. The underlying reference signatures compiled cleanly. The metadata screen does not execute the game or establish render compatibility.

The assembly references the prior BepInEx.Core and BepInEx.Unity.IL2CPP 6.0.0.0, Il2CppInterop.Runtime 1.5.3.0, Il2Cppmscorlib 4.0.0.0 and build-matched UnityEngine.CoreModule, Unity.Netcode.Runtime and Runtime 0.0.0.0, plus the pinned UnityEngine.IMGUIModule 0.0.0.0. Framework assembly versions are 6.0.0.0. No bundled references are part of the proposed plugin deployment.

Portable PDB identities and stamps matched the existing DLL debug records. Their repository document SHA-256 checksums matched the current C# files for both builds. The manifest records project file hashes separately. The accepted SI-T005 DLL hash was rechecked after building and remains `bff50eb9c8d70e703caebd3d28c51898887d76549fb5284a8084964c8d17cda7`.

## 4. Source review and proposed deployment

Changes are limited to the existing plugin and component routing, new presentation, drawing and optional diagnostics files, project references, focused tests, and SI-T006 documentation. The source-only review archive includes the proposed 230-file inventory with relative destinations, sizes and SHA-256 hashes. It reuses the prior loader payload and existing isolated cache config with regeneration disabled. The only proposed plugin is the HUD-capable DLL. No Unity DLL is added to the game folder. The authorized external diagnostics marker was recorded as a zero-byte temporary entry in si-t006-predeployment-baseline.json. The hidden marker was absent.

The review ZIP and all 13 member hashes were rechecked. The seven C# and two project files matched the reviewed archive. Both portable PDBs matched their DLL identities and compiled document hashes. The 230 reviewed paths matched the previous inventory. The 229 non-plugin entries retained identical lengths and hashes. The sole changed DLL is the 28,672-byte HUD build at version 0.2.0.0.

The game and its bootstrapper were closed. The original root matched the restored SI-T005 baseline. The build, both original fingerprints, all 176 interop DLLs, the IMGUI module and the generation marker matched. All 230 file targets and six root additions were collision-free. Creation was exclusive and all deployed file lengths and hashes matched. Only the HUD plugin is present and patchers is empty. Regeneration is disabled. The original root files and both game fingerprints matched after deployment. The owner authorized removal of the temporary additions and diagnostic marker after process exit.

Separate owner approval authorized one Steam process and owner-operated solo play with visible HUD and diagnostics. SI-CR-006 carries forward actual IMGUI compatibility, legibility, placement, resolution, input isolation, duplicate prevention, render/presentation cost, managed and native allocations, buffer retention, and the Unity serialization-layout diagnostic. The paint buffer retains at most 16,384 rows and may overwrite early measurements. Report retained duration and overwrite count. The draw timer excludes parts of the callback, instrumentation and engine cost. Whole-frame impact remains a separate measure. The architecture guide describes the planned visual and timing evidence. Actual observations and remaining limitations follow below. The objective countdown remains D. UNKNOWN.

## 5. Controlled runtime test and failure

One authorized Steam launch began at 18:10:40 Europe/Istanbul. The loader initialized, preloaded 176 preserved interop assemblies, loaded Spell Intelligence 0.2.0 and completed the chainloader. The sanitized log records no fatal, cache regeneration or Unity dependency download. The earlier scripted-object serialization error (52 read, 3660 expected) recurred once. Its relationship to the renderer remains unestablished.

| Phase | Observation |
| --- | --- |
| Main menu | Captured at 18:11:23.443. HUD absent, as intended outside active gameplay. |
| Lobby / transition | At 18:11:59.226 a transition screen was captured for observation. The individual solo lobby was not confirmed. |
| First solo mission | The provider acquired lifecycle 1 at 18:12:01.205, with 0.016665101 s. The HUD logged one rendering NotSupportedException and latched hidden. Gameplay at 18:12:19.386 showed no clock while available samples were present. |
| Progression and exit | 109 available samples extended to 17.829357 s. The next lifecycle was unavailable with no stale seconds. The owner was asked to stop the planned sequence and exit normally. |
| Pause, upgrade, second mission | Stopped at the rendering gate. No runtime HUD evidence for these phases. |
| Process exit | Steam tracked exit code 0 at 18:12:50. One clock CSV was exported. No paint CSV was emitted. |

The display was never observed in a valid run. MM:SS presentation, placement, contrast, resolution scaling, duplicate behavior and active-HUD input isolation remain unverified. No independent synchronized timer or mission-summary endpoint was recorded. Continuous in-run absolute accuracy remains partial from SI-T005. The objective countdown remains D. UNKNOWN.

### Binding diagnosis

The game log records the exact error `Mission time HUD hidden after a rendering error (NotSupportedException).` The deployed renderer calls a generated `GUI.DrawTexture` overload whose forwarding path ends in a throwing interop stub. The runtime record contains only the exception type. Section 9 documents the compiled call site, the throwing body and the candidate render paths identified offline.

## 6. Performance and retention

The exported clock CSV contains 416 rows (109 available, 307 unavailable, no faulted rows). Retained elapsed time spans 11.969 to 121.818 s, or 109.849 s between first and last sample. Zero clock rows were overwritten. The scheduler reported five skipped intervals. Independently, timestamps give 3.778 Hz mean interval frequency, median 256.386 ms, p95 271.384 ms and max 871.949 ms.

| Metric | All 416 rows median / p95 / max | 108 active rows after first valid acquisition median / p95 / max |
| --- | --- | --- |
| Clock sample work (ms) | 0.0034 / 0.0308 / 12.7645 | 0.02405 / 0.0389 / 0.0705 |
| Presentation work (ms) | 0.0001 / 0.0072 / 1.3776 | 0.0001 / 0.0107 / 0.1255 |
| Clock managed allocation (bytes) | 0 / 0 / 72,040 | 0 / 0 / 0 |
| Presentation managed allocation (bytes) | 0 / 0 / 3,568 | 0 / 32 / 32 |

P95 uses nearest rank. Both measured p95 work values were below 0.25 ms. The first observation, first inactive acquisition and first valid acquisition were the largest clock work events (10.3068, 12.7645 and 6.5655 ms). Their causes are unknown. The first valid presentation update cost 1.3776 ms. The steady-active slice still reflects a hidden HUD after renderer failure. Paint diagnostics write rows only after successful draws. With no paint export, paint work, actual paint frequency, paint allocation and buffer overwrite are unmeasured. No inference about engine frame cost or native allocation follows. No hidden-HUD benchmark ran.

## 7. Evidence and rollback

A separate sanitized UTC observation file records capture time bounds. Retained screenshots show the empty main-menu location and missing HUD during the first active mission, with no account-identifying overlays.

All files below reside in `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005`.

| File | SHA-256 |
| --- | --- |
| `si-t006-clock-20261202-151045334.csv` | `f4d4ebb90546e8ba5f738dff885e393338a521c60fcf78b3af6d3ff02f274e61` |
| `si-t006-phase-observations.json` | `41a6f1ae6d3384df52b542274e0a19b3dd9c543307ef541b59c9961ba8d01c63` |
| `si-t006-runtime-sanitized.json` | `2ea4bb64e4b59346717a6dba50060f13b06c045d6490462f1b80265157f9da5d` |
| `si-t006-01-main-menu.jpg` | `dbaf19029d3012a03c784ec8953a6ab51002203591d4ef033595e7db14a359f4` |
| `si-t006-02-hud-absent-in-run.jpg` | `c35d963363dfb3649d8dcf0fe76716240c2a84c85027ef2b891029da1a3918a7` |

After exit, 230 inventoried additions and the three identified temporary outputs were removed individually (loader log, native error log, chainloader cache), followed by empty directories and the zero-byte diagnostics marker. All nine original root entries and file hashes matched. GameAssembly and global metadata matched the original SHA-256 fingerprints. All 176 preserved interop DLLs and the marker matched. The checked Steam launch options remained unpopulated. Existing prior evidence and new approved diagnostics were preserved. Ordinary gameplay persistence is independent of this binary rollback.

## 8. Original test acceptance snapshot

| Criterion | Result | Evidence |
| --- | --- | --- |
| AC-01 | Satisfied | SI-T005 scoped acceptance at 96/100 committed. |
| AC-02 | Satisfied | Pinned game, loader, interop and cache matched before launch and as applicable after rollback. |
| AC-03 | Satisfied | Provider and gates unchanged. Single clock stream produced expected availability transitions. |
| AC-04 | Blocked | Generated DrawTexture call chain reaches a throwing stub. |
| AC-05 | Satisfied | Existing and new pure offline tests passed. |
| AC-06 | Satisfied | net6.0 build and SI-CR-006 independent review at 94/100. |
| AC-07 | Blocked | Visible HUD failed in the first mission. Remaining gameplay phases stopped. |
| AC-08 | Partial | Outside-run hiding and graceful process exit observed. Display readability, placement, scaling and active input isolation unverified. |
| AC-09 | Partial | Clock/presentation metrics, failure diagnostics and verified rollback retained. Paint evidence unavailable. |
| AC-10 | Satisfied for proposal | Focused renderer compatibility correction and renewed independent review proposed. |

## 9. SI-T006-R01 offline render compatibility investigation

### Root cause and provenance

VERIFIED from the reviewed plugin, the preserved interop assemblies and read-only native disassembly of the fingerprint-matched game build 27031902. The inspected `SpellIntelligence.Probe.dll` matches the deployed 0.2.0.0 artifact in §3. The generated `UnityEngine.IMGUIModule.dll` SHA-256 is `f53720eb376e176b703696d19ef187010f888cbd9d302b35fb8a2f35555e59c0`. The generated `UnityEngine.CoreModule.dll` SHA-256 is `4a5bdbf42b19fd54828c456d8ee70dc5b51be03608f9f29d24b28ffebf68db2c`. An in-memory adaptation of the project PE inspection helper checked the original GameAssembly and metadata SHA-256 fingerprints before decoding bodies with the existing Capstone 4 toolchain. Tokens below are local to their respective module and layer. Native addresses are GameAssembly RVAs.

- Compiled `MissionClockHud.Draw(string)` (plugin MethodDef `0x06000011`) calls MemberRef `0x0A000062` at `IL_0285`. The binding is `GUI.DrawTexture(Rect, Texture, ScaleMode, bool, float, Color, float, float)` in the generated IMGUI module, MethodDef `0x060000F6`. The last two parameters are the scalar border width and radius.
- Following actual IL `call` operands gives `0x060000F6 → 0x060000F7 → 0x060000F8 → 0x060000F9 → 0x060000FB`. The intermediate overloads expand scalar borders to `Vector4`, supply the default smooth-corners flag and pass the single color to the four-color overload. The path reaches the last overload whenever the preceding helpers return.
- MethodDef `0x060000FB` has the signature `void DrawTexture(Rect, Texture, ScaleMode, bool, float, Color, Color, Color, Color, Vector4, Vector4, bool)`. Its complete IL is `IL_0000 ldstr "Method unstripping failed"`, `IL_0005 newobj System.NotSupportedException::.ctor(string)`, `IL_000A throw`, followed by unreachable `IL_000B ret`. The bytes are `72 B6 0F 00 70 73 D6 00 00 0A 7A 2A`.
- This call target throws in generated managed interop before any native texture draw. No original `GUI.DrawTexture` definition was found in the installed build's IMGUI metadata, and the inspected helpers forward to the reconstructed overload family. DERIVED for the historical run, this is the identified cause consistent with the recorded exception type and absence of a successful paint. The original runtime record lacks a stack trace and exception message, so attribution of that event is inferential. OBSERVED during the test, the Unity serialization-layout error occurred once. Its relationship to the HUD exception remains UNKNOWN.

### Render API compatibility matrix

| Priority | Candidate | Method-body evidence | Classification |
| --- | --- | --- | --- |
| 1 | Other `GUI.DrawTexture` overloads | The two- through five-argument forms (`0x060000F2–F5`) forward to `F6`. The five-argument form reads `GUI.color` first, so tinting with global color still reaches the same stub. The tinted three border variants and nine-argument form are the `F6–F9` chain above. The 11-argument four-color form (`FA`) calls `FB` directly. These ten bodies are the full overload family in the preserved module. | VERIFIED throwing endpoint across the family. Reject all inspected overloads. |
| 2 | `GUI.Box(Rect, string)` or `GUI.Box(Rect, GUIContent, GUIStyle)` | Generated `0x060000A0/A1` invoke original `0x06000075/76` (RVAs `0x03901BD0/0x03901730`). The string form calls `GUIContent.Temp(string)` and uses the active skin's box style before calling the explicit-style path. The generated two-argument content form (`0x06000100`) also reads `s_Skin` and `GUISkin.box` (`0x06000327`) before calling `A1`. The explicit-style native path checks the GUI context, requests a control ID, checks the repaint event and mouse position, reads hot and keyboard control, and calls `GUIStyle.Draw` (original `0x06000160`, RVA `0x038F9970`) with routes to `Internal_Draw2_Injected` and `Internal_Draw_Injected`. | Statically viable. Actual skin appearance, render success and input isolation are unresolved. Adds IMGUI control bookkeeping to a passive display. Reserve for a separate review if text contrast proves inadequate. |
| 3 | `GUI.Label(Rect, GUIContent, GUIStyle)` only | Compiled MemberRef `0x0A000063` is already used for all three labels. Its generated body (`0x0600009F`) marshals the cached objects and uses `il2cpp_runtime_invoke`. The native path resolves through `CheckOnGUI` and `DoLabel` to `Internal_Draw_Injected` in the repaint branch. The existing renderer reaches these call sites only after the failing panel draw returns. | Preferred statically viable candidate. First successful paint, visual quality and input isolation remain unresolved. |
| 4 | Project-owned retained-mode UI | A separate UI object lifecycle, rendering and teardown path would require its own binding review. | Deferred because label-only IMGUI is statically viable. |

### Complete proposed label path

The retained calls below were inspected as generated IL bodies. For the token-based bridges, the native targets were matched through the generated static initializer and the original code-generation module. `il2cpp_runtime_invoke` and native internal-call dispatch leave engine behavior for the controlled retest.

| Step | Calls and evidence |
| --- | --- |
| Repaint gate | Existing `ClockProbeComponent.OnGUI` checks presentation availability, stop and fault flags and the Unity thread. It reads `Event.current` and `Event.type` (generated `0x06000031/18`, original `0x06000030/17`). The latter resolves `Event::get_type_Injected`. The renderer runs on Repaint. |
| Position and scale | `Screen.safeArea` (Core generated `0x06000B7D → 0x06000B8D`) invokes a delegate assigned by `ResolveICall` for `UnityEngine.Screen::get_safeArea_Injected`. The name exists in the installed UnityPlayer binary. The lookup and call remain runtime-dependent. `Screen.height` (generated `0x06000B5A`, original `0x06000533`) reaches `Screen::get_height`. Core `Rect` constructor and `x`, `width`, `height` and `yMax` getters (generated `0x06000A16/1B/27/29/33`) bridge to native geometry bodies. |
| Cached content | `GUIContent(string)` and `GUIContent()` (generated `0x060001C2/C1`, original `0x060000A0/9F`) allocate and bind the IL2CPP objects. The string constructor forwards to the original three-argument constructor (`0x060000A2`). `GUIContent.text` (generated `0x060001BA`, original `0x06000098`) updates the cached clock content only when the display text changes. Constructor and setter paths include native `set_textWithWhitespace` (`0x0600009A`). No skin style, temporary content or tooltip is requested by the proposed renderer. |
| Cached styles | `GUIStyle()` (generated `0x060003E2`, original `0x06000141`) allocates the object and invokes `GUIStyle::Internal_Create`. `GUIStyle.normal` (generated `0x060003E6`, original `0x06000145`) uses the `GetStyleStatePtr_Injected` binding and `GUIStyleState.GetGUIStyleState`. `GUIStyleState.textColor` (generated `0x060003A0`, original `0x06000105`) and `GUIStyle.fontSize` (generated `0x060003CA`, original `0x06000129`) reach their respective injected bindings. The color constructor (Core generated `0x06001A8B`, original `0x06000B7F`) has a native body. Styles remain renderer-owned and cached. |
| GUI color | Keep the `GUI.color` read, set to `Color.white` and restoration in `finally` to preserve the existing label colors independent of incoming tint. Generated IMGUI `0x0600008B/8C` invoke original `0x0600005F/60`, which dispatch the color getter and setter bindings. Core `Color.white` (generated `0x06001A9F`, original `0x06000B93`) has a native body. |
| Draw and exit | `GUI.Label` (original `0x06000074`, RVA `0x03902D30`) calls `CheckOnGUI` (original `0x060001CD`, RVA `0x038FF320`, backed by `get_guiDepth`) and `DoLabel` (original `0x06000077`, RVA `0x03902060`). `DoLabel` checks event type, reads pointer position for hover and dispatches the style draw through the inlined `GUIStyle.Internal_Draw_Injected` route at RVA `0x0390222F`. The additional clip and tooltip path is conditional on hover and nonempty tooltip content. The project supplies no tooltip. The outer component retains its existing fail-closed latch and successful-return paint instrumentation. |

### Recommended source changes after management approval

Change only `src/SpellIntelligence.Probe/MissionClockHud.cs`. Remove the `Panel` color field, the `Texture2D` background field and `Texture2D.whiteTexture` lookup, the panel rectangle and the `GUI.DrawTexture` call. Keep the label rectangles and offsets, cached styles and content, scale policy, text colors, scoped GUI color restoration and the three existing `GUI.Label` calls. This removes the failing call and its texture dependency while preserving the HUD's placement, identity, caption and elapsed-time presentation. Contrast over bright and moving scenes becomes a specific runtime acceptance check.

The proposal requires no changes to the accepted `MissionClockProvider`, concrete `ReadClock` body, scene or lifecycle gates, nominal 4 Hz sampling cadence, MM:SS formatting, diagnostics or fail-closed handling. It adds no fallback, input control, gameplay patch, dependency or project reference.

### Required verification and remaining uncertainties

1. After source approval, build with the existing isolated net6.0 toolchain and rerun the pure offline suite. Verify the accepted provider SHA-256, compare `ReadClock` with the accepted commit and verify the presentation, lifecycle and cadence diff is empty. Match the new DLL and PDB to the reviewed source, record the new hash and check framework references against the packaged .NET 6.0.7 host. Decode the replacement DLL to verify the three exact label calls and state restoration, with no panel, texture getter or `DrawTexture` references. Repeat the exact compatibility and deployment inventory review with the replacement artifact.
2. After separate deployment and launch approval, run one visible-HUD diagnostic Steam session with two owner-operated solo missions. Verify the first valid repaint, menu and lobby hiding, MM:SS and progression, pause and resume, a naturally occurring upgrade, exit and return to menu, and a fresh second-run clock with no duplicate HUD or stale time. Observe readability over bright and moving scenes, placement, supported resolution changes within scope, hover and input isolation. Capture minimal sanitized visual and timestamped phase evidence. Evaluate clock readings only over the interval supported by independent observations.
3. Record initialization and steady-state clock, presentation and paint timings and managed allocations separately. Evaluate measured clock and presentation p95 against the provisional 0.25 ms targets. Report actual sample and paint frequencies, overwrite counts and retained time coverage separately from skipped intervals. Instrumented draw time covers only the measured code. Native allocations and whole-frame overhead require independent evidence. Monitor the pre-existing serialization-layout diagnostic and stop on the established failure conditions. After graceful exit, preserve and hash the exports, remove the approved temporary additions and marker, and verify the original root and game fingerprints.

UNKNOWN until the controlled retest are the live `OnGUI` context through a completed label paint, runtime internal-call resolution, GUI style and font behavior, legibility without the panel, input isolation and diagnostic coverage. The current investigation stops at the native engine binding boundary. The preserved signatures, compiled references and native call paths support selecting a candidate for a test.

### Investigation closure

At the investigation checkpoint, all nine reviewed source and project files matched the original review archive. The provider SHA-256 matched §2, the concrete `ReadClock` declaration and body matched the accepted SI-T005 commit, and the five retained runtime evidence hashes in §7 matched. Management subsequently approved the rendering-only source correction below.

## 10. SI-T006-R01 correction and independent review handoff

Only `MissionClockHud.cs` changed among the nine reviewed source and project files. The focused diff removes five lines for the background color, cached texture, white-texture lookup, panel rectangle and `GUI.DrawTexture` call. The three label calls, placement, sizing, colors, cached styles and content, and scoped GUI color restoration remain. The provider, concrete `ReadClock`, lifecycle gates, nominal 4 Hz scheduling, Repaint filtering, diagnostics and fail-closed behavior retain their reviewed source bytes.

### Build and source correspondence

| Artifact or check | Result |
| --- | --- |
| Plugin and offline runner | SDK 10.0.400, isolated Release builds for net6.0 and net10.0 respectively, each with 0 warnings and 0 errors. Restore used the existing local feed with Microsoft.NETCore.App.Ref 6.0.36. |
| Existing offline tests | PASS for provider, cadence, diagnostic overwrite, HUD formatting and presentation state. |
| Plugin identity | `SpellIntelligence.Probe, Version=0.2.0.0, Culture=neutral, PublicKeyToken=null`, 28,672 bytes, MVID `583605a6-e5f7-4fe9-90b3-bdbc2fce24b7`. |
| Plugin SHA-256 | `36b93c035d3047ec31c16a500740058dfe8021917ccded4fbff207aff47543b5`. |
| Runner SHA-256 | `7fc0b6d1ee0aad18d12b4460582a67e6bc46d7077967b75478b2b92e9dc27645`. |
| Source correspondence | DLL CodeView GUIDs and stamps match the portable PDBs. PDB SHA-256 document hashes match all six plugin and all three runner repository sources, including the shared provider and presentation sources. Both project files match the original reviewed bytes. |
| Dependencies | Assembly reference identities match the original analyzed DLL. Signature-level MemberRef comparison found only the removal of `GUI.DrawTexture` and `Texture2D.get_whiteTexture`. The framework reference surface is unchanged from the plugin previously checked against .NET 6.0.7. No native imports. |

### Rebuilt render path

The rebuilt `MissionClockHud.Draw` (`0x06000011`) uses the exact remaining call chain documented in §9. The unchanged `OnGUI` gate reads `Event.current` and `Event.type` and enters drawing on Repaint. The rebuilt body retains Screen and Rect geometry, cached `GUIContent` and `GUIStyle` construction, style state and font setters, text updates and GUI color save and restoration. The calls at `IL_0258`, `IL_026B` and `IL_027E` use MemberRef `0x0A000061` for `GUI.Label(Rect, GUIContent, GUIStyle)`. It resolves to preserved IMGUI MethodDef `0x0600009F`, which invokes original method `0x06000074` at RVA `0x03902D30`. That path uses `CheckOnGUI` and `DoLabel` and reaches the `GUIStyle.Internal_Draw_Injected` binding. GUI color is restored at `IL_0287` in the compiled finally handler.

The inspected renderer has no reachable edge to generated MethodDef `0x060000FB`. The pinned interop assemblies retain the original hashes, and the save/restore, content, style, event and geometry paths introduce no new bindings. This is static evidence. Successful label rendering, contrast, input isolation and diagnostics still require the controlled retest in §9. The failed test's exact exception stack remains unverified.

### Review package

`SpellIntelligence_SI-T006_R01_REVIEW.zip` contains the reviewed source layout, focused diff, build definitions, existing offline tests, this report, architecture notes, a hash manifest and the sanitized deployment inventory. All 230 relative destinations and all 229 non-plugin entries match the prior reviewed inventory. The plugin entry has the R01 hash and verified length. The inventory is a review proposal. The original review package, failed-test evidence and rollback records were preserved.

AC-04 and AC-07 remain blocked pending successful runtime validation. SI-T007 is unstarted.

## 11. SI-CR-006-R01 review and verified temporary deployment

Management recorded the independent R01 review at 97/100 and approved supervised retest deployment and scoped rollback. The original SI-CR-006 score of 94/100 stays in the historical record. The reviewed archive SHA-256 is `0f14fde724377a168f4bed66b2951fdb64911832a01986d6a5ebc3c811343b24`. ZIP integrity, all 14 manifest-listed hashes and the nine source and project files were rechecked. The deployed inventory SHA-256 is `899ab0f0f594ec654d488579a5ed29fc718f32da14824771b88188a642dc0244`. The sole plugin is `SpellIntelligence.Probe.dll` 0.2.0.0, 28,672 bytes, with the R01 hash in §10.

The game and bootstrapper were closed. All 230 inputs passed length and SHA-256 checks. All 230 destinations and the six root additions were collision-free immediately before write. Every deployed file was created exclusively and reverified against the inventory. The approved configuration disables interop regeneration. Patchers is empty. All 176 interop DLLs, the pinned IMGUI reference, the generation marker and the cached Unity 6000.0.74 archive matched. Both companion cache databases retained their preflight hashes.

The nine original root entries, Steam build 27031902 and the original GameAssembly and metadata SHA-256 fingerprints matched before and after deployment. Previous runtime evidence and rollback records retained their SHA-256 values. The visible diagnostic marker `si-t006-hud-diagnostics` was created exclusively at zero bytes. The hidden marker was absent. Steam launch settings were untouched and the game remained closed.

The R01 rollback baseline and verified inventory are recorded as `si-t006-r01-predeployment-baseline.json` and `si-t006-r01-deployment-inventory.json` in the approved external SI-T005 directory. The baseline includes the temporary marker, exact created directories and original root checks. Use these R01 records for the scoped rollback after the game is closed.

The launch and solo gameplay received separate owner approval. Results follow in §12.

## 12. R01 controlled runtime retest

### Functional observations

The pre-launch gate reverified the 230 deployed files, preserved cache, visible-only diagnostic marker, original evidence and closed game/bootstrapper. Steam launched one game process at 19:08:35 Europe/Istanbul and recorded exit code 0 at 19:19:27. The pinned loader preloaded 176 interop assemblies and completed chainloader startup with Spell Intelligence 0.2.0. Both solo missions ran in the same game process under owner control.

| Phase | OBSERVED result |
| --- | --- |
| First render gate | At 19:10:18.032–19:10:18.104 the natural upgrade screen displayed the identity, caption and a valid `00:04` clock. The log had no rendering exception. Successful paint records covering both missions were confirmed after teardown. The early capture establishes visible rendering at that instant. The buffer overwrote the earliest paint rows. |
| Gameplay and upgrade | Clock readings advanced from `00:04` through `00:15`, `00:23`, `00:40` and `01:41`. Two upgrade observations about 11 seconds apart showed `00:15`. Selections and ordinary solo play progressed. |
| Pause and resume | The pause menu showed `02:02` at 19:13:02 and again 10.5 seconds later. After resume the active HUD showed `02:12`. The native objective countdown occupied a separate top-center region. |
| First results and solo lobby | HUD absent on the first result screen and in the solo lobby. The original game result screen displayed `03:16`. The provider's last valid sample was 196.14658 s before an unavailable sample with no carried value. |
| Second mission and exit | One HUD displayed `00:02` early in the second run. Its first valid sample was 0.083336 s under a new lifecycle. The game result screen displayed `00:18` and the last sampled value was 17.9544 s before the provider cleared. HUD absent on the final result screen and main menu. |

The three labels were distinguishable without a backdrop in observed 1920×1080 frames. The smaller identity text had lower contrast on variable terrain. No duplicate or overlap with pause, upgrade, progression or objective UI was seen. Ordinary movement, upgrade selection and menu navigation proceeded across the sampled scenarios. Additional resolutions, hover cases and exhaustive input isolation remain untested. The native result readings support endpoint comparisons at display precision. The test had no synchronized independent in-run clock. The previous test's exact exception stack remains unverified.

The Unity serialization-layout diagnostic recurred once with 52 bytes read and 3660 expected. No rendering exception, diagnostic export error, critical error, interop regeneration or Unity dependency request was recorded. No impact from the serialization diagnostic was observed in the tested phases. Its cause and relationship to the plugin remain unresolved.

### Performance and retention

The clock export retained all 2,411 rows (1,726 available, 685 unavailable, zero faulted) over 627.062 s. The measured sample rate was 3.843 Hz. Observed intervals had median 255.683 ms, p95 267.020 ms and max 1513.059 ms. The scheduler separately reported 13 skipped intervals.

| Work and measured allocation | Median | p95 | Max |
| --- | ---: | ---: | ---: |
| Clock sampling (ms) | 0.0216 | 0.0309 | 9.6384 |
| HUD presentation (ms) | 0.0001 | 0.0044 | 1.2602 |
| Retained IMGUI draw work (ms) | 0.0628 | 0.1073 | 0.8787 |
| Clock managed bytes | 0 | 0 | 71,896 |
| Presentation managed bytes | 0 | 32 | 2,744 |
| Retained IMGUI draw managed bytes | 0 | 0 | 0 |

Both clock and presentation p95 values met the provisional 0.25 ms targets. Nearest-rank p95 is used. The initial clock observation cost 9.6384 ms and 71,896 B. First valid acquisition cost 4.7989 ms and 11,000 B, and first valid presentation cost 1.2602 ms and 2,744 B. After the first valid sample of each lifecycle, clock p95 was 0.0323/0.0321 ms and presentation p95 was 0.0046/0.0046 ms. The first session's paint initialization cost is unavailable because those rows were overwritten.

The paint buffer retained 16,384 of 26,657 draw records, overwriting 10,273. Retention begins at 19:12:58.056 and ends at 19:18:39.441, a 341.385 s wall-clock span that includes a between-missions gap. Matching elapsed timestamps associated 14,800 retained rows with lifecycle 1 and 1,584 with lifecycle 3. Rates over those respective retained spans were 59.84 Hz and 59.24 Hz. Across the full retained span the rate was 47.99 Hz. Excluding the single gap larger than 250 ms, paint frequency was 59.78 Hz. Paint p95 was 0.1084 ms in retained lifecycle 1 and 0.0963 ms in lifecycle 3. The figures describe measured draw work and managed thread allocations in the retained records. Total callback and frame impact, native allocation and hidden-HUD comparison remain unmeasured.

### Preserved evidence and rollback

All evidence below is in `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005`. The two CSVs are the original teardown exports. The phase JSON contains capture time bounds and sanitized native endpoint observations. The screenshots exclude visible account names. Result and lobby views containing a display name were recorded as observations only.

| File | SHA-256 |
| --- | --- |
| `si-t006-clock-20261202-160840932.csv` | `8ea15f83f501555fe9a03de66d9d5c48b0ea0f68c6106cc38661a7ed85a86b12` |
| `si-t006-paint-20261202-160840932.csv` | `bb0d5bb55a953f267e26e64a26598a4509bbee80da126620db3fea5fe36cd134` |
| `si-t006-r01-runtime-summary.json` | `8e5452da181975e154247b0e2a5b6fa4642da8697ed2f5aaab29e2935a7b6c42` |
| `si-t006-r01-phase-observations.json` | `688df238eca6004e04c5dea712a6e0a2115f63d4a0088a421885b712a4fe2892` |
| `si-t006-r01-first-upgrade.jpg` | `cfd16fb62faa4a04a65febf289d402787e77476ea2d2b128d617ca8311d796ea` |
| `si-t006-r01-first-gameplay.jpg` | `d5c5c2ad48bf7c8ceddd542608602ea2f531e110631999efb3b761843a13ce91` |
| `si-t006-r01-first-paused.jpg` | `6f246f4d8dd204a1af9692b6bc6d5e1f521ff8fea4c4eb630605a5670df7a9d3` |
| `si-t006-r01-second-gameplay.jpg` | `ce93fee9ba07dc7bef4d4e087d050f428141474b3abfe9f1315afa181ea328b2` |
| `si-t006-r01-final-menu.jpg` | `908bf01db281e0dba49177901c64d59c20613169e99f2b48ecdb78c18875d34d` |

After the game closed, rollback initially paused on a hash mismatch for the temporary `BepInEx.cfg`. Inspection confirmed a startup rewrite. All staged values were preserved and four loader defaults were serialized. The rewritten file was 7,688 bytes with SHA-256 `6b668355cac5b2540ff5c5f1e9544adf021c0d57c01c1c5e564d50937d1cd6af`. The loader configuration and the other 229 files were identified individually and removed with the two logs, chainloader cache file, empty temporary directories and the external diagnostic marker. The nine original root entries, build 27031902, GameAssembly and metadata hashes, the 176 interop DLLs, cache generation marker, companion cache databases and prior failed-test evidence all matched after rollback. The game remained closed.

### R01 acceptance evaluation

| Criterion | Result | Evidence |
| --- | --- | --- |
| AC-01 | Satisfied | SI-T005 accepted for its scoped provider behavior and committed locally. |
| AC-02 | Satisfied | Pinned build, loader and references verified before launch and as applicable after rollback. |
| AC-03 | Satisfied in observed scope | Accepted provider, acquisition and nominal cadence preserved. Two distinct valid lifecycles and cleared values observed. |
| AC-04 | Satisfied | All three labels visible. Recorded successful paints in both runs. |
| AC-05 | Satisfied | Existing offline suite passed on the reviewed R01 build. |
| AC-06 | Satisfied | Isolated net6.0 build, source correspondence and independent SI-CR-006-R01 at 97/100. |
| AC-07 | Satisfied in observed scope | Elapsed clock displayed and advanced. Upgrade, pause, resume, hide and second-run reset observed. |
| AC-08 | Satisfied for observed scenarios | Placement, single HUD, owner-operated controls and teardown observed at 1920×1080. Other resolutions and exhaustive input cases remain untested. |
| AC-09 | Satisfied for instrumented scope | Separate performance metrics, explicit retained coverage, sanitized evidence and verified rollback. First paint initialization and whole-frame cost remain unmeasured. |
| AC-10 | Satisfied for proposal | Submit the observed solo HUD scope to management. Further resolution or whole-frame validation can be considered separately. |

**Historical R01 handoff status: REVIEW.**

## 13. SI-AR-006 scoped acceptance

The owner accepted SI-T006 at 96/100 for the R01 solo HUD scope on Steam build 27031902 at 1920×1080. SI-CR-006 remains 94/100 and SI-CR-006-R01 remains 97/100. Sections 5–12 preserve the original failed test, static diagnosis, correction and REVIEW handoff.

- The supplied independent audit matched the two CSV and two JSON SHA-256 values in §12. It analyzed all 2,411 clock rows and 16,384 retained paint rows. There were 1,726 available and 685 unavailable rows, with zero faults, invalid available values, within-lifecycle regressions or stale unavailable seconds.
- The native result readings came from the recorded phase observations. The absolute endpoint differences were 0.14658 s and 0.0456 s. Continuous in-run absolute accuracy stays partial.
- The audit confirmed p95 of 0.0309 ms for clock sampling, 0.0044 ms for presentation and 0.1073 ms for retained paint. Retained paint mean was approximately 0.06915 ms. All retained paints reported zero managed bytes, 35 exceeded the 0.25 ms comparison reference, and 10,273 earlier paint records were overwritten.
- The five supplied screenshot representations supported the reported HUD states. Management received WebP representations and did not independently verify the original JPG hashes. A local recheck matched all nine original evidence hashes in §12 and the nine reviewed source and project files.

Broader resolution support, exhaustive input isolation, first paint initialization cost, total frame impact, native allocations and diagnosis of the recurring Unity serialization message remain open.
