# SI-TR-011 | Minimal Player Defense Runtime Probe

2026-12-03 · Steam build 27031902 · Phase 3 · **REVIEW (controlled solo runtime validated)**

## Prior acceptance and scope

VERIFIED in local Git. SI-AR-010 accepted the offline defense discovery at 97/100. The acceptance commit `6872ae2732f1932ac409a7fb6a99ac174a9b57e3` has expected parent `bcf48d49435e5353e2246a5fe38d2633c86970f7`, the accepted SI-T009 baseline. Prior REVIEW reports and runtime evidence are preserved. [SI-AR-010](SI-TR-010.md#si-ar-010-scoped-acceptance)

The probe prefers synchronized owner HP, distinguishes the persistent player identity from the replaceable actor, and checks each effective stat's presence and uniqueness. Effective getters have identified allocation costs. Armor-derived outputs describe the isolated stage. The damage pipeline's 1 HP floor precedes defensive upgrades and overrides. General incoming damage and guaranteed hits until depletion remain unsupported. Deferred SI-T009 engineering items, including first-call costs, zero-HP threat policy, Configure exposure and Unity serialization, remain open. [Task and constraints](../tasks/SI-T011.md)

## Pinned inputs and implementation

VERIFIED. Steam app 2904000 build 27031902, Unity 6000.0.74f1, Windows x64 IL2CPP. GameAssembly SHA-256 `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` and global metadata SHA-256 `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642` matched. Verified the existing native analysis fingerprint gate, Capstone DLL hash `f03321188a1615d044314b1183dcd9a7ffda09286c31c369d109165d4892dcbb`, preserved Cpp2IL hash `663fb432433b4371fd1ee0ebc321a8fff2a9aac5ac4230c843f9e03ddee4e04c` and all 176 interop DLLs plus the generation marker. Reused the pinned BepInEx 6.0.0-be.788, Il2CppInterop 1.5.3, .NET 6.0.7 host and SDK 10.0.400. The signed targeting package matched the recorded SHA-256, and the restore selected Microsoft.NETCore.App.Ref 6.0.36 through one isolated source. [Prior toolchain evidence](SI-TR-010.md#pinned-provenance-and-work-performed)

The opt-in Stage A uses the existing validated RunManager on selected clock observations. It uses bounded owner-list scans and publishes direct HP and flags with explicit availability. Stage B has a separate opt-in marker, checks up to 128 stat entries and can fail independently. Time and managed allocation instrumentation are separate. Accepted clock sampling gates, HUD code, clock provider and all enemy source files are preserved. The host adds an optional receiver capture and defense export. The plugin entry point adds marker controls and changes assembly/plugin version to 0.4.0. No runtime behavior is claimed for the new path yet. [Binding matrix and architecture](../research/DEFENSE_RUNTIME_VALIDATION.md)

## Offline verification and packaging

| Check | Result |
| --- | --- |
| Build and tests | Net6.0 Release plugin and net10.0 offline runner built with 0 warnings and 0 errors. Accepted clock, HUD and enemy tests and new ownership, caps, validity, armor-only, fault/partial availability, cadence and retention cases passed. |
| Reproducibility | Forced rebuild in the same isolated directory reproduced the exact plugin and PDB hashes. Restore used the existing isolated feed with no additional package dependencies. |
| Binary | `SpellIntelligence.Probe.dll`, assembly 0.4.0.0, 79,360 bytes. SHA-256 `36441fdeb2d02830f3e94e5571718d598881a40c7d41a20b89a13a2fc7d66561`. Plugin ID is still `spellintelligence.clock.probe`. |
| Portable PDB | SHA-256 `d7be73dde446c5f7fe4f77d20557c40b55dfe08c8f1452f5c32c020dc6b0f713`. CodeView identity and SHA-256 of all 15 plugin C# sources matched. |
| Binding surface | Assembly references match the accepted SI-T009 binary. Added game references are limited to the reviewed manager, owner ID, health and stat reads. Closed conversion targets and generic list call sites were inspected. No P/Invoke, native module reference, action, patch or mutation entry was added. |
| Source-only review | Includes the manifest, architecture and method evidence, project and test sources, a Git-compatible focused patch against SI-T009, and a sanitized 230-path proposal. Only the plugin entry changed from the SI-T009 proposed game payload. The defense-marker proposal is external to the game inventory. |

To reproduce, run the isolated commands in [HUD architecture](../research/HUD_ARCHITECTURE.md#build-and-offline-checks) with artifact names `SpellIntelligence.Probe.SI-T011` and `SpellIntelligence.Probe.Offline.SI-T011`. Restore from the existing local feed, use `--no-restore` on both builds, run the isolated offline entry point and force a second plugin build with `-t:Rebuild`. Compare raw SHA-256 and portable PDB documents. The net10.0 test runner does not execute the Unity/IL2CPP adapter.

## Acceptance at handoff

| Criterion | Status and scope |
| --- | --- |
| AC-01 | Satisfied. SI-T010 acceptance, commit and expected parent verified. |
| AC-02 | Satisfied for static preflight. Pinned files and binding bodies verified. Exact live dispatch of the new collections and conversions remains pending. |
| AC-03 | Satisfied for implementation. Bounded local-owner snapshot and direct/optional acquisition separation are in place. |
| AC-04 | Satisfied offline. Unique/ambiguous selection, lifecycle, cap and independent stat presence tests passed. |
| AC-05 | Satisfied offline. Armor boundaries, current/full-health EHP, zero HP and partial availability covered. |
| AC-06 | Partial. Local build, reproducibility and package checks passed. Independent source review is pending. |
| AC-07 | Pending. No live defense HP or stats observations were collected. |
| AC-08 | Partial. Instrumentation and bounded retention tested. Runtime cadence, allocations and the p95 target remain unmeasured. |
| AC-09 | Partial. Accepted source and local tests preserved, and original game fingerprints verified during preflight. Combined runtime behavior and rollback await separately authorized testing. |
| AC-10 | Satisfied. Binding uncertainties and the bounded one-solo-mission proposal are documented. |

SI-T011 is **REVIEW** and uncommitted. The next gate is independent source review. Deployment and execution are separate authorizations.

## SI-CR-011 independent source review

Management scored the source review **96/100** and approved controlled deployment. Management independently verified the archive and 31 manifest entries, patched the SI-T009 source baseline to reproduce all 20 source and project files, and matched all 15 reported compiled-source hashes. The 230 deployment paths matched the prior inventory, with 229 entries unchanged. Management reported no blocking source issue. Its review did not include independent execution of the offline suite or inspection of the actual DLL, PDB or generated interop binaries. Live compatibility remains unverified.

## Controlled deployment verification

VERIFIED for Steam build 27031902. The SI-T010 commit and parent, reviewed archive and inventory hashes, 31 manifest entries, 20 current source/project files, and actual 0.4.0.0 plugin identity matched. The game and EOS bootstrapper were closed. Each of the 230 file targets and six game-root additions was collision-free. The deployed files were created exclusively and matched their reviewed lengths and SHA-256 values. Patchers was empty and interop regeneration was disabled. The original root entries, both source fingerprints, all 176 interop DLLs, generation marker and companion cache hashes matched after deployment.

Four authorized zero-byte diagnostics markers were created exclusively under external SI-T005 for visible HUD, enemy diagnostics, defense Stage A and defense Stage B. The hidden-HUD marker was absent. The rollback journal `SI-T005/si-t011-deployment-rollback.json` has SHA-256 `a8cf4a6b1c67e86b72a838d52597a60e0a1ba3d995fb85c2f5ba34eb1bf3b6fc`. It records all four markers, the game-root baseline, cache proofs and the historical loader configuration rewrite. Compare any new rewrite against staged settings and establish test-generated provenance before removal. Preserve historical evidence and delete only positively identified temporary additions after the game exits.

The proposed single-launch test enables both defense stages in one normal owner-operated solo mission. Compare direct HP with the native display, observe effective Armor and Dodge and the isolated calculations when available, verify the mission HUD and enemy probe, and record acquisition costs and run-exit clearing. The combined runtime work and rollback are pending separate launch authorization. [Runtime plan](../research/DEFENSE_RUNTIME_VALIDATION.md#diagnostics-and-runtime-plan)

## Controlled solo runtime validation

VERIFIED pre-launch checks on Steam build 27031902 and plugin 0.4.0.0 matched the deployment, four zero-byte markers, absent hidden marker, both original game fingerprints and preserved cache. Steam started the single game process at 08:04:25 and recorded exit code 0 at 08:08:14 Europe/Istanbul. The owner operated one normal solo mission.

### Stage A and Stage B observations

- **Stage A.** Three initial active-run samples reported `OwnerMissing` while the identity list contained one entry and the alive-actor list contained zero. At 08:05:54.927 the first valid sample passed owner, actor, health and scene checks. One stable compound key covered all 110 available rows. The persistent identity used network object 55 and the actor/health receiver used network object 75. The synchronized maximum stayed at 1,350 and current HP varied naturally, including 877.43555. The depletion flag read Active in all linked samples. Invulnerability was true in five of those rows. The 60 pre-run rows, three owner-missing rows and 21 post-run rows carried no stale key, HP or stat scalars. The first post-run sample cleared fields at 08:07:48.908. Health loss, revival, physical actor replacement and depletion are distinct. No revival, zero-HP player state or replacement was confirmed in this run.
- **Stage B.** All 110 linked rows passed the full stat scan, showed valid and unique Armor and Dodge, and read effective Armor 112 and Dodge 20%. The observed maximum scan sizes were 1 identity, 1 actor and 33 stats, within caps 8/8/128. Stage B recorded 84 `NotAttempted` rows while direct acquisition was unavailable. Neither stage recorded a fault. Failure isolation was tested offline. This run does not exercise a live Stage B failure.
- **Visual corroboration.** At 08:06:19.748 the native upgrade panel displayed Armor 112 and Dodge 20%, with health 1,350/1,350. The closest defense sample was 0.016 s earlier and matched all values. At 08:07:27.158 the native HUD showed 877/1,350. The closest sample was 0.116 s earlier and read 877.43555/1,350, consistent with the displayed integer. These are point comparisons with the game's UI. An exact hit or absolute continuous accuracy was not independently established.
- **Armor-only arithmetic.** Independent Single arithmetic matched every emitted armor-derived value. At Armor 112 the multiplier was 0.63896847 and reduction about 36.1032%. At 1,350/1,350 HP current and full-health EHP both read 2,112.7803. At 877.43555 HP current EHP read 1,373.2063, with full-health EHP unchanged. These describe the isolated armor stage. Dodge is separate and complete incoming damage remains indeterminate.

### Cadence, cost and retained coverage

DERIVED from the four retained CSVs. The defense stream contains 194 ordinary samples over 201.354 s at 0.959 Hz, with zero skipped intervals. The four anchor/teardown rows are outside that count. After excluding the first active attempt and first successful stat read, 111 active-run rows remained, of which 109 completed both stages. The following statistics use those 109 completed rows. Combined time covers the instrumented defense window, including timing overhead. Allocations cover managed stage deltas.

| Work | p50 | p95 | Maximum |
| --- | ---: | ---: | ---: |
| Stage A direct | 0.0232 ms | 0.0363 ms | 0.2400 ms |
| Stage B stats | 0.0432 ms | 0.0608 ms | 0.0725 ms |
| Combined | 0.0670 ms | 0.0998 ms | 0.2982 ms |
| Stage A allocated bytes | 40 B | 40 B | 1,424 B |
| Stage B allocated bytes | 168 B | 168 B | 168 B |

The combined p95 met the provisional 0.25 ms target. First inactive observation cost 0.3177 ms with 11,160 managed bytes. First active attempt used 6.3250 ms and 81,136 managed bytes. First successful two-stage acquisition used 4.9728 ms combined, with 1.3752 ms and 28,264 B in Stage A, and 3.5972 ms and 113,352 B in Stage B. Native allocations and whole-frame effects were outside the instrumentation.

The clock exported 766 rows at 3.794 Hz, including 450 available rows and 10 skipped intervals. The HUD was hidden in the main menu and displayed 00:18, 00:39 and 01:03 during observed gameplay. The enemy probe exported 384 ordinary rows at 1.902 Hz, including 197 available rows, two skipped intervals and a maximum scan of 32. The paint stream retained 6,960 rows over 117.177 s at 59.389 Hz and p95 0.0911 ms. First instrumented paint took 954.2973 ms and 65,368 B. The later maximum was 3.3776 ms. The first-paint spike remains an open startup issue. No stream overwrote any rows.

The known Unity serialization diagnostic recurred once (52 read versus 3,660 bytes expected), and the Configure exposure warning recurred once. The plugin loaded and both defense stages and the other diagnostics exported. The sanitized loader summary recorded zero plugin errors, rendering errors, exceptions, critical messages, regeneration or dependency downloads.

### Retained evidence

All paths below are relative to the approved external `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005` directory.

| File | SHA-256 |
| --- | --- |
| `si-t011-defense-20261203-050433353-7232.csv` | `dbedfdc78fe7570b899c54fb2323ede8b9c539ae46f2d1022654e95d2876c584` |
| `si-t006-clock-20261203-050433352.csv` | `3af1e02fec50d66390234d750885b549a5dc19cc0fa545290d03c332e08fd2a6` |
| `si-t006-paint-20261203-050433352.csv` | `cc0b1d16addea5c7c96384a9ea4594bf7f2cec1b938fb19c9a7a4bded3ea0372` |
| `si-t009-enemy-20261203-050433352-7232.csv` | `d473dcb1a5a96634e36a1283b12eb07baec4fca6f3b6a4acff340de0d45762bb` |
| `si-t011-native-stats-20261203050619748.jpg` | `1c19b3d4518f8a753040d7cfe3bbb1836c43706a365578b6f85a58616817fd90` |
| `si-t011-native-hp-20261203050727158.jpg` | `0c71cc3543f0adf5c2c161cdc39335edf19625760993c001b22a636923a2626f` |
| `si-t011-phases-20261203.json` | `5829d9e4f39980f45118160bd31ab333d7a148b4007a9f2ec305721eee63cd5b` |
| `si-t011-runtime-summary-20261203.json` | `b7d44a5f1759410c7d56a2392ba0af8ccfbef96c2536e89e0e999f170713b8f2` |

### Rollback and acceptance criteria

VERIFIED after graceful exit. The temporary `BepInEx.cfg` rewrite was 7,688 bytes and matched the known SHA-256 `6b668355cac5b2540ff5c5f1e9544adf021c0d57c01c1c5e564d50937d1cd6af`. All staged settings matched. Rollback removed 230 deployed files, three verified test outputs, four diagnostics markers and the empty temporary directories. All nine original game-root entries, both game-source fingerprints, the 176 interop DLLs, generation marker and companion databases matched. Historical evidence and the new hashed exports remain in the approved external area.

| Criterion | Final evidence and scope |
| --- | --- |
| AC-01 | Satisfied. SI-T010 acceptance commit and expected parent reverified. |
| AC-02 | Satisfied for the pinned build and observed owner/stats path. Static bindings, game files and interop reverified. |
| AC-03 | Satisfied. Bounded owner acquisition and both stages ran under their enabled markers. |
| AC-04 | Satisfied offline. Selection caps, actor replacement, inconsistent HP and missing/duplicate stat tests passed. Runtime observed one stable actor and run-exit clearing. |
| AC-05 | Satisfied offline. Formula and partial availability tests passed. Runtime arithmetic matched all emitted values. A live Stage B failure was unverified. |
| AC-06 | Satisfied. Repeat build reproduced the binary and PDB. SI-CR-011 source review completed at 96/100 within its scope. |
| AC-07 | Satisfied for the single solo run. Owner HP and effective stats were observed, with two point-in-time display comparisons. Absolute accuracy and complete incoming damage remain unverified. |
| AC-08 | Satisfied for instrumented work. Startup, cadence, cost, allocation and retention are documented. Native allocations and total frame impact remain unverified. |
| AC-09 | Satisfied for the observed scenario. HUD and enemy behavior were observed, and rollback verified the original game files and interop. First-paint startup cost remains open. |
| AC-10 | Satisfied. Known warnings and lifecycle/test limits are recorded for management review. Additional runtime scenarios require separate review and authorization. |

SI-T011 remains **REVIEW** and uncommitted. Management acceptance is pending.

## SI-AR-011 scoped acceptance

On 2026-12-03 the Project Owner accepted SI-T011 at **95/100** for the single-session Stage A and Stage B runtime validation on Steam build 27031902. The historical REVIEW handoff and the SI-CR-011 source review score of **96/100** are preserved. Acceptance covers the observed owner HP and effective stats, isolated armor calculations, HUD and enemy probe observations, and verified rollback. Absolute accuracy, revival and live Stage B fault behavior remain unverified. The first-paint startup cost remains open.
