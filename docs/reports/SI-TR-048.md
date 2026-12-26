# SI-TR-048 | Hits-to-death, combat view and layout settings

**REVIEW, offline. No runtime result.** Assembly 0.36.0.0, Steam build 27205166, built on the unaccepted SI-T047 (0.35.0.0). This is the last batch that needs no new game reads. Nothing after 0.33.0.0 has been confirmed in game.

## Changes

| Change | Behavior |
| --- | --- |
| Hits in the enemy view | Each armor-only estimate adds `N hits`: current HP divided by the highest estimate in the range, rounded up. |
| Combat view | Fifth F7 state, also `-View Combat` in the selector. Per spell: recorded-damage gain and run average. Also total gain, peak total rate, HP lost, and a summary of the previous run. |
| `OffsetX`, `OffsetY` | Move the HUD in HUD units (scaled pixels). Clamped on screen. Default 0. |
| `ShowEnemy`, `ShowDefense`, `ShowSpells` | Hide a compact section. Default true. Hiding spells also hides the `ObservedDps` block and leaves upgrade previews and the detail views. No reflow. |

No new game reads, interop assemblies or packages.

Upgrade previews also name stat 11 "Mana Pull" (**OBSERVED**: card "Mind's Reach" showed Mana Pull +12% while the 0.34.2 HUD showed "Stat 11 input +12").

## 0.36.1: panel style

`PanelOpacity` (0 to 1, default 0 = off) draws a dark backdrop with a cyan top strip behind each HUD column and makes the headings bold. It is drawn as a label background with `Texture2D.whiteTexture`, because `GUI.DrawTexture` has no native method in this build. One interop reference was added (`UnityEngine.TextRenderingModule`, for the bold style). Up to six extra draws per paint; their cost and appearance are unmeasured in game. Over the Classic position the panel hides more of the native Quick Stats panel than bare text does.

0.36.1 offline: both suites pass, two identical builds with 0 warnings. DLL `6a89eeaea033808dd7f9b04f71436550a4b770f0e386444d011bfd99c8f9809b`; PDB `71e0111befe97cf75749b34d3a14b9c3984f6efb1aec9b20767fd83d725c3f0c`. Installed with owner approval on 2026-12-26 with `Layout = Classic` and `PanelOpacity = 0.6`; 0.36.0 is backed up outside Git. Not yet launched. The hashes under Evidence are for 0.36.0.

## Installation

With owner approval on 2026-12-26, this build replaced 0.34.2 in the game folder, with `Hotkeys` and `ObservedDps` set to true. 0.34.2 is backed up outside Git. Not yet launched.

## Numbers and their limits

- **Hits** (**DERIVED**, conditional): assumes ordinary contact with no Dodge, shield or healing. It uses the same owner, freshness and depletion gates as the estimate, and is omitted while the player is invulnerable.
- **Gain and average** (**DERIVED** from OBSERVED counter samples): summed between consecutive samples of the same spell. A lower counter skips that pair. An average needs 5 mission seconds. Damage before the first sample of a spell is not counted, and the last seconds of a run may not be sampled.
- **Peak total** (**DERIVED**): the highest sum of the SI-T047 rates, which span 5 to 15 s and exist only when every owned spell has one.
- **HP lost** (**OBSERVED** drops, lower bound): healing between samples hides damage. A change of maximum HP or lifecycle is not counted.
- The previous run is kept in memory only, until the game closes. A run is replaced when a different run identity appears.

Combat totals are collected only when `Hotkeys` or `DetailControl` is on. The footer under the estimates was reworded to cover hits, so the enemy view differs from 0.35.0 even at default settings. The compact HUD at default settings does not.

## Not added

- **Enemy types.** TeethyWorm (4), BabyWorm (13) and LineEvent (16) have a different lifecycle or component order per [SI-TR-040](SI-TR-040.md), and MindFlayer (42) has another health class. The catalog, snapshot and panel are also fixed at four types. Candidates only.
- Items that need new reads are listed in the [discovery session proposal](../research/DISCOVERY_SESSION_PROPOSAL.md).

## Evidence

- .NET offline suite: exit 0, including new hits, combat, five-view cycle and offset × preset × scale checks.
- Python: 7 tests, OK.
- Release build: 0 warnings, two identical outputs. DLL 320,000 bytes, `0f95585129c4f2b3c647547718370efee5f9b6b34f155bd99b82968ed2849716`; PDB `e9b56f492fe8177c4b8b3aa7174283af68c1fff594e899e6b6a1abc8f866b19e`.
- Detail benchmark (`--detail-benchmark`, preparation ns per call, repeated rounds of one workload), one machine, three before/after pairs: no managed allocation. The last two rounds of each run read 123.5 to 146.2 after and 110.6 to 126.6 before. The ranges overlap; a small increase is possible. In-game cost is unmeasured.

## Not verified

Loading, layout, text fit, readability, key delivery, counter behavior, HP sampling during combat and the three p95 gates. Section toggles are in Unity drawing code and have no offline test.

## One-session validation

This checklist replaces the one in [SI-TR-047](SI-TR-047.md).

Installed with settings `Layout = Right`, `UpgradePreviews`, `DetailControl`, `Hotkeys` and `ObservedDps` all on, offsets 0 and all sections shown.

Telemetry needs `%LOCALAPPDATA%\SpellIntelligence\Bootstrap\SI-T005` with the empty files `si-t006-hud-diagnostics`, `si-t021-spell-roster-diagnostics` and `si-t021-spell-stored-stats`, plus an existing `SI-T032` subdirectory, and no `si-t006-hud-hidden`. They were created on 2026-12-26.

The p95 results describe this combined configuration and are not directly comparable with SI-T045. A failure would not identify the feature that caused it. Raw spell rows are a ring of 1,024, about 8.5 minutes at 2 Hz, so quit soon after the part of interest.

1. The game loads and the log has no Spell Intelligence errors.
2. The HUD sits on the right, clear of Quick Stats (open and closed) and the top objective bar.
3. F7 cycles closed, enemy, spell, element, combat. F8 changes slot. F9 hides and restores. No conflicting game action.
4. Enemy view: the hits number looks plausible against how fast HP actually drops.
5. After about 10 s of combat the rates appear; pause and upgrade screens do not drag them down.
6. A level-up keeps or briefly restarts a rate.
7. Combat view: gains grow, "HP lost" moves when you are hit, and all lines fit.
8. With several spells the list and rate block stay readable.
9. Upgrade cards show previews.
10. Play a second run, then open the combat view: it shows the previous run.
11. Return to the menu clears the HUD, then quit normally so diagnostics export.
12. Change `Scale`, offsets or section toggles only in a later launch.
13. Optional: pause and screenshot the native spell panel with the HUD visible, for item 1 of the [discovery proposal](../research/DISCOVERY_SESSION_PROPOSAL.md).

## Next step

The owner launches the game and runs the checklist.
