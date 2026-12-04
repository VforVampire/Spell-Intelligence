# SI-TR-023 | Generalized Stored Spell Statistics & Modifier Input Discovery

**REVIEW**, 2026-12-04. Generalized Stage B and the offline primitive calculation are ready for review. Live Stage C acquisition remains blocked.

## Baseline

**VERIFIED.** Accepted SI-T022 commit `5b88102b00c96640e21e41417b7c58d0494ef9e7`, parent `e19257300a4160d972320d22db4447bb533fa217`. Steam app 2904000 is build 27031902. Local pinned analysis matched GameAssembly SHA-256 `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` and metadata SHA-256 `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642`. Historical SI-T021 Mine and SI-T022 Shotgun were valid Stage A cases with empty Stage B stored-stat CSVs. Both historical deployments were rolled back and their evidence and binaries remain outside this change.

## Generalized Stage B

**VERIFIED statically.** `PlayerStats.AddSpell` constructs a common `SpellAttributes` for the matching configured enum and links it through one owned dictionary and equipped list. The common stat constructor produces concrete stat records. The read path can therefore attempt any of the 27 declared types once it passes the Stage A owner, run and roster checks. Unknown enum values, roster rejection, missing attributes, non-concrete stat receivers, and inconsistent or oversized lists are excluded by the existing and strengthened gates. See the [method-level binding and modifier dossier](../research/SPELL_MODIFIER_INPUTS.md).

- Preserve the eight-slot roster and nominal 2 Hz acquisition. Select one owned type per pass in circular numeric order across current membership. This is stable under roster reordering. The cursor resets when run, scene or owner context is unavailable or replaced. One failed type does not prevent subsequent types from being attempted unless a managed exception latches Stage B.
- Read at most 32 indexed stat entries. Before scalar access, confirm each receiver has exactly the native `Stat` class. Recheck list identity and count, dictionary entry and selected spell slot with owner and scene validation. Clear the Stage B result on lifecycle or coherence failure and preserve independent Stage A validity. Same-count in-place mutations within a list or scalar fields remain possible.
- Export one primitive row per inspected index of a coherent batch, including reserved/unknown IDs, duplicate flags, missing list entries, unsupported receivers and invalid scalars. Suppress duplicate known values. `missing_stored_identifier_mask` represents known absent IDs by bit position and stays blank when absence is unproven. `Available` as a batch means acquisition passed its consistency checks, including for an empty list. Successful data evidence requires actual `Available` scalar rows. Stored presence has no implied modifier, mechanic applicability, effective value, cast or hit meaning.
- Use the existing opt-in roster and stored markers and a dedicated external SI-T023 export directory and filename stem. Stage B stores up to 32,768 ordinary stat rows (1,024 batches at the visit cap) with a separately retained first successful batch. Stage A-only use allocates no stat ring rows. All retained records are primitive. The work CSV separates Stage A, Stage B, standalone and fully attributed total, and shares monotonic ticks with the stat and roster streams. The work header records cumulative publication ticks and bytes, excluding CSV export and unmeasured general clock gating.

## Modifier discovery and offline calculation

**VERIFIED.** The original spell-local and character lists feed the reducer in spell-before-character order. The six generated field accessors on exact StaticStatModifier, OverrideModifier and MagicCircleBuffStatModifier support primitive field-level discovery without virtual evaluation. Their shared leaf getter does not establish common semantics. The override bypasses arithmetic when it wins. Ordinary static and applicable buff values enter the sum, with modifier membership and class resolved per source. The matched Single-input native summation accumulates in Double and narrows before applying Single formulas. Native ABI and formula evidence is recorded in the dossier.

The pure calculation models PercentAdd, Flat, PercentAddLogarithmic, first-override precedence and missing-stat branches for explicitly complete, ordered primitive inputs. It bounds each source to 32 modifiers offline and rejects unresolved classes, incomplete scope, wrong identifiers, invalid numerics and missing spell keys. It has no runtime caller. There is no live native reducer, modifier enumeration, virtual evaluation, live upgrade prediction, DPS or element simulation. Actual completeness and ordered ownership for both live modifier lists, closed accessor runtime compatibility and dynamic classes remain blockers. Managed/native power parity at the last bit is unverified.

## Verification and artifacts

**VERIFIED.** Pinned SDK 10.0.400, existing local 6.0.36 reference pack, all 176 interop DLLs and three loader references were checked. Two final `net6.0` Release builds with separate source/output trees and `PathMap=<build-root>=/_/build` reproduced the same DLL and PDB. Their builds and the offline test build completed with zero warnings and errors. All eight suites passed. New cases cover all known single-type rosters, fair rotation and reordering, neutral stored fields, unknown and reserved identifiers, missing/invalid/duplicate observations, pointer/count-change simulation, list bound, owner lifecycle, fault isolation, arithmetic modes, wide accumulation, ordering and override. The initial plugin compile rejected a C# 12-only constructor. A conventional C# 10 constructor preserved the pinned configuration. Every SDK invocation set `DOTNET_GENERATE_ASPNET_CERTIFICATE=false`. The post-build read-only certificate check found only the previously documented certificate, still absent from user and machine root stores.

Compiled binding comparison added a single external member group, the closed `Il2CppClassPointerStore<Stat>.NativeClassPtr`, raising the group count from 91 to 92. The existing class-query member is reused. No removals, new assembly references or declared native imports. All 30 portable PDB source hashes matched. The Git patch reproduces all 40 source and project files. The proposed deployment inventory has 230 entries and replaces only the plugin record.

| Artifact | Verified identity |
| --- | --- |
| `SpellIntelligence.Probe.dll` | 0.13.0.0, 206,848 bytes, SHA-256 `c4a2bb226c78ca0c26929d18df0eea2629ae14884b0b8579344734c16be3a0b3` |
| `SpellIntelligence.Probe.pdb` | SHA-256 `2f22e7053fad40bf7b365da668fbf8dc771438a9c5c8a87b51ae1ebd899a6ef0` |

Artifacts persist outside synchronization under `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T023/build-a/output/bin/SpellIntelligence.Probe/release`, with an identical pair under `build-b`.

## Proposed separately authorized runtime validation

**OBSERVED starting-choice evidence.** The owner confirmed ordinary starting choices and described the random ascended alternative during SI-T022. In SI-T021, Mine (11) appeared from the first valid owned-roster snapshot with Sun Mage and the Chthonic Charge UI. In SI-T022, Shotgun (5) appeared from the first valid owned-roster snapshot and the matching Campanelli/Phantom Blades UI. Both exact IDs now pass the structural selection rule. The rule also covers all other declared types after the same ownership guards. This provides evidence of compatible ordinary starting choices independent of the random ascended pool. Prefer the previously exercised Campanelli/Phantom Blades choice, or the ordinary Sun Mage/Chthonic Charge choice if shown. Verify the actual starting spell through the native UI and early roster sample. If the intended start is unavailable, choose another directly available supported enum and record it.

Use one normal owner-operated solo mission only after separate deployment and launch approval. Require at least one coherent Stage B batch with real scalar rows before claiming successful reads. Capture start, natural upgrades and run exit, and preserve separate privacy-aware phase timestamps, native panels, joined diagnostics, retained coverage and rollback records. Keep native UI values separate from raw stored data. Measure successful batches separately from eligibility, empty or unavailable batches. Report nearest-rank fully attributed p95 against 0.25 ms after excluding the first active sample and unsampled/inactive rows, while retaining sampled active faults and rejections. Preserve first-use and publication costs separately. Runtime performance for expanded Stage B remains **UNKNOWN**.

## SI-CR-023 controlled Stage B deployment

Management approved deployment at **97/100**. Independent review verified all 49 manifest entries, 30 reported PDB source hashes, 40 reproduced source/project files, the guarded generalized selection and the offline-only primitive calculation. Management did not independently execute tests, inspect the compiled artifacts or disassemble native references.

**VERIFIED locally.** The accepted SI-T022 commit, review archive, deployment inventory, all 40 checked-out source/project files and the preserved 0.13.0.0 DLL/PDB matched. Direct portable PDB inspection matched all 30 source checksums. With the game and EOS bootstrapper closed and all destinations clear, 230 files and five zero-byte diagnostic markers were created exclusively. Deployed lengths and hashes matched the inventory. Patchers was empty, unrelated markers were absent and interop regeneration was disabled. Post-deployment checks matched all nine original root entries, both original game fingerprints, all 176 interop DLLs, the generation marker and both cache databases. No SDK or certificate operation was used for this checkpoint.

The SI-T023 spell and SI-T018 catalog destinations passed write checks and remained outside configured synchronization roots. All 111 inventoried pre-existing evidence files matched after deployment. The rollback journal at `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T023/si-t023-deployment-rollback.json` records the reviewed files, markers, pre-existing evidence and known configuration rewrite. Journal SHA-256 is `f64177d2e2c26a49684cc742fdb7632131566617e30d0f8d598c74f1f18fa30f`. Keep the original evidence and copy only new session exports into the dedicated SI-T023 runtime evidence directory.

One normal owner-operated solo mission awaits separate Steam launch authorization. Prefer the previously observed Campanelli/Phantom Blades start. The primary gate is at least one coherent batch with real `Available` scalar rows; a valid empty batch establishes only that the read completed. Compare the selected type with the roster, verify indexed records and actual modes, and recompute the missing-identifier mask when the scanned identifiers are readable. Check repeated successful observations across natural level changes, independent Stage A validity and run-exit clearing. Distinguish native UI, stored fields and effective values. Separate successful-read costs from rejected, unavailable, empty and eligibility-only samples. Report steady fully attributed nearest-rank p95 against 0.25 ms, shared-owner cost, allocations, publication cost, first-use cost and retained coverage. Stage C remains outside the test.

## SI-T023 controlled runtime review

**REVIEW**, 2026-12-04. One authorized owner-operated solo session on Steam build 27031902 with plugin 0.13.0.0. The primary Stage B scalar acquisition gate **PASSED**. Fully attributed acquisition p95 **FAILED** the 0.25 ms target. Steady HUD paint also exceeded the existing 0.25 ms reference target in this instrumented session.

### Stored scalars and lifecycle

**OBSERVED.** Of 142 sampled active acquisitions, 136 produced a valid Stage A roster and a coherent Stage B batch with real scalar rows. Six reported unavailable owner and Stage B prerequisite unavailable. All 136 available samples recorded one owned Shotgun (enum 5), selected slot zero, at levels 1–4 with infusion ID zero. There were 17, 52, 28 and 39 successful batches at those levels, respectively, under one compound owner. Native UI shows Phantom Blades at level 1 in the `00:05` upgrade view and the same icon at level 2 at `00:11`. Nearby clock/roster joins support the progression, with nearest sample offsets up to 267 ms and whole-second display uncertainty. Privately retained originals contain visible display aliases. Their SHA-256 values and transcribed observations are in the review ZIP.

**OBSERVED.** All 1,088 ordinary stat rows and eight separately retained first-batch anchor rows carried `Available` scalars. Every ordinary batch had exactly eight rows across slots 0–7, tied to the selected owned type in the same tick. Exact-class admission follows the compiled native `Stat` guard for each available observation. No independent type pointer is exported. No live unsupported receiver or negative guard case occurred. The mask `2191772340130` matched all 136 independently recomputed masks. No duplicate, unknown, unsupported identifier, invalid scalar or missing-entry rows were emitted. These rejection branches remain offline-tested only. The observed maxima were one roster slot and eight stat list entries, with zero cap or join violations. There were no live multi-spell rotations. All 32 post-run work rows were `NoRun` and cleared the owner, roster, selected type, stat visits and mask.

| ID, observed slot order | Stored BaseValue | Stored mode |
| --- | ---: | --- |
| 0 Damage | 330 | 0 PercentAdd |
| 2 FireRate | 0.485 | 0 PercentAdd |
| 3 Speed | 11.5 | 0 PercentAdd |
| 4 LifeTime | 0.67 | 0 PercentAdd |
| 6 Size | 0.95 | 2 PercentAddLogarithmic |
| 12 CriticalChance | 10 | 1 Flat |
| 13 CriticalDamage | 150 | 1 Flat |
| 20 Projectiles | 3 | 1 Flat |

These are owned stored values and actual modes from the exported records. The tuple stayed stable across all four observed levels. Effective values, upgrade deltas, and cast/hit effects were outside acquisition. The native screenshot at `00:05` shows a cast-speed upgrade offer. It does not establish the selected modifier or an effective value.

### Performance and provider continuity

**DERIVED.** Nearest-rank results use 10,000,000 Stopwatch ticks/s. The required steady active subset excludes the first active acquisition and unsampled or inactive rows. It retains the first successful acquisition. Rank 134 of 141 includes 136 successful reads and five prerequisite-unavailable rows. The success-only subset is rank 130 of 136. Times are milliseconds. Allocations are managed bytes.

| Subset and window | Median | p95 | Maximum | Bytes median / p95 / max |
| --- | ---: | ---: | ---: | ---: |
| All steady, Stage A | 0.0642 | 0.1834 | 13.4040 | 336 / 376 / 128,648 |
| All steady, Stage B | 0.0411 | 0.1003 | 15.2105 | 168 / 168 / 88,928 |
| All steady, incremental | 0.1094 | 0.2825 | 28.6145 | 504 / 544 / 217,576 |
| All steady, fully attributed | 0.1213 | 0.3205 | 28.6145 | 544 / 544 / 217,576 |
| Successful, Stage A | 0.0695 | 0.1989 | 13.4040 | 356 / 376 / 128,648 |
| Successful, Stage B | 0.0413 | 0.1172 | 15.2105 | 168 / 168 / 88,928 |
| Successful, fully attributed | 0.1217 | 0.3560 | 28.6145 | 544 / 544 / 217,576 |

Twelve steady rows exceeded 0.25 ms fully attributed. A sensitivity check excluding the first successful row still yields 0.3015 ms at rank 133 of 140. The five steady unavailable rows did no Stage B work and had fully attributed median 0.0226 ms and p95/max 0.0232 ms. No other category had empty, rejected or eligibility-only attempted batches. Of 141 steady rows, 71 shared the co-due Defense owner read, including 68 successful rows. The recorded fully attributed ticks and bytes matched incremental plus shared values throughout. Actual active cadence was 1.9074 Hz with median interval 516.8478 ms and six cumulative skipped intervals. Spell diagnostic publication totaled 5,079 ticks (0.5079 ms), zero bytes, across 253 ordinary work records. Spell rings reported zero overwrites. CSV export and general clock gating are outside these timing windows.

**OBSERVED, deferred to Phase 7.** First active acquisition was owner-unavailable at 13.2342 ms fully attributed and 71,128 B. The first successful acquisition took 28.6145 ms and 217,576 B fully attributed, including Stage B 15.2105 ms and 88,928 B. First HUD paint measured 1,357.7599 ms and 104,656 B. Cause remains **UNKNOWN**.

**OBSERVED.** The clock had 282 available rows and its last available game time was 50.288834 seconds. Defense had 68 valid Armor and Dodge rows. The catalog visited at most 16 entries, recorded 2,052 Crabling observations and zero FleshCrab observations, and cleared inactive rows. The HUD was visible in upgrade and gameplay views. **DERIVED.** Later paint p95 was 0.4148 ms (rank 4,084 of 4,298), median 0.21285 ms and maximum 5.4650 ms, with 811 over 0.25 ms and zero managed allocation in all later paint rows. The catalog's active p95 after first active was 0.4621 ms (141 rows), clock available sampling p95 was 0.0928 ms (281 rows after first available), and Defense valid acquisition p95 was 0.2573 ms (67 rows after first valid). These are simultaneous measurements with diagnostics enabled. They do not isolate the cause of the paint or catalog regression.

### Evidence and rollback

**VERIFIED locally.** Eight CSVs yielded 6,674 rows including anchors and summaries. Loader checks found one plugin load, one chainloader completion, a 176-reference preload, the known Configure and serialization-layout diagnostics and one match to the monitored fault/exception patterns. The raw loader log was removed by scoped rollback after sanitized counting. The unchanged game-owned Unity log for the same session independently showed a `NullReferenceException` in the native game's `PlayerSpell.IsOwnedByLocalPlayer` / Shotgun projectile-despawn stack. Equivalence with the counted loader line and the cause remain unconfirmed. Stage A and B emitted no fault states.

After verifying closed processes, rollback removed all 230 approved files, five markers, three positively identified runtime files and seven empty directories. The known config rewrite matched its verified fingerprint. Both game hashes, all nine original root entries, 176 interop DLLs, the generation marker, both companion databases, persistent DLL/PDB and all 111 pre-existing evidence files matched. Rollback summary SHA-256 is `991f7cab4074b0208761a5519e7682ccb745045db7835a88499a708ee930f549`.
## SI-AR-023 management acceptance

**ACCEPTED WITH PERFORMANCE GATE OPEN, 91/100.** Management accepts the generalized stored-stat implementation, offline primitive calculation and observed Shotgun runtime functionality. It independently verified the runtime ZIP and CRC integrity, all 13 manifest entries, eight CSVs with 6,674 data rows, preservation entries and internal JSON hash cross-references. The 142 active acquisitions included 136 successful batches and six owner-unavailable rows. Management reproduced the 136 roster joins, 1,088 ordinary scalar rows, eight first-batch anchors, stable values and modes through levels 1–4, all 136 missing-identifier masks, all 32 post-run clears and the 1.9074 Hz cadence. Zero Stage A or B fault states were emitted.

Performance acceptance failed. Fully attributed p95 was 0.3205 ms (rank 134 of 141), with 12 exceedances. Successful-read fully attributed p95 was 0.3560 ms, successful Stage B-only p95 was 0.1172 ms and incremental total p95 was 0.2825 ms. Excluding the first successful acquisition yielded 0.3015 ms. HUD paint p95 was 0.4148 ms (rank 4,084 of 4,298), catalog p95 was 0.4621 ms, clock p95 was 0.0928 ms and Defense p95 was 0.2573 ms. The observed multi-provider regression does not establish causation. The 0.25 ms target remains in force. First successful acquisition of 28.6145 ms and first paint of 1,357.7599 ms remain deferred Phase 7 evidence.

The locally reported native `NullReferenceException` in `PlayerSpell.IsOwnedByLocalPlayer` during Shotgun projectile despawn remains unresolved. The two private screenshots and raw game logs were outside independent inspection. Physical rollback remains locally verified. Runtime compatibility beyond the observed Shotgun, multi-spell rotation, effective-stat acquisition and the performance gate remain open. Preserve the historical REVIEW package and external artifacts.
