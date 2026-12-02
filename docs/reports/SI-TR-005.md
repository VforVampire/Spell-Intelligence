# SI-TR-005 | Minimal Runtime Probe & Mission Clock Provider

2026-12-02 · Phase 0 to Phase 1 transition · **REVIEW**

## 1. Executive Summary

The reviewed net6.0 probe ran for two solo missions in one separately authorized repeat session. The last valid readings matched the game's whole-second mission summaries within 0.35 s and 0.08 s. The probe froze at the observed pause and upgrade screens, resumed, cleared between missions and produced a fresh lifecycle for the second start. The single-session sample-work p95 was 0.031 ms. Rollback restored the nine original root entries and both game-source SHA-256 fingerprints. This is scoped runtime evidence for build 27031902.

## 2. SI-T004 Closure and Git Commit

The nine reviewed documentation and helper files were committed as `ad3f958d37ddb424cc73e655a5ce5c1287296ed9`, parent `609d4f3bf317bf391181241c1a3d359b62fb505c`, message `docs: complete loader and interop validation`. The acceptance is limited to the observed menu bootstrap, generated bindings, development assessment and rollback. Historical REVIEW reports and earlier acceptance decisions remain available.

## 3. Serialization Diagnostic Assessment

SI-TR-004 gives the error text, “A scripted object (script unknown or not yet loaded) has a different serialization layout when loading. (Read 52 bytes but expected 3660 bytes)”. The preserved allowlisted summary records the serialization marker alongside completed generation, preload and chainloader stages. SI-T004 observed the main menu and graceful exit. The summary has no script/type or stack and offers no specific source to investigate externally. The origin, relation to the loader and effect on gameplay or persistent state remain UNKNOWN. Current evidence establishes no severe gameplay integrity defect, in the initial menu test. Monitor the diagnostic in any approved test. Stop on materially worsened or state-related recurrence, validity problems, critical exceptions or gameplay/UI failure.

## 4. Build and Reference Integrity

App 2904000, build 27031902 and Unity product version 6000.0.74f1 were rechecked. The two original hashes match the approved x64 IL2CPP environment. The BepInEx archive and Unity ZIP hashes match. BepInEx.Core, BepInEx.Unity.IL2CPP, Il2CppInterop.Runtime, Il2CppInterop.Generator, Runtime, UnityEngine.CoreModule, Unity.Netcode.Runtime and Il2Cppmscorlib matched their deployment or interop inventory. The verified host is BepInEx 6.0.0-be.788, Il2CppInterop 1.5.3 and packaged .NET 6.0.7. [Reference identity and hash table](../research/LOADER_ENVIRONMENT.md#test-generated-interop-and-reference-identities)

## 5. Development Toolchain and Dependencies

SDK 10.0.400 restored exactly Microsoft.NETCore.App.Ref 6.0.36 from the isolated local feed. NUPKG SHA-256 is `f4b66056820517ca8dc94bbc91d26b6062eeb4c17f70bd8af361cddb2c30971f`. On the downloaded file, `dotnet nuget verify --all` exited 0 and reported Microsoft Corporation author signature and NuGet.org Repository by Microsoft countersignature. Their certificate SHA-256 values were `566a31882be208be4422f7cfd66ed09f5d4524a5994f50ccc8b05ec0528c1353` and `1f4b311d9acc115c8dc8018b5a49e00fce6da8e2855f9f014ca6f34570bc482d`. Restore kept all caches and outputs in the approved SI-T005 directory. No additional package was acquired. [Build commands](../research/RUNTIME_CLOCK_VALIDATION.md#build-inputs) · [Official package](https://www.nuget.org/packages/Microsoft.NETCore.App.Ref/6.0.36)

## 6. Source Architecture

ProbePlugin validates inputs and uses the pinned host's AddComponent API. ClockProbeComponent owns Unity-thread observation, cadence and bounded export. MissionClockProvider implements managed state transitions, clock validation and explicit availability. The managed runner links that provider source for deterministic checks. [Pinned host API](https://github.com/BepInEx/BepInEx/blob/5b766a3/Runtimes/Unity/BepInEx.Unity.IL2CPP/BasePlugin.cs)

## 7. Binding and Lifecycle Implementation

Generated metadata exposes the public concrete singleton and clock getters, the boolean run-start getter and Netcode IsSpawned. The source uses the project's own component, normal Unity object liveness and scene checks, and the typed generated read of the known start bit. A targeted native inspection of GameplayEndManager.IsEndingRun verified a compare against the end-state field's zero value with no calls or writes. The candidate requires a same-scene live, spawned end manager in the non-ending state. The clock is read only with a live, active and spawned concrete RunManager with the start bit set.

Store only scene/instance identity and samples. Clear the prior snapshot before acquisition, reset on an observed invalid state or changed identity, and clear on component teardown. Latch exceptions, regressions and invalid readings. Acquisition runs at scheduled samples with no scene-wide search. Sections 10 and 13 report the two-mission runtime observations and their limits. [Lifecycle details](../research/RUNTIME_CLOCK_VALIDATION.md#availability-and-lifecycle)

## 8. Build and Offline Test Results

The final Release builds for the net6.0 plugin and net10.0 offline runner each completed with zero warnings and zero errors. The runner passed active zero, positive/frozen time, negative/NaN/infinite rejection, missing receiver, invalid scene, run transition, stale clearing, regression, exception and fault latch, cadence and no catch-up, and ring wrap with 100 samples in capacity three. The ring retained the last three in order and reported 97 overwritten. The production buffer uses the same logic with capacity 8,192.

Initial restore requested unused transitive WindowsDesktop and AspNetCore targeting packs. The project now disables transitive framework-reference downloads. The local-reference check was scoped to non-empty HintPath entries after an SDK-generated reference had none. The generated UnityEngine.CoreModule exports its own public NullableAttribute, which collided with compiler nullable handling. A compile-time alias for that module resolved it while preserving normal references and nullable checking.

Plugin identity is `SpellIntelligence.Probe, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null`. The BepInEx ID is `spellintelligence.clock.probe`, plugin version 0.1.0. The DLL is 22,528 bytes with SHA-256 `bff50eb9c8d70e703caebd3d28c51898887d76549fb5284a8084964c8d17cda7`. The deployment includes only the DLL from the build output. Metadata shows net6.0 framework references and the pinned loader and game dependencies documented in the guide. Comparing framework member references to the packaged 6.0.7 implementation metadata found all 69 distinct type/name/arity/generic arity/instance member keys. The scan found no native imports. The metadata comparison is a compatibility screen. Actual loading, JIT and interop execution require the approved game test.

## 9. Deployment Authorization and Inventory

The isolated SI-T005 directory holds the exact `deployment-inventory.json` for 230 files and the prepared `BepInEx.cfg`. Verified all 229 prior loader payload inputs and the new plugin, both original game source hashes, and all 176 preserved interop DLL hashes. The official review ZIP hash matched ae70f9de558493e8117341b0bcfc73188812e25d2c0484952bc85d8681a7fa73. Its inventory member SHA-256 matched 9309bf77c724e3c628c66462da1948a3bf8c580563c0184c1da5b87040b56e12. The local JSON bytes have a different serialization hash. The 230 entries, their relative paths, lengths and hashes match the review member exactly. All six reviewed source/project files matched archive bytes. The source review score is 93/100 and approval covers controlled test deployment only.

The game and bootstrapper were closed. Steam app 2904000 and build 27031902, both source hashes, all 230 input lengths and hashes, all 176 interop DLL hashes, the Unity cache and the generation marker were verified. All 230 destination paths and six game-root additions were collision-free. Files were added using exclusive creation. Post-copy, all deployed hashes and lengths matched. The original root entries and both source hashes matched again. The only plugin is the reviewed probe and patchers is empty. The config points to the external interop profile and disables regeneration. The baseline is saved in the isolated SI-T005 directory. [Exact deployment and rollback plan](../research/RUNTIME_CLOCK_VALIDATION.md#reversible-deployment-plan)

## 10. Runtime Test Results by Scenario

An initial prelaunch check found an existing Steam game process. Codex issued no launch for it. Steam showed that process closing at 15:51:22 and a separate process opening at 15:51:45 local time. Their exports were preserved outside the repository and excluded from the single-process comparison. At the owner's request the second process was closed, the first deployment was rolled back and verified, and the same reviewed 230-file inventory was redeployed and verified. Codex then issued one Steam launch for the repeat at 17:15:31 local time. The owner performed all gameplay. Steam recorded exit code 0 at 17:22:41 for this process.

| Phase | Repeat-session observation |
| --- | --- |
| A. Main menu | Observed at 17:16:15.590 local. Nearest sample was Unavailable with no seconds. The solo lobby also returned no seconds. |
| B. First solo start | First valid lifecycle 1 sample at 17:17:13.345, 0.033342898 s. |
| C. Progression | Gameplay observations aligned to valid samples including 10.787912 s and 23.064386 s. Lifecycle 1 advanced to 104.65479 s without a fault. |
| D. Pause and resume | Pause menu observed at 17:18:08.105. 119 samples remained at 27.07372 s over 30.335 s, spanning the observed menu. The same lifecycle advanced after resume. |
| E. Natural upgrade | Upgrade screen observed at 17:18:45.557. 93 samples remained at 42.993427 s over 23.911 s, spanning the observed screen. The next gameplay observation aligned with 56.920895 s. |
| F. First mission exit | Last valid reading was 104.65479 s. The next sample, 0.254 s later, was Unavailable. Mission Stats showed 01:45. |
| G. Second solo start | Same process, new lifecycle 3, first valid value 0.1000711 s. Normal gameplay observed. Last valid value 27.079384 s. |
| H. Return and exit | Second Mission Stats showed 00:27 and the probe was Unavailable. 142 trailing samples had no value before teardown. Steam recorded a normal exit and one complete CSV was produced. The final main-menu screen itself was not captured. |

The repeat loader log recorded one probe load, preload of 176 interop assemblies and one complete chainloader startup. It contained no regeneration, Unity cache download, probe stop or fatal marker. One recurrence of the previous Unity serialization-layout error was recorded. No new state-related symptom was observed in the scoped test.

## 11. Clock Accuracy and Evidence Classifications

Runtime readings are OBSERVED. Differences below are DERIVED against the game's independently displayed Mission Stats value, at 1 s display precision. The endpoint comparison uses the last available sample, followed by an unavailable sample about one sampling period later. The provisional tolerance is 1.25 s (one display unit plus one nominal sample interval).

| Run | Game summary | Last valid probe | Absolute difference |
| --- | --- | --- | --- |
| 1 | 01:45 (105 s) | 104.65479 s | 0.34521 s |
| 2 | 00:27 (27 s) | 27.079384 s | 0.079384 s |

Both endpoints meet the tolerance. This comparison covers agreement with the game's summary. The summary's underlying source independence and continuous in-run absolute accuracy remain unverified. Pausing, upgrades and reset coverage are limited to the observed solo run paths. Countdown remains D. UNKNOWN.

## 12. Performance Measurements

The repeat CSV contains 1,570 samples, 950 available and 620 unavailable, with zero faults and zero overwritten rows. The scheduler reported eight skipped intervals. Separately, consecutive elapsed timestamps gave a minimum interval of 250.000 ms, median 255.748 ms, p95 266.950 ms and maximum 1,005.720 ms. The p95 uses the nearest-rank quantile. Sample-work median was 0.02135 ms, p95 0.031 ms and maximum 11.8972 ms. The measured p95 is below the provisional 0.25 ms budget. Allocation median and p95 were zero bytes and the maximum was 72,504 bytes. These are managed-thread sample measurements during one session. Total frame impact and native allocations were not measured.

Retained repeat CSV SHA-256 `7a7e8adad229f87a3319f5151ded650a4c5542a8714777c004b2554e93bb6726`. Sanitized runtime summary SHA-256 `00087077f59dae979229689a209555441be92e09a6059835eeaf9901001423b5`. Both remain in the approved external SI-T005 folder.

## 13. Errors, Limitations and Remaining Unknowns

SI-CR-005 scored the audited source at 93/100. No false-unavailable state was observed at the sampled gameplay, pause or upgrade screen points. The candidate scene checks may be restrictive for other scene layouts. The tested exit and restart produced distinct lifecycles, while reused same-identity objects and transitions between samples remain unverified. The repeat confirmed host initialization and concrete generic singleton access for the two solo runs. Graceful teardown exported one CSV. Other teardown paths and native failure containment remain unverified. Sampling intervals were measured separately from the skipped counter. The audited source and lifecycle gates were retained.

The 52/3660-byte Unity serialization error recurred once during startup. Its type, stack and broader effects remain UNKNOWN. Neither a broader compatibility claim nor a change to the runtime gates follows from the test.

## 14. Rollback and Integrity Verification

Both processes in the prior attempt exited normally. The original game-root baseline was verified before preparing the repeat. After the repeat exited normally, the rollback checked closed processes, the approved file list, config defaults and three identified test-generated files. Removed the 230 reviewed deployment files and only the identified loader log, native stderr log and chainloader cache, then removed the empty test directories. Nine original root entries, their original file hashes and both source SHA-256 values matched. Checked Steam LaunchOptions remained unpopulated. All 176 interop DLLs and the generation marker were verified and retained outside OneDrive with the probe exports and sanitized logs. Ordinary gameplay persistence is separate from binary rollback.

## 15. Files Changed

Added this report, SI-T005 task, runtime validation guide, three probe source files with a project file, and a package-free managed test project. Updated current decision, roadmap, README, loader environment and Game Data Map. The accepted SI-T004 closure is committed separately. SI-T005 changes are uncommitted.

## 16. Proposed Next Task

Pending management review and separate authorization, implement a minimal first HUD slice for elapsed mission time on build 27031902. Consume the existing availability and lifecycle model, display unavailable outside a validated run, and keep timer presentation independent of diagnostics. Require no countdown, unchanged probe semantics, correct reset and pause behavior for the observed solo scenarios, and a separately measured frame budget. Keep broader availability conditions and serialization diagnosis open. This task has not started.

## 17. Acceptance Status

| Criterion | Result | Basis |
| --- | --- | --- |
| AC-01 | Satisfied | SI-T004 accepted and committed. |
| AC-02 | Satisfied | Pinned game, loader, cache marker and reference hashes matched. |
| AC-03 | Satisfied | Signed targeting pack and net6.0 build verified. |
| AC-04 | Satisfied | Bounded source, audited plugin and deterministic tests. |
| AC-05 | Satisfied for tested solo transitions | Concrete binding and liveness worked in one repeat process. Other instance-reuse cases remain open. |
| AC-06 | Satisfied for mission-summary endpoints | Agreement within 1.25 s for both endpoints. Continuous absolute accuracy and summary source independence remain open. |
| AC-07 | Satisfied for tested solo transitions | Pause, resume, upgrade, exit and second-run reset observed. Final main-menu screen uncaptured. |
| AC-08 | Satisfied for measured sample work | Actual intervals and p95 reported. Recurrent serialization error documented. Whole-frame impact unmeasured. |
| AC-09 | Satisfied | Authorized repeat rolled back. The earlier separately opened process was excluded. Original root and source fingerprints matched. |
| AC-10 | Satisfied | Bounded elapsed-time HUD proposal only. |

**SI-T005 status: REVIEW.**
