# SI-TR-047 | Observed damage rate, HUD keys and HUD scale

**REVIEW, offline. No runtime result.** Assembly 0.35.0.0, Steam build 27205166, built on the unaccepted SI-T046-R02 (0.34.2.0). The owner asked for a larger batch so one session can validate several features. Nothing after 0.33.0.0 has been confirmed in game.

## Changes

All three are `[HUD]` settings, default off, read at game start. No new game reads, interop assemblies or packages.

| Setting | Behavior |
| --- | --- |
| `ObservedDps` | Per spell and total rate below the spell list, from the recorded-damage counter already sampled for shares. |
| `Hotkeys` | F7 cycles closed, enemy, spell, element. F8 advances the spell slot. F9 hides or shows the HUD. |
| `Scale` | Multiplies the automatic scale, clamped to 0.5 to 1.5. |

## Damage rate

**DERIVED** from OBSERVED counter samples: (newest total − oldest total) / (newest − oldest mission second), over at most 15 s. It is rounded to two significant digits and marked `~`. It is shown only with a span of at least 5 s and a sample no older than 6 s. The total appears only when every owned spell has a rate.

SI-TR-035 deferred rates for two reasons, handled as follows:

- **Time basis.** The mission clock replaces Stopwatch time. Samples at an unchanged second replace each other, so a frozen clock cannot dilute the rate. [SI-TR-006](SI-TR-006.md) OBSERVED the clock holding on the pause menu and on an upgrade screen on build 27031902, and [SI-TR-003](SI-TR-003.md) shows it adds scaled frame time. Behavior on 27205166 is unverified.
- **Counter continuity.** A lower total restarts that slot's window. A new run, scene or owner clears everything. Level and roster revision do not, because the counter is assumed to continue through upgrades (UNKNOWN until observed; a reset would show as a restart).

A replaced counter object that resumes at a higher total is not detectable. With 8 spells each is revisited about every 4 s, and longer while offer targets take sampling priority.

## Keys

`GetAsyncKeyState` is polled each frame and a press acts only while the game is the foreground process. There is no hook and no input is consumed, so the game also receives these keys. Whether F7 to F9 are free in the game or in overlays is UNKNOWN. The selector file still works when `DetailControl` is on; it now applies only when its content changes, so a key choice is not overwritten a second later.

`ClockProbeComponent.Configure` gained parameters. The 0.33.0 log shows Il2CppInterop skipping this method because of its logger parameter, so the new types are not registered with IL2CPP.

## Evidence

- .NET offline suite: exit 0, including the new rate, key, precedence and scaled-layout checks.
- Python: 7 tests, OK.
- Release build: 0 warnings, two identical outputs. DLL 313,856 bytes, `607c190455a38b4613e95e8158b35c061415719eae05d20bd6e7523b7b11ccea`; PDB `0598fbdbf3ee0cb12c30016bbfa719fa5ab692558e7592974deb03895c2df453`.
- Rate update with 8 spells and changing rates, offline on one machine: 2.17 µs and 549 managed bytes per sample. The text was rebuilt on 99% of samples, so this path allocates in combat, unlike the other sampled text. At 2 Hz that is about 1.1 KB/s.
- Detail benchmark, before and after: same range on repeated runs, no managed allocation. It does not cover the rate block, the key poll or in-game paint.

## Not verified

Loading, layout, text fit, readability, key delivery, counter behavior and the three p95 gates. The rate block adds one label to HUD paint; its cost is unmeasured.

## One-session validation

With separate approval for installation and for settings `Layout = Right`, `UpgradePreviews`, `DetailControl`, `Hotkeys` and `ObservedDps` all on.

Telemetry needs `%LOCALAPPDATA%\SpellIntelligence\Bootstrap\SI-T005` with the empty files `si-t006-hud-diagnostics`, `si-t021-spell-roster-diagnostics` and `si-t021-spell-stored-stats`, plus an existing `SI-T032` subdirectory, and no `si-t006-hud-hidden`. The folder did not exist on this machine on 2026-12-26.

The p95 results would describe this combined configuration. They are not directly comparable with SI-T045's compact HUD, and a failure would not identify the feature that caused it. The key poll is outside every measured interval. Raw spell rows are a ring of 1,024, about 8.5 minutes at 2 Hz, so quit soon after the part of interest. Histograms cover the whole session.


1. The game loads and the log has no Spell Intelligence errors.
2. The HUD sits on the right, clear of Quick Stats (open and closed) and the top objective bar.
3. F7 and F8 open each view and change slot. F9 hides and restores. No conflicting game action.
4. After about 10 s of combat the rates appear; pause and upgrade screens do not drag them down.
5. A level-up keeps or briefly restarts a rate.
6. With several spells the list and rate block stay readable.
7. Upgrade cards show previews.
8. Return to the menu clears the HUD, then quit normally so diagnostics export.
9. Change `Scale` only in a later launch, if size is a problem.

## Next step

Management review and owner approval for installation.
