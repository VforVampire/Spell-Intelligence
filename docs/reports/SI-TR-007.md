# SI-TR-007 | Objective Timing & Countdown Discovery

2026-12-02 · Steam build 27031902 · Phase 2

**Offline discovery status: REVIEW.**

## 1. Previous milestone and scope

SI-AR-006 accepts SI-T006 at **96/100** for the R01 solo HUD on build 27031902 at 1920×1080. The original 94/100 and R01 97/100 source reviews, failed runtime attempt, correction, and scoped limitations remain in [SI-TR-006](SI-TR-006.md). The verified local SI-T006 milestone is `a0d4953df768ec8c18f79434011a972e58f5df50` with message `feat: add validated mission clock HUD` and parent `7f0822a5db260721e4f1957c30a7414f0405f284` (SI-T005). Only the accepted SI-T006 files and edits were committed. SI-T007 work remains uncommitted.

SI-T007 inspected existing files and method bodies offline. The accepted provider, HUD and all nine reviewed source and project files still match the R01 archive. No game session, deployment, download, interop generation or gameplay method invocation occurred.

## 2. Build and provenance

VERIFIED. The Steam manifest identifies app 2904000 and build 27031902. UnityPlayer reports `6000.0.74f1 (7685f01dc6be)`. The native helper checked the pinned `GameAssembly.dll` SHA-256 `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` and `global-metadata.dat` SHA-256 `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642` before mapping native method bodies. Existing Cpp2IL declarations were cross-checked with the original metadata and native field usage. The approved bundle, Capstone DLL, generated Runtime.dll and preserved generation marker matched their pinned digests. No original game artifacts or raw analysis were added to the repository.

## 3. Conclusions by time domain

| Time domain | Finding | Evidence classification |
| --- | --- | --- |
| Elapsed mission time | Separate RunManager accumulator using scaled frame delta. The accepted solo HUD displays it. Continuous absolute accuracy remains partial. | VERIFIED static, OBSERVED in the prior solo runtime scope. |
| Cycle time and wave cadence | Separate cycle accumulator, reset on the inspected start RPC branch. The wave iterator chooses the cycle's list and yields a scaled `WaitForSeconds` of configured duration divided by wave count. | VERIFIED static. Nominal spacing is DERIVED from the configured inputs and the active list. |
| Future objective onset | The wave start passes the current wave and count into the selector. Candidate side-objective waves are 3, 7, 11 and 15. The last-wave branch selects the boss. No accessible stored deadline or validated mapping from live iterator progress to future activation was established. | VERIFIED static wave/selection rules. **D. UNKNOWN** for an authoritative future countdown. |
| Active objective remaining | The native timed objective panel formats `CountDownTimer.GetTimeLeftInSeconds()` on an already materialized objective. The concrete order timer accumulates scaled delta and returns a clamped seconds difference. | OBSERVED native countdown in R01, VERIFIED static UI and concrete timer paths. A-like stored active timing. Candidate wrapper use remains runtime-unverified. |
| Conditional selection and progression | Unlocked pool, cooldown and party weights affect which side objective is selected. The selection method invokes the weighted random path and updates cooldown state. Spawn/setup and variant activation are distinct stages. | VERIFIED static dependencies. Exact configuration values, fallback conditions and outcome distribution remain UNKNOWN. |

The method-level evidence, candidate matrix, all unresolved gates and the offline reproduction procedure are in [Objective Timing](../research/OBJECTIVE_TIMING.md).

## 4. Review and next step

A future, separately authorized validation can first establish closed director acquisition and lifecycle, then pair the concrete active timer read with the native display for one naturally activated solo objective. Observe pause and clearing only if those phases occur in scope. A future-onset HUD field remains unavailable. SI-T008 is unstarted.

| Criterion | Result |
| --- | --- |
| AC-01 | Satisfied. Scoped SI-T006 acceptance recorded and the local milestone commit verified. |
| AC-02 | Satisfied. Manifest, source fingerprints and local analysis inputs verified. |
| AC-03 | Satisfied. Iterator, selection, cooldown and spawn/notification bodies traced. |
| AC-04 | Satisfied. Native active lifetime separated from future onset and elapsed/cycle time. |
| AC-05 | Satisfied for bounded inspection. Generated IL and original bodies checked, with unresolved dispatch and lifecycle gates documented. |
| AC-06 | Satisfied. Nominal rules documented and future countdown remains D. UNKNOWN. |
| AC-07 | Satisfied. Reproduction and remaining semantics recorded. |
| AC-08 | Satisfied. Reviewed provider and HUD sources remain intact. |
| AC-09 | Satisfied. Offline file-only inspection preserved gameplay integrity. |
| AC-10 | Satisfied. A narrow read-only active-timer validation is proposed for later approval. |

## 5. SI-AR-007 scoped acceptance

The owner accepted SI-T007 at 96/100 for offline discovery on build 27031902. The REVIEW handoff and its evidence classifications above are preserved. The nominal inter-wave wait is configured run duration divided by the selected wave count. Side-objective candidate waves are 3, 7, 11 and 15, with final-wave boss selection taking precedence. Future onset remains D. UNKNOWN.

The active timer's static read path remains supported. Director acquisition and runtime lifecycle still need validation. Active-timer implementation is deferred because the native UI already shows remaining duration. Future-onset research is deferred until stronger evidence is available. Both items remain in the backlog.
