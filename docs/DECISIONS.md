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
| Runtime validation | Not started | Requires separate authorization. |
| Loader, SDK, interop, and integration | Open | The local build uses x64 IL2CPP. Loader/profile compatibility and the target framework remain open. |
| SI-T003 | ACCEPTED, 97/100 | [Offline technical report](reports/SI-TR-003.md). SI-AR-003 and the owner authorization in SI-T004 record acceptance. The concrete getter is a candidate for a supported interop read. Loader bootstrap requires separate approval. |
