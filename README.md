# Spell Intelligence

Spell Intelligence is a read-only gameplay HUD for The Spell Brigade (Steam) on Windows x64, built on BepInEx IL2CPP. It shows information and does not change gameplay, saves or rewards. Scope is solo play; multiplayer is untested. This is a personal-use project, not a release. No license has been chosen, so do not distribute the package.

## Current state

| | Version | Status |
| --- | --- | --- |
| Accepted baseline | 0.33.0.0 (SI-T045) | Scoped runtime acceptance on Steam build 27205166. Last version to pass the performance gates. |
| Latest candidate | 0.39.2.0 (SI-T054) | In review. Builds and passes the offline tests; not yet run in game. |

The plugin works only on **build 27205166** and turns itself off on any other.

## What it shows

- Elapsed mission time.
- Maximum HP and base hit of recently seen enemies (Crabling, FleshCrab, Tripod).
- Player HP, Armor, Dodge and armor-only estimates.
- Owned spells with stored base stats, infusions and recorded damage share.
- With `UpgradePreviews`: conditional current and resulting values on upgrade cards.
- Detail views for enemy, spell and element, plus a combat summary (`DetailControl` or `Hotkeys`).

The HUD uses the game's fonts and frames (`GameStyle`, on by default). Upgrade previews, detail views, hotkeys (F7 view, F8 spell slot, F9 hide) and the observed damage rate are off by default.

Stored and nominal values are not effective combat values. Effective damage and cast rate, XP to next level, next objective and future waves are not available.

**Not yet confirmed:** the 0.39.2 frame and padding, the `Right` layout, scale, offsets, hotkeys, combat view, observed damage rate and hits-to-death. Card values have been seen in game but not compared with its results. Performance has not been evaluated since 0.33.0.0.

## Install, settings and support

- [Release guide](docs/RELEASE_GUIDE.md): install, update, roll back, uninstall, build a package, every setting with its default, and troubleshooting. Its feature table was written for 0.37.0.
- [Project handoff](docs/HANDOFF.md): accepted baseline, candidates and open work.
- [Latest report](docs/reports/SI-TR-054.md)

## Development

Offline tests need no game files. Run from the repository root:

```powershell
dotnet run --project tests/SpellIntelligence.Probe.Offline -c Release
python -m unittest discover -s tests
```

Set `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` first. Building the plugin also needs the local BepInEx pack and generated interop.

## Project records

- [Canonical project charter](docs/PROJECT_CHARTER.md)
- [Roadmap](docs/ROADMAP.md) and [decision register](docs/DECISIONS.md)
- [SI-R001 recovery task](docs/tasks/SI-R001.md) and [SI-RR-001 recovery report](docs/reports/SI-RR-001.md)
- [Historical discovery report SI-TR-001](docs/reports/SI-TR-001.md) and [reconstructed Game Data Map](docs/research/GAME_DATA_MAP.md)

SI-R001 was accepted at 96/100. The [historical SI-T001 task definition](docs/tasks/SI-T001.md) has been restored. SI-T002 was accepted at 94/100. See the [technical report](docs/reports/SI-TR-002.md) and [local environment inventory](docs/research/LOCAL_ENVIRONMENT.md).

SI-T003 was accepted at 97/100. The [offline clock verification](docs/reports/SI-TR-003.md) establishes the concrete getter and scaled update path. See the [toolchain guide](docs/research/ANALYSIS_TOOLCHAIN.md) for reproduction.

The [SI-T004 loader bootstrap](docs/reports/SI-TR-004.md) was accepted at 95/100 after one loader-only menu launch, offline binding validation and verified rollback.

The [SI-T005 mission-clock probe](docs/reports/SI-TR-005.md) builds for net6.0 and passed offline tests. SI-CR-005 approved the reviewed source at 93/100 for temporary test deployment. SI-T005 was accepted at 96/100 for the tested solo scope. Continuous in-run absolute accuracy remains partial.

The first [Mission Time HUD](docs/reports/SI-TR-006.md) builds and passes offline checks. SI-CR-006 approved temporary deployment at 94/100. The controlled test reached gameplay and identified a renderer incompatibility. Rollback is verified.

The label-only R01 correction passed its scoped runtime retest and SI-AR-006 accepted it at 96/100. [Objective timing discovery](docs/reports/SI-TR-007.md) traced the game's active-objective timer and wave-based activation path. The next-objective countdown remains D. UNKNOWN.

[SI-T008 enemy discovery](docs/reports/SI-TR-008.md) was accepted at 97/100 for its offline scope. Static inspection identified separate configured, maximum and current enemy HP values, plus distinct contact and projectile damage paths.

The [SI-T009 enemy probe](docs/reports/SI-TR-009.md) was accepted at 95/100 for one controlled Crabling session on build 27031902. It reads one candidate at a time for opt-in diagnostics. The test observed live health and contact data, snapshot invalidation and verified rollback.

[SI-T010 player defense discovery](docs/reports/SI-TR-010.md) was accepted at 97/100 for its offline scope on build 27031902. It documents the ordinary contact damage path, candidate owner stat reads and the scope of armor-only EHP.

[SI-T011](docs/reports/SI-TR-011.md) adds an opt-in defense probe with direct owner HP and independently gated effective stats. SI-AR-011 accepted both stages at 95/100 for one controlled solo session on build 27031902.
