# SI-TR-021 | Spell Ownership & Stat Foundation Probe

**REVIEW**, 2026-12-04. Phase 4. Static binding review, offline tests and deterministic build completed. Controlled deployment and runtime validation await separate authorization.

## Baseline

**VERIFIED.** SI-T020 is accepted at 97/100. The working baseline is `e0188e1a41c1c006ada2f342f88b38ac8cc450d3`, with parent `f9528c63f7551aff72434dec3e58aeef70e00def`. The Steam manifest for app 2904000 identifies build 27031902. The physical game and generated interop inputs matched the preserved journal.

| Verified input | SHA-256 |
| --- | --- |
| GameAssembly.dll | `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` |
| global-metadata.dat | `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642` |
| Generated Runtime.dll | `8bcba96916c5ed517bc9a00fdef44ad24be35bad002660b346c0d8ae619af5e5` |
| Generated Il2Cppmscorlib.dll | `66cf0995c518ae3cfdc3e94736da4216e81c6617038f2b91f0447c649a2df006` |
| Il2CppInterop.Runtime.dll | `65ab051a681c2c1e52df7596ff738be401aae72cff882ff18241cf54a3ea38a4` |
| Preserved reference hash journal | `440ace0fc9194d41160dc2c2241a3cf55a85e4afe48c8bebf496c15339420109` |

## Static binding decision

**VERIFIED.** The [binding dossier](../research/SPELL_FOUNDATION_BINDINGS.md) connects generated wrappers, original metadata, exact generic instantiations and native bodies. The game's equipped-spell UI calls the shared value-enum indexer with exact `List<SpellType>` metadata. The inspected native path returns a four-byte enum and raises on invalid access. The generated conversion uses value-type unboxing. The concrete level and infusion getters use the exact owned-stat dictionary indexer. Stage B is supported for implementation by the exact dictionary lookup, original default enum comparer and previously accepted closed `List<Stat>` surface. Adoption of these bindings is scoped to the pinned build and the accepted solo owner gate.

**VERIFIED correction to SI-T020.** The original spell dossier associated Arrow with ID 19. The pinned enum declares Arrow 14 and Book 19. The first added offline test failed against the draft selection constant and exposed the mismatch. The enum mapping and Stage B logic in the reviewed source use 14 for Arrow and 19 for Book. The accepted SI-T020 dossier remains historical, with this correction recorded here and in the decision register.

## Provider design

- **Stage A.** A startup marker and dedicated export directory enable the owned-roster observer. The accepted mission lifecycle and active scene gate precedes a nominal 2 Hz spell sample. A co-due defense sample can supply its same-update owner, identity, actor and health link. A spell-only sample reuses the accepted bounded owner scan. The probe validates agreement between the concrete health-linked and identity-linked `PlayerStats`, plus owner, Unity and network keys. Each sample copies up to eight equipped spell types, levels and owned infusion IDs to primitive storage. Acquisition may return a valid empty roster. Zero is valid for Orb, the no-infusion identifier and the local client ID where supported by the observed owner keys.
- **Coherence.** The provider checks list size before each index and again at the end. It also rechecks active scene, identity, actor, linked receiver, stat object and equipped-list identity before publishing. Unavailable, oversized, duplicate, invalid or unstable observations clear the snapshot. Run or scene boundary clearing uses the clock update even between due spell samples. The revision advances for a new valid owner or membership or after an unavailable interval. Reordering, level and infusion changes keep the revision and appear in the row data. Same-object, same-count mutations can escape these checks. A revision identifies observed ownership membership under a run and owner, with no inferred active-instance or cast identity.
- **Stage B.** A second marker opts into the isolated stored-stat pass. One owned representative is selected per acquisition, alternating between Arrow and EnergyZone when both are present. Up to 32 stat entries are read, a conservative cap below the task ceiling of 64 for the two representative families. The ten tracked IDs are 0, 1, 2, 3, 4, 5, 6, 12, 13 and 20. Applicability follows the build-matched family dossier. The provider records per-field applicability, duplicate, missing, invalid and available status. Available values contain the stored finite base and actual stored mode (0–2). A second pointer and same-key lookup checks the dictionary and selected list. Same-count in-place field edits remain possible. B can latch a managed fault independently while A retains the completed snapshot. A managed fault clears and disables further Stage A reads while the clock, enemy, defense and HUD continue on their existing paths. A native process fault is outside managed containment.
- **Scope.** The probe is default disabled. It reads game-owned fields and collections on the Unity update thread using short-lived wrappers. Retained state holds primitive data. The plugin does not call effective-stat reducers, conditional modifiers, active-spell enumeration, or gameplay mutation methods. No HUD component or drawing path consumes spell data.

## Measurement and bounded export

**VERIFIED in source and offline checks.** The telemetry retains at most 1,024 work records, 8,192 roster rows and 10,240 stored-stat rows, plus first active, valid, populated and available stored-stat anchors. Each stream records overwrite totals. Monotonic sample ticks join the three CSV streams. Diagnostic publication and export are outside the functional timing window. The Stage A, Stage B and incremental total windows each have tick and managed-allocation fields. Co-due rows include the measured shared owner acquisition cost and a full-attribution sum, which conservatively includes the existing defense direct-snapshot bookkeeping. Spell-only rows already include bounded owner discovery. General clock gating is outside the spell timing window. Boundary-only rows carry `sampled=false`.

**UNKNOWN.** Actual cadence, skips under load, owner and wrapper allocations, observed revision transitions, rendered native UI equivalence, interop runtime compatibility and steady p95. During a separately authorized session, report first use separately, then nearest-rank p95, median, maximum, allocations, observed interval and skip counts for steady active rows. Include sampled active rejection and fault rows where emitted. A fault latch stops future attempts. Report incremental and full-attributed figures separately and compare the full-attributed steady p95 with the provisional 0.25 ms target. Keep Stage B's cost and coverage visible.

## Offline verification and artifacts

**VERIFIED.** The pinned .NET SDK 10.0.400, existing local package feed, 176 preserved interop assemblies and three loader references supplied the build. Two `net6.0` Release builds with `PathMap=<artifact-root>=/_/build` in separate persistent artifact directories produced byte-identical DLLs and PDBs. Final builds produced zero errors and zero warnings. All eight offline suites passed, including empty and populated roster, zero values, invalid enums and values, duplicates, limits, count and index instability, lifecycle and owner transitions, membership revision behavior, B missing/duplicate stats, B fault isolation, bounded telemetry, cadence and diagnostic marker gates. All 29 portable PDB document checksums match the compiled C# source. The review archive includes the SHA-256 source mapping, ten-member binding delta, Git-compatible patch and proposed 230-file inventory. Only the plugin entry differs from the accepted SI-T019-R01 inventory.

| Persistent artifact | Identity |
| --- | --- |
| `SpellIntelligence.Probe.dll` | 0.11.0.0, 199,680 bytes, SHA-256 `0cbc0c59044121f383a7ee38220b905c1f9a9ad47fd5d764948479de6a1f0acb` |
| `SpellIntelligence.Probe.pdb` | SHA-256 `e21e4db6ecfe2b292417bbce1a1210ed28c996d41fa8f29368e7b0193c36c038` |

The persistent non-synchronized artifact directory is `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T021/artifacts/bin/SpellIntelligence.Probe/release`. The independent build is under the same task's `reproducibility` directory. Proprietary references, packaged binaries, raw logs and machine-specific paths are excluded from the archive.

## Proposed controlled runtime validation

After separate deployment and launch authorization, verify the exact inventory, build fingerprints, diagnostics, and rollback journal. Use one normal owner-operated solo mission. Enable `si-t021-spell-roster-diagnostics` and optionally `si-t021-spell-stored-stats` for the independently evaluated Stage B pass, with the dedicated non-synchronized SI-T021 export directory. Prefer naturally available Arrow or EnergyZone choices. Record starting equipment and naturally occurring acquisition, level and infusion changes where visible. Compare nearby samples to the native UI with sampling and timestamp uncertainties and document any semantic differences. If naturally observable, check B's selected representative, stored values and availability independently from A. During run exit, confirm clearing, then export after graceful game exit, hash the evidence, roll back authorized additions and verify original inputs. Record any unobserved transition as unverified. No game launch, deployment, diagnostics markers, dependency download or commit occurred for this checkpoint.

## SI-CR-021 controlled diagnostic deployment

Management approved controlled diagnostic deployment at **96/100**. Independent review verified all 48 manifest entries, 29 reported portable PDB source hashes, reproduction of all 39 source and project files, the Arrow and Book ID correction, and 229 unchanged deployment records. The compiled binaries, native disassembly and offline test execution were outside the scope of independent management verification.

**VERIFIED locally**, 2026-12-04. Accepted baseline `e0188e1a41c1c006ada2f342f88b38ac8cc450d3`, review ZIP SHA-256 `f6d3c04a19dbe8f6bf1054ad55f47e658cc55cf41d788cbfa724483109d87c99`, inventory SHA-256 `faac1a8b05a3d731022948ac9b86853e03c083202d960bfc47234b7a39f70a4f`, working source bytes, and the preserved 0.11.0.0 DLL and PDB matched. The game and EOS bootstrapper were closed. All 230 approved files were created exclusively and verified by length and SHA-256. Patchers was empty and interop regeneration was disabled. Post-deployment checks verified all nine original game-root entries, both game fingerprints, all 176 interop DLLs, the generation marker and both companion databases for Steam build 27031902.

The five zero-byte markers enable roster, stored-stat, SI-T018 catalog, SI-T011 defense and SI-T006 HUD telemetry. Historical discovery, previous catalog and target diagnostics, legacy defense-stats, startup and hidden-HUD markers were absent. Write checks passed in the existing external SI-T021 and SI-T018 export directories, outside configured synchronization roots. The rollback journal at `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T021/si-t021-deployment-rollback.json` has SHA-256 `722d0c5580fa1f8fb715926c3d5f3e692cc53ca2345c333e7f4990868cdc4154`. It records the exact temporary destinations, markers, original fingerprints, cache baseline and previously authenticated `BepInEx.cfg` rewrite. Rollback requires closed processes and positive identification of any runtime file or rewrite. Persistent binaries and external evidence are retained.

### Launch acceptance plan

One normal owner-operated solo mission requires separate Steam launch authorization. Prefer naturally available Arrow or EnergyZone and record native UI evidence where available. Confirm Stage A owner linkage, roster membership revisions, lifecycle clearing and the eight-entry limit. Compare Orb ID zero with observed equipped UI, since a null generic return can also convert to zero. Evaluate Stage B separately for the representative, applicability, stored base values, actual modes, 32-entry limit and isolation from Stage A. Preserve existing catalog, defense and HUD continuity evidence.

Report Stage A, Stage B, incremental total and fully attributed costs separately. Use nearest-rank p95 of `charged_total_ticks` for the provisional 0.25 ms target. Exclude the first active acquisition, non-sampled rows and inactive rows. Include active rejection and fault samples where emitted. Report first-use costs, shared-owner attribution, diagnostics overhead and the exclusion of general clock gating. Record unobserved transitions and unresolved interop behavior as unverified.

## SI-T021 controlled runtime review

**REVIEW**, 2026-12-04. The owner played one solo mission in The Verdant Meadows on Hardcore, Steam build 27031902, with Spell Intelligence 0.11.0.0 and five diagnostics markers. The native results screen displayed `02:11` and character level 8. Eight CSVs and six owner-provided native UI screenshots were retained. The screenshots are original local review evidence and contain the in-game display alias. Attachment file times document receipt, with no synchronized capture clock.

### Stage A — verified within the observed roster

**OBSERVED.** There were 448 sampled active acquisitions. Four initial samples reported `OwnerUnavailable`, then 444 published a single valid spell for the same player identity, actor, linked health container and concrete `PlayerStats`. The player, actor, health and network keys matched the independently exported Defense rows. Owner client ID 0 was accepted. Spell enum 11 decoded as Mine and retained index 0. All ordinary roster rows matched the work row's count and indexed slots. The maximum observed count was one, with zero observed duplicate, invalid-value, changed-list or fault rows. This confirms valid one-slot acquisition on this run. Oversize, duplicate rejection and live list mutation were outside observed conditions.

**OBSERVED.** The roster stayed at revision 1 while Mine progressed from level 1 through level 7. Its owned infusion changed from ID 0 to ID 6 at level 7. **VERIFIED mapping from SI-T020.** These IDs represent None and Acid. Native UI corroborates the single spell progression. It shows the same spell icon with level 2 at displayed `00:21` and Chthonic Charge with level 6 at `01:41`. Matching clock buckets contain only nearby Mine rows at levels 2 and 6 respectively. **DERIVED.** The images substantiate the level and support the UI-to-internal Mine association for this single-spell session. Native screenshots do not independently identify the late infusion. Orb type ID 0 and null/default ambiguity remain untested. Neither natural membership changes nor a second owner or scene was observed.

**OBSERVED.** The first post-run row advanced the run lifecycle to 2 and published `NoRun`, count 0 and blank owner, scene and spell fields. All 44 post-run rows stayed cleared. The native results screen has no Spell Intelligence HUD. Same-count list mutations remain a static limitation.

### Stage B — representative unavailable

**OBSERVED.** All 444 valid-roster rows reported `NoRepresentative`. Four earlier rows reported `PrerequisiteUnavailable`. No Arrow or EnergyZone was observed and the stored-stat CSV has zero data rows. Stage A continued through B unavailability. Successful dictionary association, actual stored values and modes, missing/duplicate handling, the 32-entry boundary, rotation and runtime fault isolation remain **UNKNOWN**. Prior static and offline evidence still applies. Native spell panel DPS, damage, rate and size were neither compared with stored base values nor used as spell-stat validation.

### Performance

**DERIVED** from the archived work CSV at 10,000,000 ticks/s. The 447 steady active rows omit the first sampled active acquisition and all rows outside a valid run/scene or without a sample. The subset includes the remaining three `OwnerUnavailable` rows and zero emitted faults. Nearest-rank p95 is rank 425. The first successful roster read remains in this required subset and is its single outlier above 0.25 ms.

| Window | Median ms | p95 ms | Maximum ms | Managed bytes median / p95 / max |
| --- | ---: | ---: | ---: | ---: |
| Stage A | 0.0361 | 0.0593 | 8.0748 | 376 / 376 / 133,232 |
| Stage B eligibility path | 0.0003 | 0.0008 | 2.8804 | 0 / 0 / 5,728 |
| Incremental total | 0.0365 | 0.0598 | 10.9552 | 376 / 376 / 138,960 |
| Full attribution | 0.0365 | 0.0598 | 10.9552 | 376 / 376 / 138,960 |

The provisional 0.25 ms criterion passed for the measured workload. Full stored-stat workload performance remains **UNKNOWN**. Zero acquisitions shared a co-due Defense owner read, so the full and incremental windows matched. Active cadence was 1.9359 Hz, with median interval 516.7404 ms, p95 533.4216 ms and maximum 534.1755 ms. The final cumulative skipped counter was 2 and no spell ring records were overwritten. Spell diagnostic publication/export and the general clock gate are outside measured acquisition. Their overhead is unmeasured.

**OBSERVED, deferred to Phase 7.** The first active row was an early owner rejection at 0.0160 ms and 40 B. The first valid roster acquisition took 10.9552 ms and 138,960 B, including the first Stage B eligibility evaluation. The first HUD paint measured 875.3944 ms and 98,592 B. Root cause remains **UNKNOWN**.

### Provider continuity and rollback

**OBSERVED.** The clock published 897 available rows and matched the native paused time at `01:41`. Native pause stats matched HUD max HP 1350, Armor 100 and Dodge 27%. Defense exported 222 ordinary rows with both stat values valid. Catalog visits peaked at 16 and inactive rows cleared. Crabling and FleshCrab yielded 4,152 and 283 eligible observations. Both are visible in the pause screenshots with displayed 462 and 825 maximum HP and 405 cached contact each. The pause images show the bottom defense line touching the top of the native Resume button. **DERIVED.** After first paint, 13,867 paint rows yielded median 0.1142 ms, p95 0.2084 ms (rank 13,174), maximum 4.4544 ms and 298 rows above 0.25 ms. All later paint rows recorded zero managed bytes.

**VERIFIED locally.** Loader diagnostics recorded one plugin load, one completed chainloader startup, one preloading of 176 interop DLLs, the known Configure warning and one Unity serialization-layout diagnostic. No fault or exception matched the monitored log patterns. Closed game and bootstrapper processes were verified before rollback. Rollback removed the 230 approved files, five markers, three identified runtime files and seven empty directories. Its configuration rewrite matched the prior fingerprint. All nine original root entries, both game hashes, all 176 interop DLLs, the generation marker, both cache databases and the persistent DLL/PDB were reverified. The rollback evidence SHA-256 is `804f16b4e822bbc2bb94c99c764030e8ea7d6091176b39344ca2dfa3c5a74d5a`. The local runtime archive includes original CSVs, original owner screenshots, phase observations, runtime summary, preservation and rollback records, and a SHA-256 manifest.
## SI-AR-021 management acceptance

**ACCEPTED, 95/100**, for the scoped Spell Foundation implementation and observed Stage A runtime validation. Management independently checked the runtime ZIP integrity, all 19 manifest entries, eight CSVs with 17,007 data rows including anchors and summaries, six screenshot hashes and phase references, and the preservation and rollback evidence cross-references. Physical rollback was verified locally. The historical REVIEW archive remains the evidence for the pre-acceptance checkpoint.

Management reproduced 448 sampled active rows, including four initial owner-unavailable and 444 available samples, 444 matching index-zero Mine rows under one compound owner identity, levels 1–7, infusion IDs moving from 0 to 6, and all 44 post-run rows cleared. The reported fully attributed p95 of 0.0598 ms (rank 425 of 447) passed for this workload. Stage A p95 was 0.0593 ms, Stage B eligibility-only p95 was 0.0008 ms, and active cadence was 1.9359 Hz. HUD paint p95 was 0.2084 ms (rank 13,174 of 13,867), with zero managed bytes in all 13,867 later paint rows.

The first valid roster acquisition of 10.9552 ms and first HUD paint of 875.3944 ms remain deferred Phase 7 evidence. Successful Stage B reads, full combined workload performance, Orb ID zero, roster membership changes, multi-slot ownership, shared-owner acquisition and marker-free runtime remain unverified. The stored-stat CSV had zero data rows.

Supplementary pause screenshots show Crabling and FleshCrab rendered simultaneously in the HUD at displayed mission time `01:41`. The bottom defense line overlaps the top of the native Resume button. Presentation remediation is deferred.
