# SI-TR-037 | Runtime review

**REVIEW.** All mandatory gates passed in one owner-operated solo mission, Steam build 27205166, plugin 0.27.0.0. Deployment inventory SHA-256 was `96d06edb65ab29bb338b4e7222d34c78ec3a50d53ea380ec14d242db62f559a2`. The main-menu check found a responsive game window, 176 preloaded interop assemblies and the expected plugin. The sanitized loader summary preserves Unity serialization, network prefab, EOS and two game null reference signals. No plugin error or generic binding or native fault match was recorded.

| Mandatory cohort | Steady samples | p95 ms | Above 0.25 ms | Result |
| --- | ---: | ---: | ---: | --- |
| Aggregate charged | 230 | 0.2037 exact, 0.204 histogram upper bound | 7 | PASS |
| Positive-offer charged | 80 | 0.1906 exact, 0.191 histogram upper bound | 3 | PASS |
| HUD paint | 7,116 | 0.235 histogram upper bound | 280 | PASS |

DERIVED nearest ranks use the complete sampled histograms and complete raw acquisition cohorts. Ordinary paint p95 upper bound was 0.245 ms over 4,673 samples. Offer-visible paint was 0.212 ms over 2,443 samples. The optional 0.20 ms HUD target failed. No work, roster, stored or paint raw-buffer overwrite was recorded. Histograms and raw rows retain first-use and shared-owner accounting, the accepted first-active exclusion and the first positive offer. All 31 post-run samples cleared offers.

The positive cohort contained 80 three-slot observations, 49 with one owned spell and 31 with two. The aggregate steady cohort contained 3 zero-width, 139 one-width and 88 two-width observations. There were 58 projection CacheHit, 7 Refreshed and 15 NoSupportedOffer samples. Raw presentation allocated zero bytes across 74 positive rows, with p95 0.0013 ms. The six allocating rows totaled 25,400 bytes, including the first positive offer. Allocation cohorts describe measured phases. They neither establish descriptor equality nor isolate string costs.

The first positive offer took 23.1431 ms charged, including 12.6472 ms offer read, 2.1971 ms raw presentation, 7.3249 ms projection and 0.7566 ms upgrade residual. A CacheHit took 4.2263 ms charged, including 1.8263 ms and 3,320 bytes in projection and 2.2880 ms and 2,960 bytes in residual. Its raw presentation allocated zero bytes. The NoSupportedOffer tail took 2.2827 ms charged, including 2.1273 ms offer read. The preceding SI-T036 positive-offer p95 was 0.2636 ms. The natural workloads differed. The causes of historical tails and the effect of any one change remain UNKNOWN.

## Visual and functional evidence

- OBSERVED two-spell HUD was readable after offer closure. Recorded damage was displayed as 31.4k for Talon Slash and 163 for Vengeful Sprout, which used the fallback HUD label `Plant`. Hex Bomb naming remained unexercised.
- DERIVED nearby compatible raw counters of 31,375.596 and 163 reproduce the approximate 99.5% and 0.5% shares. Representative age and skew were each 500.6169 ms. Exact drawing tick remains UNKNOWN. One signed decrease was retained, with its cause unresolved.
- DERIVED three nominal spell contributions matched the visible results. All seven Armor projection metrics for +26 and all eight Max HP metrics across +100 and +200 matched. These projections describe conditional inputs. No Armor transition with an observed outcome was retained. The new-spell screen used the observed unsupported-choice fallback.

## Preservation and reproduction

After graceful exit, scoped rollback retained 11 diagnostic exports and removed 230 reviewed files, six markers and three identified runtime additions. The four game asset fingerprints, original game files, both interop profiles, approved artifacts and 736 historical files were reverified.

Run the bundled Python analyses against the diagnostics directory. Supply `evidence/phase-observations.json` as the second argument for coverage, recorded damage and share analysis, or as the only argument for defense projection frame analysis. The manifest covers every payload file.
