# Proposal: runtime discovery for the remaining charter items

**PROPOSED. Not approved, not built.** It needs its own approval and its own diagnostic build, separate from the SI-T048 validation, so a fault in a new read cannot lose that session. All reads stay passive: no invoked game calculators, hooks that change behavior, or writes.

| Priority | Item | Read needed | Main risk | Owner action |
| --- | --- | --- | --- | --- |
| 1 | Current displayed spell Damage, Cast Speed and Size ([SI-TR-024-R03](../reports/SI-TR-024-R03.md)) | Transcribe the native spell panel; no new plugin read | Only panel precision and timing | Screenshot the panel with the HUD visible, a few spells and upgrades |
| 2 | Time to next objective ([timing notes](OBJECTIVE_TIMING.md)) | The active objective timer on a concrete objective | Only the active countdown is mapped; future onset may stay UNKNOWN | Play until side objectives start and note their times |
| 3 | XP to next level | A receiver and lifecycle for current-level progress | SI-T044 is blocked; reopening needs new evidence, so static analysis comes first | Level up several times |
| 4 | More enemy types (4, 13, 16, 42) | Guarded health receiver for each different prefab or health class | Lifecycle differs from the four supported types; panel and catalog need redesign | Meet those enemies |
| 5 | Incoming, prevented and elemental damage | A damage event or counter with attribution | No passive source is mapped; needs static analysis first | None yet |

Not proposed: theoretical DPS and exact upgrade results. They need a verified effective-stat source (item 1 is a first check) and verified modifier order, caps and rounding. The charter forbids a generic DPS formula.
