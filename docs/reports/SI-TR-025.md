# SI-TR-025 | Functional Spell & Element Intelligence

**REVIEW** · 2026-12-05 · Phase 4 · Steam build 27031902

The review delivers a functional spell and owned-infusion HUD, a build-matched quantitative configuration for 20 element variants, and a narrowed next evidence gate for automatic effective statistics. Live effective-stat acquisition remains **BLOCKED**. SI-T025 runtime compatibility, rendered layout and performance are pending the separately authorized solo validation.

## Baseline and isolation

**VERIFIED.** The accepted SI-T024-R03 commit is `d5e50fa0311aad0a363f100bb157e39a0df34075`. Its runtime sources match accepted SI-T023 commit `220825f773292994eda18015b7abb57f8624e0bc`. SI-T025 is uncommitted in the isolated `codex/si-t025` worktree. The main worktree retains pending R02 source and evidence. All 44 R02 source/project files and four R02-specific documents match the preserved R02 review ZIP with SHA-256 `8467aede3d7e378f33297c2e3c5d5d1398b45dc7cb595f090a683c39075639f7`. The shared decision register in the original worktree also retains its existing R02 changes.

The pinned native analysis rechecked Steam app 2904000 build 27031902, `GameAssembly.dll` SHA-256 `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` and `global-metadata.dat` SHA-256 `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642`. The [asset dossier](../research/ELEMENT_CONFIGURATION.md) records the separate serialized-asset fingerprints.

## Workstream A | Spell and owned-infusion HUD

**VERIFIED offline.** The owned roster and selected stored-stat path run at the existing nominal 2 Hz with limits of eight roster slots and 32 selected spell-stat entries in each acquisition. The existing native adapter, exact class guard, scalar rejection, consistency checks and numeric rotation are intact. The marker configuration gates diagnostic export. Both Stage A and Stage B now run as functional acquisition without diagnostic markers. The roomier layout places eight bounded spell rows at most in a separate column. Each row displays the owned spell, level and infusion. Phantom Blades (Shotgun ID 5) and Chthonic Charge (Mine ID 11) use their corroborated game names. Other spells use the accepted English enum labels until a native display-name mapping exists.

The first roster entry anchors a stable detail row while acquisition continues rotating. The detail labels Damage, Rate and Size as **Stored base**. The first spell's valid batch supplies these values, including an observed zero. Missing, ambiguous or invalid values display `--`. A failed selected batch, whole-roster fault, ownership, run, scene, membership or focused level/infusion changes invalidate retained values. Paint expires roster data after 1.5 s and stored data after 5 s since the focused sample. The limits are managed constants on the monotonic stopwatch and allow the first slot to be refreshed during an ordinary eight-spell rotation. Long scheduling gaps can cause temporary unavailability. The configuration footer can remain independently available when the roster is fresh and stored stats are unavailable.

Repaint uses cached text and GUIContent and calls no gameplay acquisition path. Source-level layout checks place the left detail panel bottom at y=308 for a 1920×1080 inset-free safe area, above the previously observed Resume button near y=318. Narrow safe areas prioritize Mission, Enemy and Defense. Actual pause-menu overlap, readability, scaling and small-screen behavior in-game remain **UNKNOWN**. Sources such as the upgrade menu can place UI over different parts of the screen.

## Workstream B | Quantitative element configuration

**VERIFIED offline.** The serialized ResourceManager mapping, resolved MonoScript and Float32 records cover all 20 non-None variants on the pinned build. The archive contains the reproducible extractor, complete raw field JSON and a [walkthrough of principal native consumers](../research/ELEMENT_CONFIGURATION.md). Core examples are Fire burn factor 0.33, count 3, interval 0.5 s; Lightning factor 0.5 and two configured ricochets; Acid duration 3 s and resistance coefficient 0.5; Ice chill duration 4 s and factor 0.001; and Dark corruption factor 1.5. Double and unlike combinations have their own records. The native Fire handler also confirms a merged count cap of 20 and a max-magnitude rule. No synthetic event was generated to infer effect outcomes.

The pure managed element presentation uses one compact configured property for the focused owned infusion, with exact build provenance. It cannot establish the cast element, effective spell stat, per-target effect or realized damage. Those quantities require distinct sources.

## Workstream C | Automatic effective statistics

The [source decision and exact binding observations](../research/AUTOMATIC_EFFECTIVE_STAT_SOURCES.md) distinguish naturally materialized panel caches from the request/record methods that produce them. Passive inspection of a current native panel record is the best remaining route for point-in-time observations if safe publication, ownership, receiver and freshness can be demonstrated. Shotgun payload creation is downstream and supplies no verified passive owner-to-payload path. Primitive modifiers still require safe exact collection invocation, return conversion and bounded coherent input acquisition. R02 descriptor evidence cannot close those gates. No live path, runtime hook, modifier evaluation, manual transcription or replay functionality was added.

## Verification, build and proposed inventory

| Check | Result |
| --- | --- |
| Offline .NET tests | 9 suites passed, including all 8 accepted suites and the new spell HUD suite. Stable managed formatting allocated 0 bytes over the test's 4,096 repeat projections. This test does not measure native GUI allocations. |
| Accepted Python tests | 5 passed. The actual pinned assets yielded byte-identical extracted JSON on two reads. |
| Deterministic build | SDK 10.0.400, Release net6.0, local-only feed, certificate generation disabled, and each distinct artifact root mapped to `/_/build`. Both builds completed with zero warnings and errors. 176 interop binaries and 3 loader reference fingerprints passed before build. |
| Source correspondence | 32 portable PDB source checksums matched in both roots. The review includes 43 C# source/project files and the relevant offline Python tool/tests. |
| External members | Identical native/game/Unity/interop/loader MemberRef signatures to the accepted SI-T023 DLL. New external managed references are framework-only. The archived evidence lists the exact signatures and comparison method. |
| Deployment proposal | 230 relative paths inherited from the approved SI-T023 inventory. The plugin identity is the only changed record. This is an inventory for a later approved temporary deployment. |
| Assembly | `SpellIntelligence.Probe.dll`, 0.15.0.0, 215,040 bytes. |
| DLL SHA-256 | `e65c82bbbe7d19ab09d50df7b307caaac673efc3ccd0dbbabbadca1ebac94389` |
| PDB SHA-256 | `12989b7922a9b8fac548170a2f18b7695994f580bffc5f2161df70b61dad7b87` |

Persistent build directories relative to `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T025` are `build-a/output/bin/SpellIntelligence.Probe/release` and `build-b/output/bin/SpellIntelligence.Probe/release`. Both contain the verified pair. No package download, deployment or game launch occurred.

The runtime budgets are unchanged. For reference, **OBSERVED** SI-T023-R01 passed at 0.0870 ms fully attributed spell-provider p95 and 0.2075 ms paint p95. The original **OBSERVED** SI-T023 measurements of 0.3205 ms and 0.4148 ms remain historical failures with cause **UNKNOWN**. SI-T025 activates the existing Stage B acquisition for normal use and adds managed projection and GUI draws. Its acquisition and repaint budgets have not yet been measured in the game. The startup profiler remains disabled in the proposed session and first-use attribution remains deferred to Phase 7.

## One proposed controlled runtime validation

Request temporary deployment authorization for the exact reviewed DLL and a fresh rollback journal, followed by separate authorization for one normal owner-operated solo Steam launch. Verify the build, reviewed inventory, external export directories, existing evidence, closed-process preconditions and rollback readiness. Keep patchers empty, interop regeneration disabled and the R02, startup and hidden-HUD markers absent. Proposed telemetry uses the existing roster, detailed stored-stat, HUD, enemy catalog and defense markers. Report the session as instrumented.

1. Start as Campanelli with Phantom Blades when normally available. Let spell levels, infusions and roster changes occur through ordinary gameplay. Capture representative gameplay, native pause and upgrade screens where naturally encountered and an ordinary exit. Preserve screenshots without display aliases.
2. Match visible roster names/levels and observed owned-infusion labels to nearby roster records. Require repeated coherent successful Stage B batches and verify visible stored numbers against the stored diagnostic CSV for the focused spell. Native panel values have separate semantics. If an infusion occurs, verify the matching configuration footer, including a mixed variant if naturally acquired. Record unavailable states, rotation among multiple spells, pause overlap, small-area behavior and lifecycle clearing as observed or unverified. Preserve independent Mission Time, Enemy and Defense behavior.
3. Use nearest rank for the 0.25 ms steady fully attributed acquisition gate from `charged_total_ticks`, excluding first sampled active acquisition and inactive/non-sampled rows and including emitted active rejection and fault rows. Report Stage A, Stage B, separate presentation timing, shared-owner attribution, diagnostic publication, first use, cadence, allocations, and successful-read subsets. Preserve the paint target of 0.25 ms p95 and zero steady managed allocation target, excluding first paint from steady statistics. Report unexpected loader and provider faults without attributing native exceptions from recurrence alone. Hash retained exports and complete scoped rollback after graceful exit.
4. Automated effective statistics, marker-free runtime operation, and actual cast-element or damage validation remain separate gates. Do not force gameplay events or repeat the launch for naturally unobserved conditions.
