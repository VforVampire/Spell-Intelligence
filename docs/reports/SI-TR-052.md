# SI-TR-052: panel padding, text sizes and more card detail

**REVIEW, offline.** 2026-12-26. Candidate 0.37.3.0. Installed by the owner's approval with `spell_intelligence_release.py update`. Not launched by the agent, not committed.

## Proje sahibi özeti

0.37.1'de oyun tarzı yüklendi, ancak yazılar çerçevenin dışına taşıyordu ve boyutları tutarsızdı. İkisi için düzeltme yapıldı ve karttaki bilgiye değişim miktarı ile element etkisi eklendi. Yeni yerleşim ekran görüntüsünden hesaplandı; oyunda henüz görülmedi.

## Evidence

**OBSERVED**, game log and owner screenshot of one 0.37.1 session (not a validation or gate result): `game style: title IrishGrover-Regular SDF, body TitilliumWeb-Regular SDF, frame ui_store_tooltip (Sliced)`; `card text: 3 of 3 offers placed on 3 cards`; the frame's visible edge sat about 20 screen pixels inside the requested bounds (**ESTIMATED** from the screenshot), so text crossed it; row text sizes differed.

## Changes

- The tooltip frame's glow is shrunk to 4 HUD units and drawn outside the panel bounds, with 2 extra units above and below. Left text columns are 16 units narrower and spell columns 8, so the right side has padding too. The 20 pixel glow width is a constant for `ui_store_tooltip` only.
- One heading size and one body size are chosen at style load by measuring a long sample line, capped at 14 and 13. Auto sizing remains only as a guard for a still longer line, which would render smaller. Body line spacing comes from a measured line height to keep the 16 unit row pitch, with a fixed tighter fallback.
- Stat cards add the change (`Change +21 (+15%)`, no percent for a zero value; the percent is relative to the current value, not the game's offer percent). Infusion cards add the resulting element's configured effect, from the existing table. Both use values already read.
- Not added: a spell's damage share on its card, Armor effective health, and an extra line on zero-base bonus cards.

0.37.2.0 (glow and change line, without the common text sizes) was installed briefly and replaced by 0.37.3.0 before any run.

## Checks

- Two Release builds, 0 warnings, identical: DLL `2eeef4744301fbde55df63749808b90b2ca92341caa538488ecbd91e4e43341d`, PDB `b3d5f43d029919bc0a83ef9293e4ab4992942fe44171c7d5d5f90f19cfb50af8`.
- Python: 11 tests, exit 0. .NET offline suite: exit 0.

## Unverified

Padding, glow width, text sizes, line pitch and the longer card text have not been seen in game. Text measurement may be unavailable on this build; the log then says `text metrics unavailable`. The `game style:` line records the frame border, chosen sizes and line spacing. Owner check: text inside the frames, equal sizes, and no card text overflow on Armor and infusion cards. No performance gate was measured.
