# SI-TR-053: readable left panel

**REVIEW, offline.** 2026-12-26. Candidate 0.38.0.0. Installed by the owner's approval with `spell_intelligence_release.py update`. Not launched by the agent, not committed.

## Proje sahibi özeti

Sol üst panel ham veri dökümü gibi görünüyordu. Satırlar okunur hale getirildi; HP rengi ve yüzdesi eklendi, boş değerler artık gösterilmiyor. Oyunda henüz görülmedi.

## Changes

- Enemy rows: name, then `HP …` and `Base hit …` (the observed source contact value, not damage actually taken). `(older)` marks a row with no fresh observation; the mixed `fresh + recent` tag is no longer shown. Heading `Enemies seen`.
- Defense rows: `HP current / max (percent)`, green above 60%, amber above 30%, red otherwise; `Armor … Dodge …%`; `Armor blocks …% of damage`; `Effective HP … (armor only)`. A line without a reading is omitted.
- No new game reads. HUD labels now interpret rich text for the colors. The F-key detail views and the spell panel are unchanged.

## Checks

- Two Release builds, 0 warnings, identical: DLL `37cafec2bccdc301da43500a1949732be882ca4f59c1c33966381f6ae44766ad`, PDB `6c4e92284e1b2a73333aa144e5ed1cef6d3efb5652742e1e40dde4ae603c6eb2`.
- Python: 11 tests, exit 0. .NET offline suite: exit 0.

## Unverified

Layout, colors and line widths have not been seen in game. No performance gate was measured.
