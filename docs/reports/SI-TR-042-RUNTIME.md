# SI-TR-042 | Runtime review

**REVIEW** · 2026-12-13 Europe/Istanbul. One authorized launch and one owner-operated solo session used Steam build 27205166 and probe 0.31.0.0. The complete deployment inventory SHA-256 was adb3db124d41e240c165ccdd937897c1de452830234cac0af4edddaacbde81bd. The menu gate observed one plugin load, 176 preloaded interop assemblies and a responsive window. The sanitized loader log retains the Unity layout, prefab and EOS signals. It recorded zero generic binding/native fault matches, interop regeneration messages and probe error lines.

## Performance and workload

**DERIVED** from the complete histograms and retained raw rows. All mandatory gates use 0.25 ms p95.

| Established cohort | Steady samples | p95 (ms) | Above 0.25 ms | Result |
| --- | ---: | ---: | ---: | --- |
| Aggregate charged | 346 | 0.1256 exact | 7 | PASS |
| Positive-offer charged | 62 | 0.2281 exact | 3 | PASS |
| HUD paint | 10,758 | 0.238 upper bound (0.2377 exact) | 445 | PASS |

The optional 0.20 ms HUD target was not met. Established ordinary paint (offers hidden) was 0.243 ms upper bound over 8,842 samples. Offer-visible paint was 0.215 ms upper bound over 1,916. These cohorts are distinct from the detail visibility split. There were no raw paint, work, stored or roster overwrites. The first positive offer (11.9435 ms charged) remains in its established cohort. Positive samples had 59 three-slot and 3 two-slot presentations, with one spell in 18 and two in 44. The 347 active acquisitions included 4 empty, 97 one-spell and 246 two-spell rosters. All 35 positive CacheHits were within budget with zero raw-presentation, projection and residual allocations. Mission time reached 140.35622 s.

| Descriptive detail boundary | Steady samples | p95 upper bound (ms) | Steady bytes / allocating rows | First use (ms / B) |
| --- | ---: | ---: | ---: | ---: |
| Detail-hidden full paint | 6,728 | 0.195 | 23,528 / 3 | 170.5927 / 97,776 |
| Detail-visible full paint | 4,030 | 0.270 | 2,632 / 1 | 3.1563 / 2,632 |
| Isolated detail draw | 4,029 | 0.047 | 0 / 0 | 3.0174 / 2,632 |
| Armed preparation, panel inactive | 977 | 0.149 | 0 / 0 | 0.2550 / 6,696 |
| Armed preparation, panel active | 259 | 0.224 | 560 / 1 | 4.2882 / 42,328 |

The detail-visible full-paint subgroup exceeded the 0.25 ms reference value. It is descriptive and does not replace the mandatory aggregate gate. Its first visible paint remains included in steady full-paint, while isolated draw excludes its own first sample. Subgroup p95 differences cannot be added or interpreted as an isolated cost. Isolated-detail stopwatch and allocation probes sit inside the enclosing full-paint boundary. Histogram publication occurs afterward. Armed preparation includes polling, presentation and content binding. Observer overhead was not independently calibrated, and no correction was applied. Callback gaps were 16.665/18.035 ms median/p95. Continuous FPS and input focus were not recorded. SI-T040 and SI-T041 failed gates remain valid historical evidence.

## Detail activation and functional scope

**OBSERVED** owner report: the interface looked as expected, followed by normal exit. No screenshot was supplied. External marker creation and removal were recorded at approximately 04:34:14.159 and 04:35:21.125 TRT. **DERIVED** from the raw paint UTC anchor, first visible paint was approximately 0.546 s after opening and the last visible paint was approximately 0.765 s after removal. Hidden frames preceded and followed the approximately 67.19 s visible span. Both transitions are supported by telemetry. Exact focus transitions and visual layout, clipping, expiry and unavailable-estimate fallback remain unverified.

**DERIVED** example during the visible interval, spell and enemy snapshots matched at tick 929781435051 and the compatible defense snapshot was 266.629 ms earlier. The same run, scene and full player ownership tuple passed the relevant checks. The Crabling source ranged 405–405 and Armor was 112. Float32 arithmetic yields about 258.78 at the isolated armor stage. The data support this conditional estimate. The exact text that was drawn and actual HP loss were not recorded.

The separate enemy functional p95 was 0.1806 ms and 3,440 B, compared with 0.1759 ms and 9,112 B for SI-T039. Publication totaled 0.7914 ms and 12,376 B. All 347 count-consistent rotation checks passed and the 16-visit maximum held. The catalog observed at most two types, with Crabling 462 HP / 405 cached contact and FleshCrab 825 HP / 405 cached contact. Tripod and Snipjaw produced no eligible witnesses and wider live type aggregation remains unverified. All 75 post-run catalog rows were empty and all 76 post-run spell samples cleared offers. The retained spell and defense evidence includes 172 valid Armor/Dodge rows. One decrease of 148.1328125 was retained for Talon Slash. Its cause and continuous counter identity remain unknown. Recorded damage, elemental and upgrade visuals were not separately captured.

## Rollback and reproduction

**VERIFIED locally.** Rollback preserved 12 diagnostic CSVs and the marker-change log, removed 230 reviewed files and three positively identified runtime additions, removed six diagnostic markers and the detail arm marker, and verified the open marker was absent. Four game-asset fingerprints, both reference profiles, reviewed artifacts and 911 previous evidence files were reverified. Pending R02 changes were preserved.

Run the packaged replay tools against diagnostics. Calculate-session.py invokes calculate-raw-tail.py. Pass evidence/phase-observations.json as the second argument to the two counter/share checks, the accepted SI-T039 runtime ZIP to compare-enemy-catalog.py, and evidence/detail-control-events.jsonl to check-intelligence-detail.py. The manifest covers all archive payloads.

## SI-AR-042 | Scoped runtime acceptance

Management accepted the validated runtime scope at 96/100 after independent verification of the runtime archive, 38 manifest entries, 12 diagnostic preservation hashes, 18,256 CSV records, eight replay outputs and all twelve histogram cohorts.

The mandatory aggregate charged, positive-offer charged and HUD paint p95 gates passed at 0.1256 ms, 0.2281 ms and 0.238 ms upper bound. Detail-hidden and detail-visible full paint were 0.195 ms and 0.270 ms upper bounds. The visible subgroup exceeded the reference budget. Isolated draw was 0.047 ms upper bound with zero managed allocation in all 4,029 steady samples. All 35 positive CacheHits met the charged budget.

External activation and collapse were accepted. Independently matched source contact 405 and Armor 112 yield 258.7822265625 at the isolated armor stage. Displayed text, visual layout, clipping, expiry and unavailable-estimate fallback remain visually unverified. Tripod and Snipjaw remain runtime-unverified. Historical performance failures, workload and attribution limitations, and the unresolved signed counter discontinuity carry forward.
