# SI-TR-038 | Runtime review

**REVIEW.** One authorized Steam launch and one owner-operated solo mission on Steam build 27205166, plugin assembly 0.28.0.0. The complete deployment inventory SHA-256 was `74bfc61363628042611907625343c6bb9040dfb15b56bb8be362d30f2199ad0a`. The main-menu check confirmed the responsive window, 176 preloaded interop assemblies and probe registration. The loader retained Unity layout, network-prefab and EOS signals. No regeneration, probe error or generic binding/native fault match was observed.

## Elemental and functional evidence

- **OBSERVED at mission 01:42.** The native Talon Slash infusion cards offered Ice and Acid. The right-edge HUD showed Ice → Ice and Acid → Acid, with `Chill 4s, input x0.001` and `Acid 3s, resist input 0.5`. Both summaries and result identities match the pinned build-27205166 configuration. The two rows and two detail lines were legible without visible wrapping, clipping or overlap in the submitted frame.
- **OBSERVED and DERIVED.** The next image shows the ordinary two-spell HUD, Talon Slash with Acid and an `Acid duration 3s` footer. Twenty-five nearby two-offer acquisitions co-occurred with Talon Slash owned without an infusion. The next corresponding roster sample changed its owned ID from 0 to 6. Counts and owned IDs support the visual sequence. Exact draw ticks, per-slot descriptors in telemetry and realized effect outcomes remain UNKNOWN. The image supplies configured inputs without establishing hit damage, actual resistance change or live duration.
- **DERIVED.** A representative compatible pair of counters, 83,539.11 and 6,779.401, reproduces the displayed approximate shares of 92.5% and 7.5%. Sample age and skew were both 528.0068 ms in that pair. Exact draw tick remains UNKNOWN. One signed recorded decrease was retained on type 2, with no cause assigned.
- **Coverage.** This runtime confirms two uninfused core previews and a return to the ordinary two-spell HUD. Doubled Fire or Dark, supported mixed elements, unsupported-combination fallback, a same-panel mixture with stat projections, larger layouts, Vengeful Sprout and Hex Bomb naming, and native counter-panel correspondence were not visually exercised. Telemetry recorded eight defense-ready positive samples. No submitted frame establishes the displayed defense or ordinary spell projection values, and no Armor transition outcome was retained.

## Performance

DERIVED nearest ranks from complete sampled histograms, with exact raw steady acquisition values where shown. The threshold is 0.25 ms p95 per mandatory cohort.

| Mandatory cohort | Steady samples | p95 ms | Above threshold | Outcome |
| --- | ---: | ---: | ---: | --- |
| Aggregate charged acquisition | 494 | 0.1678 exact, 0.168 histogram upper bound | 13 | PASS |
| Positive-offer charged acquisition | 95 | 0.8873 exact, 0.888 histogram upper bound | 8 | FAIL |
| HUD paint | 11,334 | 0.226 histogram upper bound | 391 | PASS |

Ordinary paint p95 upper bound was 0.234 ms over 9,051 steady samples. Offer-visible paint was 0.188 ms over 2,283 samples. The optional 0.20 ms aggregate HUD target failed. No work, roster, stored or paint raw-buffer overwrite was recorded. The established first-active exclusion and first-use measurements are preserved. The first positive offer stays in the positive cohort. All 24 post-run samples cleared offers.

There were 70 three-slot and 25 two-slot positive observations. Positive roster widths 1 and 2 accounted for 24 and 71 observations. Overall steady roster widths 0, 1 and 2 accounted for 3, 104 and 387. Positive projection states were 35 CacheHit, 13 Refreshed, 11 Ineligible and 36 NoSupportedOffer. Shared-owner charges appear in 46 positive rows. Raw presentation allocated zero bytes in 82 positive rows, with p95 0.0010 ms. The remaining 13 rows allocated 33,024 bytes, including the first positive offer. These categories describe allocation observations and do not establish descriptor equality.

The first positive offer took 16.6003 ms charged, including 6.0012 ms offer read, 2.2543 ms raw presentation and 8.0002 ms projection. Two CacheHit observations took 1.7620 ms and 1.2459 ms charged. The former included 1.6786 ms and 2,448 bytes in the upgrade residual. The latter included 1.1299 ms and 4,024 bytes in projection. The rank-defining 0.8873 ms two-slot NoSupportedOffer row is compatible with the infusion observation window. It included 0.4681 ms offer read and 0.3149 ms and 5,808 bytes of raw presentation. Timing attribution is to the measured phase, with no finer string or descriptor attribution available. The causes of these costs and the difference from the SI-T037 workload remain UNKNOWN. The positive-offer failure is retained as such.

## Preservation and reproduction

After graceful exit the scoped rollback retained 11 diagnostic exports and removed 230 reviewed files, six markers and three positively identified runtime additions. The original game files and four pinned asset fingerprints, both interop profiles and 772 historical evidence files were reverified.

The bundled Python tools reproduce the retained histograms, costs, coverage, replayed shares, counter data and infusion checks. The infusion tool takes the diagnostics directory, `evidence/phase-observations.json` and `evidence/element-preview-evidence.json`. The share, counter and coverage tools take the directory and phase transcript. Other analyses take the diagnostics directory. The manifest covers all payload files.
