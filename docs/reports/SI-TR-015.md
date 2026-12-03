# SI-TR-015 | Enemy Threat Selection & Lifecycle Integrity

**REVIEW — controlled single-session validation complete.** Baseline SI-T014 closure `7e76014fb9fc544c61feae6d8e45e9e07665f824` with SI-T013 parent `4add5d6a0a9992e734ca0d11b4b7416bdadbd22b`. SI-T014 remains deferred to Phase 7. Startup root cause remains UNKNOWN.

## Policy and evidence

On Steam build 27031902, SI-T009 accepted the Crabling provider. SI-T011 reported 197 available enemy samples, including 111 zero-HP samples per the subsequent management evidence supplied for this task. These are historical observations. Zero HP alone supplies no despawn evidence, and registry size does not establish live-enemy population. See [SI-TR-009](SI-TR-009.md) and [SI-TR-011](SI-TR-011.md).

The presentation provider requires finite positive current HP and valid positive effective maximum HP. Current HP must be at most effective maximum. A previously selected compound identity wins when still eligible within the current bounded scan. The previous slot is checked first. If the identity has moved, the rotating scan can still find it. Otherwise the first eligible fallback is published within the same sample with its own vitals and a new observed lifecycle. If the scan finds no eligible candidate, presentation clears. Run and scene gates, registry-count checks and the managed fault latch continue to clear stale presentation data.

The diagnostic CSV appends the count and first compound identity, max HP and current HP for validated zero-HP observations in the scanned subset. These columns describe raw reads and can coexist with a different positive-HP presentation target. The rejection mask identifies zero-HP ineligibility. Missing cached damage remains a partial reading when health is eligible. The published target represents an observed eligible Crabling. Distance, threat rank, elite status, hostility and completed despawn remain outside the supported inference.

## Binding and performance scope

The [exact generated and native binding evidence](../research/ENEMY_RUNTIME_VALIDATION.md) is reused for build 27031902. The adapter, archetype, compound identity, owner/spawn and same-scene requirements, linked health receiver and scalar reads are unchanged. The provider allows the existing scalar reads for fallback candidates as well as the retained identity. A healthy target in its prior slot normally costs one entry. Replacements or moved targets can cost up to 32 entries total, including the hint, with more scalar reads than before. Only primitive-valued structs are retained. Cadence remains nominally 2 Hz. Same-count registry changes and identity reuse invisible to the existing compound fields remain limitations. Runtime cost and actual churn are UNKNOWN.

## Offline build

SDK 10.0.400 restored from the existing local feed. All 176 interop DLL hashes and three loader reference DLL hashes matched the pinned baseline. The Release net6.0 build and rebuild each reported zero warnings and zero errors. `SpellIntelligence.Probe` remains assembly version 0.5.0.0 and is 89,088 bytes. Unmapped build outputs changed across artifact paths. The final build, rebuild and build in a separate artifact directory used PathMap to map the artifact root to /_/build and matched the SHA-256 values below.

| Artifact | SHA-256 |
| --- | --- |
| DLL | `f835bf876d8cdf773347a646d4dd16f77f124b26468a09f7eac12ad425a600a2` |
| PDB | `eb4bfeeb21e56f18436147e24c8194bddb6e2c2f4ce00477eeb6df1ac17e4fd0` |

All offline suites passed. The initial offline runner build encountered a missing compiler-output path in the longer temporary artifact layout. The successful offline runner used a shorter artifact directory and disabled shared compilation. Both successful builds had zero compiler warnings and errors. All 16 plugin C# hashes were checked against the portable PDB. The archive manifest binds the supplied source files and focused patch to the reported binary hashes. The deployment inventory projects the same 230 paths with only the plugin entry changed.

## Proposed solo runtime gate

With separate approval, run one short normal owner-operated solo mission with the existing enemy diagnostics enabled. Observe initial positive-HP selection, retention while eligible, naturally occurring loss or zero HP, replacement where observed, and run-exit clearing. Compare identities, lifecycle counters, selected and raw fields, visited counts, actual intervals, managed allocations and acquisition cost. Keep clock, defense and HUD continuity checks. Record natural events only. If target loss or replacement does not occur, keep that criterion unverified and preserve the result. Roll back the temporary deployment after graceful exit under the separately approved procedure.

## SI-CR-015 and deployment preflight

Management scored the source review **97/100** and approved controlled deployment. Its independent verification covered the ZIP and 28 manifest entries, 16 PDB source hashes, patch reproduction of all 22 source and project files, the three changed source and test files, preserved acquisition limits and all 230 inventory paths. Management did not rerun the offline tests or inspect the compiled DLL and PDB. Runtime cost, retention and natural replacement remain UNKNOWN.

**VERIFIED** locally before deployment for Steam build 27031902. The accepted SI-T014 commit, reviewed ZIP and embedded deployment inventory SHA-256 values matched the authorization. The archived source and test files matched the working copy. All 229 non-plugin inputs matched the reviewed sizes and hashes. The original game root and fingerprints, 176 interop DLLs, generation marker and two cache databases matched the pinned baseline. The game and bootstrapper were closed, all 230 destinations were absent and the four intended diagnostic markers, startup profiler marker and hidden-HUD marker were absent.

**Deployment blocked before writing.** Neither build output path from the completed offline task was accessible. Among 24 local plug-in DLL candidates under the project and established bootstrap artifacts, none matched the authorized 89,088-byte DLL with SHA-256 `f835bf876d8cdf773347a646d4dd16f77f124b26468a09f7eac12ad425a600a2`. The review archive contains source and hashes. No deployment files, diagnostic markers or SI-T015 deployment journal were created, and there were no deployment changes to roll back. Resume only with the exact existing DLL or separate authorization for a hash-matching rebuild.

## Deterministic recovery and controlled deployment

**VERIFIED** after separate owner authorization. One SDK 10.0.400 net6.0 Release build from the exact reviewed sources succeeded with zero warnings and errors. Restore used the existing local feed. The build mapped the artifact root to `/_/build` with PathMap. The compiled assembly is version 0.5.0.0 and 89,088 bytes. Both SHA-256 values matched the approved identities in the offline build table above. All 16 portable PDB source hashes matched the reviewed manifest and current source files.

The persistent, non-synchronized recovery directory is `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T015`. Both `SpellIntelligence.Probe.dll` and `SpellIntelligence.Probe.pdb` are under its `artifacts/bin/SpellIntelligence.Probe/release` subdirectory. The PDB was preserved alongside the DLL for evidence. The approved deployment inventory contains only the DLL.

**VERIFIED** on Steam build 27031902 after repeating deployment preflight. All 230 files were created exclusively and matched the reviewed lengths and hashes. The four zero-byte markers for enemy, defense, defense stats and visible HUD diagnostics were created exclusively. The startup profiler and hidden-HUD markers were absent, patchers was empty, and the staged configuration keeps interop regeneration disabled. Game and bootstrapper processes were closed. The original game root items and source fingerprints, 176 interop DLLs, generation marker and both companion databases matched after deployment.

The fresh `si-t015-deployment-rollback.json` in the recovery directory lists the temporary additions, the four markers, original integrity baselines, and the known startup rewrite of `BepInEx.cfg`. Its SHA-256 is `a582a2af1db32f419fc6f60bca08cc76e10ab66d344e164ea83f81b0b188b757`. At this checkpoint the deployment awaited separate launch authorization.

## Controlled solo validation

**OBSERVED** on Steam build 27031902 with reviewed SI-T015 DLL SHA-256 `f835bf876d8cdf773347a646d4dd16f77f124b26468a09f7eac12ad425a600a2`. The owner reported the main menu, normal solo gameplay with only the existing mission clock HUD visible, return to menu and graceful exit. The first active acquisition anchors the start of retained active telemetry. The exact mission-entry instant was not observed. Four matching-session streams were exported. The loader preloaded 176 interop assemblies and initialized the approved plugin. The known Unity serialization-layout diagnostic and Configure exposure warning each occurred once. The sanitized log scan found no other error or fatal lines and no matching managed exception message.

### Selection and lifecycle

**DERIVED** from the retained enemy CSV on this build. Of 536 ordinary samples, 211 were active and 210 published a target. All published samples had finite positive current HP, a finite positive effective maximum and current HP at or below that maximum. Published current HP ranged from 21.014404 to 462. There were zero positive-HP, visit-budget, compound identity, lifecycle or stale-field violations and zero enemy fault samples or fault anchors. Highest recorded visit count was 32.

There were 178 adjacent active samples retaining the same compound identity and observed lifecycle, and 30 adjacent same-run transitions publishing a different identity with a new lifecycle in the same sample. In 17 of those replacement samples, the first raw zero-HP identity matched the previous selected identity. The scanned subset recorded 194 valid zero-HP observations across 46 samples, all alongside a positive published target. The tally counts reads and can include the same enemy more than once. It cannot establish destruction, despawn or the state of unsampled entries.

One active transition cleared the previous target with `SelectionNotObserved` and blank identity and vitals. Later acquisition resumed with fresh data. The first post-run sample cleared selection and vitals, followed by 111 post-run `NoRun` samples in total and a cleared teardown row. This shows observed lifecycle clearing. Pool reuse between observations and the eligibility of an old target outside the bounded scan remain unverified.

### Timing and continuity

**DERIVED** from ordinary enemy rows with populated run scene and instance and a reason other than `NoRun`. Excluding the first active acquisition at tick `415070226141` left **210** samples spanning ticks `415075449452` through `416156694290`, including the active unavailable row. At the recorded 10 MHz Stopwatch frequency, nearest-rank index `ceil(0.95 × 210) = 200` yielded **0.1982 ms**. This is 0.0454 ms above the corrected historical SI-T011 value of 0.1528 ms and 0.0518 ms below the 0.25 ms target. Different run conditions limit causal comparison.

The active rate was 1.933 Hz and the median interval was 516.776 ms, with two skipped intervals reported overall. Steady-state total acquisition median and maximum were 0.0277 ms and 0.4026 ms. Managed allocations were 40 B median, 4,240 B p95 and 70,112 B maximum. First active acquisition and first selection were the same sample, at 8.6150 ms and 121,120 B. The separate first `NoRun` sample recorded 0.0480 ms and 7,064 B. These timings and managed allocations describe the instrumented acquisition scope.

**DERIVED** continuity from the other session streams. The clock had 423 available rows at 3.841 Hz with observed values from 0.016666397 s to 88.40817 s and cleared on run exit. Defense had 104 linked HP samples and 104 complete stat samples with valid Armor and Dodge, with no defense fault anchors. Paint exported 6,542 rows across 110.119 s with no overwrite. The observed HUD and paint records support rendering continuity and the instrumented time covers draw work. Absolute clock accuracy, total frame cost and independent HP accuracy were outside this test.

### Evidence and rollback

**VERIFIED** after graceful exit. Removed 230 inventoried files, three positively identified startup artifacts, seven empty temporary directories and all four temporary markers. The loader config matched the known startup rewrite hash and retained the pinned no-regeneration setting. Original game root items and source fingerprints, all 176 interop DLLs, the generation marker and both companion databases matched. The recovered DLL and PDB remained hash-matched at their persistent paths.

The four CSVs and UTC phase observations are retained under `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T015/runtime-evidence`. The runtime review ZIP contains this report, those files, a sanitized runtime summary and a SHA-256 manifest. The summary includes the export and rollback evidence hashes and no raw loader log text.

## SI-AR-015 management acceptance

On 2026-12-03, management accepted SI-T015 at **97/100** for bounded positive-HP enemy selection and the single owner-operated solo session on Steam build 27031902. The historical REVIEW record and SI-CR-015 source review score of 97/100 are preserved. Management independently verified the runtime archive SHA-256, ZIP integrity, all seven manifest entries and 8,418 ordinary CSV records. Physical rollback and loader verification relied on the reported local evidence.

Management reproduced 210 eligible target samples with zero HP, scan-budget or observed stale-field violations, 178 retained-target transitions and 30 same-sample replacements. In 17 replacements the previous identity was observed at raw zero HP. The scan recorded 194 raw zero-HP observations across 46 samples, with 32 observed target lifecycles and 30 distinct compound identities. Clearing on bounded selection failure and run exit was confirmed. Clock, defense and paint continuity were independently checked.

Management reproduced steady active acquisition p95 of 0.1982 ms at nearest-rank index 200 of 210, median 0.0277 ms and maximum 0.4026 ms. Managed allocation was 40 B median, 4,240 B p95 and 70,112 B maximum. First active acquisition took 8.6150 ms and allocated 121,120 B.

**DERIVED, deferred to Phase 7.** The retained paint CSV records a recurring first instrumented HUD paint of **955.4936 ms** with detailed startup profiling disabled. The value measures the instrumented draw interval. Root cause remains **UNKNOWN**. No further startup attribution is authorized for this phase.
