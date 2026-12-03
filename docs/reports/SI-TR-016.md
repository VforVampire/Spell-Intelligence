# SI-TR-016 | Combined Enemy & Defense HUD

**REVIEW — one controlled instrumented solo session completed.** Verified SI-T015 acceptance commit `08deaf5dcbb1dd4ecd2ce85c24bb289243ef105d` and direct SI-T014 parent `7e76014fb9fc544c61feae6d8e45e9e07665f824`. The pinned integration targets Steam build 27031902. Startup attribution remains deferred to Phase 7.

## Functional and visual design

The mission clock retains its original formatting, placement, cadence and visibility gate. The Enemy section presents the selected observed Crabling, finite positive current HP, effective maximum HP and cached source contact damage when present. The Defense section presents direct player HP, effective Armor and Dodge, and derived armor-only reduction and current EHP. Optional fields use `--` while unavailable. Text uses invariant formatting, with up to five significant digits for the new metrics. The display reads each provider at its accepted cadence, so values can describe different acquisition instants. Enemy selection carries no priority or distance inference. Source contact describes a cached damage payload. Armor-only current EHP describes the accepted isolated armor calculation.

Independent provider snapshots are checked against the clock's current run lifecycle after provider boundary processing. A failed or unavailable enemy read clears its rows. A failed defense read clears defense rows. A failed optional defense stat gate preserves fresh direct HP and clears optional values. An individually invalid Armor or Dodge read suppresses that stat, with armor-derived fields requiring valid Armor. An inactive or depleted player has no current EHP. A replacement snapshot supplies its own values. The run exit and scene transition clear previous section data without waiting for the slower cadences.

The original upper-left mission labels are followed by fixed Enemy and Defense rows. The combined text uses the existing color palette and a label-only layout. Detail rows fall back to the clock on a restricted safe area. There is no interaction. The preview uses illustrative values over a neutral background and represents the reference safe-area crop. Actual game contrast, occupancy and legibility are UNKNOWN. [Design preview](../research/SI-T016-HUD-PREVIEW.png)

## Acquisition and telemetry

The clock, enemy and defense acquisition algorithms and binding adapters were preserved. Cadences remain nominally 4, 2 and 1 Hz, with the existing 32-entry enemy cap and the existing defense caps. The exact clock read body, both snapshot providers, both native acquisition adapters, defense selection and historical profiler are unchanged. The component instantiates both functional probes with optional writers. The enemy, defense and HUD diagnostic markers enable exports. Neither absent markers nor the legacy defense-stats marker gate normal health or stat acquisition. The existing hidden test marker still requires HUD diagnostics.

Presentation formatting refreshes only changed fields outside Repaint. Repaint updates a fixed set of cached content objects only when their string references change. The GUI color is restored in the existing finally block. The existing render fault gate remains fail-closed. HUD diagnostics retain their bounded paint buffer, and the clock CSV appends section formatting elapsed time and managed bytes separately from mission formatting and acquisition. The startup profiling marker is outside the proposed SI-T016 test.

## Binding evidence

**VERIFIED statically** against pinned build 27031902. The extracted metadata comparison found the same 70 named game, loader and interop member groups and overload counts as SI-T015. The new rows call the existing `GUI.Label(Rect, GUIContent, GUIStyle)` overload, generated MethodDef `0x0600009F`, original `0x06000074` at RVA `0x03902D30`, through `CheckOnGUI`, `DoLabel` and the native style draw binding. They reuse the same content constructors and text setter, two existing cached styles, `Rect` constructor, Screen safe-area and height reads, and GUI color save and restore. The DrawTexture path remains excluded. The exact binding audit and the accepted provider paths are linked below.

- Rendering, safe-area and GUI state. [SI-T006 R01 binding verification](SI-TR-006.md#10-si-t006-r01-correction-and-independent-review-handoff)
- Enemy registry and linked health. [Enemy binding table](../research/ENEMY_RUNTIME_VALIDATION.md#binding-compatibility-gate)
- Player ownership, health, stats and derived armor values. [SI-TR-011](SI-TR-011.md)

## Build, tests and artifacts

**VERIFIED** offline using SDK 10.0.400, Release net6.0, the existing local feed and 176 hash-verified interop DLLs plus three verified loader references. Two builds in separate artifact directories with each artifact root mapped to `/_/build` produced identical binaries. Both successful Release builds and the offline runner reported zero warnings and errors. An initial net6.0 compile caught a C# 12 collection expression. An array initializer restored C# 10 compatibility before the verified builds.

| Artifact | Identity |
| --- | --- |
| DLL | `SpellIntelligence.Probe` 0.6.0.0, 100,352 bytes, SHA-256 `83884fde9b70604c215b8d08998981a0dcfbf57e86667b30d2df4f507a4bc852` |
| PDB | SHA-256 `534ca29afc8744def01de321e05c788ab14422b7bad925f998e21fed032bc3b6` |

All 19 portable PDB source hashes matched the working sources. The persistent artifacts are under `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T016/artifacts/bin/SpellIntelligence.Probe/release`. The proposed 230-path deployment inventory changes only the plugin entry from SI-T015. The review archive contains a Git-compatible focused patch, source and tests, build and binding evidence, inventory, preview and manifest.

All four previously accepted offline suites and the combined HUD suite passed. The added cases exercised supported fields, optional or invalid stats and damage, defense and enemy faults, zero HP, replacement, run and scene invalidation, cached strings, allocation-free steady managed presentation, diagnostic marker combinations and safe-area geometry at 720p, 1080p and 2160p.

## Proposed runtime validation

Request separate deployment and launch approval after management review. Run one normal owner-operated solo mission with visible HUD diagnostics and optional enemy and defense exports. Keep startup profiler and hidden HUD markers absent. Verify first readable presentation, normal clock behavior, independently unavailable fields when naturally observed, changes in player health or effective stats, positive-HP enemy replacement and run-exit clearing. Record any lack of natural examples as unverified. Observe placement, legibility and input isolation at the actual game resolution.

Report first use and later paint outliers separately. Use 0.25 ms for steady-state paint p95 and steady active enemy acquisition p95. Report section formatting independently from acquisition and note retained paint coverage and any overwritten records. Instrumented paint excludes some callback and engine frame costs. After graceful exit, preserve and hash only the scoped evidence and perform the separately authorized rollback. No activation, deployment or in-game measurements occurred during SI-T016 offline work.

## SI-CR-016 review and controlled deployment

Management scored SI-CR-016 at **96/100** and approved the compact text-only design for initial functional validation. Final visual refinement is deferred. Management independently verified the archive and 38 manifest entries, 19 reported PDB source hashes, patch reproduction of all 26 source and project files, preserved providers and adapters, lifecycle-aware presentation, cached text and acquisition independent of the diagnostic markers. All 230 deployment paths were verified, with 229 unchanged entries. Management did not independently run the offline suites or inspect the physical DLL and PDB.

The historical startup profiler's `ColorRestore` interval now includes the additional section rendering after the last clock label. Its boundaries differ from SI-T012 and require adjustment for comparison. The SI-T016 validation keeps the startup profiler disabled and does not reopen startup attribution.

**VERIFIED** for Steam build 27031902 before deployment. The SI-T015 acceptance commit, review archive and inventory hashes matched. Both preserved artifact hashes, DLL version and length, and all 19 portable PDB source hashes matched. All 230 temporary files were created exclusively and their lengths and hashes matched after deployment. The original root entries and fingerprints, 176 interop DLLs, generation marker and two companion databases matched before and after deployment. The game and bootstrapper were closed, interop regeneration remained disabled and patchers was empty.

The three zero-byte markers for HUD, enemy and defense diagnostics were created exclusively. The legacy defense-stats, startup profiler and hidden-HUD markers were absent. The fresh rollback journal, `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T016/si-t016-deployment-rollback.json`, includes the three markers and known `BepInEx.cfg` startup rewrite. Its SHA-256 is `8f07b8862d5b23574ad283f28d0be2a258767e6c79a7090beab633fd5dfba0d9`. At this checkpoint the instrumented deployment awaited separate launch approval. Runtime operation with diagnostics disabled remains unverified.

## Controlled runtime results

**OBSERVED** on Steam build 27031902 with reviewed SI-T016 DLL SHA-256 `83884fde9b70604c215b8d08998981a0dcfbf57e86667b30d2df4f507a4bc852`. One separately authorized launch and one normal owner-operated solo mission used HUD, enemy and defense telemetry. The legacy defense-stats marker was absent, as were startup profiling and hidden HUD markers. A run without any telemetry markers remains unverified.

### Presentation and screenshot correlation

Five retained frames include the initial main menu, gameplay, natural upgrade, a sanitized respawn crop, and a later upgrade transition. All were acquired at 1920×1080. The installed game window showed the combined labels in the upper-left safe-area region. The observed frames had no overlap with the native top-center progress bar, right-side icons, lower HP bar or visible upgrade controls. Values were readable on these frames. The cyan headings had less contrast over bright world effects than on the dim upgrade background. This is a reviewer observation from captures. No subjective owner readability rating was supplied. A manual pause capture, alternate-resolution runtime placement and a second active scene were unverified.

**DERIVED** from screenshot UTC request/return brackets and the clocks embedded in the CSV headers. The comparison uses the previous sample relative to each capture midpoint. Distinct provider cadences and screenshot buffering allow uncertainty, and the agreement is at displayed precision.

| Frame and clock | HUD / native values | Nearby telemetry |
| --- | --- | --- |
| Gameplay, `00:11` | Crabling 286/462, cached source contact 405, HUD and native HP 1350/1350. Armor 112, Dodge 20%, armor-only reduction 36.103%, current EHP 2112.8 HP. | Previous clock 11.707003 s at −120 ms, matching enemy at −370 ms and matching defense at −887 ms. |
| Natural upgrade, `00:26` | Crabling 462/462, contact 405, HUD and native HP 1350/1350. | Previous clock, enemy and defense samples approximately −35 ms from the capture midpoint. |
| Respawn, `01:02` | Enemy and clock remained present, while all defense values showed `--`. | Previous sample approximately −164 ms in each stream. Defense reason `OwnerMissing` with blank HP and stats. Enemy remained 462/462 with contact 405. |
| Later upgrade, `01:50` | Crabling 126/462, contact 405. HUD HP 1034.7/1350 and native HP 1035/1350. Armor 112, Dodge 20%, reduction 36.103%, EHP 1619.4 HP. | Previous clock 110.44008 s at −180 ms, matching enemy at −433 ms, and defense HP 1034.7178 and EHP 1619.3566 at −937 ms. |

The native HP bar supported direct health at its display precision. No independent native UI evidence identified the exact enemy instance or verified cached source damage. The diagnostic compound identity and archetype 0 support the Crabling labels. Armor and Dodge were stable in the linked samples, so natural changes to those effective stats and isolated missing-stat presentation remain unverified at runtime.

### Provider behavior and clearing

**DERIVED** from four matching-session exports with zero overwritten rows. The clock supplied 697 available samples at 3.828 Hz, no observed regressions or faults, and cleared on run exit. The enemy stream had 349 active rows and 344 published targets, with zero positive-HP, budget, stale-field, identity or lifecycle violations and zero reported faults. It recorded 295 adjacent retained-target transitions and 43 same-sample replacements. In 21 replacements the previous identity matched the first raw zero-HP observation. Five active rows cleared the selection with `SelectionNotObserved`. The maximum visit count was 32 and the active rate was 1.917 Hz. The retained stream includes 50 post-run `NoRun` rows and a cleared teardown. These observations do not establish a physical despawn.

The defense stream had 174 active samples at 0.963 Hz, including 167 linked HP and complete effective-stat samples despite the absent legacy defense-stats marker. Seven `OwnerMissing` rows described independent unavailability. Maximum visits were one identity, one actor and 33 stats against caps of eight, eight and 128. No defense fault was exported. The loader completed startup and reported the same Unity serialization-layout diagnostic and Configure exposure warning observed historically. The sanitized log scan found no other error or fatal lines and no monitored managed exception mentions. The initial menu screenshot showed the HUD hidden. Telemetry confirmed clearing on run exit.

### Performance

| Metric and subset | Median | Nearest-rank p95 | Maximum |
| --- | ---: | ---: | ---: |
| Paint, 10,697 rows after excluding first paint, rank 10,163 | 0.1151 ms | 0.2040 ms | 3.3445 ms |
| Active enemy acquisition, 348 rows, rank 331 | 0.0274 ms | 0.2052 ms | 0.5069 ms |
| Clock acquisition, 696 active rows after first | 0.0233 ms | 0.0355 ms | 0.1415 ms |
| Mission clock formatting, same 696 rows | 0.0001 ms | 0.0053 ms | 0.1838 ms |
| Enemy and Defense formatting, same 696 rows | 0.0010 ms | 0.0071 ms | 0.1394 ms |
| Active defense, 173 rows after first | 0.0560 ms | 0.0972 ms | 9.2939 ms |

**DERIVED** on the pinned session. Both target p95 values were below 0.25 ms. Paint retained 10,698 rows spanning 182.061 s at 58.755 Hz. After the first paint, 253 rows exceeded 0.25 ms. The largest three later timings were 3.3445, 1.4938 and 1.1776 ms. All 10,697 later paint rows reported zero managed bytes in the measured thread scope. Total frame impact remains UNKNOWN.

The enemy subset contains only ordinary rows with run scene and instance present and a reason other than `NoRun`. The first active anchor at tick `475822863893` was excluded. The retained subset spans ticks `475837372598` through `477638230060` at 10 MHz and includes active unavailable acquisitions. The p95 was 0.0070 ms higher than SI-T015's 0.1982 ms. Steady allocations were 40 B median, 4,800 B p95 and 65,840 B maximum. These are cross-session measurements under different conditions. For defense, direct-stage p95 was 0.0318 ms and stat-stage p95 was 0.0712 ms. Combined section formatting allocation was 0 B median, 240 B p95 and 2,864 B maximum.

**Deferred Phase 7 evidence.** First instrumented combined paint took 1414.1592 ms and 90,784 B. First active enemy acquisition took 20.4613 ms and 122,240 B. First active clock acquisition took 4.1973 ms, mission formatting took 1.3845 ms and combined section formatting took 1.5246 ms. The first active defense attempt took 14.5426 ms with 69,712 B and no stat-stage read. Detailed startup profiling was disabled, root cause remains UNKNOWN, and the changed ColorRestore interval was not compared to SI-T012.

### Evidence and rollback

**VERIFIED** after owner-reported graceful exit and closed-process verification. Removed 230 temporary files, three positively identified runtime artifacts, seven empty directories and three diagnostic markers. The known `BepInEx.cfg` rewrite matched. Original game root and fingerprints, 176 interop DLLs, generation marker and both companion databases matched. The preserved 0.6.0.0 DLL and PDB still matched their approved hashes.

The four CSVs, five screenshots and UTC phase observations are retained in `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T016/runtime-evidence`. The runtime review ZIP includes the report, those files, correlation and timing results, sanitized rollback summary and SHA-256 manifest. Raw loader log text is excluded.

## SI-AR-016 management acceptance

On 2026-12-03, management accepted SI-T016 at **96/100** for the combined HUD implementation and single instrumented solo session. SI-CR-016 remains **96/100**. Management independently verified the runtime ZIP and its 13 manifest entries, 12,572 ordinary CSV rows, and all five screenshots and their phase hashes. It reproduced 344 eligible enemy samples, 295 retained-target transitions, 43 same-sample replacements, 21 prior identities observed at raw zero HP on replacement, and 167 complete defense samples with 668 armor-derived Float32 values. The respawn image corroborated independent defense clearing.

Management reproduced paint p95 of 0.2040 ms over 10,697 later rows with zero managed allocation across those rows, enemy p95 of 0.2052 ms over 348 steady active samples, defense p95 of 0.0972 ms and clock acquisition p95 of 0.0355 ms. First paint of **1414.1592 ms** remains additional Phase 7 evidence with root cause **UNKNOWN**. Fully marker-free runtime operation, manual pause, other resolutions and physical rollback verification were outside management's independent validation scope.

The rollback summary references SHA-256 `57a40c9e22462494d79c58411ab2803c10e5ac3013ae7b1a59108c4f7b6506a6`, the original `si-t016-phase-observations.json` written at rollback with three screenshot records. Two additional verified screenshots were preserved afterward. The completed `si-t016-phase-observations-complete.json` holds all five screenshot records, with SHA-256 `50f07450d48e7c4fc51d12f17c1596f7c79439ad481e44ad30d4f06ba56234cd`. The ZIP stores the completed file as `si-t016-phase-observations.json`, matching its manifest and runtime summary. Both originals, the rollback summary and the historical review ZIP are preserved.

Phase 3 remains open. The owner's revised Enemy Intelligence requirement is a type-based maximum-HP catalog. Its implementation is outside this acceptance.
