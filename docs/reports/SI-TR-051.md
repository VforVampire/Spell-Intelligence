# SI-TR-051: game style did not load in 0.37.0

**REVIEW, offline.** 2026-12-26. Candidate 0.37.1.0. Installed by the owner's approval with `spell_intelligence_release.py update` (first run on the real game folder; installed DLL and PDB hashes match below; `PanelOpacity` set to 0.9). Not launched by the agent, not committed.

## Proje sahibi özeti

Oyun tarzı görünüm 0.37.0'da hiç devreye girmedi; eklentideki bir hata yüzünden düz yedek panel çizildi. Ayrıca taban değeri olmayan yüzde istatistiklerinde kart "Now 0" gösteriyordu. İkisi de düzeltildi; oyunda henüz doğrulanmadı.

## Evidence

**OBSERVED**, game log and owner screenshot of one 0.37.0 session (not a validation or gate result):

- `game style waiting: card component not found`, and no line reporting that the style loaded.
- `card text: 3 of 3 offers placed on 3 cards`: the card text path works.
- `card value character stat 0 unconfirmed: current 0, base 0, sum 15, mode 0, amount 5`.
- The spell panel heading ran past the fallback panel's right edge. Not changed; the game style shrinks text to its row.

## Changes

- The style now takes fonts from a card found the same way as card text: the offer prefab's children, then the live cards. A missing title, tooltip or frame each has a fallback and its own log line. Why the old root lookup failed is **UNKNOWN**; the prefab layout was not inspected.
- A percent stat with zero base and zero value shows its modifier total (`Bonus now 15% -> 20%`). **DERIVED** from the game's stored modifier sum; not an effective value.

## Checks

- Two Release builds, 0 warnings, identical: DLL `ae4729a66c4c42e856f2d83872168befbf48793872be64f8e3ab55ded8fa379e`, PDB `d5f673e861099e24a6690f157c271381650094996d15aa5cd098c7ef1b2b513a`.
- Python: 11 tests, exit 0. .NET offline suite: exit 0.

## Unverified

The style itself has never been seen in game. If no card exists until the first card screen, the plain panel shows until then. Owner check: the `Spell Intelligence game style:` log line, the HUD frame and fonts, and the bonus line on the card for stat 0. `PanelOpacity` sets both the frame's alpha and the flat fallback panel's, so about `0.9` shows the frame clearly without making a fallback box solid.
