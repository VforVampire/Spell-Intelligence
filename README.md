# Spell Intelligence

Spell Intelligence is a read-only gameplay intelligence project for The Spell Brigade on Windows and Steam. Phase 0 covers technical discovery and feasibility. The mission-clock probe has scoped solo runtime evidence. Production HUD implementation is pending.

- [Canonical project charter](docs/PROJECT_CHARTER.md)
- [Roadmap](docs/ROADMAP.md) and [decision register](docs/DECISIONS.md)
- [SI-R001 recovery task](docs/tasks/SI-R001.md) and [SI-RR-001 recovery report](docs/reports/SI-RR-001.md)
- [Historical discovery report SI-TR-001](docs/reports/SI-TR-001.md) and [reconstructed Game Data Map](docs/research/GAME_DATA_MAP.md)

SI-R001 was accepted at 96/100. The [historical SI-T001 task definition](docs/tasks/SI-T001.md) has been restored. SI-T002 was accepted at 94/100. See the [technical report](docs/reports/SI-TR-002.md) and [local environment inventory](docs/research/LOCAL_ENVIRONMENT.md).

SI-T003 was accepted at 97/100. The [offline clock verification](docs/reports/SI-TR-003.md) establishes the concrete getter and scaled update path. See the [toolchain guide](docs/research/ANALYSIS_TOOLCHAIN.md) for reproduction.

The [SI-T004 loader bootstrap](docs/reports/SI-TR-004.md) was accepted at 95/100 after one loader-only menu launch, offline binding validation and verified rollback.

The [SI-T005 mission-clock probe](docs/reports/SI-TR-005.md) builds for net6.0 and passed offline tests. SI-CR-005 approved the reviewed source at 93/100 for temporary test deployment. SI-T005 was accepted at 96/100 for the tested solo scope. Continuous in-run absolute accuracy remains partial.
