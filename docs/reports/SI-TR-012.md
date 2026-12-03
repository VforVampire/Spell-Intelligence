# SI-TR-012 | Startup Performance Investigation & First-Paint Attribution

2026-12-03 · Steam build 27031902 · **REVIEW**

## SI-AR-011 closure

VERIFIED locally. SI-T011 acceptance commit `c1315a72250dcd5173e95478bbfac9b4bd28d454` has the expected SI-T010 parent `6872ae2732f1932ac409a7fb6a99ac174a9b57e3`. SI-AR-011 accepted scoped two-stage solo runtime validation at 95/100. SI-CR-011 remains 96/100. The previous source, reports and external evidence are preserved. [SI-AR-011](SI-TR-011.md#si-ar-011-scoped-acceptance)

The six supplied CSV and JSON evidence hashes matched the retained records. The two retained screenshots also matched their hashes. Read-only analysis reproduced 8,304 ordinary records (194 defense, 384 enemy, 766 clock and 6,960 paint), 110 linked defense samples with one compound identity, and Armor 112 and Dodge 20% throughout those linked samples. All 440 armor-derived Float32 values matched independent arithmetic. The sampled values matched the native screenshot observations at the documented display precision. The nearest samples preceded their screenshots by approximately 16.2 ms and 115.7 ms. There were 84 unavailable defense rows without stale identity or scalar fields. Combined defense steady-state p95 was 0.0998 ms, with median and p95 combined managed allocation of 208 B. Of 197 available enemy samples, 111 had zero HP. No stream reported overwrite. [Retained evidence](SI-TR-011.md#retained-evidence)

Management supplied 0.1468 ms as the enemy active acquisition p95 excluding the first active anchor. For the 224 ordinary active enemy samples excluding the first active timestamp, sorting `total_ticks` and taking nearest rank `ceil(0.95 × n)` yields 0.1528 ms. The supplied value is present among the observations. The original percentile convention or exact subset was unavailable, so both results are recorded with their provenance. This does not affect the startup attribution.

## Offline startup investigation

VERIFIED build 27031902, Unity 6000.0.74f1, original GameAssembly and metadata fingerprints, all 176 pinned interop DLLs, the generation marker and pinned package hashes. Native inspection used the accepted read-only helper's fingerprint checks and Capstone hash. The work inspected generated PE bodies, original native targets, pinned loader and ClassInjector IL. [Provenance and fingerprints](SI-TR-010.md#pinned-provenance-and-work-performed)

OBSERVED initial paints of 182.7136 ms in SI-T009 and 954.2973 ms in SI-T011. DERIVED for SI-T011, the first two paint starts were 971.538 ms apart, with 17.2407 ms outside the measured first draw. The first draw accounted for 67.45% of the recorded paint work. It allocated 65,368 managed bytes. Later paint p95 was 0.0911 ms, with maximum 3.3776 ms. The clock start gap was 971.113 ms while the game clock moved from 0.0333348 to 0.0500007 seconds. The first successful effective-defense-stat row began about 3.27 s after first paint began. These observations locate a startup interval, with exact frame loss, causal responsibility and root cause still UNKNOWN. [Measurement boundaries and ranked hypotheses](../research/STARTUP_PERFORMANCE.md)

The draw includes lazy content and style creation, native binding calls, GUI state, geometry, three labels and restoration. The accepted implementation had only an enclosing wall timer. Build-matched IL confirms the `GUI.Label(Rect, GUIContent, GUIStyle)` route and known injected engine calls. The Configure warning is explained by the native-exposure eligibility filter rejecting a managed parameter. The managed call remains unchanged. The Unity serialization diagnostic remains unresolved. [Binding evidence](../research/STARTUP_PERFORMANCE.md#build-matched-call-chain)

## Diagnostic implementation and verification

The existing external directory accepts one new opt-in marker. The bounded profiler exports first-use anchors and four repaint attempts with separate stage timestamps, existing allocation windows and partial trace evidence. It introduces no GUI operation, gameplay call or prewarm. The provider state machines, acquisition conditions and cadences remain. The host and rendering source add timing hooks, the enemy and defense probes publish existing measured acquisition anchors, and the plugin declares version 0.5.0. The Configure body and signature remain unchanged. [Overhead and runtime experiment](../research/STARTUP_PERFORMANCE.md#instrumentation-and-overhead)

| Check | Result |
| --- | --- |
| Builds/tests | Plugin net6.0 Release and managed net10.0 runner built using SDK 10.0.400 and the existing isolated targeting 6.0.36 source, with 0 errors and 0 warnings. Accepted clock, HUD, enemy and defense tests and the new gating, retention and timing bookkeeping tests passed. |
| Binary | SpellIntelligence.Probe.dll, assembly 0.5.0.0, 87,040 bytes. SHA-256 `d1aa9619d6b9489c3e0ab988cb4f9c0173f5ff66d6183c56bd314f53ad494929`. |
| PDB and reproduction | SHA-256 `791da18d697d7db087cf7227b7e565ebd72f47e10a4990ef5ccf2aa4b1fbe230`. All 16 plugin source documents matched their PDB hashes and the CodeView identity matched. A forced repeat build reproduced both raw hashes. |
| Binding surface | Same assembly references as SI-T011, no new game member references or native imports. Ordered GUI calls are unchanged. The compiled Draw still calls the same three explicit content/style Label MemberRefs and restores GUI color. |
| Review package | Source, tests, exact binding evidence, verified manifest and Git-compatible focused patch against accepted SI-T011. The proposed game inventory retains 230 paths and 229 entries. The changed entry is the diagnostic plugin. |

Reproduce historical totals by loading the retained SI-T011 runtime summary and verifying hashes against its inventory and prior report, separating `record=sample` from anchor rows, recomputing ordered sample intervals, and comparing derived arithmetic with operation-by-operation Float32 rounding. Use the paired UTC anchors only for approximate cross-file correlation. To reproduce the build, use the [existing isolated commands](../research/HUD_ARCHITECTURE.md#build-and-offline-checks) with artifact names `SpellIntelligence.Probe.SI-T012` and `SpellIntelligence.Probe.Offline.SI-T012`. Repeat with `-t:Rebuild` and compare DLL and PDB hashes.

## Acceptance at handoff

| Criterion | Result |
| --- | --- |
| AC-01 | Satisfied. Prior scoped acceptance, commit and parent verified. |
| AC-02 | Satisfied for historical startup metrics. Evidence hashes and timings reproduced. The unrelated enemy percentile difference is documented. |
| AC-03 | Satisfied offline. Initialization, managed and native draw calls, and Configure eligibility inspected. |
| AC-04 | Satisfied. Timer boundaries, support for hypotheses and remaining UNKNOWN costs documented. |
| AC-05 | Satisfied for implementation. Partitioning is justified by the historical timer boundary and is opt-in and bounded. |
| AC-06 | Satisfied offline. Accepted data algorithms and renderer behavior preserved in source and local tests. The new instrumented runtime path is untested. |
| AC-07 | Satisfied for local preparation. Tests, repeat build, audit and source-only package verified. Independent review remains pending. |
| AC-08 | Satisfied for design characterization. Overhead and retention boundaries documented. Actual opt-in overhead is pending runtime measurement. |
| AC-09 | Satisfied as a proposal. One normal owner-operated solo mission and one separately authorized launch. |
| AC-10 | Satisfied. The spike has no assigned root cause and no optimization was applied. |

SI-T012 remains **REVIEW** and uncommitted. Deployment and launch require separate authorization.

## SI-CR-012 independent source review

Management scored SI-CR-012 at **97/100** and approved controlled deployment. It independently verified the safe archive, 30 manifest entries, the Git patch reproducing all 22 source and project files, 16 reported source hashes, the 230 deployment paths, and all six historical SI-T011 CSV and JSON evidence hashes. It confirmed the preserved GUI operations and provider algorithms. Its review did not independently inspect the actual DLL, PDB or native interop binaries or execute the offline suite. Runtime compatibility and actual instrumentation overhead remain unverified.

### SI-AR-011 management audit correction

Management traced the original **0.1468 ms** result to a filter that treated a positive run lifecycle counter as an active-run signal. That admitted 40 post-run `NoRun` rows. The correct set has 224 ordinary samples with an active run after excluding the first active timestamp. The 1-based nearest-rank index is 213 and the corrected p95 is **0.1528 ms**. The original reported value is retained above for provenance, and the SI-AR-011 acceptance score remains 95/100.

A failed paint can leave a later checkpoint spanning part of an unfinished operation. Interpret such an interval using the return flag and adjacent available checkpoints. Its name alone cannot establish exclusive attribution.

## Controlled deployment verification

VERIFIED for build 27031902. The accepted SI-T011 commit and parent, reviewed archive and inventory hashes, 30 manifest entries, 22 working source and project files and actual 0.5.0.0 plugin matched. The game and bootstrapper were closed. All 230 target paths were collision-free, created exclusively and verified by length and SHA-256. Patchers was empty and the pinned configuration disables interop regeneration. After deployment the original root entries, both game-source fingerprints, 176 interop DLLs, generation marker and two cache databases matched.

All five authorized markers were created exclusively as zero-byte files under external SI-T005. The hidden-HUD marker was absent. The rollback journal `SI-T005/si-t012-deployment-rollback.json` records the marker scope, original root, cache baseline and known `BepInEx.cfg` startup rewrite. Journal SHA-256 is `501bede31b7731cd8c32a20005d4931c4a70839ba4eb655eafbe45fd2ff3cc13`. The staged configuration must be compared against any rewrite before removal. Historical SI-T011 evidence hashes matched before deployment.

The game is closed. The proposed test is one Steam process with one normal owner-operated solo mission and a visible HUD. Capture the first natural Repaint, its subsequent traces and acquisition anchors without forced gameplay events. The test and its scoped rollback follow separate launch authorization. [Runtime plan](../research/STARTUP_PERFORMANCE.md#smallest-useful-runtime-experiment)

## Controlled startup attribution result

VERIFIED for build 27031902, plugin 0.5.0.0. Before launch, all 230 deployed files, five markers, pinned cache, closed processes and original game fingerprints matched. Steam tracked one game process from 08:42:48 to 08:45:40 Europe/Istanbul and recorded exit code 0. The owner played one normal solo mission. The mission HUD was absent in the main menu and visible at 00:10 in gameplay.

OBSERVED on the startup profiler's shared Stopwatch timeline. The first observed managed OnGUI entry was 08:43:05.493, 51.766 s before the first draw. Its anchor is a timestamp and has no callback duration. The first eligible event lookup started 2.4804 ms before the first draw and took 2.4537 ms. The first recorded Repaint's separate event gate took 0.0027 ms. These were distinct exported intervals. The first draw began at 08:43:57.260.

### First four Repaint attempts

All four returned normally. Each expected checkpoint is present for the work reached, including the three first-use setup checkpoints on attempt 1. Template dashes indicate the initialization branch did not execute. Values are ms from the startup CSV. The residual is DrawTotal minus the sum of contiguous checkpoint durations. EventGate is outside DrawTotal.

| Checkpoint | Attempt 1 | Attempt 2 | Attempt 3 | Attempt 4 |
| --- | ---: | ---: | ---: | ---: |
| EventGate | 0.0027 | 0.0005 | 0.0009 | 0.0005 |
| DrawEntry | 0.8623 | 0.0016 | 0.0028 | 0.0021 |
| SafeArea | 1.4196 | 0.0008 | 0.0012 | 0.0010 |
| Content | 1.2158 | — | — | — |
| Styles | 2.0507 | — | — | — |
| StyleStates | 1.3488 | — | — | — |
| FontAndText | 0.1128 | 0.0034 | 0.0031 | 0.0026 |
| Geometry | 0.1929 | 0.0026 | 0.0080 | 0.0030 |
| ColorRead | 0.9471 | 0.0011 | 0.0017 | 0.0009 |
| ColorSet | 0.1139 | 0.0013 | 0.0018 | 0.0009 |
| IdentityLabel | **160.2742** | 0.0332 | 0.0497 | 0.0336 |
| CaptionLabel | 1.7035 | 0.0058 | 0.0084 | 0.0049 |
| ClockLabel | 1.1437 | 0.0040 | 0.0062 | 0.0041 |
| ColorRestore | 0.0012 | 0.0001 | 0.0002 | 0.0001 |
| DrawTotal | **171.3876** | 0.0559 | 0.0832 | 0.0533 |
| Unattributed residual | 0.0011 | 0.0020 | 0.0001 | 0.0001 |

DERIVED. The first IdentityLabel interval represented 93.52% of DrawTotal. First-use content, style construction and style state together took 4.6153 ms. The first-to-second draw-start gap was 182.7892 ms, including 11.4016 ms outside the first measured draw. The first draw was close to SI-T009's 182.7136 ms. The SI-T011 magnitude of 954.2973 ms did not recur. The observed delay localizes to the interval spanning the first existing Label call. The interval can include checkpoint bookkeeping, wrapper invocation, engine work and thread delay. It does not identify the cause or prove any JIT, GC, resource creation or binding-resolution contribution.

The first draw allocated 80,200 managed bytes on the Unity thread; the next three recorded zero bytes. The 4,681 subsequent legacy paint rows after the profiler cap had median 0.0617 ms, p95 0.0929 ms and maximum 1.6250 ms. These characterize the normal later window in this session. Three warm instrumented rows cannot establish an independent overhead estimate against that series. Opt-in probes add timestamps and bounded primitive writes. The draw residual does not represent total instrumentation overhead. No native allocation, scheduling, GPU, whole-frame or exact lost-frame measurement was performed.

### Early acquisition and provider continuity

OBSERVED on the same monotonic timeline. Offsets are relative to the first DrawTotal start. Negative values precede it. AddComponent and Configure cover their instrumented managed call windows after the profiler was created. Unrecorded startup between those calls and later callbacks remains outside these durations.

| Anchor | Offset (ms) | Duration (ms) | Managed bytes |
| --- | ---: | ---: | ---: |
| AddComponent | −63,483.7011 | 23.3644 | — |
| Configure | −63,460.1680 | 1.2745 | — |
| First clock | −52,160.4361 | 9.2109 | 73,048 |
| First enemy | −52,149.9651 | 0.0426 | 5,768 |
| First defense | −52,148.5558 | 0.3417 | 11,160 |
| First available clock | −6.9745 | 1.1308 | 11,200 |
| First available clock presentation | −5.8437 | 0.8495 | 3,096 |
| First active and selected enemy | +256.1228 | 7.8685 | 123,976 |
| First active defense attempt | +773.2945 | 4.7469 | 69,584 |
| First successful defense stats | +2,816.9290 | 3.6798 | 102,960 |

The clock exported 578 rows with 306 available, and retained an unavailable state after run exit. The enemy stream retained 291 ordinary samples, 145 available and a maximum scan of 22. Defense retained 146 ordinary samples with 69 completed stat reads and seven initial owner-missing observations. The first completed row reported 1,350/1,350 HP, Armor 112 and Dodge 20%. Run exit cleared the defense key and values. The paint stream retained 4,685 successful rows. No legacy stream overwrote any rows. This scoped test observed the existing providers without proving timing accuracy or broader gameplay coverage.

The prior Unity serialization-layout diagnostic and Configure exposure warning each occurred once. The sanitized log found zero rendering errors, plugin errors, exceptions, critical messages, regeneration or dependency downloads.

### Retained evidence and rollback

The external `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005` directory contains the following verified exports and sanitized evidence.

| File | SHA-256 |
| --- | --- |
| `si-t012-startup-20261203-054253775-3436.csv` | `2456dc4218407b91964fa9e62f3884fdb17d9bef04670d72f4bdc987cc3e95a5` |
| `si-t006-clock-20261203-054253799.csv` | `2fc17bf6b232cecf6e2c229df6972cbb24735553128f606d8b1dfbc3be9b1e58` |
| `si-t006-paint-20261203-054253799.csv` | `2e3b62e9c618d9f2aa588d9d3d2f785da2729fb3d674cc16d0be23a76a33a5de` |
| `si-t009-enemy-20261203-054253800-3436.csv` | `d5da86ffcdf2bf08d76d7e1abfbf5860976187c79cbef80cd5b0ecf741142a35` |
| `si-t011-defense-20261203-054253800-3436.csv` | `b58d799eccf3817243181aa7c0c40d3322fb6d7012bb0994f41759cdd5701d00` |
| `si-t012-solo-hud-20261203054419583.jpg` | `97b342edb194b13fab609f7d21301475fa00ead3133baa50959dc5698aca2a64` |
| `si-t012-phases-20261203.json` | `c31836ad579471eb33c8fc5485842d0572b691cb66d3ac9d16a6885a9032542b` |
| `si-t012-runtime-summary-20261203.json` | `b598ad4e516e1e54a37e915da0dc059003f2cb028145e2b7a8f7a6ac0f90f014` |

VERIFIED after graceful exit. The temporary loader configuration rewrite retained the staged settings and matched the previously verified 7,688-byte rewrite. Rollback removed 230 deployed files, three positively identified runtime artifacts, the empty temporary directories and all five markers. Both game fingerprints, the original game-root inventory, the 176 interop DLLs, generation marker and companion databases matched. Historical SI-T011 evidence and all new exports were preserved.

### Final acceptance evaluation and next gate

| Criterion | Result |
| --- | --- |
| AC-01 | Satisfied. SI-T011 acceptance commit and parent reverified. |
| AC-02 | Satisfied. Prior startup evidence reproduced and audit percentile correction recorded with provenance. |
| AC-03 | Satisfied offline. Managed and native GUI bindings and initialization paths inspected. |
| AC-04 | Satisfied. Measurement boundaries and candidate causes documented, with the measured delay isolated to the first Label interval in this session. |
| AC-05 | Satisfied. Opt-in bounded instrumentation produced four complete natural paints and the expected anchors. |
| AC-06 | Satisfied for the scoped run. Clock, enemy, defense and accepted HUD operated without a recorded plugin fault. Rollback was verified. |
| AC-07 | Satisfied. Offline suite, repeated build and source package checks completed. SI-CR-012 independently reviewed the source at 97/100 within its reported scope. |
| AC-08 | Satisfied for bounded overhead characterization and retention. Absolute runtime instrumentation overhead remains unverified. |
| AC-09 | Satisfied. The one authorized owner-operated solo experiment completed. |
| AC-10 | Satisfied. The measured delay location is established for this run. Its underlying cause is UNKNOWN. |

The smallest follow-up that could distinguish causes is one separately approved matched cold-start capture using already available CLR and operating-system thread tracing alongside the existing startup timestamps. Limit collection to the first natural Repaint and correlate the label interval with observed CLR activity and thread scheduling. Any unaccounted engine cost remains UNKNOWN. Keep the renderer and workload fixed for the comparison. No mitigation, extra launch or optimization is part of this handoff.

SI-T012 remains **REVIEW** and uncommitted.

## SI-AR-012 scoped acceptance

On 2026-12-03 the Project Owner accepted SI-T012 at **96/100** for scoped startup instrumentation and first-paint attribution. The historical REVIEW handoff and the SI-CR-012 source review score of **97/100** are preserved.

Management independently verified both the startup CSV and runtime summary SHA-256 hashes, all 64 diagnostic records, four completed paints, 43 contiguous checkpoint intervals and 13 anchors. The first IdentityLabel interval was 160.2742 ms of the 171.3876 ms first DrawTotal (93.5156%) on build 27031902. Management assessed the other runtime streams, screenshots and rollback through the local report. Root cause and absolute instrumentation overhead remain UNKNOWN.
