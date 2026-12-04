# SI-TR-018 | Catalog-First Enemy Intelligence HUD

**Status: REVIEW.** Offline implementation and reproducibility verified on 2026-12-04. Scope is the pinned Steam build 27031902, Unity 6000.0.74f1, Windows x64 IL2CPP and the supported solo profile. Runtime compatibility, visual fit, observed coverage and performance remain **UNKNOWN** for this binary.

## Accepted baseline and acquisition

**VERIFIED.** The local baseline is `4a42fee452a50c26eac797e686dc242db95d7af5` with parent `a8f1765471ac7fcd478409635814ebba00bee103`. SI-AR-017-R02 accepted the two-type catalog and one instrumented session at 95/100. Its historical runtime evidence remains in [SI-TR-017-R02](SI-TR-017-R02.md).

`EnemyProbe` uses one `EnemyCatalogAcquisition` at nominal 2 Hz. A pass starts at the rotating cursor and visits up to 16 distinct slot indices. The previous eight-slot budget applied only to residual work after individual selection. The old selector and native adapter remain callable internally, and their source is byte-identical to the baseline. The live path neither calls the selector nor reads base health or the individual target's configured contact field through that selector. It uses the existing guarded catalog read once per visited slot.

The storage cap remains 128 identities and the recent observation lifetime remains three seconds. **DERIVED.** At the nominal cadence the configured scan can visit up to 32 slots per second, or 96 slots across six acquisitions. Actual progress depends on cadence, count and membership changes, faults and admissible observations. The 16-slot limit improves the scheduled rotation while limiting the number of potentially expensive exact-class and health reads. A lower or higher value requires runtime evidence.

Each indexed read uses the existing active-scene, per-object same-scene, spawn, owner, linked receiver, network and compound identity gates. Exact native `EnemyHealthContainer` class and a non-boss, finite observation satisfying `0 < CurrentHealth <= MaxHealth` are required. Crabling 0 and FleshCrab 1 are the only admitted types. Cached `DamageInfo?.Damage` is optional. A missing or invalid scalar leaves valid HP available. A managed exception in contact acquisition retains the accepted catalog fault latch. Known zero HP or a verified replacement identity invalidates the corresponding stored observation without implying despawn. Rejections before an identity is established cannot be linked to a historical entry. Such entries can remain as recent evidence until expiration.

The registry count is checked before every indexed read and at the end of the pass. A mid-pass count change discards the staged readings, clears catalog data and resets rotation. Count changes between passes are flagged and the cursor is normalized to the new size. A same-count membership change may escape detection. `StableCountPass` means that all slot indices were visited within one count-consistent acquisition. This status conveys neither identity stability nor complete battlefield coverage. `BoundedPartial` exposes the configured limit. The old primary-budget starvation path is absent from the live acquisition.

## Presentation

The [design preview](../research/SI-T018-HUD-PREVIEW.png) illustrates the English, background-free HUD. The two types occupy stable rows in admitted-type order. The range formatter collapses equal extrema and uses invariant-culture `G5` values. `fresh` means all values contributing to the row were observed in the latest acquisition. `fresh + recent` identifies mixed-age observations and `recent` means none were refreshed in that acquisition. `No recent observation` is a statement about the retained sample set. The HUD uses effective maximum HP and optional source contact, with no individual remaining-HP value.

Run or scene changes invalidate the catalog at the clock update boundary. Managed expiration recomputes surviving extrema on clock updates. A cached draw-time deadline masks a row as soon as any contributing observation expires, including between updates, until the ranges can be recomputed. The draw path uses the accepted IMGUI label bindings, Repaint filtering, GUI state restoration and safe-area scale. The 320-unit width stays fixed and the detailed section extends 36 units vertically. Tight safe areas retain the existing clock-only fallback. Two populated catalog rows can add up to two label calls compared with SI-T016. Native rendering, clipping and contrast require the solo runtime review.

## Offline verification and artifacts

| Check | Result |
| --- | --- |
| Bindings | **VERIFIED** against the accepted SI-T017-R02 DLL. 72 named external member groups match. The generic class pointer reference is present and the DLL declares zero P/Invokes. `UnityEnemyRegistry.cs` and the clock and defense acquisition sources were checked against the baseline. |
| References | **VERIFIED** 176 preserved interop DLL hashes and three loader reference hashes against pinned local evidence. |
| Build | **VERIFIED** SDK 10.0.400, net6.0 Release and approved local feed. Separate artifact roots mapped to `/_/build` produced identical DLL and PDB bytes. Both plugin builds and the offline test build reported zero warnings and errors. |
| Source correspondence | **VERIFIED** 23 portable PDB source document SHA-256 hashes against the working sources. See `build-and-binding-evidence.json` in the package. |
| Offline suites | **VERIFIED** all seven suites passed. Coverage includes the retained target selector, unified rotation, count mutation, budget and no duplicate slot, guard filtering, optional contact, mixed freshness and expiration, empty catalog, run and scene clearing, fault isolation, safe-area fallback and marker-independent acquisition. The steady cached managed presentation test measured zero allocations over 4,096 identical apply calls. |
| Plugin | **VERIFIED** `SpellIntelligence.Probe.dll`, assembly 0.9.0.0, 149,504 bytes. SHA-256 `56e1c67513d2151294faf9a240eadbe6ba2c9a6a9cff69459f91589352105b87`. |
| Portable PDB | **VERIFIED** SHA-256 `7fff25b32c31dc06f76d13105e066267d5e19f1c7bc6b271e0a93e6b7b44a6a5`. |

The persistent artifacts are under `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T018/artifacts/bin/SpellIntelligence.Probe/release` and the independent reproducibility copy is under `SI-T018/reproducibility` in the same external tree. The review ZIP contains source, tests, the patch, design preview, sanitized build and binding evidence, the 230-path inventory with only the plugin record updated, and a SHA-256 manifest.

## Coverage and performance evidence

The catalog CSV records visit counts, registry size, start and next slots, count-change flags, coverage state, eligible fresh and recent counts, latest observation times, expirations and evictions. Use these fields to measure truncated passes, gaps and expiry by type, and occupancy versus capacity. The 1,024-row sample ring reports overwrites. First active cost is retained in standalone metadata and the history file preserves two first eligible witnesses and cumulative counts. Extrema and witnesses cannot reproduce every read or prove that a registry slot represented a living enemy at presentation time.

The optional `si-t018-enemy-catalog-diagnostics` marker selects export into the external SI-T018 directory. All functional reads and presentation operate independently of the marker. Old target and verbose discovery markers do not start their former readers. The measured functional acquisition window includes scene and registry access, guarded reads, rotation and due-sample expiration, aggregation and snapshot publication. Diagnostic-buffer publication is counted separately. Standalone expiration between acquisitions, HUD string preparation, teardown and export are outside the acquisition window. Track the presentation separately through the HUD diagnostics.

**OBSERVED, historical SI-AR-017-R02.** R02 measured 0.1893 ms functional p95 over 235 steady active samples, 14 primary-budget starvation samples, and two observed FleshCrab absence intervals of approximately 5.65 s and 3.10 s. Peak occupancy was 28/128. These results motivated the rotation change and are evidence for the historical build only. **UNKNOWN.** SI-T018 acquisition p95, paint p95, actual allocation, in-game alignment and continuity. The offline tests establish managed invariants in fixtures. First-use acquisition and paint observations remain deferred Phase 7 evidence. The startup profiler's `ColorRestore` interval includes section work, whose boundaries differ from SI-T012.

## Proposed controlled runtime validation

After separate integrity and deployment approval, use the known exclusive 230-file procedure and scoped rollback. Plan one separately approved Steam launch and one short natural solo mission at the owner's resolution. Enable only SI-T018 catalog, accepted HUD and defense diagnostics, with the historical target, verbose discovery, defense-stats, startup and hidden-HUD markers absent. Use the established build, plugin, interop, destination collision, marker and rollback checks.

Observe lobby, natural gameplay and a normal return to menu. Capture the minimum sanitized screenshots for catalog readability and nearby Clock, Defense and catalog sample comparisons. Evaluate both supported types if encountered, extrema and optional-contact rendering, freshness transitions, rotation progress, gaps, expiry, capacity pressure and clearing. Record unobserved scenarios as **UNKNOWN**. Observe the owner's resolution, overlap and contrast directly. Preserve first-use cost separately. Calculate nearest-rank functional p95 from steady active acquisition rows, excluding the first active record and inactive rows. Include active fault or mutation samples in the analyzed window, and record them separately. Calculate paint p95 and managed allocations from retained paints after first paint. Report sample counts, ring overwrites, median, max, p95, budget breaches and read/render faults. Compare the two p95 values to 0.25 ms each. Keep the Phase 7 attribution investigation closed.

Preserve and hash the new evidence after graceful exit. Restore the game directory using inventoried rollback and verify game and interop integrity. Stop for review before another run or any further scope.

## SI-CR-018 source review and temporary deployment

Management scored SI-CR-018 at 96/100 and approved controlled deployment. The review independently verified the archive, its 42 manifest records, 23 reported PDB source hashes, exact reproduction of 32 source and project files, 72 reported external member groups, and the 230-path deployment inventory. The archived preview matched the standalone preview byte for byte. Independent review did not execute the offline suite or inspect the compiled DLL, PDB or native reference binaries.

**VERIFIED locally, 2026-12-04.** The accepted SI-T017-R02 commit and parent, review archive `aa8b3f652d1011bf0e9e61e593054209109028af6a2ad5ce27fdedef3f6f03d8`, deployment inventory `116445bc3d6fb3b2b05c78204078eaeca496258ec3dac29e324d2c17d8f07d81`, reviewed source files, preview and preserved 0.9.0.0 DLL/PDB matched. The 23 portable PDB source hashes matched the actual sources. The game and bootstrapper were closed. The Steam manifest matched build 27031902. The original root and both game fingerprints matched the accepted baseline. All 176 interop assemblies, the generation marker and both companion cache databases matched before and after deployment.

All 230 reviewed files were created exclusively and verified by size and SHA-256. The six additions to the game root match the journal. The patchers directory is empty and interop regeneration is disabled. Only the SI-T018 catalog, HUD and defense telemetry markers were created, each as a zero-byte file. Historical target, R01 discovery, R02 catalog, legacy defense-stats, startup and hidden-HUD markers are absent. The external SI-T018 export directory was resolved outside configured synchronization roots and verified writable under normal privileges.

The pre-write journal is `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T018/si-t018-deployment-rollback.json`, SHA-256 `6af8ccc0d22efce43be0d693e0800b1f3e61021bebe1b812dcccc90102bb5e27`. The rollback includes the 230 reviewed files, journal-listed directories, three markers and positively identified temporary runtime files after graceful exit. The journal retains the known startup rewrite fingerprint for `BepInEx.cfg`. Verify its staged settings, runtime provenance and identity before treating a rewritten configuration as temporary. Preserve both deterministic artifacts, the interop cache and historical evidence.

**Checkpoint: deployed and verified, awaiting launch authorization.** The proposed single owner-operated solo mission prioritizes both catalog types and their maximum HP and optional contact, all naturally observed freshness states, rotation and count changes, observation gaps and expiration, the 16-slot cap and absolute 32-slot ceiling, readability, clipping and contrast at the owner's resolution, plus separate acquisition and paint performance. Unobserved cases remain UNKNOWN. The process was not launched during deployment.

## Controlled runtime validation

**Status: REVIEW.** On 2026-12-04, Steam build 27031902 ran the reviewed 0.9.0.0 plugin in one launch and one owner-operated solo mission. Three diagnostics markers were enabled. The game reached the main menu, the owner completed the mission and returned to the lobby, and graceful exit produced five CSV exports. The loader log confirmed one plugin load, chainloader startup and preload of 176 interop assemblies. The known Unity serialization-layout diagnostic recurred once. No fatal log line, managed exception mention or catalog/render fault was observed.

### Catalog and visual evidence

**OBSERVED** at 1920×1080. The gameplay capture shows `00:42`, Crabling `Max HP 462 [fresh + recent]`, `Source contact: 405`, and FleshCrab `no recent observation`. The catalog record nearest the capture window midpoint, approximately 22 ms after it, contains 18 retained Crabling identities, 15 fresh, with HP extrema both 462 and contact extrema both 405. The nearby clock row reads 42.156708 s. The nearest defense row, approximately 276 ms after the midpoint, reports 1132.4355/1350 HP, consistent with the HUD's 1132.4/1350 and native 1132/1350. The capture spans 127 ms and the timestamps establish nearby observations. Absolute synchronized display accuracy remains unverified.

Both type positions and Defense were legible on the captured gameplay background. No clipping or native HUD overlap was visible in that frame. The subdued section headings had less contrast than the values. The HUD was absent at initial menu and on return to the solo lobby. The lobby capture included a player display name and was excluded from the package. Alternate resolutions and in-game contrast across all backgrounds remain unverified.

**DERIVED** from the unoverwritten catalog CSV and history on build 27031902. The catalog recorded 378 acquisitions, 183 active. Crabling contributed 2,219 eligible observations at 462 max HP and 405 contact. Its active snapshots were 5 fresh, 169 mixed and 9 recent. FleshCrab contributed 25 eligible observations at 825 max HP and 405 contact. Its snapshots were 14 fresh, 6 mixed, 25 recent and 138 unavailable. Actual FleshCrab rendering was outside the retained visual evidence. Missing contact, variable ranges and draw-time expiration masking were not directly observed in gameplay. The offline suite covers these managed paths.

Crabling stayed in the catalog throughout the active window and its longest interval between fresh observations was 2.0663 s. FleshCrab first became observable 71.5095 s after the active window opened, remained retained through its end and had a longest interval between fresh observations of 3.1352 s. No mid-run type disappearance and reappearance occurred after first observation. R02 recorded two closed FleshCrab catalog-absence intervals near 5.65 and 3.10 s. These sessions had different gameplay durations and encounter conditions. Their results cannot isolate the effect of the scan policy. Unavailable rows indicate a lack of retained observations, and physical absence remains unknown.

The largest registry count was 94 and the median was 22. There were 180 bounded partial scans, three single-pass stable-count results and 88 count-change flags between acquisitions. Every reported start/next rotation matched the visit count and registry size. No mid-pass mutation, active fault, primary visits or visit-budget violation was recorded. The maximum was 16 visits, within the absolute 32 ceiling. Peak occupancy was 35/128 with 96 expirations and zero evictions. All 195 inactive rows, including 85 after the final active acquisition, had empty catalog state. The single mission does not establish behavior across arbitrary scenes or exhaustive battlefield coverage.

### Performance and scope

**DERIVED** on the same build and instrumented session. All CSVs retained their full recorded sample counts.

| Window | Steady samples | Nearest rank | Median | p95 | Max | Above 0.25 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Functional active acquisition | 182 | 173 | 0.11995 ms | 0.1842 ms | 0.7287 ms | 5 |
| Instrumented HUD paint | 5,652 | 5,370 | 0.1139 ms | 0.1877 ms | 5.3634 ms | 62 |

The active functional subset spans ticks 697619268331 to 698557068838 at 10 MHz. It excludes first active tick 697614184367 and 195 inactive rows. Fault or mutation rows would be included if active. Mean active cadence was 1.9302 Hz, median interval 0.5168 s and maximum interval 0.6365 s. Acquisition outliers were 0.7287, 0.6359, 0.3083, 0.3015 and 0.2662 ms. Allocation median/p95/max was 640/3,552/69,944 B. R02's corresponding scoped p95 was 0.1893 ms on 235 measurements. Both SI-T018 p95 targets passed in this session.

The paint window excludes exactly the first paint. Later paints spanned approximately 95.04 s from first retained to last retained with no overwrites. The largest later paint spikes were 5.3634, 3.7690, 1.5442, 1.0313 and 0.9082 ms. All 5,652 later paints recorded zero managed allocation. The instrumented draw measurement covers only the measured paint work. Total frame impact remains unverified.

Steady clock acquisition p95 was 0.0338 ms, clock presentation p95 0.0061 ms and combined Enemy/Defense section preparation p95 0.0097 ms with median 0.0020 ms, maximum 1.1979 ms and p95 allocation 240 B. Each clock-derived subset has 366 steady active samples. Defense p95 was 0.1029 ms over 89 steady valid rows. Diagnostic catalog enqueue publication used 0.6311 ms in total across 378 rows, mean approximately 0.00167 ms, and 13,160 B in total. This instrumentation does not separately time standalone expiration between acquisitions. That work is outside the functional acquisition window, along with HUD string preparation and export.

First active acquisition was 10.3978 ms and 139,256 B. First paint was 195.8097 ms and 97,712 B. Preserve these measurements for Phase 7. Startup attribution remains deferred and root cause remains UNKNOWN.

### Evidence and rollback

**VERIFIED** after graceful exit. The scoped rollback removed all 230 inventoried files, three identified runtime artifacts, seven empty directories and three temporary markers. The known `BepInEx.cfg` rewrite matched the journal. Both original game fingerprints, root inventory, 176 interop DLLs, generation marker, two companion databases and persistent DLL/PDB hashes matched. No unaccounted artifact was encountered.

`SpellIntelligence_SI-T018_RUNTIME_REVIEW.zip` contains this report, five CSVs, two window-only screenshots, phase observations, the sanitized runtime summary and rollback evidence, and the SHA-256 manifest. The persistent runtime evidence is in `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T018/runtime-evidence`. Review covers the verified scoped session. FleshCrab visual rendering, natural missing contact and range behavior, reappearance after an observation gap, mid-pass mutation recovery, other resolutions and marker-free operation remain unverified.

## SI-AR-018 management acceptance

**ACCEPTED, 95/100** on 2026-12-04 for the two-archetype catalog-first HUD and one instrumented solo session on Steam build 27031902. The sections above preserve the historical REVIEW handoff and SI-CR-018 source review at 96/100.

Management independently verified runtime archive SHA-256 `7521ebf762301bb9dae84a577577ee334fd7d13325e8543fe565ccc2bf3ec618`, archive integrity, all 11 manifest entries, eight rollback evidence hash references, 6,975 ordinary CSV rows and both screenshots. The audit reproduced 183 active acquisitions, Crabling's 2,219 eligible observations at 462 max HP and 405 source contact, and FleshCrab's 25 observations at 825 max HP and 405 source contact. FleshCrab first appeared in the catalog 71.5095 s after the first active acquisition and remained retained through the last active sample. No sampled type disappearance after first observation, rotation mismatch, primary visit or visit-limit violation occurred. Peak occupancy was 35/128, with 96 expirations and zero evictions. All 195 inactive catalog rows were clear.

Both performance criteria passed. The steady functional p95 was 0.1842 ms at rank 173 of 182. The paint p95 was 0.1877 ms at rank 5,370 of 5,652. All 5,652 later paints recorded zero managed allocations. First active acquisition of 10.3978 ms and first paint of 195.8097 ms remain deferred Phase 7 evidence.

FleshCrab rendering, between-acquisition visibility continuity, variable ranges, missing contact, alternate resolutions and marker-free operation remain unverified. Management inspected retained screenshots and relied on the local report for live gameplay and physical rollback. The 16-visit limit, 128-identity capacity and three-second observation lifetime remain provisional. Phase 3 stays open.
