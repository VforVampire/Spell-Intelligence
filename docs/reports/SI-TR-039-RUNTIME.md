# SI-TR-039 | Runtime review

**REVIEW.** A single authorized launch and one normal owner-operated solo mission used Steam build 27205166, plugin assembly 0.29.0.0 and deployment inventory `fbb6d209e293955e7ed6354fff884a9ac950f3c7792cb9709d9796bb03d15757`. Main-menu validation observed a responsive window, 176 preloaded interop assemblies and successful probe registration. Loader evidence preserves the Unity layout, network-prefab and EOS signals and three game null-reference matches. No regeneration, plugin error or generic binding or native fault match was reported.

## Cold comparison signatures

**DERIVED.** Exact second positive acquisition at tick 600087333414, 526.0734 ms after the first, had one owned spell, three offer slots, CacheHit, spell Ready and no supported defense offer. All time and byte totals below are from the complete raw work cohort.

| Interval | ms | Managed bytes |
| --- | ---: | ---: |
| Charged total | 0.0940 | 704 |
| Native offer read | 0.0156 | 160 |
| Raw presentation | 0.0003 | 0 |
| Projection | 0.0012 | 0 |
| Upgrade residual | 0.0007 | 0 |

Projection at the same ordinal took 1.2923 ms / 3,672 B in SI-T034, 1.0360 ms / 3,320 B in SI-T035, 1.0102 ms / 3,320 B in SI-T036, 1.8263 ms / 3,320 B in SI-T037 and 1.1299 ms / 4,024 B in SI-T038. The preceding reports and their pass and fail results remain historical evidence. None of the 86 SI-T039 CacheHits allocated in the projection or residual interval.

**DERIVED.** The first retained transition-backed Armor window starts at positive ordinal 48. The first comparable repeat, ordinal 49 at tick 600526777171, had three slots, one owned spell, unchanged raw text accounting, Ready defense and CacheHit. It took 0.0867 ms charged, 0.0043 ms / 0 B in projection and **0.0038 ms / 0 B in upgrade residual**. The tracker retained one unassociated transition, 112 → 138, from three windows with a recorded baseline. The 00:22 +26 Armor frame and 00:31 Armor 138 frame support the window and visible endpoint. This is the first identifiable comparable repeat in the retained transition-backed record. Other baseline windows, exact card identity inside each periodic sample, exact draw/selection ticks and the isolated tracker time inside residual remain UNKNOWN.

The observed cold cost signatures did not recur in the same intervals in this session. The evidence is consistent with the offline bounded-comparison result. It cannot resolve the causes of all historical managed allocations, native reads, JIT work, GC or scheduling delays.

## Performance and workload

DERIVED from full sampled histograms and exact complete raw acquisition records. The three mandatory gates each use 0.25 ms p95.

| Cohort | Steady samples | p95 ms | Above 0.25 ms | Result |
| --- | ---: | ---: | ---: | --- |
| Aggregate charged | 759 | 0.1205 exact | 10 | PASS |
| Positive charged | 246 | 0.1781 exact | 7 | PASS |
| HUD paint | 23,542 | 0.203 upper bound | 637 | PASS |

Ordinary HUD p95 upper bound was 0.200 ms over 15,951 samples. Offer-visible HUD was 0.206 ms over 7,591. The aggregate optional 0.20 ms target was not met. There were 7,159 overwritten raw paint rows. The complete paint histograms remain intact. Work, roster and stored raw buffers reported no overwrites. Established cohorts retain first-use evidence, shared-owner charges and all seven over-limit positive rows, including the first positive observation (16.3208 ms charged). No offer sample was discarded to improve the result.

Positive coverage was 234 three-slot and 12 two-slot samples, with one owned spell in 73 samples and two in 173. Overall steady widths were 13 zero, 147 one and 599 two. Positive states were 86 CacheHit, 22 Refreshed, 11 Ineligible and 127 NoSupportedOffer. All 24 post-run samples cleared offers. Separate phase and tail tables are in the evidence JSON files.

## Functional observations

- **OBSERVED and DERIVED.** All three visible Talon Slash contributions matched the stored bases and raw inputs. The 00:13 Max HP +100 preview matched all four metrics. The 00:22 Armor offer showed the raw +26 input and no conditional Armor forecast in that frame. The reason at the exact draw tick is unknown.
- **OBSERVED and DERIVED.** Acid and Ice config lines matched the pinned settings and were legible. The Talon Slash owned infusion changed 0 → 6 near the transition. The ordinary HUD returned with the Acid footer. Native augmentation choices used the raw unsupported fallback where observed, and the Smg +25 Damage row showed conditional gain unavailable. Double and mixed infusion results were outside the supplied visual evidence.
- **DERIVED.** The two captured two-spell HUD share pairs match compatible raw counters, at approximately 68.4% / 31.6% and 68.5% / 31.5%. Exact draw ticks are unverified. Three observed decreases remain signed and unexplained.

## Rollback and replay

Scoped rollback after graceful exit retained 11 diagnostic exports and removed 230 reviewed files, six markers and three identified runtime additions. The four game asset fingerprints, two interop profiles and 808 historical evidence files were reverified.

The bundled Python analyses reproduce from the diagnostics directory. For cold signature analysis, also pass `evidence/historical-replay.json` and `evidence/phase-observations.json` in that order. For infusion analysis, also pass the phase transcript and `evidence/element-preview-evidence.json`. Coverage, share and recorded counter analyses take the directory and phase transcript. Projection frame analysis takes the transcript only. The manifest covers all payload files.
