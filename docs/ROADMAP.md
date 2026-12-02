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
