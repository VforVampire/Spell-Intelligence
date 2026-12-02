# SI-TR-002 | Recovery Closure, Baseline Commit & Local Technical Discovery

Spell Intelligence · SI-T002 v1.1 · 2026-12-02 · **REVIEW**

## 1. Executive Summary

SI-R001 was accepted at 96/100 and the initial local baseline was committed. Steam build `27031902` uses Unity `6000.0.74f1` and Windows x64 IL2CPP. Local metadata matches the mission-clock field and identifies a public instance method returning `System.Single`. The next-objective countdown source remains **D. UNKNOWN**. No active loader profile or native method behavior was established.

## 2. Recovery Closure

Current-state documents record SI-R001 acceptance at 96/100 and retain SI-T001 conditional acceptance at 87/100. Historical SI-RR-001 and SI-TR-001 retain their original REVIEW handoffs. SI-T001 v1.1 was recovered from the original management conversation and preserved as a historical task definition.

## 3. Historical Task Restoration and Hash Checks

| Artifact | SHA-256 | Result |
| --- | --- | --- |
| SI-TR-001 workspace file and supplied archival copy | `11cba49202a84acdba219b969859e6172e1a27a81ef855a470dacbc4d6017a9d` | Both match management's hash. |
| Supplied SI-T001 v1.1 and [restored copy](../tasks/SI-T001.md) | `2f8ab67669b816977c14bceaa68821257935963ce96f8f0590486cc9a16ba2e0` | Both match management's hash. |

The original historical repository was unavailable for comparison.

## 4. Initial Git Baseline

`c19f4986a46d388f511f4caf43753cf1d4cce55f` on `main`, message `docs: establish recovered project baseline`. The root commit contains the 11 reviewed policy and documentation files. Staged blobs matched workspace bytes. Markdown hard breaks in the charter and historical task were preserved. The sandbox required scoped approval for Git metadata writes. The supplied identity was applied to the commit invocation. No remote was configured.

## 5. Local Execution Environment

Local Windows 10.0.26300, host x64. Verified workspace access, Steam executable and library mapping access, readable game manifest and game binary/metadata access. The workspace is on C: and the Steam game directory is on D:. See [local environment evidence](../research/LOCAL_ENVIRONMENT.md).

## 6. Installed Game Identity and Build Evidence

Steam app `2904000`, build `27031902`. The executable and Unity player version resources identify Unity `6000.0.74f1 (7685f01dc6be)`. The executable PE machine value is `0x8664` (AMD64), independently of the host architecture. `GameAssembly.dll` and metadata v31 establish IL2CPP. The [inventory](../research/LOCAL_ENVIRONMENT.md) records relative paths and SHA-256 fingerprints. An independent game product version remains UNKNOWN.

## 7. Loader, Interop, and Mod Profile Inventory

No BepInEx core, generated game interop, Harmony or Il2CppInterop binaries were found in the game tree. Vortex and Overwolf data roots were present. The scoped per-user directory checks identified no matching Spell Brigade profile. An active profile, loader versions and architecture, relevant installed mods and assembly identities remain UNKNOWN. Supply the specific profile location or a sanitized inventory if a matching profile exists.

## 8. Development Toolchain Assessment

The installed SDK is `10.0.400`. Available runtimes span .NET 8, 9 and 10. PowerShell sufficed for the static table inspection. The dedicated inspectors named in the [inventory](../research/LOCAL_ENVIRONMENT.md) were unavailable in the checked locations. A Windows x64 IL2CPP loader and its matching interop runtime and build-matched reference for the `Runtime.dll` types are candidates. The project framework depends on the selected loader's target and reference set. SI-TR-001 records an external `net6.0` example. Local loader support and any Harmony dependency remain unresolved. Prefer an ordinary verified read if available.

## 9. Mission Clock Discovery

Evidence is local static metadata in build `27031902`, linked by the image's type-row range to the logical IL2CPP image `Runtime.dll`. The namespace string is empty.

| Member | Locally verified | Remaining limits |
| --- | --- | --- |
| `RunManager.currentRunTimeInSeconds` | Field token `0x0400269C` on type token `0x02000968`. Field type index `60159` also appears on `currentCycleTimeInSeconds`. | Exact field type, visibility and static/instance flags require native type-table or matched interop evidence. External reference indicates a float. |
| `RunManager.GetCurrentRunTimeInSeconds()` | Method token `0x06003CAA`, zero parameters, flags `0x01E6` (public, instance). Return index `60158` matches `System.Single` by-value index. | Native body, field relationship and side effects are UNKNOWN. |

`Awake`, `Update`, `StartRun` and `StartNewCycle` are lifecycle investigation leads. Candidate acquisition would use the active run's `RunManager` instance after verifying its owning reference and invalidation behavior. Exact acquisition path, initialization, reset, time source and scaled time behavior remain UNKNOWN. Mission Timer's freeze behavior and DamageMeter's read are external references. Local pause and upgrade-screen behavior was neither established statically nor observed at runtime.

## 10. Objective Schedule Discovery

| Local metadata structure | Evidence and interpretation |
| --- | --- |
| `RunConfiguration` and `RunManager` | `RunDurationInSeconds`, `Waves`, `WavesAfterFirstCycle`, separate run/cycle time fields, `CurrentWave` and `StartWave` support a possible wave-derived model. Units and trigger ordering require implementation evidence. |
| `ObjectiveDeterminer` | `waveNumbersForObjectives`, `unlockedObjectives`, `cooldownPerObjective`, `GetObjective` and `GetRandomObjective` point to potential wave, eligibility and selection dependencies. Names alone establish no rule or probability. |
| `ObjectiveDirector` and definitions | `ActiveObjective` getter, `OnObjectiveStarted`, `OnObjectiveEnded` and `SuccessfullyCompletedObjectives` metadata identify current state and lifecycle leads. `ObjectiveConfiguration` and its repository expose objective definitions and lookups. |

**Countdown classification: D. UNKNOWN.** No authoritative stored deadline (A) was identified in the examined structures. A wave-based calculation (B) and a conditional forecast (C) remain hypotheses. Trace actual conditions and configuration before deciding whether a countdown can be supported. An active objective or start event establishes no future deadline.

## 11. Updated Feature Feasibility Assessment

SI-M01 elapsed time remains LIKELY, now with a matching field declaration and a typed method signature. The method's read-only behavior and runtime semantics are open. Upcoming objective time remains UNKNOWN. SI-M02 through SI-M07 retain their historical classifications. No feature was implemented or game-tested.

## 12. Evidence and Reproduction Instructions

1. Read the Steam library mapping and app manifest as text. Extract `appid`, `buildid` and `installdir`. Inspect PE version resources and the machine word immediately after the PE signature. The PE header pointer is the little-endian 32-bit value at file offset `0x3C`. Verify fingerprints with `Get-FileHash -Algorithm SHA256`.
2. Read fingerprinted metadata bytes using PowerShell. Verify the magic and version at offsets 0 and 4. Interpret header table entries as little-endian offset and byte length pairs. For this file use pairs at offsets 24 (strings), 48 (36-byte methods), 96 (12-byte fields), 160 (88-byte type definitions) and 168 (40-byte images). Use NUL-terminated strings indexed from the string table base.
3. In the type row read name, namespace and by-value type index at offsets 0, 4 and 8. Field and method starts are at 32 and 36, with 16-bit counts at 68 and 64. Image type start/count are at 8/12. Field rows hold name index, type index and token at 0/4/8. Method rows hold name, declaring type, return index, token, flags and parameter count at 0/4/8/24/28/34. Cross-check declaring type and token prefixes. RunManager is row 2410. Inspect the neighboring objective types named in §10 the same way.
4. Inspect install and scoped profile directories for loader components using the inventory names. Use `dotnet --list-sdks` and `dotnet --list-runtimes`. Check Git and historical hashes locally.

Static inspection and repository checks were performed. No compilation, unit test, or in-game validation ran.

## 13. Blockers and Remaining Unknowns

The exact field type and flags, native method behavior, instance lifetime and reset, clock semantics, scheduling conditions, and loader/profile compatibility remain open. The smallest next input is a build-matched existing reference/profile, or approval for a suitable offline inspector and a native static follow-up. Generating interop by starting the game would require separate authorization.

## 14. Proposed Runtime Validation Plan

Conditional on a build-matched x64 IL2CPP loader, matching interop runtime and reference, a verified active-instance acquisition path, and static evidence that the candidate read preserves game state. Obtain separate owner approval for isolated profile deployment and solo game launch. Sample only the chosen read at 4 Hz in memory. Compare against an independently visible mission timer with recorded display precision. Check steady progression, normal pause/resume, upgrade screen entry/exit, and teardown and reset into a second run. Record sampling overhead, allocation, frame time and dropped samples against an uninstrumented solo baseline.

Pass if the read agrees within one display unit plus one sampling interval, freezes in independently verified frozen states, resumes without a jump beyond the tolerance, and resets at the run boundary. Agree on a performance budget before testing. Stop and mark unavailable on build mismatch, stale instance, read errors or repeated discrepancies. Lack of an independent reference yields partial evidence. After exit, disable the probe, remove only its files from the isolated profile, restore prior launch selection, and verify the profile inventory. No probe was implemented or executed.

## 15. Files Changed

The baseline includes the restored `docs/tasks/SI-T001.md`, recovery documentation and closure edits to README, ROADMAP and DECISIONS. The SI-T002 handoff adds `docs/tasks/SI-T002.md`, `docs/research/LOCAL_ENVIRONMENT.md` and this report. It updates README, ROADMAP, DECISIONS and the Game Data Map. SI-T002 changes remain uncommitted. The historical reports and charter were preserved.

## 16. Proposed Next Task

After management review, authorize a focused offline clock implementation and instance-lifecycle verification for build `27031902`. Require a compatible inspector or existing build-matched artifacts. Acceptance requires traceable field flags and type or equivalent verified read, documented instance lifetime and implementation path, and a concrete schedule classification or scoped UNKNOWN. Consider a solo probe only after those gates. SI-T003 has not started.

## 17. Acceptance Status

| Criterion | Result | Basis |
| --- | --- | --- |
| AC-01 Recovery Closure | SATISFIED | Historical task restored and SI-R001 accepted. |
| AC-02 Version Control Baseline | SATISFIED | Reviewed local root commit recorded. |
| AC-03 Local Access | SATISFIED | Steam files and separate game installation read. |
| AC-04 Build Identity | SATISFIED | Build, Unity, PE machine, backend and fingerprints verified. |
| AC-05 Loader and Toolchain | SATISFIED for scoped inventory | SDK and known artifacts recorded. Active profile and loader identities remain open. |
| AC-06 Mission Clock | SATISFIED for local match | Exact field name and token, typed candidate method. Field flags/type and behavior remain open. |
| AC-07 Objective Schedule | SATISFIED for static investigation | Nearby definitions and selection/event structures identified. Countdown D. UNKNOWN. |
| AC-08 Evidence Integrity | SATISFIED | Build-specific findings and limits documented. |
| AC-09 Scope Compliance | SATISFIED | Read-only inspection and authorized local repository changes. |
| AC-10 Next Development Gate | SATISFIED | Bounded offline verification and conditional runtime proposal documented. |

**SI-T002 status: REVIEW.**
