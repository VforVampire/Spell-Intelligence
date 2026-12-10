# SI-TR-029 | Consolidated runtime validation

**Status REVIEW.** One Steam launch on build **27205166** and one owner-operated solo mission tested the temporary SI-T029 **0.19.0.0** assembly. The launch and rollback records identify the exact reviewed DLL and deployment inventory. Loader startup preloaded 176 interop assemblies, loaded the plugin, registered its probe and completed without a blocking plugin marker. The main-menu check used the responsive process and loader evidence. An independent menu image was unavailable. Subsequent gameplay images and sampling establish that the mission ran.

## Empirical Armor findings

**OBSERVED, build 27205166.** Two natural +16 Mystic Barrier offers appeared in slot two, at visible mission times 02:18 and 02:48. The owner independently confirmed selecting both. The attached stills show the offers and first later HUD state. The private native pause-panel frames corroborate the second change. The package excludes those originals because they display the owner's alias. No continuous recording of either input was supplied.

The exported rows remain `Unassociated`. In review, the offer images and owner attestation corroborate these specific selections. The two candidate rows describe two distinct windows with a single candidate each and no lost rows. Both before/after samples matched the original defense stream on run, identity, lifecycle and tick. Both offer windows matched the retained spell work stream at their last positive and first no-offers ticks. That stream contains counts, so the card images also supply descriptor correspondence. The panel closing carries no independent selection information.

| Sampled transition | Observed Armor and current HP | Independently recomputed armor-only reduction | Armor-only current EHP | Armor-only full EHP |
| --- | --- | --- | --- | --- |
| First, 1.01698 s observation interval | 100 → 116 (+16, +16.00%); 555.3845 HP at both endpoints | 34.61538% → 36.55462%, +1.93924 percentage points | 849.41 → 875.37, +25.96 | 2064.71 → 2127.81, +63.11 |
| Second, 1.01696 s observation interval | 116 → 132 (+16, +13.79%); 241.47693 HP at both endpoints | 36.55462% → 38.17481%, +1.62019 percentage points | 380.61 → 390.58, +9.97 | 2127.81 → 2183.58, +55.76 |

**DERIVED.** The isolated Flat hypothesis adds the raw +16 input while holding other Armor inputs fixed. Both observed deltas match that hypothesis in these windows. The accepted build formula uses Float32 `m = (1 + 0.007 × Armor) / (1 + 0.016 × Armor)`, reduction `1 − m`, and EHP `HP / m`. The independent calculator reproduces the CSV results. Maximum HP was 1350 and invulnerability did not change at either pair of endpoints. The later 02:19 still shows current HP down to 298.43 and EHP 470.37 while Armor remains 116. This is a later combat snapshot than the matched endpoint. Concurrent modifier changes between samples remain unobserved. These two ordinary outcomes are not a universal rule or authoritative preview.

## Regressions and performance

**OBSERVED.** The mission clock reached 169.48 s. The catalog showed Crabling and FleshCrab within its 16-slot bound. Defense recorded 266 valid Armor/Dodge samples. Stage A/B recorded 532 successful batches and 4,256 available stored values across Shotgun ID 5 and Rifle ID 6. Five of 537 active spell acquisitions had no owner. The two-spell HUD independently showed stored base values and the Lightning configuration footer. All 70 post-run spell samples had zero offers and the clock, defense lifecycle and catalog cleared. There were 168 positive-offer acquisition samples and zero recorded upgrade faults. A pause frame at 02:48 retained the offer overlay that was active before pausing. At 02:49 the overlay changed back to spell details. The offer HUD used `Rifle` while the corresponding native upgrade card used `Magic Missile`. This is an observed presentation naming discrepancy. Its introduction point was not established.

| Complete steady sampled cohort | Samples | Nearest rank | Conservative p95 upper bound | Strictly above 0.25 ms |
| --- | ---: | ---: | ---: | ---: |
| Fully attributed spell acquisition | 536 | 510 | 0.115 ms | 9 |
| Fully attributed, positive offer | 168 | 160 | 0.215 ms | 8 |
| Upgrade observation, positive offer | 168 | 160 | 0.096 ms | 4 |
| HUD paint, all | 16,637 | 15,806 | 0.191 ms | 199 |
| HUD paint, offers visible | 5,180 | 4,921 | 0.176 ms | 33 |

**DERIVED from the CSVs.** Both mandatory 0.25 ms gates pass. The HUD also met the optional 0.20 ms target from SI-T027 in this session. Steady raw Stage A p95 was 0.0518 ms and successful Stage B p95 was 0.0316 ms. Incremental acquisition p95 was 0.1114 ms. Shared-owner work was charged in 268 steady rows. Active cadence was 1.9346 Hz. Provider p95 values were 0.0336 ms for clock, 0.1847 ms for catalog and 0.0862 ms for defense under their established windows.

The complete paint histogram covers all sampled frames. The raw paint buffer lost 254 records and retained 16,384. The spell work buffer lost zero records. Steady paint allocated 4,640 managed bytes on one sample and zero on the other 16,636. All 536 steady fully attributed spell samples registered nonzero managed bytes, 672,952 bytes in total. The positive-offer acquisition cohort registered 230,128 managed bytes. The measurements do not attribute those allocations solely to the new tracker.

Independent first-use evidence is preserved. First active charged spell sample was 0.0165 ms with owner unavailable. First valid and first stored batch were 12.6503 ms. First observed positive offer cost 5.1393 ms fully attributed, with 5.0493 ms for the upgrade block. First HUD paint was 714.3573 ms. These are retained separately from steady p95. The spell interval includes the upgrade observation and Armor tracker. Spell diagnostic publication occurs after the acquisition timestamp and cost 0.9784 ms in aggregate with zero managed bytes. Paint histogram publication and exit-time CSV serialization fall outside the timed draw. Paint histogram publication was not independently timed.

## Rollback and residual limits

After graceful exit, the scoped rollback removed 230 deployment files, six temporary markers and three identified runtime additions. It verified the restored game fingerprints, four serialized asset fingerprints, both 176-DLL interop profiles with marker and companion caches, persistent candidate artifacts and all 444 historical evidence files. A known loader configuration rewrite was validated. The preservation record lists all 11 CSVs. The archive includes three privacy-safe owner images and a complete SHA-256 manifest.

Sanitized loader counts retain one Unity serialization-layout signal, ten network prefab signals, two EOS validation signals and two NullReferenceException markers. No known Shotgun ownership/despawn match or generic binding/native fault match was identified by the recorded filters. Origin and causation remain unresolved. The validation covers these observed spell and Armor cases on this build. Marker-free operation, every modifier combination, maximum workload, automatic selection attribution and authoritative predictions remain open. No additional launch was used.
