# SI-TR-039 | Offer performance reliability

**REVIEW.** Candidate 0.29.0.0 for Steam build 27205166, baseline `91d6b61e1d980a029e49a174ff138c5ac6b763c5`. Candidate runtime performance remains UNKNOWN.

## Historical replay

**DERIVED** from the five pinned runtime archives, using the accepted nearest-rank cohorts and exact acquisition values from complete raw work. HUD values are histogram upper bounds. Mandatory threshold 0.25 ms p95. The first positive offer is included. Earlier pass and fail outcomes remain in the record.

| Runtime | Aggregate charged p95 (ms) | Positive charged p95 (ms) | Positive rows above 0.25 ms | HUD p95 upper bound (ms) |
| --- | ---: | ---: | ---: | ---: |
| SI-T034 | 0.1265 PASS | 0.4277 FAIL | 3 / 58 | 0.227 PASS |
| SI-T035 | 0.1941 PASS | 1.1795 FAIL | 15 / 64 | 0.251 FAIL |
| SI-T036 | 0.1431 PASS | 0.2636 FAIL | 5 / 83 | 0.198 PASS |
| SI-T037 | 0.2037 PASS | 0.1906 PASS | 3 / 80 | 0.235 PASS |
| SI-T038 | 0.1678 PASS | 0.8873 FAIL | 8 / 95 | 0.226 PASS |

SI-T038's two-slot subgroup had 1 of 25 rows above threshold and p95 0.1886 ms. The three-slot subgroup had 7 of 70 above and p95 1.0071 ms. These subgroups describe workload differences. The rank-defining two-slot row records 0.4681 ms native read, 0.3149 ms and 5,808 B raw presentation, and 0.0003 ms projection. It lies in a window compatible with the visual infusion evidence. The exports lack per-slot descriptors and exact draw ticks. Phase intervals do not establish which raw presentation operations allocated those bytes.

Every one of the five sessions had exactly one CacheHit with nonzero projection allocation, at positive ordinal 2 and 502–525 ms after the first positive sample. Such rows took 1.0102–1.8263 ms in projection and allocated 3,320–4,024 B there. SI-T038's 1.2459 ms charged CacheHit belongs to this recurrence. Nonzero CacheHit residual allocation appeared in three sessions, at positive ordinals 5, 2 and 58 in SI-T035, SI-T037 and SI-T038, respectively. SI-T038's 1.7620 ms charged row spent 1.6786 ms and 2,448 B in residual with zero projection bytes. The projection and residual signatures therefore receive independent treatment. `evidence/replay.py` verifies each archive and manifest, recomputes all seven histogram cohorts per session and exports exact raw ranks, phase splits, first-use evidence, slot/roster distributions and raw losses.

## Confirmed avoidable work

In production, projection first validates the current defense inputs and the same-update spell batch, then computes up to four gains. It calls generic span equality only when a cached variant is initialized and its defense input agrees. Hit classification is published after this compare. Refresh formatting is excluded on a hit. The upgrade residual includes the Armor tracker plus boundary and measurement work. The tracker reaches its generic descriptor comparison only when a retained Armor context is comparable. The first opening can short-circuit. No native offer read or HUD paint is inside either member's managed fixture.

The offline fixture linked the production managed sources and ran in separate console processes using the local loader's verified **.NET 6.0.7** runtime files. Seven fresh processes per case and tiering setting recorded the first, second and third call, followed by a 32,768-call warm batch after warm-up. This is DERIVED fixture evidence, with overlays limited to the two comparison source files. Unity, interop, game process state, host initialization order and frame scheduling are outside the fixture.

| Cold second call, tiering enabled | Baseline ms / bytes | Candidate ms / bytes |
| --- | ---: | ---: |
| Spell-only projection hit | 0.9232 / 224 | 0.0019 / 0 |
| Mixed spell and defense projection hit | 0.8808 / 232 | 0.0033 / 0 |
| Defense-only projection hit | 0.9664 / 224 | 0.0036 / 0 |
| Mixed Armor baseline comparison | 1.5967 / 648 | 0.0932 / 0 |
| Defense-only Armor baseline comparison | 1.5562 / 584 | 0.0935 / 0 |

With tiering disabled, the three second-call projection medians fell from 0.8730–0.9273 ms to 0.0012–0.0015 ms, with zero candidate projection bytes. The two Armor-tracker medians fell from 1.6785–1.6947 ms to 0.2533–0.2603 ms, with candidate allocation of 256 B versus 784 B. Warm raw, projection and Armor paths allocated zero for both variants. The infusion-only control never qualified for a projection hit or Armor baseline and had zero second-call allocation. First-call costs are retained separately and are still material.

These controlled edits remove a reproducible millisecond-scale cold-path cost associated with the generic comparisons. Historical byte counts were larger and were not reproduced by this fixture. First-use initialization/JIT is consistent with the cold pattern. The replay cannot attribute individual live allocations, GC pauses, scheduling stalls, native interop costs or the rank-defining raw refresh to a particular runtime mechanism. No raw-presentation change follows from the present evidence.

## Correction and regression checks

Use bounded in-method comparisons for the existing four gain slots and the Armor tracker's observed descriptor slice. `double.Equals` preserves equal unavailable NaN sentinels. The Armor comparison preserves descriptor value equality, ordered slots and equal lengths. The existing validity checks, first-open behavior, cache keys, refresh decisions, arithmetic, owned-infusion presentation, comparison lifecycles and timing boundaries remain intact. Elemental configuration previews, spell names, combined HUD, counters and native access use their accepted SI-T038 paths. No new diagnostic stamp is installed.

An extra timestamp and thread-allocation stamp could split the Armor tracker from surrounding residual work in a future investigation. Its isolated warm measurement was about 0.020–0.022 microseconds per call including fixture dispatch, versus about 0.002 for an empty delegate. The non-tiered stamp batch also recorded 112 B across 32,768 calls. Cold instrumentation and in-game cost would need separate measurement. Existing attribution is sufficient to test the bounded correction against its fixture and the two phase intervals. An extra production stamp would change the observed workload and is deferred.

Twelve .NET offline suites and six Python tests passed. Tests confirm a later changed gain refreshes the same variant, an unavailable later gain clears its old value, a repeated NaN slot remains a cache hit, and changed Armor descriptor order or length clears the baseline. Existing elemental and timing wiring checks passed. Two independent Release/net6.0 builds matched, using SDK 10.0.400, the local targeting pack and pinned interop-c inventory with `DOTNET_GENERATE_ASPNET_CERTIFICATE=false`. `evidence/build-evidence.json` records the DLL and PDB hashes, size and 39 PDB source digests. The bundled fixture runner, observations and summary explain the cold/warm result without a game launch.

## Consolidated runtime validation proposal

After separate deployment and launch approvals, run one normal owner-operated multi-spell solo session using the accepted six diagnostic markers. The information objective is to check whether the recurring **second positive CacheHit projection allocation** and the **first comparable repeated Armor window residual** change after the bounded replacements. Record timing and thread allocations using the existing intervals. Retain the exact second positive acquisition regardless of classification. If it does become a CacheHit, compare projection and residual individually with the historical signatures. If Armor naturally appears, use the native offer frame and retained tracker evidence where available to bracket its window and compare the residual separately. The telemetry's descriptor and draw-tick limitations still apply. A missing comparable case is unresolved. One passing run cannot establish historical root cause.

Assess aggregate charged acquisition, positive-offer charged acquisition and HUD paint independently against **0.25 ms p95** on the established complete histograms. Preserve first-use records, first positive inclusion, all outliers, shared-owner charges, allocations, phase partitions and raw-buffer losses. Report positive count, slots, roster widths and transitions. Where naturally observed, check elemental configuration, unsupported raw fallback, spell and defense projections, combined HUD, names and recorded-damage shares. One session is proposed without induced faults, forced outcomes or repeat-until-pass. Follow graceful exit and scoped rollback. No runtime actions occurred for this review.
