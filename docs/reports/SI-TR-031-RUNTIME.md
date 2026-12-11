# SI-TR-031 | Defense upgrade intelligence and offer efficiency runtime review

**REVIEW.** One Steam launch and one owner-operated solo mission tested SI-T031 assembly 0.21.0.0 on build 27205166. Before handoff the game window responded and the loader verified the startup path, preloading 176 interop assemblies, registering the probe and completing without a blocking plugin or binding marker. No independent main-menu image was captured.

## Conditional previews and observed outcomes

**OBSERVED.** At 00:44 the right-edge HUD showed the native +400 Vitality Forge offer and its conditional Max HP result. At 01:03 it showed the native +36 Mystic Barrier and its conditional Armor result. Both cards used full-health armor-only EHP at the displayed current baseline. The full assumption text was visible, with fixed other stat inputs, no override and no healing forecast. The four captured three-card views showed readable right-edge text without clipping or overlap with the game's cards or heading. Other resolutions and maximum simultaneous projected-offer workload were not exercised. The two categories were captured in separate offer panels.

| Captured card | Conditional change | Full-health armor-only EHP | Other displayed change |
| --- | --- | --- | --- |
| Vitality Forge +400 | Max HP 1350 → 1750 at Armor 128 | 2170 → 2813 (+29.63%) | No current HP or healing projection |
| Mystic Barrier +36 | Armor 128 → 164 at Max HP 1750 | 2813 → 2953 (+4.95%) | Reduction 37.80% → 40.73%, +2.93 percentage points |

**DERIVED.** The independent Float32 calculator reproduced all 11 transcribed numerical results, using `m = (1 + .007 × Armor) / (1 + .016 × Armor)` and full-health EHP `maximum HP / m`. At 00:16 a +16 Mystic Barrier appeared as a raw offer with Armor 112 and no conditional rows. That frame supplies no cause for suppression and no confirmation of isolated expiry/invalidation. +16, +26 and +50 Armor and +100, +200 and +300 Max HP numerical presentation remain unverified in this session.

**OBSERVED.** The owner attested to choosing the highlighted defense cards in the supplied frames. Two separate automatic Armor windows matched their original Defense endpoints and offer counts, with zero candidate-row losses: 112 → 128 and 128 → 164. The intervals were 2.0359 and 2.0412 s. The automatic rows remain unassociated. Adjacent equal-identity Defense rows showed Max HP 1350 → 1750 with Armor 128 unchanged and current HP 814.2125 → 1214.2125 in that pair. A later image showed 1229.2/1750. Current-HP changes are observed endpoints, with intervening inputs unobserved, and are separate from the full-health projection. The 01:25 Swift Overlay frame showed raw Dodge +6. Adjacent defense rows around the attested selection show 20% → 26%, and the 01:34 image confirms 26% and no offer block. No Dodge probability or survivability projection was published.

## Provider and performance validation

The clock reached 94.32 mission seconds and cleared. The catalog observed Crabling and FleshCrab within its 16-slot bound. Defense recorded 207 valid Armor/Dodge samples and cleared its lifecycle. Slash ID 17 produced 415 successful Stage B batches and 2,905 scalar rows. Four active spell acquisitions lacked an owner. All 68 post-run spell samples cleared roster and offers. The captured gameplay and pause frames also show the offer block clearing. No upgrade fault latch was recorded.

| Complete sampled steady cohort | Samples | Nearest-rank position | Conservative p95 upper bound | Over 0.25 ms |
| --- | ---: | ---: | ---: | ---: |
| Fully attributed spell acquisition | 418 | 398 | 0.146 ms | 7 |
| Fully attributed positive offers | 117 | 112 | 0.230 ms | 5 |
| Upgrade block, positive offers | 117 | 112 | 0.174 ms | 3 |
| HUD paint, all | 12,944 | 12,297 | 0.232 ms | 470 |
| HUD paint, offers visible | 3,617 | 3,437 | 0.203 ms | 65 |

**DERIVED from complete sampled histograms.** All three mandatory 0.25 ms gates passed. SI-T030's positive-offer failure remains part of the historical evidence. The comparison does not establish its cause or attribute the changed result to one optimization. No rolling paint records or active spell work samples were lost. All 117 positive steady samples reconcile with the retained split rows. There were zero shared-owner rows in the observed session, so the charged positive-offer cohort contains no shared-owner allocation or timing cost. Active cadence was 1.9367 Hz.

| Retained positive phase | Exact p95 | Managed bytes | Rows with nonzero bytes |
| --- | ---: | ---: | ---: |
| Native read and guards | 0.0342 ms | 90,840 | 117 |
| Raw offer presentation | 0.0266 ms | 21,360 | 12 |
| Conditional projection | 0.0091 ms | 31,536 | 4 |
| Upgrade residual | 0.0101 ms | 7,352 | 2 |

The 4 projection refreshes had rank-4 p95 of 0.9203 ms for the projection phase, with all 31,536 projection bytes. The 113 non-refresh rows had 0.0032 ms projection p95 and zero projection bytes. The refresh bit does not distinguish true cache hits from unsupported or ineligible offers within the non-refresh cohort. Neither the measured phases nor their quantiles establish additive p95 contributions. Residual is the upgrade block less the three split intervals, including tracker and measurement boundaries. Fully attributed steady acquisition allocated 657,448 bytes, including 214,736 on positive offers. Steady paint allocated 9,680 bytes across two frames.

First active charged acquisition was 0.0648 ms, first valid stored acquisition 16.6131 ms, first charged positive offer 5.9246 ms and first paint 973.5763 ms. They are preserved independently. Between-sample invalidation runs outside sampled acquisition and remains untimed. Spell diagnostic publication was separately measured at 0.8167 ms aggregate and zero bytes. Paint histogram publication and shutdown serialization are outside measured draw time.

## Scoped rollback

After graceful exit, rollback preserved 11 CSVs and removed 230 staged files, six markers and three identified loader artifacts. It verified the game fingerprints and four serialized assets, both 176-DLL interop profiles and companion caches, the persistent candidate and all 518 historical evidence files. Sanitized records retain one Unity layout signal, ten network prefab signals, two EOS signals and 49 broad exception/fault matches. The filters did not identify NullReferenceException or generic binding/native faults. The remaining signals are unresolved. No repeat launch was used.
