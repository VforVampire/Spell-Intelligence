# SI-TR-037 | Targeted offer performance recovery

**REVIEW.** Candidate 0.27.0.0, Steam build 27205166. Baseline `a7f8f63cc05cce0a1b751859c35e6ec3d65a1f1e`. Candidate runtime performance is UNKNOWN.

## Accepted runtime evidence

The replay independently verified the SI-T036 runtime archive, all 44 manifest entries and all seven timing cohorts. DERIVED charged acquisition p95 was 0.1431 ms overall and 0.2636 ms for 83 complete steady positive-offer samples. HUD paint p95 was bounded above by 0.198 ms. The positive-offer gate failed. The expensive observations, first positive offer included, were:

| Charged ms | State | Largest relevant interval | Bytes in that interval |
| ---: | --- | --- | ---: |
| 11.5629 | First positive / Refreshed | Projection 6.2062 ms | 18,000 |
| 1.1186 | CacheHit | Projection 1.0102 ms | 3,320 |
| 0.6312 | NoSupportedOffer | Offer read 0.4702 ms | 1,936 |
| 0.2647 | Refreshed | Raw presentation 0.1627 ms | 504 |
| 0.2636 | Refreshed | Raw presentation 0.1505 ms | 512 |

The final two samples target the raw formatting path. Their allocation and timing intervals include descriptor comparison, formatting, text assembly and cache invalidation. The evidence does not isolate these costs. The expensive CacheHit followed the first positive refresh. CacheHit indicates reuse of a built variant after current input validation and key comparison. Ordinary warmed managed replay of the same cache path in SI-T036 allocated zero bytes. The historical sample cannot attribute its 3,320 bytes to a particular managed operation or establish a JIT, GC or scheduling cause.

## Changes and checks

- Raw stat rows render the invariant amount directly into a bounded span. Small exactly integral values use integer formatting with the same sign convention. Fractional and larger values use the original numeric format. Fallback stat IDs are formatted into the output row without a temporary display-name string. Single-row snapshots reuse the row as the complete text. Multi-row snapshots still combine per-row cached strings. Full descriptor identity, eligibility, projection arithmetic and cache invalidation continue to govern each sample.
- Both offer and roster presentation use **Hex Bomb** for spell ID 9, corroborated by the accepted upgrade card and native spell panel. The diagnostic type identity remains `BombLauncher`. The native reader, HUD draw path, freshness rules, acquisition cadence and phase boundaries retain their SI-T036 implementation.
- Twelve .NET offline suites and six Python tests passed. The offer fixture checks culture-independent fractional, negative and zero formatting, the public spell name, one-string allocation on a single-row fallback refresh, and zero allocations on repeated unchanged offers. Two independent Release/net6.0 builds matched byte for byte. The build evidence includes all 39 portable PDB source digests and compiled identities. SDK invocations set `DOTNET_GENERATE_ASPNET_CERTIFICATE=false`.

### Managed benchmark

DERIVED from seven batches of 40,000 operations after warm-up on .NET 10, with tiered compilation disabled. The identical fixture exercised three slots and excluded native I/O, projection and GUI calls. Source runtime artifacts were replayed offline. The benchmark reflects managed preparation only.

| Scenario | SI-T036 ns/op | SI-T037 ns/op | Bytes/op before → after |
| --- | ---: | ---: | ---: |
| Unchanged snapshot | 9.0 | 9.3 | 0 → 0 |
| One fallback row changes | 288.2 | 450.4 | 352 → 304 |
| All three rows change | 681.1 | 674.3 | 544 → 488 |

Allocations fell on both refresh scenarios, with a timing trade-off for the single changed row. This evidence does not establish recovery of the 0.25 ms positive-offer gate. Reproduce with `evidence/benchmark.py` using a git archive of the specified baseline and this candidate tree. Use `evidence/replay.py` with the exact SI-T036 runtime archive for the historical calculation.

## Consolidated runtime proposal

After separate approvals, run one normal owner-operated multi-spell solo mission with the accepted six diagnostic markers. Observe naturally refreshed, cached, unsupported and unavailable offers when they occur. Record the public Hex Bomb label if naturally acquired. Include ordinary and offer-visible screens, a transition back to the combined spell HUD, and representative defense/spell projections and recorded-damage shares where observed. Record absent scenarios as coverage limits.

Evaluate aggregate charged acquisition, positive-offer charged acquisition and HUD paint independently against 0.25 ms. Preserve complete sampled histograms, first-use records, established steady cohort definitions, the first positive offer, all outliers, allocations, shared-owner charges and raw-buffer losses. Report positive-offer counts and slot/roster widths, separate raw formatting from projection and residual, and compare refreshed and unchanged rows where supported by the evidence. A passing run alone cannot resolve the historical tail causes. Follow graceful exit and scoped rollback. One session is proposed without forced outcomes or automatic repetition.
