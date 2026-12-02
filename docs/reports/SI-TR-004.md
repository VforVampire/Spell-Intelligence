# SI-TR-004 | Isolated Loader Bootstrap & Interop Validation

2026-12-02 · Phase 0 · **REVIEW**

## 1. Executive Summary

The single authorized Steam launch reached the main menu with BepInEx 6.0.0-be.788. The loader generated and preloaded 176 interop DLLs and completed chainloader startup with zero plugins and patchers. The game exited through Quit with Steam exit code 0. Both clock getters and the generic singleton accessor were found in the generated bindings. Rollback restored the nine original root entries and both source hashes. One Unity serialization-layout error was logged. It did not prevent the observed startup and exit. Its broader effect remains unknown.

## 2. SI-T003 Closure and Git Commit

Seven accepted SI-T003 documents were committed locally as `609d4f3bf317bf391181241c1a3d359b62fb505c`, with parent `9919ea4245fe7229bf84bce64078b8daed1d2082`. The historical SI-TR-003 REVIEW handoff remains intact. SI-T001 remains conditionally accepted at 87/100. SI-R001 and SI-T002 retain acceptance at 96/100 and 94/100. Production implementation and runtime clock validation have not started. Countdown is D. UNKNOWN.

## 3. Installed Build Integrity

App 2904000, Steam build 27031902, Unity 6000.0.74f1, AMD64 PE and IL2CPP metadata header 31 matched the targeted build. Both SHA-256 fingerprints matched. Layout 31.1 is from SI-T003 on the same inputs. [Fingerprint record](../research/LOCAL_ENVIRONMENT.md)

## 4. Artifact Isolation and Tool Reproducibility

The existing `local/analysis` directory sits inside the configured OneDrive root. OneDrive was not running during the check. This observation leaves previous sync state unknown. Git ignores do not control cloud sync. The approved `%LOCALAPPDATA%/SpellIntelligence/Analysis` and `Bootstrap` destinations were checked against one distinct configured sync root from environment and registry discovery. Their existing ancestry had no reparse point. The copy to `Analysis` matched all 16,929 relative file paths, lengths and SHA-256 hashes (48,352,222 bytes). The original remains in place. Deleting a local original would leave the status of previous cloud copies unresolved.

The local helper contained a hardcoded install path. The reviewed repository copy replaces it and implicit Capstone discovery with explicit CLI inputs. It contains project-authored inspection logic and build fingerprints. It reproduced the two getter disassemblies using local Python and previously approved Capstone, with no Cpp2IL reconstruction rerun. [Helper usage](../research/ANALYSIS_TOOLCHAIN.md)

## 5. Loader Package Provenance

The pinned listing verifies publisher BepInEx, version 6.0.788, x64 Unity IL2CPP and upstream build 788+5b766a3. The official archive passed ZIP CRC validation. Local SHA-256 is `ce25d925f9eaba817214f5d6b2083b8e135ed0592b5a61b9f75ea5d4c02f5300`. A publisher digest or signature was not found. The exact package contains Doorstop x64 4.5.0, .NET 6.0.7, BepInEx 6.0.0-be.788, Il2CppInterop 1.5.3 and bundled Cpp2IL development.1452. Archive licensing evidence and upstream terms are documented. [Loader environment](../research/LOADER_ENVIRONMENT.md)

## 6. Profile Isolation and Baseline Inventory

Recorded the game root inventory and checked scoped Steam launch configuration, manager discovery and the expected LocalLow path. No matching active profile was established. The manual loader-only profile deployed 229 files across six authorized root additions after a process, build and collision check. Every file matched its approved length and SHA-256. The plugins and patchers directories are empty. The pre-deployment baseline is retained in the isolated profile. [Isolation plan](../research/LOADER_ENVIRONMENT.md#isolation-and-rollback-plan)

## 7. Permissions and Dependency Acquisition

Owner approved and completed the exact package acquisition and scoped LocalAppData writes. The shipped configuration enables generation and requires the listed Unity 6000.0.74 archive for the fresh profile. The approved ZIP was cached and verified offline. Its local SHA-256 is f6053fdf4ed845aa976a3d8c763f562ad96d943b905394d148efeac1a189e4de. No publisher digest or signature was located. The final 229-file manifest includes the staged config hash and passed collision checks. Deployment, launch and scoped rollback were authorized and executed.

## 8. Loader-Only Launch Results

Immediately before launch the 229 deployment files, empty plugins and patchers, both source hashes and the Unity ZIP were verified. Steam App ID 2904000 was started once. The BepInEx log recorded local Unity library extraction, IL2CPP metadata layout 31.1, bundled Cpp2IL completion, interop generation, preload of 176 assemblies and chainloader startup complete. It recorded zero plugins to load and zero patcher plugins loaded. There was no loader dependency download marker or critical preloader/interop exception in the observed log. The game made its normal EOS startup service requests. A game window showed the usable main menu. Quit was selected there, and Steam recorded process exit code 0. No mission, matchmaking or clock probe was performed.

Unity logged one scripted-object serialization layout mismatch (52 bytes read, 3660 expected). Its cause and impact outside the observed menu test were not determined. The test also reported ordinary Unity/EOS warnings.

## 9. Interop Generation Results

Generated references remain under the isolated Bootstrap profile's interop directory. The sidecar generation hash and method-address/xref caches remain there. A per-DLL SHA-256 inventory and allowlisted sanitized loader diagnostics were saved alongside the profile manifest. The archive and DLLs remain outside Git and OneDrive. [Assembly identities and hashes](../research/LOADER_ENVIRONMENT.md#test-generated-interop-and-reference-identities)

## 10. RunManager Binding Validation

Offline PEReader metadata inspection of generated Runtime.dll found global RunManager, NetworkSingleton<T> and IRunManager. The RunManager base TypeSpec resolves to NetworkSingleton<RunManager>. Both RunManager clock methods are public virtual instance methods with managed signature blob 20000C (zero parameters, System.Single return). The generic base has public static get_Instance with signature blob 00001300 (zero parameters, declaring-type parameter T return).

IRunManager has its own wrapper type and both methods. Generated RunManager has no CLR InterfaceImpl row for IRunManager. Use the concrete binding for any future probe and verify that the closed generic Instance accessor compiles and resolves under the host. The signature evidence agrees with SI-TR-003 for the two clock reads. It supplies no new native implementation or runtime behavior evidence.

## 11. Development Framework and Reference Assessment

The actual BepInEx Unity IL2CPP host and Il2CppInterop runtime target net6.0. The packaged .NET 6.0.7 CLR hosted this test. SDK 10.0.400 and its 10.0.11 targeting pack are installed. A 6.0 targeting pack was not found in the checked SDK or user NuGet cache. A build still requires an approved .NET 6 reference pack or a minimal restore of Microsoft.NETCore.App.Ref for net6.0. Compilation was not attempted.

Use references from the exact pinned package and the preserved build-matched interop output. Start with BepInEx.Core, BepInEx.Unity.IL2CPP, Il2CppInterop.Runtime and generated Runtime.dll. Add generated UnityEngine.CoreModule, Il2Cppmscorlib and Unity.Netcode.Runtime as required by Unity object validity and the singleton base hierarchy. Resolve any additional transitive compile reference only when the compiler demonstrates the need. Keep reference inputs and build output outside OneDrive. A future approved probe DLL would deploy only to the isolated test plugin location. Ordinary getter access requires no explicit Harmony patch.

## 12. Rollback and Post-Test Integrity

Confirmed the game and bootstrapper had exited. The loader had rewritten its temporary config to add four default settings. All reviewed settings still matched. The only extra deploy-tree files were the loader log, native stderr log and chainloader metadata cache. Preserved an allowlisted diagnostic summary and the interop inventory in the isolated profile. Removed the 229 inventoried deployment files, the three verified test outputs and their empty directories individually. All nine original root entries, original top-level file hashes and both critical source SHA-256 fingerprints matched the saved baseline. Steam launch options were unpopulated before and after. No existing profile selection was changed. Generated external interop and the original OneDrive analysis copy were retained.

## 13. Limitations and Remaining Unknowns

The launch verifies menu-level compatibility. The logged Unity serialization-layout mismatch remains a diagnostic to monitor in any separately authorized test. Clock sampling, compiled use of the closed singleton binding, lifecycle transitions, pause and second-run behavior remain untested. The missing .NET 6 development targeting references gate compiling the probe. Objective countdown remains D. UNKNOWN.

## 14. Files Changed

SI-T003 closure is committed. SI-T004 adds this report, the task, the loader environment and the portable helper. It updates the analysis toolchain guide, Game Data Map, README, roadmap and decision register. These changes are available for review in the worktree.

## 15. Proposed Minimal Runtime Probe

Obtain management approval and the required .NET 6 targeting references before building a minimal read-only probe. Validate compile-time resolution of the concrete RunManager singleton and both fingerprints. Obtain separate authorization for deployment and a controlled solo run. Resolve the concrete singleton on the Unity thread at valid lifecycle boundaries. Reject invalid references and clear the sample on scene exit, teardown or run identity change. Sample the ordinary run getter at 4 Hz in memory. Compare with an independently visible mission clock during normal play, pause/resume, upgrade selection and a second run. Pass when readings agree within one display unit plus one sampling interval, freeze during independently verified frozen states, and reset at the next run. An unavailable independent reference yields partial evidence. Stop on loader errors or stale bindings, then close and roll back the isolated profile.

## 16. Acceptance Status

| Criterion | Result | Basis |
| --- | --- | --- |
| AC-01 | Satisfied | SI-T003 accepted at 97/100 and committed locally. |
| AC-02 | Satisfied | Build and source fingerprints matched pre-test and after rollback. |
| AC-03 | Satisfied | Test artifacts and verified analysis copy are outside OneDrive and Git. Original analysis copy retained by instruction. |
| AC-04 | Satisfied | Exact package, local hashes, payload and Unity cache documented. |
| AC-05 | Satisfied | Approved 229-file deployment and isolated configuration verified. |
| AC-06 | Satisfied for menu startup | Loader, interop and chainloader completed. Unity logged one non-blocking-at-menu serialization error. |
| AC-07 | Satisfied for offline bindings | Build-matched references and concrete/generic member signatures verified. |
| AC-08 | Satisfied for assessment | net6.0 verified. Targeting pack and compile test are future prerequisites. |
| AC-09 | Satisfied | Game exited normally, temporary additions removed and original root and fingerprints restored. |
| AC-10 | Satisfied | Minimal probe plan and stop, comparison and rollback criteria documented. |

**SI-T004 status: REVIEW.**
