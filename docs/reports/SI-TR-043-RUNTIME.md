# SI-TR-043 | Runtime review

One owner-operated solo mission on Steam build 27205166 used the preserved SI-T043 build-a candidate, v0.32.0.0. The approved DLL, PDB and inventory identities are recorded in the rollback receipt. Rollback verified the original game root, preserved all 949 historical evidence files and removed 230 deployed files, six diagnostic markers, the detail arm marker and three scoped runtime byproducts. The operator had already removed the open marker through the close command. The loader confirmed the pinned interop preload and plugin startup. The sanitized log retains a game NullReference marker and other loader/game warnings without attributing them to the plugin.

## Performance

DERIVED from complete sampled histograms. With raw rows overwritten, the complete-cohort p95 is reported as a histogram upper bound. The third column compares the applicable established cohort or descriptive workload with 0.25 ms.

| Cohort | p95 upper bound, ms | Result | Steady observations |
| --- | ---: | --- | ---: |
| Aggregate charged | 0.118 | PASS | 993 |
| Positive-offer charged | 0.224 | PASS | 171 |
| All HUD paint | 0.239 | PASS | 30,822 |
| Detail-hidden full paint | 0.195 | Within reference | 9,814 |
| Detail-visible full paint | 0.255 | Above reference | 21,008 |
| Isolated detail draw | 0.021 | Descriptive | 21,007 |
| Hidden preparation | 0.178 | Descriptive | 247 |
| Open preparation | 0.267 | Descriptive | 1,355 |

The optional 0.20 ms all-paint target failed. SI-T042 open full paint and isolated-draw upper bounds were 0.270 and 0.047 ms in a different workload. The retained SI-T042 summaries do not isolate equivalent closed polling observations, so preparation incidence and percentile differences do not establish an improvement. Live observer overhead was not isolated by an observer-on/off run. Preparation windows, draw timing, managed allocations and first-use records are retained separately. One steady isolated draw allocated 11,368 bytes, and the first isolated draw took 2.8475 ms and allocated 2,744 bytes. Open preparation recorded 1,564,168 steady managed bytes over 347 allocating measurements. Hidden preparation had zero steady managed bytes.

The first positive offer (17.8737 ms, 142,296 B) remains in the positive cohort. The export lost 14,439 raw paint rows and 28 sampled active spell rows. The complete histograms remain available. The offer phase summary covers 164 of 171 positive rows. All 61 retained positive CacheHits were within budget, with zero raw presentation, projection and residual managed bytes. The 22 retained refreshed projection rows had 0.2821 ms charged p95. Costs are preserved with their original phase boundaries and without historical causal attribution. No shared-owner charge occurred in the retained positive phase rows.

## Observed presentation and lifecycle

- The enemy images show Crabling at 462 and FleshCrab at 825 observed maximum HP, source contact 405, and a displayed conditional armor-only estimate of 258.78 at Armor 112. Applying the accepted Float32 formula to the displayed inputs yields 258.7822265625 (DERIVED). Actual HP loss depends on other combat stages. The one-row and two-row images show row substitution, but exact expiry attribution and unavailable-estimate fallback were not visually isolated.
- The spell slot 1 images show Talon Slash L9 and seven stored values with calculation modes. Damage 138, Cast Rate 0.75, Range 2 and Lifetime 0.5 use PercentAdd, Size 3 uses PercentAddLogarithmic, and Critical Chance 10% and Critical Damage 150% use Flat. These values and modes match retained Stage B observations for this spell. Effective values, other detail slots and projectile count were not visually verified.
- The element slot 1 image shows Talon Slash L11 with owned Acid, configured duration 3 s and resistance input 0.5. The retained roster reports owned infusion ID 6. The panel labels the values as configured inputs and separates ownership from cast payload and realized damage. Double/mixed comparisons were not visually exercised.
- The view blocks are readable at the captured 1920×1080 layout, including during upgrades, infusion offers and ordinary combat. Wider layout and other safe-area configurations were not exercised. The images show Hex Bomb naming and two- and three-spell recorded shares. For example, 370.6k, 49k and 17.7k imply approximately 84.7%, 11.2% and 4.0% from rounded totals, consistent with the 84.7% / 11.2% / 4.1% display to within 0.1 percentage point. Counter continuity remains unresolved. The Hex Bomb cast-rate and maximum-HP conditional offer lines and the Ice/Acid configuration previews are readable in the supplied captures.
- The close marker was issued at 22:21:16.884 Istanbul time. The first subsequent hidden paint was at 22:21:17.383, followed by 667 consecutive hidden samples including that first paint. Collapse is OBSERVED from telemetry. A post-close screenshot was not captured. The retained trace includes 10,701 Spell and 5,016 Element paints. Early Enemy view paint rows were overwritten and its exposure is supported by selector records and screenshots.
- The guarded catalog history records 851 eligible Tripod observations. Its first witness has an identified enemy, hitbox, health receiver and network ID, 1500 maximum HP and source contact 405. The compact HUD shows Tripod. Snipjaw had zero eligible observations. Three types coexisted in 374 retained catalog samples. The retained catalog reached the 16-visit bound and cleared in all 58 post-run samples. Separate enemy functional p95 was 0.1726 ms and 3400 B across 966 active samples. The catalog raw buffer lost 148 rows.
- Captures show 60 FPS at those instants. The retained paint callback cadence was 16.664 ms median and 18.250 ms p95. Neither measure establishes continuous game frame rate or causes of prior performance differences.

All previous run failures and the SI-T042 open-panel limitation remain part of the historical record. This package is for REVIEW.
