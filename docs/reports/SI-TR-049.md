# SI-TR-049: upgrade values on the cards and game-styled HUD

Status: REVIEW. Offline evidence only. Version 0.37.0.0 on top of the SI-T048 candidate. Steam 2904000, build 27205166. Installed 2026-12-26 with owner approval (backup of 0.36.1 kept outside Git). Nothing here has run in the game.

## Request

The owner reported that the upgrade panel at the top right should instead be on the choice cards, showing the current value and the value if chosen, and that the HUD should look like the game's own interface.

## Changes

- Each offer card gets one plugin-owned TextMeshPro label under the native description, using the description's font and material. It is parented under the description object, takes no pointer input and is destroyed when the offer set ends. No native text, component value or gameplay state is written.
- While the labels cover the offers, the previous top-right panel is not drawn. It returns if the cards cannot be matched in 8 observations or the card path faults.
- The HUD is drawn on a plugin-owned overlay canvas using the game's card title and description fonts and a frame sprite from the card tooltip prefab, borrowed by reference. No game asset is copied or committed. IMGUI remains as the fallback.
- `GameStyle = true` in the `HUD` section. `false` restores the 0.36.1 display, including the top-right panel.

## New game reads

Added to the earlier read set, all on the validated local `PlayerStats`, once per offer set (at most 4 attempts):

| Member | Use |
|---|---|
| `GetCharacterValue(StatType)` | current character value |
| `GetPlayerStats()`, `Stat.BaseValue`, `GetSumOfModifiers()`, `StatCalculationType` | cross-check and gain |
| `GetSpellValue(SpellType, StatType)` and the overload with an extra modifier | current and resulting spell value |
| `GetEquippedSpellStats()` | spell base value and mode; also guards against an absent spell |

SI-TR-024 recorded automatic effective spell statistics as blocked for live use, SI-TR-027 rejected hooking `GetSpellValue` and SI-TR-028 found that the descriptor and displayed value alone do not determine the result. These are direct calls rather than hooks, but freshness and invocation safety are not established at runtime. They need owner review.

## When a result is shown

- Character stat: the current value must equal base and modifier sum under the stat's mode (percent or flat). Result = current plus the gain on the base value.
- Spell stat: the calculation with an extra 0 must equal the current value, and the difference with the offer must equal the gain on the base value.
- Otherwise the card shows only the current value and the log records the inputs once. Logarithmic stats never show a result.
- Armor cards add damage reduction before and after. Infusion cards show the resulting element.

All resulting values are DERIVED and conditional. No in-game value has been compared with them.

## Performance boundaries

Painting moved from IMGUI calls to updates of retained UI objects, so canvas rebuild and rendering cost now falls outside the measured paint section. Card work runs inside the offer observation and therefore inside the positive-offer charged acquisition cohort. Neither cohort is comparable with earlier results, and no gate result is claimed.

## Offline checks

- .NET offline suite exit 0, including new value and text checks. Python tests: 7 passed.
- Two Release builds identical, 0 warnings. DLL SHA-256 begins `321b14b9`, 337,920 bytes.
- The Unity drawing code has no offline test. Required members were checked for native method pointers in the generated interop assemblies.

## Owner checklist

1. Cards show "Now X" and, where confirmed, an arrow and the new value. Text fits inside the card and follows hover.
2. Take an upgrade: the next offer's "Now" value matches the result shown before.
3. Reroll or a second level-up refreshes the numbers.
4. HUD frame and fonts look like the game's. Note stretched frames or uneven text sizes.
5. F7 to F9 still work and F9 hides the card values too.
6. The log lines `Spell Intelligence game style`, `card text` and `card value` explain any missing part.
7. The SI-TR-048 checklist and the three p95 gates remain open.
