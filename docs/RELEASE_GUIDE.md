# Spell Intelligence: installation, settings and support

Personal-use candidate, **not a release**. It works only with The Spell Brigade (Steam 2904000) **build 27205166** on Windows x64, solo play. It reads game data and does not change gameplay, saves or rewards. Multiplayer is untested.

No license has been chosen. Do not distribute the package.

## Compatibility

On any other game build the installer refuses, and the plugin checks the build, game files and loader/interop files at start and turns itself off on a mismatch (`Clock probe disabled during initialization` in the log). A game update needs a reviewed migration. Do not edit the hashes to get past the check.

## What you need

- Python 3.10 or newer.
- The package folder (plugin, scripts, this guide, `manifest.json`).
- Your local BepInEx 6.0.0-be.788 pack (`BepInExPack`) and the generated `interop` / `unity-libs` folder. They are not in the package. The installer refuses files that differ from the ones the package was built with.

Close the game first. Keep the record and backup folders: uninstall and rollback need them. Put them outside the game folder and outside `AppData` (Microsoft Store Python redirects writes there).

## Install, update, roll back, uninstall

Run from the package folder.

```powershell
python spell_intelligence_release.py install --package . --game "<game folder>" --loader "<BepInExPack>" --interop "<interop folder>" --record "<state>\install-record.json"
python spell_intelligence_release.py update --package "<newer package>" --record "<state>\install-record.json" --backup "<state>\before-update"
python spell_intelligence_release.py update --package "<older package>" --record "<state>\install-record.json" --backup "<state>\before-rollback"
python spell_intelligence_release.py uninstall --record "<state>\install-record.json"
```

- `install` never overwrites a file. If any loader file or folder already exists, it stops.
- `update` replaces only the plugin DLL and PDB and keeps your settings. It refuses if the installed plugin was changed. Rollback is the same command with the older package.
- `uninstall` removes what was added plus the loader's cache, logs and configs. A copy of your settings is saved next to the record. Files you added or changed are kept and listed.
- After a refused or interrupted install, run `uninstall` with the same record if it was created.

## Build a package (maintainer)

Build twice with SDK 10.0.400 and the local feed only, with `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` set. Use a fresh copy of `src/SpellIntelligence.Probe` without `bin` and `obj` for each build, map its folder to the same name, and compare the DLL and PDB hashes:

```powershell
dotnet build "<copy>\SpellIntelligence.Probe.csproj" -c Release --source "<feed>" --artifacts-path "<out>" "-p:LoaderCore=<BepInExPack>\BepInEx\core" "-p:GameInterop=<interop folder>\interop" "-p:PathMap=<folder holding copy and out>=/_/build"
```

Then, from the repository root:

```powershell
python tools/spell_intelligence_release.py package --build "<release output>" --loader "<BepInExPack>" --interop "<interop folder>" --out artifacts/SpellIntelligence-<version>
```

`manifest.json` records the version, game build, file hashes, loader and interop hashes, source revision and whether the source had uncommitted changes.

## Settings

File: `BepInEx/config/spellintelligence.clock.probe.cfg` in the game folder, section `[HUD]`. It appears after the first launch. Changes apply at the next start.

| Setting | Default | Values | Effect |
| --- | --- | --- | --- |
| `Layout` | `Classic` | `Classic`, `Right` | Side of the screen. `Right` leaves the left side to the native Quick Stats panel. |
| `Scale` | `1` | 0.5 to 1.5 | HUD size. Sections that no longer fit are not drawn. |
| `OffsetX`, `OffsetY` | `0` | HUD units | Moves the HUD right and down. Kept on screen. |
| `ShowEnemy`, `ShowDefense`, `ShowSpells` | `true` | `true`, `false` | Compact sections. |
| `UpgradePreviews` | `false` | `true`, `false` | Read-only previews on upgrade cards. |
| `DetailControl` | `false` | `true`, `false` | Lets `Set-SpellIntelligenceView.ps1` open detail panels. |
| `Hotkeys` | `false` | `true`, `false` | F7 next view, F8 next spell slot, F9 hide or show. Keys are read, not captured, so the game still receives them. |
| `ObservedDps` | `false` | `true`, `false` | Growth of each spell's recorded-damage counter per mission second. Not a game DPS statistic. |
| `GameStyle` | `true` | `true`, `false` | Game fonts and frame, values on the cards. |
| `PanelOpacity` | `0` | 0 to 1 | Opacity of the panel behind the HUD, in either style, with bold headings. 0 draws no panel. |

Numbers outside a range are clamped and non-finite numbers fall back to the default. For text that cannot be parsed, BepInEx is expected to log a warning and use the default; this was not tested here.

**Reset:** close the game and delete the file, or one line of it.

Detail views from PowerShell: `.\Set-SpellIntelligenceView.ps1 -View Enemy` (also `Spell` or `Element` with `-Slot 1` to `8`, `Combat`, `Close`).

Priority: while upgrade cards are on screen the card values replace the compact HUD. Detail views are closed unless you open them.

## What it shows

| Feature | Evidence in game | Limit |
| --- | --- | --- |
| Mission time | Accepted | Elapsed time only. No future events. |
| Player HP, Armor, armor-only estimates | Accepted | Ordinary contact. No Dodge, projectiles or special attacks. |
| Enemy maximum HP and source contact | Accepted for Crabling, FleshCrab, Tripod | Snipjaw has no runtime witness. Other types are not read. |
| Spell roster and stored base stats | Accepted | Stored values, not effective combat values. |
| Recorded damage and approximate share | Observed | The game's per-spell counter, not enemy HP lost. |
| Owned infusion and configured values | Accepted | Configuration, not realized damage. |
| Conditional upgrade gains | Accepted in part | Nominal gain on the base value. Unsupported offers stay as the game shows them. |
| `Right` layout, scale, offsets, keys | Not confirmed in game | |
| Observed DPS, hits-to-death, combat view | Not confirmed in game | Derived from samples. HP lost is a lower bound. |
| Current and resulting values on cards | Not confirmed in game | Conditional. No value has been compared with the game. |

Not available: effective damage and cast rate, XP to next level, next objective, future bosses and waves, damage prevented.

## Privacy, logs and performance

- Nothing is sent over the network by the plugin. The installer turns off the loader's download and interop regeneration.
- `BepInEx/LogOutput.log` is written by the loader and contains local paths. Check it before sharing.
- Extra diagnostics are **off by default**. They are turned on only by empty marker files (or an `SI-T032` folder) in `%LOCALAPPDATA%\SpellIntelligence\Bootstrap\SI-T005`, and write CSV files there for every session until the markers are removed. `uninstall` does not touch that folder.
- The target is p95 up to 0.25 ms for acquisition, offer acquisition and HUD paint. It was last passed formally at version 0.33.0.0. Later versions have not been evaluated.
- First use is much slower than the target. At 0.33.0.0 the first HUD paint took 588.8 ms and the first upgrade offer 12.96 ms (OBSERVED, one session, SI-T045).
- Never seen in game: a Snipjaw, character-wide Damage, Cast Rate or Critical Chance offers, and double or mixed elements.

## Problems

| Symptom | Check |
| --- | --- |
| No HUD at all | The log should show `Loading [Spell Intelligence <version>]` with no `disabled` line after it. F9 may have hidden it. |
| HUD missing after a game update | Expected. The build is not supported. |
| `--` or a missing row | The value is stale, unavailable or unsupported. This is intended. |
| Plain text, no game frame or card values | Look for `Spell Intelligence game style`, `card text` and `card value` in the log, or set `GameStyle = false`. |
| Detail view does not open | `DetailControl` or `Hotkeys` must be `true` at game start. |

When reporting a problem, give the plugin version, game build, settings file, the `Spell Intelligence` log lines and a screenshot.
