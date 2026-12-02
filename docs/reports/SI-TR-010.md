# SI-TR-010 | Player Defense, Damage Mitigation & Effective HP Discovery

2026-12-03 · Steam build 27031902 · Phase 3 · **REVIEW**

## SI-AR-009 closure

VERIFIED in local Git. The SI-T009 acceptance commit is `bcf48d49435e5353e2246a5fe38d2633c86970f7`, with parent `096befd50c8789440859ec93b2be975553152aee`. SI-AR-009 accepted the scoped runtime evidence at 95/100. SI-CR-009 remains 96/100 for source review. The accepted code, historical report and external evidence are preserved. [SI-AR-009](SI-TR-009.md#si-ar-009-scoped-acceptance)

All five SI-AR-009 CSV and JSON hashes were checked again against SI-TR-009. The independent review analyzed 690 enemy samples, 1,377 clock samples and 15,995 paint records. A read-only rerun reproduced the figures below. The sample totals exclude startup anchors and teardown. [Evidence hashes](SI-TR-009.md#evidence-and-rollback)

| SI-AR-009 finding | Evidence on build 27031902 |
| --- | --- |
| Availability and identity | OBSERVED 435 available and 255 unavailable enemy samples. DERIVED 71 observed lifecycles and 56 distinct compound identities, excluding the observed lifecycle counter from the identity key. All 255 unavailable rows had empty identity and scalar fields. |
| Scalars | OBSERVED all 435 available rows retained configured base HP 154, effective maximum HP 462, configured contact 135 and cached source contact 405. DERIVED 212 available rows had zero current HP and 33 observed lifecycles began at zero. |
| Visit cap and acquisition | DERIVED maximum 32 visits, no cap violation. Active acquisition p95 0.1560 ms excluding first active acquisition. OBSERVED first active acquisition 19.4967 ms. |
| HUD paint and retention | OBSERVED first paint 182.7136 ms. DERIVED subsequent maximum 1.1145 ms. Enemy, clock and paint streams reported zero overwrites. |

An observed identity gap or zero HP does not establish physical despawn or pool reuse. Deferred engineering items remain open. Separate valid zero-HP observations from actionable threat selection, investigate startup acquisition and paint costs, investigate the unsupported `Configure` exposure warning, and preserve the unresolved Unity serialization-layout diagnostic. SI-T010 makes no implementation changes for these items.

## Pinned provenance and work performed

VERIFIED from the installed manifest and file fingerprints. Steam app 2904000 is build 27031902, Unity 6000.0.74f1, Windows AMD64 IL2CPP. GameAssembly SHA-256 is `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19`. Global metadata SHA-256 is `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642`. The metadata uses the established v31.1 analysis layout. The preserved Cpp2IL executable hash is `663fb432433b4371fd1ee0ebc321a8fff2a9aac5ac4230c843f9e03ddee4e04c` and the Capstone DLL hash is `f03321188a1615d044314b1183dcd9a7ffda09286c31c369d109165d4892dcbb`. Local generated Runtime.dll matches `8bcba96916c5ed517bc9a00fdef44ad24be35bad002660b346c0d8ae619af5e5`. All 176 generated interop assemblies and the existing marker matched the prior inventory. Native disassembly and generated PE IL inspection were read-only. [Prior provenance](SI-TR-008.md#build-and-analysis-provenance)

## Results

The representative owner path links the active run's injected manager, locally owned persistent identity, current actor, linked health receiver and concrete stats source. Synchronized maximum/current HP are preferable to reconstructing HP from the stat list. The effective Armor accessor performs lookup and modifier calculation, with per-call allocations identified. The exact live linkage, initialization gates and performance of a future snapshot remain UNKNOWN.

Ordinary contact passes through cooldown, HP, spawn and active-object admission, then player invulnerability, effective Armor, payload-specific handling and dodge. Admitted damage is shaped by target multiplier providers, resistance, a lower floor, the defensive upgrade and any payload override. The selected effective amount is distinct from displayed damage and authoritative HP delta after zero clamping. Ordinary contact, friendly fire and special payload paths have separate predicates.

The isolated armor calculation is statically VERIFIED. Armor-only reduction and armor-only EHP are DERIVED on a finite nonnegative input domain. Complete incoming damage and hit counts are conditional on explicit hit-specific inputs. No defense statistics were observed in live gameplay during this task. [Object map, damage stages, formulas and bindings](../research/DEFENSE_INTELLIGENCE.md)

## Acceptance criteria

| Criterion | REVIEW result |
| --- | --- |
| AC-01 | Satisfied. Prior accepted commit and expected parent verified. SI-AR-009 evidence and deferred items recorded. |
| AC-02 | Satisfied. Installed fingerprints, metadata, Capstone identity and preserved interop inventory verified. |
| AC-03 | Satisfied for static discovery. Owner, actor, stats, health and lifecycle mapped. Live linkage and revival timing remain unverified. |
| AC-04 | Satisfied for ordinary contact. Payload, damage stages, result and owner application traced. Other attack families remain out of scope. |
| AC-05 | Satisfied. Effective stat, interface slot, Single constants, arithmetic and practical input domain documented. |
| AC-06 | Satisfied. Immunity, avoidance, corruption, friendly-fire, modifier, floor, override and depletion boundaries documented with unresolved branches. |
| AC-07 | Satisfied. Isolated EHP and conditional scenario outputs classified. A whole-pipeline EHP value and guaranteed hit count remain unsupported. |
| AC-08 | Satisfied as evaluation. Candidate reads have body-level evidence and constraints. Unresolved PlayerStatus generic closure and allocation-prone shortcuts are deferred or excluded. |
| AC-09 | Satisfied. Accepted runtime sources preserved. Work was offline with no game launch, deployment, download, rebuild or interop regeneration. |
| AC-10 | Satisfied. Reproduction and a separately authorized owner-only proposal are documented. |

SI-T010 is **REVIEW** and uncommitted. The next checkpoint is independent management review. The proposed follow-up starts with a bounded low-frequency owner snapshot of HP and flags, then conditionally adds verified effective values. [Reproduction and runtime proposal](../research/DEFENSE_INTELLIGENCE.md#reproduce-and-propose-the-next-gate)

## SI-AR-010 scoped acceptance

On 2026-12-03 the Project Owner accepted SI-T010 at **97/100** for offline defense discovery on Steam build 27031902. The original REVIEW handoff above is preserved. Acceptance covers the documented ordinary contact damage path, candidate owner defense reads and isolated armor-only calculations with their stated limits. Live player linkage, defensive values and hit-specific outcomes remain unverified in gameplay.
