# SI-TR-030 | Quantitative Armor Preview runtime review

**REVIEW.** One Steam launch and one owner-operated solo mission tested SI-T030 assembly 0.20.0.0 on build 27205166. Startup preloaded 176 interop assemblies, registered the probe and completed without a blocking plugin or binding marker. The game window responded before the solo handoff. Main-menu evidence is limited to the loader and responsive window. Gameplay is independently visible in the retained frames and output records.

## Conditional projection and realized observations

**OBSERVED.** Two 1919 × 1079 images show natural +16 Mystic Barrier cards in slot two, at mission times 01:46 and 02:05. The overlay matches the card, labels Armor as conditional, and displays the assumption that there is no override and other Armor and HP remain fixed. All lines are readable without clipping in both images. The offer block is close to the native upgrade subtitle. Maximum layout workload and other display configurations were not tested. The owner confirmed selecting both cards. Still images preserve presentation and the attestation supplies selection evidence independently of panel closure.

| Captured offer | Conditional Armor | Armor-only reduction and delta | Full-health armor-only EHP |
| --- | --- | --- | --- |
| 01:46, +16 | 100 → 116 | 34.62% → 36.55%, +1.94 percentage points | 2065 → 2128, +3.06% |
| 02:05, +16 | 116 → 132 | 36.55% → 38.17%, +1.62 percentage points | 2128 → 2184, +2.62% |

**DERIVED.** The independent Float32 calculator reproduced all seven displayed metrics in each image. It uses the accepted multiplier `(1 + .007 × Armor) / (1 + .016 × Armor)`, reduction `1 − multiplier` and full-health EHP `maximum HP / multiplier`. Deltas are computed before rounding, so subtracting rounded display endpoints can yield a different final decimal.

**OBSERVED.** There were three distinct retained Armor transitions, three candidate rows and zero candidate-row losses. The original Defense samples matched both endpoints of all three windows and the offer work stream confirmed positive offers followed by zero offers. Changes were 100 → 116, 116 → 132 and 132 → 148. All matched the isolated +16 hypothesis. The first two paired endpoints had 1350 current and maximum HP. The third paired endpoints both had 1136.7866 current HP out of 1350, with derived full-health EHP increasing from 2183.58 to 2233.20. Each interval was approximately 1.017–1.018 seconds. The third selection was not independently confirmed. At 04:30 a private pause image showed native and plugin Armor 148, and no projection for the visible non-Armor offers. The original contains a display alias and is excluded from the ZIP.

The empirical tracker continues to classify every row as `Unassociated`. Concurrent modifiers and exact sub-sample ordering remain unobserved. Natural close and teardown clearing were observed in telemetry. The standalone stale-defense and owner invalidation paths remain offline-verified only. +26, +36 and +50, Magic Missile presentation and multiple simultaneous Armor previews were not observed in this mission.

## Provider behavior and performance

**OBSERVED.** The clock reached 281.88 s and cleared. The enemy catalog observed Crabling and FleshCrab within its 16-slot sample limit. Defense recorded 365 valid Armor/Dodge rows and cleared its lifecycle. Retained sampled work contained 671 successful Stage B batches and 10 OwnerUnavailable acquisitions. These successes were Mine / Chthonic Charge, with levels 1–10 and an owned transition to Acid. The provider retained 343 post-run work rows, all with zero offers. No upgrade fault latch was observed.

| Complete sampled steady cohort | Samples | Nearest-rank position | p95 conservative upper bound | Over 0.25 ms |
| --- | ---: | ---: | ---: | ---: |
| Fully attributed spell acquisition | 743 | 706 | 0.120 ms | 10 |
| Fully attributed, positive offers | 151 | 144 | 0.294 ms | 8 |
| Upgrade block, positive offers | 151 | 144 | 0.168 ms | 5 |
| HUD paint | 23,015 | 21,865 | 0.207 ms | 391 |
| HUD paint, offers visible | 4,654 | 4,422 | 0.200 ms | 75 |

**DERIVED.** Both mandatory aggregate 0.25 ms gates passed. The positive-offer charged cohort exceeded 0.25 ms and its regression cause is unresolved. Its cohort includes all observed offers, without a separate projection-visible timing signal. Retained raw steady Stage A, successful Stage B and incremental acquisition p95 were 0.0497 ms, 0.0277 ms and 0.1008 ms. Retained active cadence was 1.9332 Hz, with 341 shared-owner rows. Clock, enemy catalog and defense p95 under their existing definitions were 0.0352, 0.1822 and 0.0900 ms.

The full histograms cover loss in the rolling buffers. The raw paint buffer overwrote 6,632 records and the raw spell work buffer overwrote 230 records, including 63 sampled active acquisitions. Retained stored exports include 3,645 available scalar rows grouped into 729 samples. Older work rows were overwritten, so that count differs from the 671 successful batches joinable to retained active work. Steady paint allocated 9,440 bytes over two samples. Fully attributed steady acquisition allocated 837,568 bytes across 743 samples, including 280,840 bytes in the positive-offer cohort.

First-use records are preserved separately. First active charged acquisition was 5.5563 ms, first valid stored acquisition was 14.1997 ms, first positive-offer charged sample was 5.5962 ms and first paint was 1194.5497 ms. The acquisition timing includes projection formatting in the sampled upgrade block. Between-sample invalidation occurs outside that window and was not separately timed. Spell diagnostic publication was separately measured at 2.0516 ms aggregate and 45,904 bytes. Paint histogram publication and shutdown serialization are outside measured draw time.

## Scoped rollback

Graceful exit produced 11 preserved CSVs. Rollback removed 230 staged files, six markers and three identified loader additions. It verified current game fingerprints, four serialized assets, both 176-DLL interop profiles and their companion caches, persistent candidate artifacts and all 481 historical evidence files. Sanitized startup evidence retained one Unity serialization signal, ten network prefab signals, two EOS signals and four general exception/fault matches. No NullReferenceException or generic binding/native fault matched the recorded filters. The remaining signals were not resolved. No repeat launch was used.
