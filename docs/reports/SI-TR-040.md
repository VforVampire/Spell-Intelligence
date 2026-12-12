# SI-TR-040 | Enemy Intelligence Expansion

**REVIEW** · 2026-12-12 · Steam app 2904000, build 27205166 · SI-T039 baseline 777ada632aed03da2d501b01d3d550afd6ac1518.

## Supported archetypes

| ID | HUD label | Build-27205166 receiver and lifecycle evidence | Materialized HP and source contact |
| --- | --- | --- | --- |
| 0 | Crabling | **VERIFIED** same-root exact prefab chain. **OBSERVED** live in SI-T025-R01 and SI-T039. | **OBSERVED** 462 maximum HP and 405 cached source contact in SI-T039. |
| 1 | FleshCrab | **VERIFIED** same-root exact prefab chain. **OBSERVED** live in SI-T025-R01 and SI-T039. | **OBSERVED** 825 maximum HP and 405 cached source contact in SI-T039. |
| 2 | Tripod | **VERIFIED** same-root exact prefab chain and ordinary root component list. | Publish only guarded live values. **VERIFIED** configured contact input of 135. Materialized values and encounter coverage are **UNKNOWN**. |
| 3 | Snipjaw | **VERIFIED** same-root exact prefab chain and ordinary root component list. | Publish only guarded live values. **VERIFIED** configured contact input of 135. Materialized values and encounter coverage are **UNKNOWN**. |

The verifier checks four pinned asset fingerprints, follows the registry entry to its same-root NetworkObject and GameObject, confirms the exact Enemy script and configured archetype, and follows Enemy → Hitbox → EnemyHealthContainer. The four roots share the same ordered root MonoBehaviour list, including the ordinary death/despawn component. Production checks scene, spawn, ownership, shared network ID, nonzero compound identity, exact native health class and boss state before reading health. An initialized finite positive maximum and consistent living current HP remain required. The developer's public announcement supplies the names Tripod and Snipjaw. [The Bloated One announcement](https://steamcommunity.com/games/2904000/announcements/detail/498325386812195951).

**DERIVED** from the retained build-27031902 SI-T017-R01 and SI-T019-R01 CSVs, Tripod and Snipjaw had no recorded receiver witness. TeethyWorm, TeethyWorm_Baby and LineEvent had 33, 9 and 1,249 archetype-only visits in the former archive and 5, 3 and 774 in the latter. Counts can repeat an actor. The first archive's visit ring overwrote rows. SI-T008 established representative contact and synchronized HP semantics. SI-T015 and SI-T016 established bounded selection and the Crabling observations. SI-T017-R01 supplied FleshCrab receiver witnesses, SI-T018 established the rotating catalog, and SI-T019-R01 retained guarded candidate receipts and witnesses. SI-T025-R01 rechecked the registry, scalar bindings and isolated Armor stage on build 27205166, then observed the two previously admitted types. The newly recovered serialized links justify using those checks for two additional types. Pooling, live coverage and materialized values require runtime evidence.

Other IDs stay outside the catalog. **VERIFIED** from the pinned assets, the TeethyWorm root includes EnemyNetworkSpawnOnDeath, BabyWorm has a different root component order, and LineEvent includes LineEventEnemyController. Their lifecycle and source application remain outside this review. MindFlayer has a different health MonoScript and fails the exact-class requirement. Unknown archetypes, uninspected variants and exceptional enemies supply no published values.

## Quantities and presentation

- Materialized maximum HP is the synchronized maximum getter value. Per-type minima and maxima cover eligible sampled identities in the catalog's three-second freshness window. They describe neither configured prefab HP nor current HP.
- Source contact is the finite nonnegative cached ordinary contact payload. Configured contact enters the source producer with difficulty and instance scaling. The source range is independent of the HP range. Missing cached contact leaves eligible HP visible. The cached payload's last recalculation time is **UNKNOWN**. Optional contact failure on IDs 2 and 3 leaves guarded HP available, following the historical diagnostic behavior. Required-read faults clear the catalog through the fail-closed acquisition latch. The optional family recorder measures this guarded path without changing admission.
- **DERIVED** using the verified build-27205166 armor-only stage, source × (1 + 0.007 × Armor) / (1 + 0.016 × Armor) gives 258.78 for input source 405 and Armor 112. A fixed valid Armor scales both ends of a compatible source range by the same positive factor. The candidate omits this HUD field because the catalog and defense samples are independent and a third line would exceed the existing row space. Actual HP loss, projectile and boss damage, and subsequent damage stages are outside this calculation.
- The catalog keeps the 128-identity capacity, three-second expiration, nominal 2 Hz sampling and 16 visits per acquisition. A mid-pass count change clears staged data. Same-size mutations and unobserved pool reuse remain limitations. The HUD displays the two most recently observed types, favoring higher archetype IDs on ties. At expiry it can substitute a still-current cached row. Repaint performs up to four managed deadline checks without formatting and uses at most the previous two enemy labels. Spell, defense and offer layouts retain their positions.

## Offline checks and artifacts

**VERIFIED.** Two independent Release/net6.0 builds using SDK 10.0.400 and pinned local reference inputs matched byte for byte. All 39 portable PDB source hashes matched. Twelve .NET offline suites and six Python tests passed. New fixtures cover identity and exact-class rejection, unsupported IDs, range aggregation, replacement, expiry, scene and count clearing, four-type HUD bounds, telemetry and zero managed allocation on stable presentation and expiration lookup. An initial whole-snapshot equality shortcut allocated in the regression fixture and was removed. Runtime performance was not measured.

| Artifact | Identity |
| --- | --- |
| Probe DLL | 0.30.0.0, 280576 bytes, SHA-256 58562f14d43bc0c165c8dee988aa620c232ff4c885900b74fe9c02f9f6d234fa |
| Probe PDB | SHA-256 8068bd7bba674dfbe8481cb03036c607fc8a176a74d7a65551975dabb927aa4f |
| interop-c inventory | SHA-256 fee93ba084de2a4e72933baf1edff5603689d0916ae675d6a092c75810ce12ba |

The source archive includes the patch, exact source hashes, asset-evidence verifier and results, and build recipe. Build-a binaries remain under local/SI-T040-build/build-a/output/bin/SpellIntelligence.Probe/release. Proprietary game files, generated references and private runtime traces stay external.

## One consolidated runtime proposal

After separately authorized deployment and launch, use one ordinary owner-operated solo mission in a familiar setting. Allow natural multi-spell and later-wave progression. Preflight the build, four pinned asset fingerprints, complete interop inventory, candidate DLL/PDB, closed process, collision-free external diagnostic destinations and rollback journal. Enable only the six previously accepted markers and a si-t040-spell- export destination. Keep R02, patchers, hooks, startup profiling and the legacy family marker disabled.

Capture natural Tripod or Snipjaw sightings with matching recent catalog samples and first guarded witnesses. Check readable ranges, expiry and row substitution, catalog rotation and visit bound, registry widths and count changes, sample/first-use and raw-buffer evidence, optional contact availability, catalog timing/allocation and post-run clearing. Report unencountered types as runtime-unverified. Check existing spell and offer HUDs, defense, elemental previews and recorded-damage shares where naturally observed.

Apply all three mandatory **0.25 ms p95** gates to the established aggregate charged, positive-offer charged and steady HUD paint cohorts. Include the first positive offer and all valid costly samples. Retain complete histograms, first-use records, loss and allocation accounting, and shared-owner charges. Report workload coverage, positive counts, offer and roster widths, enemy coverage, and ordinary and offer-visible paint. The accepted SI-T039 p95 values 0.1205 ms, 0.1781 ms and 0.203 ms are historical comparators. Preserve results regardless of the outcome. Collect after normal exit, confirm scoped rollback and stop for review.
