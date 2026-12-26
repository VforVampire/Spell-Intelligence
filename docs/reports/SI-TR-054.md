# SI-TR-054: Stats frame on the left panels (v0.39.2)

Status: REVIEW

## Change
The Project Owner chose `ui_panel_stats` for the top-left menu. Panels at the left screen edge now use it. A moved or Right-preset panel keeps the tooltip frame.

## Evidence (build 27205166)
- VERIFIED (asset files): `GameplaySystems/GameplayStatsCanvas/Background` in gameplay levels 5-9 shows the sprite, mirrored (scale x -1). The sprite is 1478x1844, has no slice border, and its texture rect is 1470x1844.
- DERIVED: slice border 420/260/0/260 texture pixels, chosen from the extracted image and checked with an offline mock.

- VERIFIED (interop metadata): `GameObject.Find` has no native method in this build, so 0.39.0 would have kept the old frame. 0.39.1 reaches the stats canvas from the store panel's root with `Transform.Find`. `StoreManager` and `StatPanelShower` share the root `GameplaySystems` in level5.

- OBSERVED (0.39.1, owner session, log): the stats frame loaded. The owner reported text too close to it. 0.39.2 grows the frame 13 units above and below, adds 8 units of right text padding and moves the lower detail panel down 18 units. Not yet run.

## Checks
Offline .NET and Python suites pass. Two Release builds, no warnings, identical hashes.

## Not verified
No game run. Runtime `Sprite.Create`, finding the stats object, layout, text overlap and paint time are UNKNOWN. On failure the tooltip frame stays and the log says why.
