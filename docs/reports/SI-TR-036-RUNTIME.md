# SI-TR-036 | Runtime review

**REVIEW — two gates passed and the positive-offer gate failed.** One authorized Steam launch and one owner-operated solo mission, Steam build 27205166, plugin 0.26.0.0. The launch used the reviewed build-a DLL and complete deployment inventory `a6dd36543e61fd9732e645d50fd2e79129122cb0617bc5044fb0f6af16131b9e`. The main-menu gate confirmed a responsive window, 176 preloaded interop assemblies and probe registration. The retained loader summary records Unity serialization, network-prefab and EOS parameter signals. Their causes and broader effects remain UNKNOWN.

## Performance

DERIVED nearest ranks from the preserved full sampled histograms. The exact raw acquisition p95 values in parentheses use the same complete steady cohorts. The threshold is 0.25 ms for each mandatory gate.

| Cohort | Steady samples | p95 upper bound, ms | Above threshold | Outcome |
| --- | ---: | ---: | ---: | --- |
| Aggregate charged acquisition | 430 | 0.144 (0.1431 exact) | 8 | PASS |
| Positive-offer charged acquisition | 83 | 0.264 (0.2636 exact) | 5 | FAIL |
| HUD paint | 13,324 | 0.198 | 267 | PASS |
| Ordinary HUD paint | 10,757 | 0.202 | 238 | Diagnostic |
| Offer-visible HUD paint | 2,567 | 0.178 | 29 | Diagnostic |

All 83 positive observations had three offer slots. Positive roster widths 1 and 2 account for 45 and 38 observations. The aggregate widths 0, 1 and 2 account for 3, 131 and 296 observations. No raw work, roster, stored or paint observations were overwritten. Outputs preserve the first-use records, the accepted first-active exclusion and the first positive offer in the steady positive-offer cohort. The first positive offer cost 11.5629 ms charged. Its offer read, raw presentation, projection and residual cost 3.0924, 1.9092, 6.2062 and 0.2241 ms respectively. Thirty post-run rows cleared offers.

Positive-offer phase p95s were 0.0494 ms for offer read, 0.0262 ms for raw presentation, 0.0042 ms for projection and 0.0016 ms for residual. Projection status counts were 48 CacheHit, 7 Refreshed, 4 Ineligible and 24 NoSupportedOffer. For cache hits, charged p95 was 0.1431 ms and projection p95 was 0.0027 ms. Cache hits still included a 1.1186 ms charged observation with 1.0102 ms and 3,320 managed bytes in projection. The instrumentation measures that phase as a whole. Causes of this tail and of the historical SI-T034/SI-T035 tails remain UNKNOWN.

SI-T035 historically measured 1.1795 ms positive-offer exact p95 and 0.251 ms HUD upper-bound p95. SI-T036 used a different natural workload and a smaller maximum roster. The observed improvements do not isolate the effect of a code change. The native label work is within the whole HUD paint interval. The cached block preparation is within whole spell presentation. The managed replay modeled 311 unchanged displays with zero allocated bytes and 114 changed displays with 92,712 allocated bytes. Those intervals include all spell-presentation work and cannot isolate the extra combined string. The isolated managed stress benchmark remains in the SI-T036 source review.

## Functional evidence

- **OBSERVED** Two owned spells, Talon Slash and Hex Bomb, rendered legibly without visible clipping in the submitted frames. Ordinary rows reappeared after offers and the captured two-row spacing was readable. The overlay uses the internal fallback name `BombLauncher` for the game's **Hex Bomb**. Exact drawing ticks, measured native label counts, missing-detail blank spacing, larger rosters, and independent expiry/fallback transitions remain unverified visually.
- **DERIVED** Three visible nominal contributions reconcile with supplied stored bases and card inputs. Talon Slash gives +0.1125 cast rate and +13.8 damage, and Hex Bomb gives +22.35 damage. The mixed offer image shows a target contribution marked unavailable and a raw-only size input. Exact same-update input selection for that draw remains unknown. All 83 positive samples reported no supported defense offer. Armor and Max HP projection rendering were unexercised this session.
- **DERIVED** Nearby raw counter samples reproduce the native and compact totals for Talon Slash (72,195 and 72.2k) and Hex Bomb (6,923 and 6.9k). All three captured approximate share pairs match complete compatible sample sets under the three-second freshness and two-second skew limits. The two-spell model reports 292 available rows and four missing. It does not resolve exact drawing ticks. Two signed decreases were preserved. Counter identity and decline causes remain UNKNOWN.
- **OBSERVED** The mission used two naturally obtained spells. Further roster widths, new faults, offer compositions and upgrade outcomes were outside captured coverage.

## Rollback and reproduction

The scoped rollback followed graceful exit. It retained 11 diagnostic exports and removed 230 reviewed files, six markers and three verified runtime artifacts. The original game fingerprints including all four pinned assets, both interop profiles, preserved build artifacts and 700 historical evidence files were verified after rollback. See `evidence/rollback-summary.json`, `evidence/preservation.json` and the complete SHA-256 manifest.

Run the bundled Python tools with the diagnostics directory. `calculate-session.py` uses `calculate-raw-tail.py` and the histogram reader. `calculate-armor.py`, `calculate-offer-costs.py` and `check-rotation.py` take the directory alone. `check-recorded-damage.py`, `check-damage-share.py` and `check-session-coverage.py` also take `evidence/phase-observations.json`. The captured session ends at REVIEW, with performance acceptance outstanding.
