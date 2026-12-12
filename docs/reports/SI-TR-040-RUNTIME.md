# SI-TR-040 | Runtime review

**REVIEW** · 2026-12-13 Europe/Istanbul. One separately authorized Steam launch and one normal owner-operated solo session used Steam build 27205166, probe 0.30.0.0 and complete deployment inventory 4245c6944898cd524c411931c6ce1225846d25bfc31f406ff6758cfcae928aa8. The responsive game window passed the loader gate. The loader preloaded 176 interop assemblies and recorded one plugin load and completed startup. The filtered log retained Unity serialization-layout and network-prefab warnings and EOS signals. No interop regeneration, plugin error or generic binding/native fault match was recorded. General log matches retain their original broad classifier.

## Mandatory runtime performance

**DERIVED** from complete sampled histograms and exact nearest-rank calculations on complete retained raw acquisition cohorts. All three mandatory gates remain 0.25 ms p95.

| Cohort | Steady samples | p95 (ms) | Above gate | Result |
| --- | ---: | ---: | ---: | --- |
| Aggregate charged | 423 | 0.1857 exact | 12 | PASS |
| Positive-offer charged | 99 | 0.2943 exact | 7 | FAIL |
| HUD paint | 4,911 | 0.299 histogram upper bound | 351 | FAIL |

Ordinary paint p95 upper bound was 0.305 ms (3,800 samples). Offer-visible paint was 0.256 ms (1,111 samples). First paint took 637.4421 ms and allocated 97,840 bytes. The first positive offer took 15.6324 ms charged and remains in the steady positive cohort. At rank 95 the charged observation was Refreshed with 0.1695 ms raw presentation, 0.0240 ms native read and 0.0117 ms projection. All 68 positive CacheHits had zero managed bytes in raw preparation, projection and upgrade residual. No samples were overwritten in the work, roster, stored or paint buffers. The seven complete histograms, first-use records, shared-owner charges and the recorded phase and allocation boundaries remain available.

All positive samples had three slots. Positive roster widths were one spell in 31 acquisitions and two in 68. Across all 424 active acquisitions the roster was empty in 3, one spell in 112 and two spells in 309. The mission clock reached 169.2689 seconds. Screenshots display 23 and 20 FPS at their respective instants. The different workloads, frame cadence and first-use costs limit causal comparison with SI-T039. The cause of either threshold failure remains **UNKNOWN**.

## Enemy catalog comparison

**DERIVED** independently using retained rows with a populated scene, excluding the separately reported first active anchor and retaining all active coverage outcomes. Enemy functional work and publication use distinct timing boundaries outside the charged spell cohorts. There is no separate enemy threshold.

| Metric | SI-T039 | SI-T040 |
| --- | ---: | ---: |
| Steady active samples | 759 | 423 |
| Functional p95 (ms) | 0.1759 | 0.2097 |
| Managed bytes p95 | 9,112 | 8,064 |
| Steady maximum (ms) | 0.5542 | 3.2780 |
| Steady maximum bytes | 145,104 | 69,752 |
| First active (ms / bytes) | 12.0294 / 142,528 | 12.7941 / 144,416 |
| Publication totals (ms / bytes) | 0.7627 / 13,160 | 0.7563 / 13,160 |
| Peak registry slots | 198 | 87 |
| Catalog raw rows overwritten | 0 | 0 |

The candidate's functional p95 increased by 0.0338 ms and its p95 allocations decreased by 1,048 bytes in this comparison. The session does not isolate effects of the code change. Rotation arithmetic matched all 424 count-consistent acquisitions (419 partial and 5 full), with at most 16 slots per acquisition. The CSV recorded 207 count-change flags and 49 empty post-run rows across all four type records. A bounded scan, same-size mutations and unknown actor lifecycles limit this evidence.

| Type | Eligible observations | Cached contact observations | Observed maximum HP range | Observed source contact range |
| --- | ---: | ---: | ---: | ---: |
| Crabling | 4,203 | 4,203 | 462–462 | 405–405 |
| FleshCrab | 544 | 544 | 825–825 | 405–405 |
| Tripod | 0 | 0 | — | — |
| Snipjaw | 0 | 0 | — | — |

**OBSERVED** in the retained snapshots. Counts can repeat an actor. Crabling and FleshCrab first guarded witnesses are preserved. Tripod and Snipjaw produced no eligible guarded witnesses. Their actual encounter status, runtime HP and contact are unverified. The catalog retained one observed type in 171 active rows and two in 253. Live wider aggregation, missing contact, exact displayed ordering at Update boundaries and paint-time cache substitution remain unexercised or uncorrelated. The recorded expiration counters establish sampled expiration by age, and post-run clearing was observed in telemetry. Source contact is a cached input prior to target damage processing.

## Existing functionality and evidence limits

Both screenshots show readable FleshCrab and Crabling rows with the recorded HP and contact amounts, and the existing Defense and two-spell display. Talon Slash and Meteor showed approximate shares of 87.8%/12.2% at 01:49 and 83.3%/16.7% at 02:45. Each pair matches compatible samples (three and four matches). Representative age/skew were approximately 541.14/541.14 ms and 504.93/504.93 ms. Exact draw ticks are unknown. One Talon Slash counter decreased by approximately 740.37 and remains signed and unexplained. The spell provider recorded 421 successful stored-stat batches and 49 post-run rows with zero offers. Defense recorded 211 valid Armor/Dodge samples. The owner supplied no offer frame and all sampled owned infusions were None. Upgrade and elemental preview visuals are runtime-unverified.

## Preservation and reproduction

**VERIFIED locally.** After the owner exited, scoped rollback preserved 11 CSVs, removed 230 reviewed files, six markers and three identified runtime additions, and reverified the four asset fingerprints, both interop profiles, the retained candidate binaries and 844 earlier evidence files. The pending 14 R02 paths remain in the main worktree. No new session was started.

Run calculate-session.py, calculate-offer-costs.py, calculate-armor.py and check-rotation.py with the diagnostics directory. Pass phase-observations.json as a second argument to check-recorded-damage.py and check-damage-share.py. Pass the accepted SI-T039 runtime ZIP as a second argument to compare-enemy-catalog.py. The SHA-256 manifest covers every archive payload.

## SI-AR-040 | Partial functional acceptance

Management accepted the validated functional scope at 91/100. Independent verification confirmed both archives, the 11 diagnostic preservation hashes, 12,602 CSV records, all seven analysis outputs and all seven histogram calculations.

Accepted observations cover the Crabling and FleshCrab ranges, readable two-row display, the 16-visit bound, 424 count-consistent rotation checks, all 49 post-run clearing samples and two recorded-damage share comparisons. Tripod and Snipjaw remain runtime-unverified.

Performance acceptance was withheld. Aggregate charged p95 passed at 0.1857 ms. Positive-offer charged p95 failed at 0.2943 ms. HUD paint failed at 0.299 ms histogram upper bound and 0.2987 ms exact raw p95. All 68 positive CacheHits were within budget and allocated zero bytes in raw presentation, projection and upgrade residual. Separately measured enemy functional p95 was 0.2097 ms versus 0.1759 ms in SI-T039. The workload limitations, unresolved attribution and signed counter continuity limitations above carry forward.
