# SI-TR-009 | Minimal Enemy Runtime Probe

2026-12-03 · Steam build 27031902 · Phase 3 · **REVIEW (controlled solo runtime validated)**

## Prior acceptance and scope

VERIFIED in local Git. SI-AR-008 accepted offline discovery at 97/100. SI-T008 is commit `096befd50c8789440859ec93b2be975553152aee` with the expected parent `fb86f43f0acaf2cce0ce695008ed5fe614ecea9f`. Its historical REVIEW report is preserved. SI-T009 observes materialized maximum/current HP and the configured plus cached source-side contact values. The representative projectile formula and isolated armor stage retain their original scopes. Pool reuse, live linkage, initialization and wrapper cost await runtime evidence. The health association is now documented explicitly as `Enemy.hitbox → Hitbox.HealthContainer → EnemyHealthContainer`. Active objective timing is deferred and future objective onset remains D. UNKNOWN. [SI-AR-008](SI-TR-008.md#si-ar-008-scoped-acceptance) · [Task](../tasks/SI-T009.md)

## Environment and binding evidence

VERIFIED from the local manifest, Windows PE metadata, and SHA-256 comparison. App 2904000, build 27031902, Unity 6000.0.74f1, Windows x64 IL2CPP, GameAssembly `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` and global metadata `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642` matched the prior baseline. BepInEx 6.0.0-be.788 ZIP and staged loader/config inputs matched the approved R01 inventory. Il2CppInterop reports 1.5.3.0 and the packaged hostpolicy reports .NET 6.0.7. The existing Unity 6000.0.74 ZIP, all 176 interop DLLs, including IMGUI, and the generation marker matched the prior hashes. The pinned config disables regeneration. SDK 10.0.400 restored Microsoft.NETCore.App.Ref 6.0.36 from the existing local source. Its SHA-256 is `f4b66056820517ca8dc94bbc91d26b6062eeb4c17f70bd8af361cddb2c30971f`, equal to the previously signed package. No dependency was acquired.

The binding evidence identifies generated method bodies, original tokens and native or generic targets, including the Unity scene and liveness paths, the closed list and float value bodies and the concrete managed type conversion. Callability on the new live receiver chain remains UNKNOWN. [Binding matrix](../research/ENEMY_RUNTIME_VALIDATION.md#binding-compatibility-gate) · [Prior package signature](SI-TR-005.md#5-development-toolchain-and-dependencies)

## Implementation and offline verification

The opt-in probe runs alongside the clock after its accepted read and presentation. It shares the existing run identity with a getter and uses an independent nominal 2 Hz cadence, a 32-entry scan cap, one tracked Crabling candidate and primitive-only snapshots. Conservative ownership, receiver, scene and identity gates clear stale values. A managed acquisition exception disables only the enemy probe. The accepted `ReadClock` method, clock algorithms, 4 Hz cadence, HUD drawing and presentation remain intact. The focused review diff includes the added clock run getter, component routing, marker wiring and plugin version change from 0.2.0 to 0.3.0. [Architecture and diagnostic bounds](../research/ENEMY_RUNTIME_VALIDATION.md)

| Verification | Result |
| --- | --- |
| Release plugin and offline executable | Both built against the pinned local SDK with 0 warnings and 0 errors. The plugin targets net6.0 and the offline runner targets net10.0. A forced repeat build produced the same plugin DLL and PDB SHA-256 hashes in the same isolated directory. |
| Deterministic tests | All existing clock/HUD cases passed. New cases passed for scalar validation, partial cached payload, zero values, uninitialized health, scope gates, linkage and identity loss, run changes, cursor and bounds, collection size changes, managed fault isolation, cadence, and ring overwrite with retained startup rows. |
| Plugin identity | `SpellIntelligence.Probe`, assembly 0.3.0.0, BepInEx plugin ID `spellintelligence.clock.probe`, version 0.3.0, 51,200 bytes. |
| Binary SHA-256 | `b43310474e8b3e3b27da3d7b6a80f9de9e5ad26e449b211e1dda34061d88ed31` |
| Portable PDB SHA-256 | `5dd4c0d4cb05602161e0a6187a01e188ea6fc4c77143fe4ee05754d5b46c765a`. CodeView GUID and stamp matched. SHA-256 matched for all ten checked-in or proposed plugin C# sources. |
| Reference surface | Pinned external assembly references plus existing .NET 6 framework assemblies. Closed `List<Enemy>` and `TryCast<EnemyHealthContainer>` member specifications verified. The enemy references are read-only. No P/Invoke imports, native module references, combat operations, collection mutation or new third-party dependency. |
| Review packaging | Source-only ZIP with test sources, project definitions, focused diff against accepted SI-T006, binding evidence, manifest and sanitized proposed deployment inventory. All 230 game paths match the accepted R01 proposal, with only the probe entry updated. No binary or external runtime evidence is included. |

The package and build outputs are described independently by the review archive manifest. The offline runner exercised pure managed behavior and did not run the Unity adapter or the game.

## Acceptance at the handoff

| Criterion | Status and scope |
| --- | --- |
| AC-01 | Satisfied. Scoped SI-T008 acceptance, local commit and expected parent verified. |
| AC-02 | Satisfied for static preflight. Pinned inputs and binding integrity verified. Runtime dispatch verification remains open. |
| AC-03 | Satisfied for implementation. Bounded read-only acquisition and opt-in diagnostics are implemented. |
| AC-04 | Satisfied offline. Deterministic lifecycle, validity, fault, scan and retention tests passed. |
| AC-05 | Partial. Build and review package verified. Independent management review awaits the handoff. |
| AC-06 | Pending. Live enemy acquisition and values await authorized solo observation. |
| AC-07 | Partial. Offline transitions passed. Runtime despawn, linkage loss and run-exit handling remain to be observed. |
| AC-08 | Partial. Measurement instrumentation and bounded retention are verified offline. Runtime costs and allocations have no observations yet. |
| AC-09 | Partial. Accepted clock behavior is preserved in source and tests. Combined runtime behavior and rollback await the controlled test. |
| AC-10 | Satisfied. Remaining uncertainties and the bounded test and rollback plan are documented. |

SI-T009 remains uncommitted at the independent pre-deployment review checkpoint. The proposed runtime scope is one separately authorized Steam process and one normal owner-operated solo mission. The conservative scene and shared ownership checks may reject otherwise live candidates. Pool reuse between ticks and absolute HP or damage accuracy require independent evidence. [Runtime plan](../research/ENEMY_RUNTIME_VALIDATION.md#proposed-one-process-runtime-validation)

## SI-CR-009 independent source review

Management scored the source review 96/100 and approved controlled deployment. The review independently verified the archive, all 25 manifest entries, reproduction of all 14 source and project files using a standard patch tool, the preserved clock and HUD bodies, and the 230-entry proposed inventory. The focused diff requires a standard patch tool because it is incompatible with direct `git apply`. Management classified this as a non-blocking packaging issue. Management did not independently execute the offline tests or inspect the compiled DLL, PDB or generated interop binaries. The earlier local verification and runtime limitations retain their original scope.

## Controlled deployment verification

VERIFIED for Steam build 27031902. The game and EOS bootstrapper were closed before and after deployment. The SI-T008 commit and parent, reviewed ZIP and inventory hashes, all 230 source lengths and hashes, and the 0.3.0.0 assembly identity matched. Only the plugin row differed from the accepted R01 payload inventory. All 230 destinations and six root additions were collision-free and each file was created exclusively. The deployed lengths and SHA-256 hashes matched the review inventory. The patchers directory was empty. The pinned offline cache configuration disables regeneration. All 176 interop DLLs, both cache databases and the generation marker matched. The nine original game-root entries and both game fingerprints still matched after deployment.

The visible-HUD and enemy diagnostics markers were created exclusively as zero-byte files. The hidden-HUD marker was absent. The external `SI-T005/si-t009-deployment-rollback.json` journal records both markers, game files, directories, original root baseline and relevant cache hashes. For later rollback, compare a rewritten configuration with the staged settings and the documented R01 rewrite. Remove a changed configuration only after its test-generated provenance is established. Rollback requires a closed game and positively identified test artifacts. [R01 rollback](SI-TR-006.md)

This deployment checkpoint preceded the separately authorized runtime session below.

## Controlled solo runtime result

The owner authorized one Steam launch and one normal owner-operated solo mission. The pre-launch gate reverified the complete deployment, identical plugin, both zero-byte markers, absent hidden marker, empty patchers, closed game/bootstrapper, original game fingerprints and pinned interop cache. Steam tracked one game process from 00:25:50 to 00:32:16 Europe/Istanbul and recorded exit code 0.

OBSERVED on build 27031902 with probe 0.3.0.0. The HUD was hidden at the main menu and displayed `00:03`, `00:39`, `02:13` and `03:13` in gameplay. Clock diagnostics recorded one available run lifecycle, followed by a return to unavailable with empty clock values. The final menu and lobby were not independently captured. The observation verifies scoped display behavior, with no independent continuous clock reference.

The first active enemy sample at 00:27:23.972 had archetype 0, the verified Crabling enum value. It passed liveness, scene, linked receiver, ownership and identity gates. Its compound key used enemy, hitbox and health instance IDs −44510, −44532 and −44512 and network ID 57 in the same run. Its observed lifecycle spanned 46 samples. The first row reported configured base HP 154, effective maximum and current HP 462, configured contact 135 and cached source-side contact 405. Current HP for this key decreased to 286 at 00:27:38.057 and reached a valid zero at 00:27:40.107. The selected identity became unavailable at 00:27:47.941 with `SelectionNotObserved` and an empty snapshot. The evidence supports a loss of observed identity. Physical despawn and pool reuse remain unverified. The screenshot shows ordinary enemies in the scene, with no visual link to the exact sampled instance. Field meanings have static support and the numbers are observations from this run. Cached contact values describe the source payload, and absolute enemy HP and damage accuracy remain independently unverified.

The enemy CSV contains 690 sample rows, including 518 active and 435 available rows. It records 132 pre-run and 40 post-run `NoRun` rows, 70 `SelectionNotObserved` and 13 `NoCandidate` rows. The first post-run row at 00:31:52.406 had empty identity and scalar fields. Rejection masks included `DifferentArchetype` in 93 samples and `DifferentIdentity` in 72 samples. The maximum raw registry size was 104. The count describes registry entries. The scan reached its 32-visit cap on 59 samples and never exceeded it.

### Measurements and diagnostics

DERIVED from the session CSVs. The 690 enemy samples covered 359.586 s at a mean 1.916 Hz, with a median interval of 516.783 ms under nominal 2 Hz scheduling. The 1,377 clock rows averaged 3.824 Hz under nominal 4 Hz scheduling. Eight clock intervals and one enemy interval were counted as skipped. All enemy and clock samples were retained. The 15,995 paint rows averaged 59.593 Hz across their 268.388 s retained interval. No paint rows were overwritten. The capture has no frame counter for independent whole-frame coverage.

| Observed workload | p50 | p95 | Maximum |
| --- | ---: | ---: | ---: |
| Enemy active acquisition, excluding the first active anchor | 0.0261 ms | 0.1560 ms | 0.7431 ms |
| Enemy scan and gates, same active rows | 0.0221 ms | 0.1560 ms | 0.7306 ms |
| Enemy scalar reads, same active rows including zero work | 0.0035 ms | 0.0082 ms | 0.0125 ms |
| Enemy managed allocation, same active rows | 40 B | 3,568 B | 82,336 B |
| Clock sampling, all retained rows | 0.0220 ms | 0.0314 ms | 10.7037 ms |
| HUD presentation, all clock rows | 0.0001 ms | 0.0050 ms | 1.4140 ms |
| HUD instrumented paint, all retained rows | 0.0608 ms | 0.0970 ms | 182.7136 ms |

The enemy acquisition p95 was below the provisional 0.25 ms target both with and without the first active anchor. The first inactive observation used 0.0408 ms and 5,768 managed bytes. The first active and first selected anchors identify the same sample at 19.4967 ms and 128,320 managed bytes, including 2.2145 ms of scalar reads. The first paint accounted for 182.7136 ms and 65,656 managed bytes. Clock sampling and paint had p95 managed deltas of 0 B, and HUD presentation had 32 B. The timings cover instrumented work. Native allocation and whole-frame cost remain unmeasured.

Loader evidence records 176 preloaded interop DLLs, the intended plugin and completed chainloader startup. The known serialization layout diagnostic recurred once (52 read versus 3,660 bytes expected). The managed component registration also logged an unsupported parameter warning for exposure of `Configure` to IL2CPP. The managed call initialized diagnostics successfully. No acquisition fault row, plugin error, rendering exception, fatal loader message, regeneration or download was identified.

### Evidence and rollback

The evidence is in the previously approved external `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005` directory.

| Retained file | SHA-256 |
| --- | --- |
| `si-t009-enemy-20261202-212558680-12704.csv` | `0091f597bdcfa5147c9a4f6fb4b5b4c7f9605455ef70afcffdfc7e39ae2fae81` |
| `si-t006-clock-20261202-212558680.csv` | `dae5e646ed863a5012170136dc2b4e703533924b84322180e3b4a073656f9911` |
| `si-t006-paint-20261202-212558680.csv` | `64394401efcdb7278867458299582de90674c63981b4237df90db833e8b82fb3` |
| `si-t009-solo-early-20261202212727531.jpg` | `667c6b30693d57bf7245b4a54a16afe76384258c6f67b2ab7f92fe1c8f125d54` |
| `si-t009-phases-20261203.json` | `c8960c520025a3910229d4bbf52966de6d897754cc3e9649086ef78fc39e1748` |
| `si-t009-runtime-summary-20261203.json` | `b5a12c5847bd5c578cfabf6968409291cd0f8d36a143444a94278395c40711fb` |

VERIFIED after graceful game exit. The runtime rewrite of `BepInEx.cfg` matched the recorded R01 bytes (7,688 bytes, SHA-256 `6b668355cac5b2540ff5c5f1e9544adf021c0d57c01c1c5e564d50937d1cd6af`). All staged setting lines matched. The 230 deployed files, three identified temporary runtime files, empty temporary directories and both markers were removed individually. The nine original game-root entries, both game fingerprints, 176 interop DLLs, marker, companion cache databases and previously preserved evidence matched after rollback.

### Runtime acceptance criteria

| Criterion | Final evidence and scope |
| --- | --- |
| AC-01 | Satisfied. SI-T008 acceptance commit and parent reverified. |
| AC-02 | Satisfied for the pinned build and observed receiver path. Deployment, cache and required bindings reverified. |
| AC-03 | Satisfied. Bounded read-only acquisition ran with a maximum of 32 visits. |
| AC-04 | Satisfied offline. Snapshot validity, identity and lifecycle tests passed. |
| AC-05 | Satisfied. Reproducible net6.0 build and independent SI-CR-009 source review completed. Independent binary inspection and test execution were outside that review. |
| AC-06 | Satisfied for the solo scope. Representative Crabling acquisition and configured/current/maximum HP and contact payload observed. |
| AC-07 | Satisfied for observed identity loss and run clearing. Physical despawn, pool reuse and possible unobserved transitions remain unverified. |
| AC-08 | Satisfied. Startup, steady-state costs, managed allocations, cadence and retention documented. Native allocations and full-frame cost remain unverified. |
| AC-09 | Satisfied for the observed run. Clock HUD behavior and normal solo play observed. Game and interop integrity verified after rollback. |
| AC-10 | Satisfied. Limits documented. The next checkpoint is management review of this single-session evidence and scope. |

SI-T009 remains uncommitted at **REVIEW**. Acceptance is pending management review.

## SI-AR-009 scoped acceptance

On 2026-12-03 the Project Owner accepted SI-T009 at **95/100** for the single-session Crabling runtime validation on Steam build 27031902. The historical REVIEW handoff above and the SI-CR-009 source review score of **96/100** remain part of the record. Acceptance covers the observed enemy reads, snapshot invalidation, HUD behavior and verified rollback under the documented test conditions. Physical despawn, pool reuse and independent absolute HP and damage accuracy remain unverified.
