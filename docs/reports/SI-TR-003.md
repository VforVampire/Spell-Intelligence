# SI-TR-003 | Offline Analysis Toolchain & Mission Clock Verification

2026-12-02 · Phase 0 · **REVIEW**

## 1. Executive Summary

On Steam build 27031902, the concrete run-time getter returns a private instance float in one load and a return. Its Update path adds Unity's scaled frame delta while the run-start flag is set. Static evidence supports using the ordinary getter on a valid concrete instance. Instance lifetime, pause/upgrade behavior and second-run reset still require validation. Wave-based objective selection was confirmed. Seconds until the next objective remain D. UNKNOWN.

## 2. Previous Milestone Closure and Git Commit

SI-T001 remains conditionally accepted at 87/100. SI-R001 remains accepted at 96/100. SI-AR-002 and owner authorization closed SI-T002 at 94/100. Seven reviewed documents were committed locally as `9919ea4245fe7229bf84bce64078b8daed1d2082`, parent `c19f4986a46d388f511f4caf43753cf1d4cce55f`. The commit message is `docs: complete local technical discovery`. The Game Data Map labels the historical recovery snapshot separately. SI-TR-002 retains its original REVIEW handoff. Production implementation and runtime validation have not started.

## 3. Installed Build and Fingerprint Verification

The Steam manifest returned app 2904000 and build 27031902. UnityPlayer product version is 6000.0.74f1 (7685f01dc6be), the game executable PE machine is AMD64 (0x8664), and Cpp2IL loaded the native GameAssembly/metadata pair. The file header reports metadata 31 and Cpp2IL selects 31.1. Both measured hashes match SI-T002.

| Input | SHA-256 |
| --- | --- |
| GameAssembly.dll | bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19 |
| global-metadata.dat | eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642 |

## 4. Analysis Tool Selection and Provenance

No local Cpp2IL was identified on PATH or in the checked workspace, Downloads, per-user tools and package-cache locations. The owner approved the official Windows x64 Cpp2IL 2022.1.0-pre-release.21 acquisition and offline execution. The digest matched before execution. Release provenance, license, runtime model and exact commands are recorded in the [toolchain guide](../research/ANALYSIS_TOOLCHAIN.md).

## 5. Toolchain Setup and Validation Results

Cpp2IL detected the precise Unity version, selected the PE backend, resolved both registrations, mapped the method definitions and emitted declarations successfully. Diffable C# supplied the field layout, inheritance and interface evidence. The targeted native check used the PE bytes and the same distribution's Capstone 4.0. This avoided another tool download. All output resides under the Git-ignored local analysis directory.

## 6. Mission Clock Signature Verification

Logical image `Runtime.dll`, global namespace, `RunManager` token `0x02000968`. Cpp2IL reconstructs `private float currentRunTimeInSeconds` as an instance field, token `0x0400269C`. The public instance method `System.Single GetCurrentRunTimeInSeconds()` has zero parameters and token `0x06003CAA`. Metadata flags `0x01E6` encode public, final, virtual, hide-by-signature and new-slot. The concrete type derives from `NetworkSingleton<RunManager>` and implements `IRunManager`. The interface also has a different implementer, `TestRunManager`. A consumer should validate the concrete receiver and build before applying the native finding.

## 7. Native Implementation Findings

| Build-specific native entry | Verified implementation |
| --- | --- |
| Run getter, GameAssembly RVA `0x277A680` | `movss xmm0, dword ptr [rcx+0x108]` then `ret`. The operand matches the reconstructed run field. The body contains no writes, calls or conditional branches. |
| Cycle getter, RVA `0x277A630` | Same scalar load from the distinct cycle field at `+0x10C`, followed by return. |
| Update, RVA `0x277AED0` | A zero `runHasStarted` byte takes the exit branch. The active path loads each counter, adds the result of a call, and stores each sum. Both direct calls target RVA `0x388BC40`, independently matched to `UnityEngine.Time.get_deltaTime` in `UnityEngine.CoreModule.dll`, token `0x060010F1`. The unscaled and fixed getters map elsewhere. |

These RVAs and field offsets identify static evidence for this exact fingerprint. Use the ordinary getter via a compatible interop binding once the receiver is valid. Interface resolution, object acquisition and wrapper validity are separate from the leaf getter's behavior. Unity documents time-scale dependence for this delta. [Unity Time.deltaTime](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Time-deltaTime.html)

## 8. RunManager Instance and Lifecycle

The reconstructed generic base exposes a public static `Instance` getter, a private setter and a static backing field. Base `Awake` and `OnDestroy`, plus concrete `Awake`, `OnNetworkSpawn` and `OnDestroy`, identify lifecycle boundaries. On a branch of `StartRunOnClientRpc` the native implementation sets `runHasStarted` and clears the cycle counter. The inspected evidence does not establish when the total run counter first reaches zero or whether a second run creates a fresh object. Update increments both counters independently.

Candidate approach: resolve the supported singleton at a run/scene boundary on the Unity thread. Check concrete type, Unity-object validity and run identity before accepting a sample. Invalidate cached references on scene exit, destruction, network teardown or change of run. Reacquire at the next valid boundary. Exact singleton assignment/clearing order and wrapper handoff remain UNKNOWN. Pause and upgrade screens would freeze this accumulator if they stop Update or reduce the scaled delta to zero. Actual behavior in either screen remains unobserved.

## 9. Objective Schedule Findings

`RunConfiguration` has ordinary and later-cycle wave lists and a run duration. The wave coroutine declares an interval in seconds. Native `RunManager.StartWave` calls `ObjectiveDeterminer.Determine` and includes a call to `ObjectiveDirector.StartObjective`. The determiner accepts wave number and number of waves and returns a nullable objective. It compares those inputs, consults `waveNumbersForObjectives` on one path, conditionally calls `GetRandomObjective`, and can call `DecreaseCooldownForAllObjectives`. The determiner therefore has selection side effects and is unsuitable as a preview read.

These calls connect wave progression to selection and distinguish identity/cooldown logic from elapsed seconds. A validated mapping from current mission/cycle time to the next eligible wave start, including delays, transitions and alternative onset paths, remains unavailable. Countdown **D. UNKNOWN**. Neither an authoritative timestamp (A), a validated calculation (B), nor a calibrated forecast (C) was established.

## 10. Loader Bootstrap Recommendation

Candidate `BepInEx-BepInExPack_IL2CPP-6.0.788` is listed for The Spell Brigade and explicitly targets IL2CPP x64 Unity games. The publisher traces it to Windows x64 BepInEx 6 bleeding-edge build 788, revision `5b766a3`. Its pinned IL2CPP project targets `net6.0` and declares Il2CppInterop runtime/generator 1.5.3. Exact compatibility with this game build requires a separate test. [Community pack](https://thunderstore.io/c/the-spell-brigade/p/BepInEx/BepInExPack_IL2CPP/) · [Pinned loader project](https://github.com/BepInEx/BepInEx/blob/5b766a3/Runtimes/Unity/BepInEx.Unity.IL2CPP/BepInEx.Unity.IL2CPP.csproj)

1. With separate authorization, inventory launch settings, root files and selected profile. Use a fresh, loader-only isolated profile and preserve a comparison inventory. Inspect the exact package, x64 bootstrap, packaged CLR and dependencies before deployment. A loader-only launch needs the matching runtime payload. A future plugin build needs an SDK able to target net6.0 plus matching reference packs. Installed SDK 10.0.400 alone does not verify those references.
2. Allow only approved downloads for the exact pack and any required Unity base libraries. Confirm endpoints and local cache behavior before allowing first-start network requests. Track manager cache, profile loader/core/config, log, interop/cache and any manager-created root bootstrap files.
3. With explicit game-launch permission, perform one isolated solo loader launch with no project plugin. Verify clean startup, interop generation, exact dependency identities and a generated Runtime assembly containing the expected RunManager API. Recheck baseline fingerprints. Generated assemblies and logs stay local.
4. Stop on version mismatch, failed interop generation, unexpected file writes or network requirements. Preserve a sanitized error and close the game. Disable the profile, restore launch selection, remove only inventoried test additions, and compare against the original file inventory. Confirm normal launch behavior only if approved. [BepInEx IL2CPP installation](https://docs.bepinex.dev/master/articles/user_guide/installation/unity_il2cpp.html)

## 11. Evidence and Reproduction Instructions

Recheck the manifest, version resource, PE machine and both SHA-256 hashes. Use the [toolchain procedure](../research/ANALYSIS_TOOLCHAIN.md) for declarations, token-to-native lookup and concrete method disassembly. Python 3.14.5, PowerShell 7.6.9 and Git 2.55.0.windows.4 were available. The evidence consists of release documentation, local parsed declarations and native static instructions. No game process or live object was inspected. No compile or runtime tests were performed.

## 12. Limitations, Blockers and Unknowns

Loader/profile compatibility, generated bindings, singleton lifetime across scenes/runs, exact initial total-clock reset, active state at UI boundaries and future objective timing remain open. No blocker remains for review of the static result. A generated stub cannot validate native behavior.

## 13. Files Changed

The preceding seven-file SI-T002 milestone is committed. SI-T003 adds its [task](../tasks/SI-T003.md), this report and the toolchain guide. It updates the Game Data Map, decision register, roadmap and README. The ignored local tool, extracted native dependency, helper and generated declarations are outside the reviewed source inventory. Historical reports retain their original handoffs.

## 14. Proposed Next Task

Subject to management and owner approval, test a loader-only bootstrap with the exact package in §10. Required permissions cover package acquisition, isolated profile changes, one solo launch, generation of local references and rollback. Pass if startup succeeds, the two fingerprints still match, required loader/interop identities and build-specific RunManager binding are recorded, and the baseline configuration is restored. Runtime clock sampling remains a subsequent, separately authorized test.

## 15. Acceptance Status

| Criterion | Result | Basis |
| --- | --- | --- |
| AC-01 | Satisfied | SI-T002 accepted at 94/100 and committed locally. |
| AC-02 | Satisfied | Identifiers, PE architecture, Unity and both fingerprints match. |
| AC-03 | Satisfied | Pinned, hash-checked offline tool parsed this build. |
| AC-04 | Satisfied | Field type, visibility, ownership and method attributes resolved. |
| AC-05 | Satisfied | Concrete accessor maps to a single scalar load and return. |
| AC-06 | Satisfied for candidate strategy | Singleton and lifecycle leads identified. Transition behavior awaits validation. |
| AC-07 | Satisfied for bounded investigation | Native wave-to-selection path established. Seconds-to-onset remains unknown. |
| AC-08 | Satisfied for plan | Exact package, runtime, isolation, checks and rollback documented. |
| AC-09 | Satisfied | Offline file inspection, approved tool acquisition and local documentation only. |
| AC-10 | Satisfied | Loader-only gate has explicit prerequisites, permissions and criteria. |

**SI-T003 status: REVIEW.**
