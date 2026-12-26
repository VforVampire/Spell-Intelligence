# SI-TR-050: handover roadmap status, release tooling and guide

**REVIEW, offline.** 2026-12-26. No change under `src/`; the installed plugin is still SI-T049 0.37.0.0. Nothing was installed or launched. The owner then approved a local commit on branch `si-t046-t050-review`; nothing was pushed or merged. This maps every item of the owner's handover roadmap (kept untracked at the repository root, unedited) to a status.

## Proje sahibi özeti

Yol haritasının çevrimdışı yapılabilen kısmı tamamlandı: paketleme, kurulum, güncelleme, geri alma ve kaldırma aracı, kullanım kılavuzu ve madde madde durum listesi. **Yol haritası tamamlanmış değil.** Oyun içi doğrulama, doğal olarak karşılaşılacak örnekler, sürüm kararı ve engellenmiş araştırmalar açık.

## Added

- `tools/spell_intelligence_release.py`: package, install, update (also rollback) and uninstall. It takes all paths as arguments, never packages loader, interop or game files, and refuses on a different game build, changed inputs, existing files or a changed plugin.
- `tests/test_release_tool.py`: four tests on a fake game folder.
- [Release guide](../RELEASE_GUIDE.md): install, settings with defaults and reset, feature matrix, privacy, support.
- A package of 0.37.0.0 under the ignored `artifacts/` folder. Its DLL and PDB hashes equal the installed ones, and its 481 loader and interop hashes match the current install record (the patched loader config excluded). DLL `321b14b973486809e0a3360d10ba3dd0c106b275f9325a2a2a7165f79863a2ea`, PDB `2b024a4e430e1b379b18762d37f31946f72caba449a1718e4c9b68de0b5c80ed`. The manifest records revision `abc8ae5` **with uncommitted source changes**, because it was built before the commit.

The new script has not been run against the real game folder.

## Retained 0.36.1 session (not previously reported)

SI-TR-048 says 0.36.1 was not launched. The game log shows it was loaded, and the telemetry started at 2026-12-26T13:32:48Z. **OBSERVED**, from `tools/read_timing_histogram.py` on the retained histograms:

| Cohort | N | p95 upper bound | Over 0.25 ms | First use |
| --- | ---: | ---: | ---: | ---: |
| Charged aggregate acquisition | 289 | 0.108 ms | 5 | 6.837 ms |
| Charged positive-offer acquisition | 267 | 0.094 ms | 1 | 13.492 ms |
| All steady HUD paint | 34,917 | 0.080 ms | 26 | 267.9 ms |

**These do not pass or fail a gate.** Upgrade cards were on screen for 32,157 of 34,917 painted frames, one spell (Rifle) was owned, one offer refresh and 266 cache hits make up the offer rows, detail views were never opened, and the session was not run as an approved validation. They say nothing about 0.37.0, which changes both the paint and the offer path. The zero-offer cohort (N 22, p95 0.360 ms) is not one of the three gates. The log also has two `NullReferenceException` lines without a stack; their source is unknown. No new coverage witness was established from these files.

## Roadmap status

**Done**, **Candidate** (built, not confirmed in game), **Owner** (needs the owner's session or decision), **Blocked** (research gate).

| Item | Status | Note |
| --- | --- | --- |
| §2 repository, governing documents, `git status`, game build | Done | |
| §2 SI-T045 committed | Done | `b38d217`, documented by `abc8ae5`. |
| §2 game asset fingerprints and patcher folder preflight | Owner | The build gate checks the game image at start; the full preflight belongs to the validation session. |
| §2 verify SI-T045 archives | Owner | Archives not located on this machine. |
| §2 reproduce baseline hashes | Not met | The local 0.33.0.0 build is `9d621df4…`, the recorded one `758bd747…`. Interop references were regenerated here. |
| §2 next task authorized | Owner | SI-T046 to T050 are REVIEW candidates. |
| WP0 pending R02 protected | Owner | SI-T024-R02 is on a separate older tree; not touched. |
| WP1 Quick Stats overlap | Candidate | `Right` layout. |
| WP1 position, scale, visibility, bounds, fallback | Candidate | Offline tests. Reset is by deleting the config. |
| WP1 detail selection | Candidate | File selector, plus F7/F8 keys. |
| WP1 precedence of compact, offer and detail views | Done | In the release guide. Native menus: not confirmed. |
| WP1 cached text, no added per-frame allocation | Candidate | Offline checks. GameStyle canvas cost is unmeasured. |
| WP1 documentation and layout/freshness/error tests | Done | |
| WP1 startup and refill cost attribution | Deferred | No new attributable evidence. |
| WP2 runtime validation, three gates, detail-open | Owner | Checklist below. |
| WP3 character Damage, Cast Rate, Critical Chance witnesses | Owner | Unobserved. |
| WP3 recipient rotation, double or mixed elements, more spell names | Owner | Unobserved. |
| WP3 Snipjaw | Owner | Static mapping only. |
| WP3 Armor and Max HP offers, open panel | Owner | Partly witnessed up to SI-T045. |
| WP4 feature matrix, compatibility, build instructions | Done | Release guide and handoff. |
| WP4 install/update/uninstall/rollback, tested | Candidate | Tested on a fake folder only. |
| WP4 installable artifact | Candidate | Built. Licensing and distribution review is the owner's. |
| WP4 default privacy and log settings, support | Done | Diagnostics are opt-in markers. Markers are currently present on this machine for the validation session. |
| WP3 decide whether unwitnessed, statically supported cases ship | Owner | Listed in the release guide as never seen. |
| WP4 frozen feature matrix and release notes | Owner | The guide has the matrix. Release notes wait for an accepted scope. |
| WP4 release manifest, runtime report and decision record | Owner | Waits for WP2. |
| WP5 reviewed source committed | Owner | Committed locally for review; not reviewed or merged. |
| WP5 two identical builds, offline checks | Done | SI-TR-049 builds; suites rerun here. |
| WP5 gates, legibility, restoration, release authorization, version | Owner | No 1.0 version set. |
| WP5 missing witnesses and first-use spikes disclosed | Done | Release guide. |
| WP5 no promoted metric; guard and read-only behavior preserved | Candidate | No new mutation path. See departure 4. |
| WP5 artifact and evidence inventory retained | Owner | SI-T045 archives are missing here. |
| §7 effective stats, DPS, XP, objectives, future timeline, projectiles | Blocked | No new evidence. Not reopened. |

## Departures from the handover roadmap, for the owner to decide

1. It asked for no new input binding. SI-T047 added polled F7/F8/F9 keys (default off).
2. It lists rolling DPS as UNKNOWN. SI-T047 shows a derived recorded-counter rate (default off).
3. `GameStyle` defaults to **on** although it has never run in game.
4. SI-T049 calls `GetCharacterValue` and `GetSpellValue` directly; invocation safety is not established.
5. Detail-open paint against 0.25 ms as a v1.0 criterion needs approval.

## Owner session (one normal solo run)

1. Settings: `UpgradePreviews`, `DetailControl`, `Hotkeys`, `ObservedDps`, `GameStyle` on; `Layout = Right`.
2. Menu loads; log shows `Loading [Spell Intelligence 0.37.0.0]` and no `disabled` line.
3. Play normally. Close the card screen promptly so ordinary HUD frames dominate. Aim for two or more spells.
4. Cards: "Now X" with an arrow where confirmed; the next offer's "Now" equals the earlier result; reroll refreshes; text fits.
5. HUD frame and fonts; Quick Stats overlap; F7 through each view, F8, F9.
6. Note any naturally seen Snipjaw, mixed element or character-wide offer, with a screenshot.
7. After closing: `python tools/read_timing_histogram.py <file>` for `si-t006-paint-full-*.csv`, `si-t006-paint-detail-full-*.csv` and `SI-T032\*-timing-full.csv`.
8. Keep failures. Do not repeat a session only to get a passing percentile.

## Checks

- Python: 11 tests, exit 0.
- .NET offline suite (`dotnet run --project tests/SpellIntelligence.Probe.Offline -c Release`): exit 0. Offline evidence only.

## Next approvals

Review of the committed SI-T046 to SI-T050 work; then the owner session above.
