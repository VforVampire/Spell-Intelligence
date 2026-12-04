# SI-TR-019 | Enemy Archetype Coverage Expansion

**REVIEW**, 2026-12-04. Offline scope on Steam build 27031902, Unity 6000.0.74f1, Windows x64 IL2CPP, pinned BepInEx 6.0.788 and .NET 6 host. Verified accepted SI-T018 commit `f5cd902a4e01d62dbedddac2bc08b1adcb7119b1` and parent `4a42fee452a50c26eac797e686dc242db95d7af5`.

## Classification and admission

The [44-identifier matrix](../research/ENEMY_ARCHETYPE_MATRIX.md) separates directly verified registry and receiver evidence from triage based on verified enum symbols. Crabling and FleshCrab remain the only admitted types. Tripod and Snipjaw are the only additional candidates supported by the previously reviewed guarded read surface. Neither has a successful receiver witness in the retained R01 evidence. Three more IDs were seen at the archetype gate in R01, and concrete receiver and lifecycle evidence for them is still missing. Group admission requires actual build-matched linked receiver, exact class, health and lifecycle evidence for the relevant implementation. Enum naming and inheritance alone do not establish that equivalence.

## Diagnostic design

The optional `si-t019-enemy-family-diagnostics` marker selects the dedicated existing `SI-T019` external directory. Every acquisition still rotates through at most 16 distinct registry slots on the nominal 2 Hz schedule. With the marker enabled, the registry index, live enemy and enum are read once. The shared linked-object guards then apply to the two established types and two explicit candidates. Other types exit before linked inspection. Positive and finite health with consistent maximum, same-scene and same-network identity, live spawned locally owned objects, exact native class and the existing boss exclusion are mandatory. The marker-free route retains the accepted guards and uses no diagnostic recorder or candidate path.

The diagnostic recorder reuses the staged results after the catalog has published. The catalog's existing allowlist prevents any candidate result from entering production storage. Missing, invalid or faulted candidate contact can coexist with an eligible HP witness. Managed exceptions after a candidate is identified latch only that candidate's subsequent guard reads. A managed diagnostic publication exception disables publication and candidate reads for the rest of the session. Shared registry index or type failures before identification and existing production-path failures retain established catalog failure handling. Native process faults remain outside managed containment.

Only count-consistent batches contribute individual records. Faulted or mutated batches retain timing and coverage fields while dropping staged observations. Each of four types gets cumulative outcome counters, a permanent first eligible witness and a rolling 64-record primitive buffer. A separate 1,024-row ring retains per-acquisition timings and overwrite counts. There is no per-read formatting, LINQ or allocation by the managed recorder on its steady acquisition path. Managed wrappers and native calls can still incur costs. Candidate guard timing and bytes are recorded explicitly. An augmented whole acquisition plus separate publication costs are retained. Subtracting guard time leaves residual instrumentation and cannot substitute for a marker-free baseline. If the older catalog diagnostics marker is enabled simultaneously, the augmented rows carry its `verbose_discovery` flag to keep them out of the normal functional comparison.

## Build and offline evidence

**VERIFIED.** Pinned SDK 10.0.400, existing local feed, net6.0 Release and mapping each artifact root to `/_/build` produced byte-identical outputs across two artifact directories. The verified inputs were all 176 interop DLLs and the three pinned loader references. All 72 named external member groups match SI-T018 and the plugin declares zero native imports. The exact generic `NativeClassPtr` reference remains present. Native linked and scalar read evidence is listed in the [binding map](../research/ENEMY_TYPE_INTELLIGENCE.md). The accepted HUD, catalog storage and clock/defense sources passed baseline comparisons.

Both final plugin builds and the offline test build reported zero warnings and zero errors. All seven offline suites passed. The SI-T019 fixtures cover the exact candidate allowlist, rejection and optional contact accounting, no duplicate slot reads, catalog parity, marker independence, candidate-specific failure and ring overwrite with first witness retention. The first local plugin build identified a scope error in the extracted guard, and an initial fixture expectation overcounted retained records. Both were corrected before the verified build.

| Artifact | Verified identity |
| --- | --- |
| DLL | `SpellIntelligence.Probe.dll`, 0.10.0.0, 161,792 bytes, SHA-256 `0965e4a67810e7a8820e25e9dc4ae8a5189dbfad141c4fe288ed33be90eb727c` |
| PDB | `SpellIntelligence.Probe.pdb`, SHA-256 `2b47603bbf6098096cb5926dd5e295ebd22a9d4398de2187a28cd57763242df6`, 24 verified C# source hashes |

Artifacts persist in `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T019/artifacts/bin/SpellIntelligence.Probe/release`. The independent copies are under `SI-T019/reproducibility` in the same external tree. The review ZIP includes the Git-compatible patch, source/projects/tests, build-and-binding evidence, matrix, sanitized deployment inventory and hash manifest. Only the plugin row changes in the 230-path inventory.

## Future presentation and controlled test

The accepted arrangement needs two vertical rows and up to two Label calls per visible type. Extending it vertically would expand the collision and clipping surface on smaller safe areas. A future layout can show type, max HP, optional source contact and freshness in two compact columns or wrapped table rows with a safe-area-dependent row cap. Use deterministic order, visibly indicate omitted observed rows when capped, keep missing contact distinct, and measure paint and readability before adoption. No layout or admission implementation is included here.

After separate deployment and launch approval, use one normal owner-operated solo mission on a previously supported setting with broad natural wave progression. Let the owner play normally and continue through natural variation while monitoring diagnostics and retaining one successful witness per candidate if encountered. Avoid forced events, scene changes or repeated launches. No encounter schedule establishes that either candidate will appear. Capture a representative HUD frame and verify both existing types and lifecycle clearing. Confirm the destination and rollback journal, verify baseline hashes and cache again, and retain the diagnostic exports and sanitized log summary after graceful exit.

Report nearest-rank steady augmented acquisition p95, candidate guard timing and allocation, separate publication cost, sample count and overwrite coverage. Compare against the accepted SI-T018 marker-free functional path measured with catalog telemetry and its 0.1842 ms p95 as historical evidence. A diagnostic run cannot establish the current binary's unaugmented 0.25 ms functional target. Report steady paint p95 against 0.25 ms and allocation using the retained later paints. Keep the first-use evidence separate and Phase 7 deferred. Stop on a production fault or integrity mismatch. Mark unencountered candidates and absent natural transitions UNKNOWN. Production admission requires separate review.

## SI-T019-R01 | Efficient archetype discovery revision

**REVIEW**, 2026-12-04. SI-CR-019 provisionally scored the original source at 94/100. Management verified 42 manifest entries, 24 PDB source hashes, exact reproduction of all 33 source and project files, 72 unchanged external member groups, and 229 unchanged deployment records. Independent review did not run offline tests or inspect actual compiled binaries. The original ZIP contained SI-TR-018 in place of this report. The R01 package includes `docs/reports/SI-TR-019.md` and preserves the original ZIP as historical evidence. Deployment remains outside this checkpoint.

### Candidate decision

**VERIFIED** against the retained SI-T017-R01 visits CSV, SHA-256 `57a07fc2302890108a9605590be23ed4991a500499a8539570f2f952b3c9dec1`. The 4,096 retained records contain IDs 0, 1, 4, 13 and 16 in counts 2,720, 85, 33, 9 and 1,249 respectively. IDs 2 and 3 had zero retained encounters. The visit buffer had overwritten 1,662 earlier records. These counts describe retained visits. Distinct identity counts, physical presence over the full run and receiver compatibility cannot be inferred from them.

**DERIVED.** All 33 ID 4 visits (33 acquisition timestamps) and all nine ID 13 visits (five timestamps) end at `Archetype/DifferentArchetype` with no linked receiver or compound-identity evidence. The local build-matched `EnemyPrefabRegistry.Entry` and `EnemyPrefab` declarations expose an enum and a serialized `NetworkObject` link. The inspected evidence does not resolve either actual prefab, its linked hitbox or whether the configured health receiver uses the ordinary initialized exact-class path. The additional enum references in `CauseOfDeath` and `SpellTargetType` establish neither receiver wiring nor readiness. Keep ID 4 and ID 13 identifier-only pending a build-matched prefab or receiver link that justifies widening the existing pre-attestation path. This decision requires no prior successful runtime validation for a later justified candidate. Tripod and Snipjaw retain their existing guarded authority from SI-CR-017-R01. LineEvent and all other unsupported IDs remain identifier-only.

### Encounter accounting and validation

The opt-in `si-t019-r01-enemy-family-diagnostics` marker uses the dedicated external `SI-T019-R01` directory. The adapter stages the already-read enum in a fixed 16-receipt buffer. No additional native property is accessed solely to count identifiers. Each verified identifier has a cumulative row, including zero-count rows. Out-of-range values share one `unknown` bucket with no dynamic key storage. Counts include encounters from partial, changed-count and faulted batches when the enum was obtained successfully. Candidate guard attempts and rejections remain separate from encounters, and a latched candidate can still contribute an encounter without another attempted read. Eligible HP and optional contact counts and first witnesses require a count-consistent batch with the existing exact-class and health gates. Candidate contact failure does not suppress eligible HP. Cumulative first/last monotonic ticks and acquisitions containing a type are exported in `*-encounters.csv`. The four existing 64-row visit rings and first eligible anchors are preserved. There are no detailed per-visit rings for the other identifiers.

Timing separates the augmented acquisition, guarded-read subinterval and diagnostic publication. Receipt staging is part of the augmented path and publication includes reducing the fixed receipt buffer. Guarded-read subtraction leaves instrumentation and shared work in the remainder. It does not establish marker-free runtime performance. The nominal 2 Hz cadence, 16-slot limit, 128 identities, three-second lifetime, production eligibility and HUD remain unchanged.

All seven offline suites passed, including full 0–43 accounting, unknown bucketing, shared limit, repeated identifiers in one acquisition, retention, candidate filtering and fault isolation. Both final plugin builds and the offline test build reported zero warnings and zero errors. SDK 10.0.400 and the local pinned references produced byte-identical net6.0 Release DLL/PDB outputs in two directories independently mapped to `/_/build`. All 176 interop hashes and three loader references matched, all 72 named external member groups match SI-T018, the original exact-class pointer reference remains, and the plugin declares no native imports. All 24 portable PDB source hashes matched.

| R01 artifact | Verified identity |
| --- | --- |
| DLL | `SpellIntelligence.Probe.dll`, 0.10.1.0, 164,864 bytes, SHA-256 `00218f19261d1c4f2f259b7f90e5f60560809be77a6e60b95e9ab77c4886960d` |
| PDB | `SpellIntelligence.Probe.pdb`, SHA-256 `aaa53db4d27191d31696ac150c670bd5ff287d301a3e30bbe1625489b4442168` |

Persistent paths are under `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T019-R01/artifacts/bin/SpellIntelligence.Probe/release`, with the independent copy under `SI-T019-R01/reproducibility`. The Git-compatible patch applies to accepted SI-T018. The R01 source and test delta against the original SI-T019 package is limited to encounter accounting and guard instrumentation, plugin identity and tests. Of the 230 deployment records, only the plugin record changes.

### Efficient natural solo proposal

The retained R01 phase evidence places the ID 4 and 13 encounters during one ordinary solo mission. It does not record a verified mission identifier, difficulty, objective, wave or spawn schedule for either candidate. The available generated spawn and registry declarations expose configurable scheduling and serialized references. Concrete conditions likely to expose Tripod or Snipjaw remain **UNKNOWN**. After separate authorization, use one normal solo mission on the accepted build, choose an ordinary setting the owner already plays, and let the mission progress naturally past its initial waves while observing the production HUD. Record the selected mission and difficulty as observations for later correlation. Read the 44 cumulative rows after graceful exit to prioritize later evidence work, and preserve any candidate witnesses and rejection counts. Report absent candidates as unobserved. Do not extend the visit budget or force encounters. Evaluate augmented timing and the two production performance targets within their distinct measurement scope. Roll back the temporary files and markers using the verified inventory.

### SI-CR-019-R01 controlled deployment

Management scored the revised source review at **97/100** and approved diagnostic deployment. Its review verified the archive and 42 manifest entries, 24 reported PDB source hashes, 33 reproduced source/project files, 72 matching external member groups and 229 unchanged deployment records. The actual compiled DLL, PDB, native references and offline execution were outside independent management verification.

**VERIFIED locally, 2026-12-04.** Accepted baseline `f5cd902a4e01d62dbedddac2bc08b1adcb7119b1`, reviewed ZIP SHA-256 `358653005b2fe537fd10dba4543765ea671f687a882bed229108025b97909ae9`, inventory SHA-256 `a448c7167d1020471c85a9ec08df74ac551ac2450d58ea6e1eed73fa814d7d48`, working source/project bytes, preserved DLL/PDB and 24 portable PDB source hashes matched. A deployment script count-check error stopped the initial preflight before any write. With the assertion corrected to 230, the full preflight and deployment verification passed.

The game and bootstrapper were closed. Steam build 27031902, original game-root inventory, both original game fingerprints, all 176 interop DLLs, generation marker and both cache databases matched. All 230 reviewed files were created exclusively and verified by size and SHA-256. The expected six additions are present. Patchers are empty and interop regeneration is disabled. The SI-T019-R01 family, SI-T018 catalog, HUD and defense telemetry markers are the four zero-byte additions. The historical discovery, target, defense-stats, startup and hidden-HUD markers are absent. Both external export directories were verified writable under normal Windows privileges and outside configured synchronization roots.

The fresh rollback journal is `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T019-R01/si-t019-r01-deployment-rollback.json`, SHA-256 `440ace0fc9194d41160dc2c2241a3cf55a85e4afe48c8bebf496c15339420109`. It records the approved paths, four markers and the known `BepInEx.cfg` startup rewrite fingerprint. Rollback requires a closed game and positive identification of any rewritten or runtime-generated files. Keep the persistent artifacts and historical evidence.

**Checkpoint: deployed and verified, awaiting separate launch authorization.** The planned one-mission session records the owner's mission and difficulty, all 44 identifier rows and the unknown bucket, guard attempts, rejections, first witnesses, contact and retention evidence. Take representative production HUD evidence. Report augmented acquisition, candidate guard work, diagnostic publication and steady paint separately. TeethyWorm, TeethyWorm_Baby and other unsupported identifiers stay encounter-only. The instrumented run cannot establish marker-free performance for this build.

### SI-T019-R01 controlled runtime discovery

**REVIEW**, 2026-12-04. One Steam launch and one owner-operated solo run used build 27031902 and the reviewed 0.10.1.0 DLL with all four approved markers. The native results screen identified **The Verdant Meadows**, **Hardcore**, **Cycle 1** and **01:39**. The owner confirmed Hardcore and return from the mission. The results showed level 7 and zero completed objectives. Natural early and later progression was observed, with no automated gameplay or repeat launch.

**OBSERVED** at 1920×1080. Screenshots at 00:21 and 01:38 show Crabling max HP 462, source contact 405 and mixed freshness, with Clock and Defense visible. Nearby diagnostic clock samples reported 21.287827 s and 98.45833 s, and nearby catalog samples agreed with Crabling's displayed values. The last available mission-clock sample was 99.34548 s. FleshCrab was unavailable in the retained screenshots and present in the diagnostic catalog at other times. The HUD cleared at the native results screen, which was recorded as a phase observation because the image contained a player display name.

#### Encounter and witness evidence

**DERIVED** from the verified encounter, visit, work and catalog CSVs. All 44 identifier rows and the unknown bucket were present. The table shows the five nonzero identifiers. The first and last monotonic ticks are at 10 MHz. The runtime summary also provides UTC projections from the export anchor.

| ID and identifier | Encounters | Acquisitions containing ID | First tick | Last tick | Eligible HP / cached contact |
| --- | ---: | ---: | ---: | ---: | --- |
| 0 Crabling | 2,914 | 210 | 717707052234 | 718943591297 | 2,456 / 2,456. First witness max HP 462 and source contact 405 |
| 1 FleshCrab | 105 | 44 | 718467190431 | 718886100411 | 88 / 88. First witness max HP 825 and source contact 405 |
| 4 TeethyWorm | 5 | 5 | 718757170891 | 718860301179 | Identifier only |
| 13 TeethyWorm_Baby | 3 | 2 | 718896443871 | 718922453492 | Identifier only |
| 16 LineEvent | 774 | 63 | 718570434209 | 718943591297 | Identifier only |

Tripod and Snipjaw each had zero encountered slots, attempts, rejections, successful HP/contact records and witnesses. Their compatible acquisition and additional read costs remain **UNKNOWN**. The unknown bucket counted zero. All 3,801 encounters are indexed visit observations, with distinct enemy populations and physical absence outside their scope.

The 455-row acquisition and catalog rings retained all rows. There were 239 active acquisitions, 236 bounded partial passes, three stable-count passes and 107 between-acquisition count changes. Every acquisition stayed within 16 visits and there were zero primary visits. All 216 inactive catalog rows had empty production type state. The visit rings retained 64 representative rows each for Crabling and FleshCrab with 2,850 and 41 overwritten respectively. Both first eligible witnesses remained available separately.

#### Performance and rollback

| Window | Steady samples | Nearest rank | Median | p95 | Maximum | Above 0.25 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Augmented active acquisition | 238 | 227 | 0.1231 ms | 0.2013 ms | 0.3506 ms | 4 |
| Instrumented HUD paint | 7,227 | 6,866 | 0.1228 ms | 0.1996 ms | 5.1878 ms | 73 |
| Family diagnostic publication | 238 | 227 | 0.00175 ms | 0.0028 ms | 0.0049 ms | — |

The active acquisition subset excludes first active tick 717707052234 and inactive rows. Mean active cadence was 1.9247 Hz. The four augmented outliers above target were 0.3506, 0.2948, 0.2884 and 0.2635 ms. Managed acquisition allocation median/p95/max was 640/3,440/63,408 B. No candidate guard ran, so there is no measured candidate guard interval distribution. Steady family publication recorded zero managed allocations. The largest later paint samples were 5.1878, 3.6697, 3.3750, 3.2055 and 1.2666 ms. All 7,227 later paints recorded zero managed allocations. Both measured p95 values were below 0.25 ms, with marker-free acquisition and active candidate guard overhead unverified. First active acquisition of 8.2778 ms and 151,024 B and first paint of 168.8165 ms and 97,712 B are deferred Phase 7 observations.

**VERIFIED.** Graceful exit produced nine CSVs. The existing Unity serialization-layout diagnostic recurred once. Sanitized counts confirmed one plugin load, one completed chainloader startup, a preload of 176 assemblies and no fatal line, managed exception mention or provider fault line. The initial rollback precheck used the preceding task's baseline and stopped before any writes. After correcting the baseline check, all 230 inventoried files, three positively identified runtime artifacts, seven empty directories and four markers were removed. The known configuration rewrite matched prior evidence. Restored root inventory, both game fingerprints, all 176 interop DLLs, generation marker, both cache databases and the preserved DLL/PDB were verified.

`SpellIntelligence_SI-T019_R01_RUNTIME_REVIEW.zip` contains this report, nine CSVs including all identifier statistics, two gameplay screenshots, sanitized phases and runtime and rollback summaries with a SHA-256 manifest. The persistent evidence directory is `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T019-R01/runtime-evidence`.

### SI-AR-019-R01 management acceptance

**ACCEPTED, 96/100**, 2026-12-04, for the scoped diagnostic implementation and one solo session on Steam build 27031902. The preceding sections preserve the historical REVIEW evidence and the SI-CR-019-R01 score of 97/100.

Management verified runtime ZIP SHA-256 `336656bbd4477d404147a0a673b4ba570251c3b376a1c1836566eaf14ef2ba2e`, CRC integrity, safe unique paths, 15 manifest entries, 12 rollback evidence hash cross-references, both screenshots and nine CSVs with 9,556 data rows including anchors and summaries. Management verified evidence-file integrity. Physical rollback verification remains a local observation.

The audit reproduced all 3,801 indexed encounters, all 44 identifier rows and the unknown bucket, 455 acquisitions including 239 active, zero candidate attempts and visit-limit violations, peak occupancy of 34/128, 112 expirations and zero evictions. All 216 inactive catalogs were empty. Both measured targets passed. Augmented acquisition p95 was 0.2013 ms at rank 227 of 238, paint p95 was 0.1996 ms at rank 6,866 of 7,227, and diagnostic publication p95 was 0.0028 ms. All 7,227 later paints had zero managed allocations.

The deployment preflight initially asserted 240 paths instead of 230 and stopped before writing. The rollback preflight initially referenced the preceding baseline and also stopped before writing. Both assertions were corrected before their respective verified operations. Historical evidence retains these corrections. First active acquisition of 8.2778 ms and first paint of 168.8165 ms are deferred Phase 7 evidence.

Candidate guard compatibility and cost, marker-free operation and FleshCrab visual rendering remain unverified. Phase 3 is ACCEPTED WITH DEFERRED SCOPE. Production coverage remains restricted to Crabling and FleshCrab. See the [Phase 3 closure and deferred backlog](../ROADMAP.md#phase-3-closure).
