# Development roadmap

The [canonical charter](PROJECT_CHARTER.md) governs the provisional phases.

| Phase | Scope |
| --- | --- |
| 0 | Technical discovery, evidence mapping, and feasibility. SI-R001 was accepted at 96/100. SI-T002 was accepted at 94/100. |
| 1 | Core architecture, build pipeline, integration layer, and validation strategy. |
| 2 | Compact HUD and Mission Intelligence. |
| 3 | Enemy and Defense Intelligence. |
| 4 | Spell and Element Intelligence. |
| 5 | Read-only Upgrade Preview. |
| 6 | Combat Analytics. |
| 7 | Optimization, compatibility, usability, and release preparation. |

The [SI-T002 report](reports/SI-TR-002.md) establishes the local build and matches static mission-clock metadata. Schedule semantics and runtime validation remain outstanding. Later implementation depends on verified evidence and the applicable task approvals.

SI-T003 was accepted at 97/100. A loader-only bootstrap in an isolated profile is the proposed next gate. Owner approval precedes profile changes and any solo launch.

SI-T004 was accepted at 95/100 for menu-level loader and interop validation. Unity libraries are cached and verified. One loader-only menu launch and rollback were verified. A separately approved clock probe requires net6.0 targeting references.

The SI-T005 probe builds for net6.0 and passed offline tests. The reviewed probe completed two solo missions in one controlled repeat. SI-AR-005 accepted the provider at 96/100 for the tested solo scope. Continuous in-run absolute accuracy remains partial.

SI-T006 implements the first elapsed-time HUD. The original controlled launch exposed an incompatible IMGUI draw path. The label-only R01 correction rendered in both controlled solo missions. SI-AR-006 accepted the R01 scope at 96/100 for build 27031902 at 1920×1080.

SI-T007 offline discovery was accepted at 96/100. Its [objective timing findings](research/OBJECTIVE_TIMING.md) distinguish a statically mapped active timer from future objective onset, which remains D. UNKNOWN. The active timer and future-onset research remain deferred backlog items.

SI-AR-008 accepted [offline enemy discovery](reports/SI-TR-008.md) at 97/100. It identified materialized health and separate contact, projectile and mitigation stages. A bounded solo health and contact read would require separate approval.

[SI-T009](reports/SI-TR-009.md) adds the opt-in, bounded enemy snapshot probe. One controlled solo run observed Crabling acquisition, health changes and snapshot invalidation while the clock HUD remained functional. Rollback verified the original game and interop files. SI-AR-009 accepted the scoped runtime validation at 95/100.

[SI-T010](reports/SI-TR-010.md) maps the ordinary contact-to-player damage path and distinguishes isolated armor-only EHP from conditional per-hit mitigation. SI-AR-010 accepted the offline discovery at 97/100. A player defense probe awaits separate approval.

[SI-T011](reports/SI-TR-011.md) implements the bounded owner snapshot and opt-in defense diagnostics. One controlled solo session observed both defense stages alongside the clock and enemy probes. Rollback was verified. SI-AR-011 accepted this scope at 95/100.

[SI-T012](reports/SI-TR-012.md) measured four natural HUD paints in one controlled solo run. The first Label interval contained most of the observed first-paint delay. SI-AR-012 accepted that scoped result at 96/100. The cause remains unresolved and the test has been rolled back.

[SI-T013](reports/SI-TR-013.md) was accepted at 96/100 for offline feasibility. A narrow WPR capture could correlate CLR activity and thread scheduling around the first label. Collection requires explicit system-wide tracing authorization.

[SI-T014](reports/SI-TR-014.md) stopped at the mandatory capture deadline gate and verified rollback. [SI-AR-014](tasks/SI-T014.md#si-ar-014-management-closure) closes the task as BLOCKED / DEFERRED TO PHASE 7. The startup delay's root cause remains UNKNOWN. Any future experiment requires separate authorization.

[SI-T015](reports/SI-TR-015.md) accepted the positive-HP enemy selection in one controlled solo session. [SI-AR-016](reports/SI-TR-016.md#si-ar-016-management-acceptance) accepted the combined HUD and instrumented solo validation at 96/100. Phase 3 remains open. The owner revised Enemy Intelligence to a type-based maximum-HP catalog. Implementation requires separate authorization. Startup attribution stays deferred to Phase 7.

[SI-T017](reports/SI-TR-017.md) reached the multi-archetype evidence gate. The current catalog design stays pending while a second type's concrete prefab and health receiver remain unverified. Accepted target acquisition and the combined HUD remain in place.

[SI-T017-R01](reports/SI-TR-017-R01.md) was accepted at 94/100 for guarded diagnostic discovery. FleshCrab is eligible for scoped catalog implementation through the exact-class path. Combined acquisition missed its target and production runtime acceptance remains pending.

[SI-AR-017-R02](reports/SI-TR-017-R02.md#si-ar-017-r02-management-acceptance) accepted the bounded two-type catalog and single-session functional performance at 95/100. Catalog continuity remains provisional. Phase 3 stays open and HUD integration remains a separate task.

[SI-T018](reports/SI-TR-018.md) is at REVIEW for the offline catalog-first HUD implementation. Crabling and FleshCrab have fixed display positions and visible freshness. Catalog coverage, readability and performance await a separately authorized solo validation. Phase 3 remains open.

[SI-AR-018](reports/SI-TR-018.md#si-ar-018-management-acceptance) accepted the two-archetype catalog-first HUD and single-session runtime scope at 95/100. Both performance targets passed. Phase 3 remains open.

[SI-T019](reports/SI-TR-019.md) is at offline REVIEW. The existing 16-slot scan can observe the two additional candidates with diagnostics enabled. Runtime evidence and any production expansion require separate review.

## Phase 3 closure

**ACCEPTED WITH DEFERRED SCOPE**, 2026-12-04. [SI-AR-019-R01](reports/SI-TR-019.md#si-ar-019-r01-management-acceptance) accepted bounded archetype diagnostics at 96/100. Production enemy coverage is Crabling and FleshCrab.

- Enemy expansion remains open, including Tripod and Snipjaw receiver compatibility and overhead, other archetypes and families, exceptional health semantics, bosses and additional attack-damage paths.
- Objective timing remains limited to the mapped active countdown path. Future objective onset remains UNKNOWN.
- Startup optimization and attribution remain deferred to Phase 7.
- Multiplayer, alternate resolutions and marker-free runtime operation remain unverified. [SI-AR-021](reports/SI-TR-021.md#si-ar-021-management-acceptance) adds visual evidence of simultaneous Crabling and FleshCrab rendering during one paused solo mission. The defense HUD overlap with the native Resume button is deferred.

## Phase 4 discovery

[Development protocol v2.0](DEVELOPMENT_PROTOCOL.md) consolidates compatible functional and validation work. [SI-T024-R03](reports/SI-TR-024-R03.md) prioritizes observed native spell-panel values and owned-infusion identity. Automatic effective-stat acquisition remains gated.

[SI-T020](reports/SI-TR-020.md) was accepted at 97/100 for offline discovery. The build-matched spell dossier separates equipped ownership, active instances, dynamic stat calculations and cast payloads. [SI-AR-021](reports/SI-TR-021.md#si-ar-021-management-acceptance) accepted the Spell Foundation implementation and observed Stage A runtime at 95/100. Its initial session left successful Stage B reads and performance with the full workload open.

[SI-T025](reports/SI-TR-025.md) is at REVIEW with a functional stored-stat and owned-infusion HUD, and build-matched serialized configuration for 20 element variants. Historical Shotgun Stage B acceptance and performance measurements are recorded in [SI-AR-023-R01](reports/SI-TR-023-R01.md#si-ar-023-r01-management-acceptance). SI-T025 layout, compatibility and performance require separate runtime validation. Automatic effective stats remain blocked on a safe, fresh, attributable native source. Actual cast-element attribution, combat outcomes and upgrade simulation remain open.

## Current position

Status by charter item on 2026-12-26. SI-T026 to SI-T045 are recorded in [the handoff](HANDOFF.md). **Accepted** means confirmed in game within its stated scope, up to SI-T045 v0.33.0.0. **Candidate** means built and tested offline only ([SI-T046-R02](reports/SI-TR-046-R02.md), [SI-T047](reports/SI-TR-047.md), [SI-T048](reports/SI-TR-048.md), all at REVIEW). **Needs research** means a game source is not yet established ([proposal](research/DISCOVERY_SESSION_PROPOSAL.md)). The roadmap is not complete.

| Charter item | Status | Scope or reason |
| --- | --- | --- |
| M01 Mission time, lifecycle clearing | Accepted | Solo only. |
| M01 Next objective, sequence, boss and wave timing | Needs research | Only the active countdown path is mapped. |
| M01 Multiplayer timing | Not started | Outside the solo scope. |
| M02 Max HP and source contact by type | Accepted | Crabling, FleshCrab, Tripod. Snipjaw lacks a runtime witness. |
| M02 Other types, elites, bosses, other attacks, scaling, resistances, debuffs | Needs research | No verified receiver or source. |
| M03 Armor reduction, EHP, contact estimate | Accepted | Ordinary contact only. |
| M03 Hits-to-death | Candidate | SI-T048, same assumptions. |
| M03 Damage prevented, shields, healing, regeneration, Dodge effects | Needs research | No passive event source is mapped. |
| M04 Stored base stats, modes, roster | Accepted | |
| M04 Observed DPS | Candidate | Derived from the recorded-damage counter. |
| M04 Effective stats, projectile count, caps, theoretical DPS | Needs research | No fresh, attributable native source. |
| M05 Owned infusion and configured values | Accepted | Configuration, not hit outcomes. |
| M05 Stacking, application, resistances, realized contribution | Needs research | Not established. |
| M06 Armor, Max HP, nominal spell gains, elemental identity | Accepted | Conditional; several categories lack a runtime witness. |
| M06 Exact effective results, caps, DPS change | Needs research | Depends on effective stats. |
| M07 Recorded damage share | Accepted | Approximate. |
| M07 Rates, run history, peak, HP lost | Candidate | SI-T047 and SI-T048. |
| M07 Elemental, prevented and overkill damage | Needs research | No attribution source. |
| UI compact HUD, detail views, upgrade previews | Accepted | |
| UI position, scale, visibility, keys, Right layout | Candidate | Needs visual sign-off. |
| Phase 7 performance | Open | Last passed at SI-T045. Nothing later has been measured. |
| Pause handling, information density, mathematical breakdowns | Open | Pause and rate behavior is untested in game. Section toggles are a candidate. Breakdowns cover only the armor-only estimate. |
| Phase 7 compatibility, install and removal, release | Open | Needs the owner's session and decision. Startup cost is deferred. |

SI-T049 (REVIEW, offline) moves the upgrade preview onto the cards and restyles the HUD. See [SI-TR-049](reports/SI-TR-049.md).

SI-T050 (REVIEW, offline) adds the [release tool and guide](RELEASE_GUIDE.md) and maps the owner's handover roadmap item by item. See [SI-TR-050](reports/SI-TR-050.md).

SI-T051 (REVIEW, offline): 0.37.1.0 fixes the game style not loading in the 0.37.0 session and the zero-base card value. [Report](reports/SI-TR-051.md).

SI-T052 (REVIEW, offline): 0.37.3.0 fixes panel padding and text sizes seen in the 0.37.1 session and adds card detail. [Report](reports/SI-TR-052.md).

SI-T053 (REVIEW, offline): 0.38.0.0 rewrites the left panel text for readability. [Report](reports/SI-TR-053.md).

SI-T054 (REVIEW, offline): 0.39.2.0 puts the game's stats frame on the left panels. [Report](reports/SI-TR-054.md).
