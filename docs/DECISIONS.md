# Decision register

| Record | Status | Basis |
| --- | --- | --- |
| SI-PR-001 v1.1 | Active | [Canonical charter](PROJECT_CHARTER.md). Read-only gameplay and build-specific evidence govern development. |
| SI-T001 | Conditionally accepted by management, 87/100 | Management outcome supplied in [SI-R001](tasks/SI-R001.md). [Original SI-T001 v1.1 task definition](tasks/SI-T001.md) recovered from the original management conversation. Its instructions are historical. |
| SI-TR-001 | Delivered and preserved | [Historical report](reports/SI-TR-001.md). Its REVIEW status records the original handoff. |
| SI-AR-001 | Management review completed | Status supplied in SI-R001. Original audit artifact unavailable in the inspected sources. |
| SI-H001 | Cancelled for the current recovery path | Recorded by SI-R001. |
| SI-R001 | ACCEPTED, 96/100 | Management audit SI-AR-R001 and owner acceptance recorded in the SI-T002 v1.1 authorization. The [recovery report](reports/SI-RR-001.md) retains its original REVIEW handoff. |
| SI-T002 | ACCEPTED, 94/100 | [Static discovery report](reports/SI-TR-002.md). SI-AR-002 and the owner authorization in SI-T003 record acceptance. |
| Installed-build identity | Verified statically | [Local inventory](research/LOCAL_ENVIRONMENT.md) documents build 27031902, Unity 6000.0.74f1 and x64 IL2CPP. |
| Production implementation | Not started | Phase 0. |
| Runtime clock validation | Scoped solo evidence | Two mission endpoints, pause, upgrade and run reset were observed. Broader scenarios require separate authorization. |
| Loader, SDK, interop, and integration | Open | The local build uses x64 IL2CPP. Loader/profile compatibility and the target framework remain open. |
| SI-T003 | ACCEPTED, 97/100 | [Offline technical report](reports/SI-TR-003.md). SI-AR-003 and the owner authorization in SI-T004 record acceptance. The concrete getter is a candidate for a supported interop read. Loader bootstrap requires separate approval. |
| SI-T004 | ACCEPTED, 95/100 | SI-AR-004 and SI-T005 record owner acceptance of the [loader test](reports/SI-TR-004.md). The pinned archive and isolated artifact copy were verified. Unity base libraries were verified and cached. Loader-only menu launch, build-matched bindings and rollback verified. Runtime clock validation remains unstarted. |
| SI-T005 | ACCEPTED, 96/100 scoped | [Probe report](reports/SI-TR-005.md). The signed targeting pack, net6.0 build and offline tests passed. SI-CR-005 scored source review at 93/100 and approved controlled test deployment. The authorized repeat observed two solo missions and completed rollback. SI-AR-005 verified both retained hashes and all 1,570 samples. AC-06 remains partial for continuous in-run absolute accuracy. |
| SI-T006 | ACCEPTED, 96/100 scoped | [HUD report](reports/SI-TR-006.md). SI-AR-006 accepted the tested R01 solo HUD on build 27031902 at 1920×1080. SI-CR-006 scored 94/100 and SI-CR-006-R01 scored 97/100. |
| SI-T007 | ACCEPTED, 96/100 scoped | [SI-AR-007 closure](reports/SI-TR-007.md#5-si-ar-007-scoped-acceptance). The active countdown has a statically viable concrete read chain. Future onset remains D. UNKNOWN. Both items are deferred in the backlog. |
| SI-T008 | ACCEPTED, 97/100 scoped | [SI-AR-008 closure](reports/SI-TR-008.md#si-ar-008-scoped-acceptance). Acceptance covers offline discovery of enemy health, attack paths and scaling. Runtime validation requires separate approval. |
| SI-T009 | ACCEPTED, 95/100 scoped | [SI-AR-009](reports/SI-TR-009.md#si-ar-009-scoped-acceptance) covers a single controlled Crabling session on build 27031902. SI-CR-009 scored the independent source review 96/100. |
| SI-T010 | ACCEPTED, 97/100 offline scope | [SI-AR-010](reports/SI-TR-010.md#si-ar-010-scoped-acceptance) covers the ordinary contact damage path, candidate owner defense reads and isolated armor-only calculations. |
| SI-T011 | ACCEPTED, 95/100 scoped | [SI-AR-011](reports/SI-TR-011.md#si-ar-011-scoped-acceptance) accepts both defense stages for one solo session on build 27031902. SI-CR-011 scored the source review 96/100. |
| SI-T012 | ACCEPTED, 96/100 scoped | [SI-AR-012](reports/SI-TR-012.md#si-ar-012-scoped-acceptance) covers startup instrumentation and first-paint attribution within one solo run. SI-CR-012 scored the source review 97/100. Root cause remains UNKNOWN. |
| SI-T013 | ACCEPTED, 96/100 offline scope | [SI-AR-013](reports/SI-TR-013.md#si-ar-013-scoped-acceptance) records conditional viability of the proposed narrow WPR capture. Trace collection requires separate authorization. |
| SI-T014 | BLOCKED / DEFERRED TO PHASE 7 | [SI-AR-014](tasks/SI-T014.md#si-ar-014-management-closure) scored preparation, blocker identification and rollback evidence at 97/100. The capture deadline gate prevented activation. Root cause remains UNKNOWN. |
| SI-T015 | ACCEPTED, 97/100 scoped | [SI-AR-015](reports/SI-TR-015.md#si-ar-015-management-acceptance) accepts bounded positive-HP Crabling selection and one solo runtime session. SI-CR-015 scored the source review 97/100. The first-paint observation remains deferred to Phase 7. |
| SI-T016 | ACCEPTED, 96/100 scoped | [SI-AR-016](reports/SI-TR-016.md#si-ar-016-management-acceptance) accepts the combined HUD and one instrumented solo session. SI-CR-016 scored 96/100. Phase 3 remains open for the owner's revised type-based enemy maximum-HP catalog requirement. |
| SI-T017 | BLOCKED, discovery handoff | [SI-TR-017](reports/SI-TR-017.md) verifies the enum map and the Crabling-only admitted scope. A second compatible prefab and health receiver require evidence before type aggregation. Accepted runtime is preserved. |
| SI-T017-R01 | ACCEPTED, 94/100 diagnostic scope | [SI-AR-017-R01](reports/SI-TR-017-R01.md#si-ar-017-r01-management-acceptance) accepts the guarded solo discovery. FleshCrab is eligible for scoped catalog implementation. Combined acquisition failed the performance target and production runtime acceptance remains pending. |
| SI-T017-R02 | ACCEPTED, 95/100 scoped | [SI-AR-017-R02](reports/SI-TR-017-R02.md#si-ar-017-r02-management-acceptance) accepts the two-type catalog and single-session functional performance. Catalog continuity remains provisional. |
