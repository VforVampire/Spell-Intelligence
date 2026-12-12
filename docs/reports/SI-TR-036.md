# SI-TR-036 | Focused performance recovery

**Status** — REVIEW. Candidate 0.26.0.0, Steam build 27205166, based on SI-T035 commit `6ddb8d5fb47390a82c8add5c1a6e22983c39eb82`. The native runtime performance of this candidate is UNKNOWN. SI-T035's functional acceptance and failed performance gates still apply to that baseline.

## Historical replay

The measurements below are DERIVED via independent nearest-rank replay of the complete sampled histograms from the three accepted build-27205166 runtime archives. The SI-T035 positive-offer histogram's nearest rank is in its overflow bin, so the table uses the exact p95 from the complete raw positive-offer cohort. Archive and diagnostic identities, first-use records, allocation totals, loss counters and workload widths are listed in `evidence/historical-performance.json` and checked by `evidence/replay_performance.py`.

| Runtime | Aggregate charged p95 (ms) | Positive-offer charged p95 (ms) | HUD paint p95 (ms) | Positive-offer samples over 0.25 ms |
| --- | ---: | ---: | ---: | ---: |
| SI-T033-R01 | 0.110 PASS | 0.217 PASS | 0.192 PASS | 7 / 143 |
| SI-T034 | 0.127 PASS | 0.428 FAIL | 0.227 PASS | 3 / 58 |
| SI-T035 | 0.195 PASS | 1.1795 FAIL | 0.251 FAIL | 15 / 64 |

SI-T035 ordinary paint had a 0.252 ms p95 upper bound (963 of 18,412 over 0.25 ms). Offer-visible paint had a 0.224 ms upper bound (59 of 1,986 over). The full paint histogram includes all 20,398 steady observations, including 4,015 paint observations displaced from the raw buffer. The complete spell-work cohort had zero raw overwrites. The 64 positive-offer observations included the first positive offer and covered roster widths 1, 2 and 3 with 13, 48 and 3 observations respectively. Positive-offer phase p95 values were 0.3208 ms for offer read, 0.1707 ms for raw presentation, 0.0172 ms for projection and 0.0082 ms for upgrade residual. Percentiles of individual phases cannot be summed.

| SI-T035 charged (ms) | Projection status | Offer read / raw presentation / projection / upgrade residual (ms) | Dominant-phase managed bytes |
| ---: | --- | --- | ---: |
| 13.9161 | First positive, Refreshed | 4.6495 / 1.8768 / 6.9369 / 0.2507 | 19,408 projection, 69,432 offer read |
| 1.8274 | CacheHit | 0.0170 / 0.0005 / 0.0036 / 1.7444 | 2,448 residual, zero projection |
| 1.2996 | Refreshed | 0.0331 / 0.0339 / 1.1417 / 0.0022 | 30,176 projection |
| 1.1795 | NoSupportedOffer | 0.7795 / 0.2685 / 0.0009 / 0.0019 | 8,648 offer read, 2,624 raw presentation |
| 1.1451 | CacheHit | 0.0190 / 0.0011 / 1.0360 / 0.0081 | 3,320 projection |

The first positive sample traversed several first-use paths and stays in the steady positive-offer cohort. The residual-heavy cache hit differs from the projection-heavy cache hit. The measured residual includes Armor transition observation and associated bookkeeping. Its historical time and bytes cannot be assigned to a particular call. A projection cache hit establishes that the formatted variant was reused, while the measured phase also includes rebuilding and validating its current inputs and comparing them against the cache. A refresh formats text. The unsupported-offer sample spent most of its measured time before projection. The retained evidence cannot isolate JIT, GC or scheduling interruptions, and it does not establish a cause for the historical regression or implicate recorded-damage acquisition.

## Changes and constraints

- **Offer read.** For ordinary spell-stat, character-stat and infusion descriptors, reuse the already established exact class check before creating the typed interop wrapper. VERIFIED against the pinned generated `Runtime.dll`, `Il2Cppmscorlib.dll` and loader interop assembly. The typed pointer constructors only forward through the wrapper chain to handle creation. The original list item stays rooted through descriptor extraction. This removes the repeated object-class and assignability checks inside `TryCast` for these exact classes. Native list and descriptor calls remain necessary for freshness, ownership and ordered final verification. Typed wrappers may still allocate. No descriptor, native address, or roster target is retained across updates.
- **Upgrade residual.** Reject non-Armor offers and closed states with no Armor baseline before evaluating a defense sample. An Armor offer still requires its original inputs and lifecycle validation. A non-Armor offer, invalid state, or mismatched identity still clears any prior transition window. Projection keys, arithmetic, supported identifiers and same-update target gating remain intact.
- **Ordinary spell paint.** Prepare a multiline block during measured spell presentation when at least two spells are shown and no positive offer is being acquired. At a valid paint, this replaces up to eight spell-row calls with one, separately from the heading and infusion configuration. Text, padding for rows without detail, column, top and vertical budget are preserved. Unity's actual multiline pitch, transitions and clipping across scales require visual runtime confirmation. The cached block expires at the first applicable row or displayed-share deadline. Paint then selects the existing independently aged row strings. This preserves the five-second stored-detail limit, the three-second share freshness and the two-second inter-sample skew requirement. Paint does not build text, and unchanged visible content reuses the cached string. A changed ordinary block allocates one additional combined string. Existing GUIContent initialization and text updates retain their original measurement boundaries.
- **Timing and behavior.** There are no new per-sample timing stamps. Offer read, raw presentation, Stage B, spell presentation, projection and residual maintain their accepted boundaries and shared-owner allocation/time charging. Acquisition cadence, ordinary rotation, offer-target sampling, complete-roster shares, signed differences and conditional spell/defense projections remain covered by the offline suites. Automatic effective Damage and Cast Rate, counter identity continuity and any rolling rate remain unresolved.

## Offline checks

The fixtures ran under .NET 10 Release with tiered compilation disabled. Each median uses seven warmed batches of 30,000 operations on the same host. These are DERIVED managed fixture measurements, and they exclude Unity GUI calls, native wrappers and acquisition. The deliberately changing input is a stress case for text allocation. The compact HUD case uses a three-spell roster; regression tests also exercise eight spell rows and four offer slots.

| Fixture | SI-T035 ns/op | SI-T036 ns/op | SI-T035 → SI-T036 bytes/op |
| --- | ---: | ---: | ---: |
| Non-Armor transition observation | 46.7 | 13.5 | 0 → 0 |
| Stable three-spell display preparation | 77.1 | 86.4 | 0 → 0 |
| Changing three-spell display preparation | 1,771.4 | 2,019.3 | 688 → 1,116 |
| Warm mixed-offer raw presentation and projection cache hit | 56.6 | 57.0 | 0 → 0 |
| Mixed-offer raw presentation and projection refresh | 4,406.9 | 4,452.7 | 2,916 → 2,916 |

The stable cache-hit fixture gives no basis for removing the per-update validation that precedes cache selection. It does not reproduce the anomalous runtime allocations. Warmed changed text and native paint must be considered together in the next review. Reproduce with `evidence/benchmark.py`, a git archive of the accepted base, this source tree and the existing .NET SDK. `evidence/offline-benchmark.json` contains the individual batches.

Twelve .NET offline suites and six Python tests passed. Tests cover zero allocations after warming stable presentation, row and share expiry at paint, roster invalidation, the offer-visible fallback, maximum layout counts and the existing timing/byte partition. Two independent Release/net6.0 outputs built under SDK 10.0.400 matched byte for byte. See `evidence/build-evidence.json` for DLL/PDB identities and all 39 source digests, and `manifest.json` for package integrity. The preserved interop-c inventory was verified before SDK execution.

## Proposed runtime validation

After separate deployment and launch approvals, run one normal owner-operated solo mission with unrestricted natural spell acquisition. Use the accepted diagnostics and isolated matching profile. Capture a representative ordinary pause HUD with several spells and an offer HUD, including successive spell acquisition when observed. Compare compact totals and approximate shares with native panels and compatible counters. Check ordinary and offer-visible alignment, clipping, changeover back to the spell block, and suppression after detail/share expiry. Confirm retained supported, unsupported and unavailable projection behavior as offers naturally occur. Any workload or visual case absent from the single session remains unverified.

Report all three mandatory p95 gates independently at **0.25 ms** for aggregate charged acquisition, positive-offer charged acquisition and HUD paint. Use complete sampled histograms and established nearest-rank cohorts. Preserve the first-use anchors, include the first positive offer per the accepted rules, record raw-buffer losses and resolve histogram overflow with exact raw p95 only when the cohort is complete. Report positive-offer counts, offer slot counts, distinct roster widths and observations at each width, ordinary versus offer-visible paint, and sample frequencies. Inspect acquisition charging and all phase partitions for both time and bytes. Report cache hits, refreshes, unsupported/ineligible cases, changed versus unchanged presentation where observable, and remaining tails separately. Preserve workload gaps and attribution uncertainty. Use graceful exit and the existing scoped rollback with fingerprint and historical evidence checks. No upgrades, faults, roster compositions or repeat sessions are forced.
