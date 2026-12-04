# SI-TR-022 | Effective Spell Statistics — Guarded Discovery and Probe

**REVIEW**, 2026-12-04. Mine stored-stat scope is ready for source review. Effective-stat acquisition is blocked by the native call chain and missing verified primitive inputs.

## Baseline and evidence

**VERIFIED.** Accepted SI-T021 commit `e19257300a4160d972320d22db4447bb533fa217`, parent `e0188e1a41c1c006ada2f342f88b38ac8cc450d3`. Steam app 2904000 is build 27031902. Approved local analysis verified GameAssembly SHA-256 `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` and metadata SHA-256 `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642`. Inherited SI-T021 runtime results validate one Mine roster under the tested solo conditions. Successful stored-stat acquisition remains unverified across all representatives.

## Implementation scope

Stage B now rotates over equipped Arrow 14, EnergyZone 2 and Mine 11 in a fixed order. It performs one existing guarded lookup per acquisition with at most 32 indexed reads. A Mine row can publish stored Damage, FireRate, Size, CriticalChance and CriticalDamage, each with its actual stored calculation mode and explicit availability. The [method-level dossier](../research/SPELL_EFFECTIVE_STATS.md) records applicability from build-matched native consumers, default construction modes and exclusions. Observing a supported stat in a native consumer does not establish the presence or actual value of that owned field.

The implementation keeps the existing eight-slot roster, nominal 2 Hz cadence, startup markers and SI-T021 external export location. Ownership, count and pointer rechecks, optional B fault latch, run boundary handling, publication shape and separate stage timing are reused. Stage A's implementation, other providers and HUD drawing paths are unchanged. The compiled metadata comparison found 91 external member groups on each side, no new or removed groups, identical assembly references and no new native imports.

## Effective-stat decision

**VERIFIED.** The two-argument reducer uses spell-local and character stat sources and the first override in spell-before-character order. Ordinary composition dispatches virtual modifier getters and uses the selected stat's default or stored mode. In the both-present branch the spell stat supplies base and mode. Native inspection identified lazy writes of object references in low-health and standing-still modifiers. The three-argument overload has distinct modifier and missing-value behavior. See the dossier for exact branch and token evidence.

**UNKNOWN.** A complete, bounded and coherent primitive snapshot of all winning and ordinary modifiers and their dynamic inputs has not been established. There is no Stage C marker, native reference read, speculative modifier capture, managed effective-stat API, DPS calculator or element simulation in this patch. Effective values stay unavailable while A and B remain independent of that decision. Stage C tests, timing and runtime fault exercises are inapplicable to this implementation.

**OBSERVED, historical context.** The SI-T021 native pause panel showed Chthonic Charge level 6, Damage 168, Cast Speed 0.84/s and Spell Size 2.58. These observations do not establish Mine's stored values, a fixed expected tuple, final hit damage or live reducer parity. Mine's spawn size includes a final-upgrade multiplier after the reducer. Cast speed presentation and scheduler intervals also have distinct semantics.

## Offline verification and artifacts

**VERIFIED.** The pinned .NET SDK 10.0.400, local Microsoft.NETCore.App.Ref 6.0.36, all 176 preserved interop assemblies and three pinned loader references were checked. Two `net6.0` Release plugin builds from separate persistent trees with `PathMap=<build-root>=/_/build` yielded identical DLL/PDB bytes. Both final plugin builds and the offline test build reported zero warnings and errors. All eight offline suites passed, including fixed-order representative rotation, unsupported-type rejection, Mine applicability and stored-value/mode preservation, exact 32-entry cap, missing/duplicate status and Stage B fault isolation. All 29 portable PDB document hashes matched the compiled source. The Git-compatible patch and complete 39-file source/project snapshot are included. Four files changed. The proposed 230-file deployment inventory changes only the plugin record from SI-T021.

| Artifact | Verified identity |
| --- | --- |
| `SpellIntelligence.Probe.dll` | 0.12.0.0, 199,168 bytes, SHA-256 `4ab206ca945b868e1431bf9bdad0551f1e87c52cde76027f454268c6eb266e54` |
| `SpellIntelligence.Probe.pdb` | SHA-256 `cc7435312ec4a5f4528a36738a88714245d626f1f8fe41706d1b34686e0165ec` |

The verified binaries are under `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T022/build-mapped-a/output/bin/SpellIntelligence.Probe/release`, with the identical comparison pair under `build-mapped-b`. PDB verification rejected the initial output because the SDK output root excluded the nested source tree from compilation. The verified builds place the output beneath a separate subdirectory. The SDK's first run created an untrusted ASP.NET Core development certificate in the current user's personal store. Certificate generation was disabled for the verified builds. The trust store contains no matching development certificate. The baseline binaries and runtime evidence were preserved.

## Proposed future validation

The prior solo run observed Mine as the first roster entry at level 1 and showed Sun Mage with Chthonic Charge in the native UI. This supports a starting-choice candidate. Current availability on the owner's save has yet to be confirmed. Confirm a normal starting option before a launch request. Use one separately authorized solo mission with the existing Stage A and B diagnostic markers and verified export path. If available, choose that starting spell through the normal UI, record name and level before and early in the mission, and capture contemporaneous upgrades, native stat panels and end-of-run clearing. Compare stored fields, mode and applicability over natural changes, keeping native displayed values as independent context. Record unavailable branches as such. Report per-stage and fully attributed timing and managed bytes with the existing 0.25 ms p95 target, first-use values and diagnostic costs separately. Full SI-T022 workload performance is currently **UNKNOWN**. No deployment, launch or subsequent work is part of this checkpoint.

## SI-CR-022 controlled Stage B deployment

Management approved the source and deployment scope at **95/100**. Independent review verified the 48 manifest entries, 29 reported PDB source hashes, 39 reproduced source and project files, the representative rotation and the Mine stat shortlist. Management concurred that Stage C remains unavailable. Independent review did not run the tests or inspect the compiled binaries or native game references.

**VERIFIED locally.** Accepted SI-T021 baseline, reviewed ZIP and inventory, all 39 checked-out source/project files, 29 recorded PDB source correspondences and the preserved 0.12.0.0 DLL/PDB matched the approved identities. With the game and EOS bootstrapper closed and no collisions, 230 inventoried files and five authorized markers were created exclusively. The deployed lengths and hashes matched the inventory. Patchers was empty, unrelated markers were absent and interop regeneration was disabled. Post-deployment checks verified all nine original root entries, both original game fingerprints, 176 interop DLLs, the generation marker and both cache databases.

The historical `SI-T021` spell and `SI-T018` catalog export directories remain writable and outside configured synchronization roots. The fresh rollback journal at `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T022/si-t022-deployment-rollback.json` records 78 pre-existing evidence files by size and SHA-256. All 78 matched after deployment. Journal SHA-256 is `43603490cd1a6688da5380fb5182a90b17beece9113dccc3161084e5d613aa16`. Correlate new exports with the single launch and its fresh file baseline. Copy and hash new files in the separate SI-T022 runtime evidence directory. The rollback journal also records the known configuration rewrite and the scoped temporary paths.

### Environment incident

**VERIFIED locally.** The normal user's personal store contains one ASP.NET development certificate with subject and issuer `CN=localhost` and extension OID `1.3.6.1.4.1.311.84.1.1`. The offline chain check returned `UntrustedRoot`; the matching certificate was absent from the user and machine root stores. Its validity starts at 2026-12-04 11:08:57 UTC and ends at 2027-12-04 11:08:57 UTC. The SI-T022 SDK first-run output reported creation, and both the first-use and ASP.NET-certificate sentinels were created within the same second. **DERIVED.** This strongly attributes the unintended store change to the SI-T022 invocation. No certificate event or creation transcript linked the thumbprint directly to that process. The owner handoff records the machine-specific thumbprint. The audit used read-only store and offline trust checks. Future authorized SDK invocations require `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` in the process environment, as recorded in the repository instructions.

### Starting choice and runtime gate

**OBSERVED from owner confirmation.** Supported spells are available through ordinary starting choices. Ascended wizards can start with a random replacement from the spell pool. Prefer the ordinary Sun Mage innate Chthonic Charge (Mine) choice when shown, or a directly offered supported Arrow or EnergyZone start. Confirm actual starting ownership from the native UI and early roster data. Do not rely on a later random acquisition to validate the intended starting state. The single launch and owner-operated solo mission require separate authorization.

When validated in play, report Stage A, successful Stage B and fully attributed costs separately. Count sampled active rejection and fault rows in the full nearest-rank p95 against 0.25 ms, excluding the first active acquisition. Keep phase-specific evidence and first-use costs. Compare stored values and actual modes with contemporaneous native panels as distinct observations. Keep effective statistics unavailable.

## SI-T022 controlled runtime review

**REVIEW**, 2026-12-04. One authorized owner-operated mission ran with 0.12.0.0 on Steam build 27031902. Stage A observations extend to the single-slot Shotgun roster and one actor/receiver replacement. The Stage B runtime objective remains unverified because the observed starting spell was outside the admitted Stage B set. The last available clock sample was 80.24817 seconds. Final mission results and a synchronized UI timestamp were unavailable.

### Stage A and native UI

**OBSERVED.** 248 sampled active rows included 232 available and 16 owner-unavailable rows. The first five lacked a validated owner. All 232 ordinary roster rows matched the corresponding available work row, contained one Shotgun (type 5) at index zero and reported infusion 0. Levels advanced from 1 to 5. There were zero observed indexed-slot, duplicate or count violations and no emitted spell acquisition faults. This session exercised one slot. Multi-slot acquisition, exceptional list rejection and Orb type zero remain unverified in runtime.

**OBSERVED.** Availability returned under a replacement actor and health receiver after 11 owner-unavailable samples. Player identity, client and concrete stats keys remained the same. Revision advanced from 1 to 2 and the Defense stream reported the same two actor/health linkages. The game event that caused the linkage change is unknown. All 28 post-run ordinary work records cleared scene, owner and roster fields, including the first boundary row without a scheduled sample.

**OBSERVED.** The owner screenshots show Campanelli and the native name Phantom Blades. The level badge shows 2 on the `00:25` upgrade screen, 3 on the `00:26` pause screen and at an upgrade shown at `00:35`, and 4 during gameplay at `00:40`. Nearby captured clock buckets support those levels. **DERIVED.** The matching single-spell roster supports Phantom Blades to Shotgun correspondence in this run. The native `00:26` panel displayed Damage 446, Cast Speed 0.69/s, Spell Size 1.17, Lifetime 0.67 s and Projectiles 3. These are UI observations. The probe did not measure the corresponding stored or effective values. Five originals were hash-preserved privately because they include visible display aliases. The review ZIP carries timing notes and image hashes.

### Stage B and performance

**OBSERVED.** All 232 available-roster acquisitions recorded `NoRepresentative` and the other 16 active samples recorded `PrerequisiteUnavailable`. The stored-stat export has zero data rows. Mine, Arrow and EnergyZone stored reads, observed calculation modes, successful-read costs, and live rotation among representatives remain **UNKNOWN**. Stage A continued through Stage B ineligibility.

**DERIVED.** Steady active timing is calculated from 247 ordinary sampled rows at 10,000,000 ticks/s, excluding the first active row and including the remaining 15 active owner rejections. Nearest-rank p95 uses rank 235. The first successful roster sample remains in this subset and is the sole fully attributed sample above 0.25 ms.

| Window | Median ms | p95 ms | Max ms | Managed bytes median / p95 / max |
| --- | ---: | ---: | ---: | ---: |
| Stage A | 0.0248 | 0.0604 | 2.5511 | 336 / 376 / 76,872 |
| Stage B eligibility | 0.0004 | 0.0010 | 1.9600 | 0 / 0 / 9,880 |
| Incremental total | 0.0253 | 0.0611 | 4.5111 | 336 / 376 / 86,752 |
| Fully attributed total | 0.0348 | 0.0708 | 6.0129 | 376 / 376 / 120,048 |

The measured workload passed the 0.25 ms provisional target. Full Stage B performance remains unmeasured. Of the 247 rows, 124 included co-due owner attribution. Active cadence was 1.9399 Hz, with a median interval of 516.6697 ms and one reported skipped interval. No spell ring overwrites were recorded. Diagnostic publication and general clock gating remain outside the measured spell window.

**OBSERVED, deferred to Phase 7.** The first active owner-unavailable sample took 4.5091 ms and 70,840 B. The first valid roster sample took 6.0129 ms fully attributed and 120,048 B. The first paint took 183.2505 ms and 97,472 B. Root cause remains **UNKNOWN**.

### Existing providers and rollback

**OBSERVED.** Clock recorded 496 available samples and Defense produced 117 ordinary rows with valid Armor and Dodge. The catalog recorded Crabling and FleshCrab, reached at most 16 supplemental visits and was cleared across inactive rows. Steady paint p95 was 0.2121 ms, rank 7,270 of 7,652, with zero managed bytes on every subsequent paint. Upgrade, pause and gameplay screenshots show continued HUD operation. The pause-menu overlap remains deferred.

**VERIFIED locally.** Loader evidence includes one 0.12.0 load, one chainloader completion, 176 preload references, one Configure warning and one Unity serialization-layout diagnostic. No monitored fault, exception or regeneration/download pattern matched. After closed-process verification the scoped rollback removed the 230 temporary files, five markers, three positively identified runtime artifacts and seven empty directories. The known config rewrite matched its prior fingerprint. All 78 pre-existing evidence files matched, as did the nine original game-root entries, both original game fingerprints, all 176 interop DLLs, generation marker, companion databases and persistent DLL/PDB. Rollback summary SHA-256 is `9617f704d9ab33dcb654036fa19f4d0d9241f0ded2691348b9a901cfb6b9b07c`.
## SI-AR-022 management acceptance

**ACCEPTED, 93/100**, for scoped stored-stat implementation, effective-stat safety discovery and observed Stage A runtime. Management independently verified all 13 runtime archive manifest entries, eight CSVs with 9,853 data rows, preservation hashes and internal JSON cross-references. The five private screenshots were represented by hashes and phase observations. Management verified the recorded hash correspondence. The image contents remain local evidence.

Management confirmed 248 sampled active rows, including 232 available and 16 owner-unavailable, with exact correspondence to the 232 published Shotgun rows. The roster progressed through levels 1–5 with infusion ID 0. Revision 1 published 161 rows, an 11-sample unavailable interval preceded the actor replacement, and revision 2 published 71 rows. All 28 post-run rows cleared. The verified p95 was 0.0604 ms for Stage A, 0.0010 ms for B eligibility, 0.0708 ms fully attributed (rank 235 of 247, 124 shared-owner reads), and 0.2121 ms for paint (rank 7,270 of 7,652). Those later paint rows recorded zero managed bytes. Preserve the first valid fully attributed acquisition of 6.0129 ms and first paint of 183.2505 ms as Phase 7 evidence.

Stage B representative selection remains a repeated validation limitation. SI-T021 observed Mine before it was admitted. SI-T022 admitted Mine and observed Shotgun, outside the allowed set. Both stored-stat exports contained zero data rows. Successful Stage B reads and full workload performance remain unverified. Stage C remains unavailable. The next applicable runtime plan needs a confirmed starting spell whose internal type is in the active Stage B set.

Management acknowledged the read-only certificate identification and the requirement to disable certificate generation for future SDK invocations. The historical REVIEW archive and persistent binaries remain preserved.
