# Enemy type intelligence for Steam build 27031902

## SI-T019 expansion evidence

The [44-identifier matrix](ENEMY_ARCHETYPE_MATRIX.md) distinguishes the accepted exact-class acquisition family from candidates and evidence gaps. The optional SI-T019 diagnostic path can validate Tripod and Snipjaw inside the same 16-slot rotation. First eligible witnesses and counters survive visit overwrites. Production admission remains Crabling and FleshCrab. See [SI-TR-019](../reports/SI-TR-019.md) for fault isolation, timing semantics and the proposed runtime gate.

## SI-T018 live scan and catalog

One rotating catalog-only pass supersedes the live target-first schedule. The scanner stages up to 16 indexed results, checks registry size before each slot and after the pass, and applies the exact-class guarded observations only after those checks succeed. A size change detected during the pass clears the catalog and resets the cursor. Changes between passes preserve progress and flag uncertainty. A count-consistent pass gives slot-level evidence. Same-size membership changes and unvisited enemies still limit the inference.

The two admitted archetypes, three-second observation lifetime and 128-identity cap come from SI-T017-R02. Compound identity and positive HP qualify observations. Observed effective maximum HP drives the type extrema. Optional cached source contact follows its own range and count. Early guard rejection may yield no key for invalidating a retained identity. Recent values express the age of observed samples. The individual-target class and adapter remain present for internal use. See [SI-TR-018](../reports/SI-TR-018.md) for comparative evidence and the proposed runtime gate.

## Archetype mapping and support

**VERIFIED** from literal fields in generated `Runtime.dll` `EnemyType` TypeDef `0x020002A3`, cross-checked with the pinned Cpp2IL declarations. Names below are enum identifiers. Crabling is the sole admitted display name for the existing supported acquisition path. Other names do not verify prefab links, localization, encounter roles or eligibility.

| Ordinals and enum identifiers | Acquisition support |
| --- | --- |
| 0 Crabling | Accepted owner-operated solo path. Current adapter requires linked, live, owned, spawned receivers in the validated scene with one network object ID and rejects the boss flag. |
| 1 FleshCrab, 2 Tripod, 3 Snipjaw, 4 TeethyWorm, 5 ShieldCrab, 6 ExplodingTick, 7 Crablodon, 8 Spitter, 9 Buffer, 10 Squid, 11 SneakyBug | Verified identifiers. No verified type-specific prefab and receiver link or accepted sample on this path. |
| 12 HuntTargetDefault, 13 TeethyWorm_Baby, 14 FlyingManta, 15 Mole, 16 LineEvent, 17 MobEvent, 18 ConvergentEvent, 19 Toad, 20 Stinkbug, 21 StaticShooter, 22 BounceEvent, 23 Spawner, 24 SpawnerEgg, 25 SpawnerHatchling | Verified identifiers. Event, objective and spawn-related labels require separate receiver and lifecycle evidence before inclusion. |
| 26 EliteTeethyWorm, 27 EliteExplodingTick, 28 EliteBuffer, 29 Hydra, 30 ExplodingTickFast, 31 BufferFast, 32 SpitterSpread, 33 TeethyWormFast, 34 TeethyWorm_BabyFast, 35 Hoarder, 36 HydraHealer, 37 HuntTargetBig, 38 HuntTargetPregnant, 39 HuntTargetBaby, 40 CursedArtifact, 41 Jellyfish, 42 MindFlayer, 43 ShieldCrabGibbing | Verified identifiers. No runtime support added. Elite-looking names, variants, boss-like names and scripted forms have no general classification guarantee. |

The serialized registry declaration pairs an enum with a `NetworkObject` prefab. It provides a schema, with actual entries and links serialized separately. Four inspected asset-file headers used serialized-file format 22, Unity 6000.0.74f1 and no embedded type tree. The existing declarations and interop audit did not establish a second prefab's concrete `Enemy → Hitbox → EnemyHealthContainer` association and network identity. The derived `MindFlayerHealthContainer` declares an overheal path and `DummyHealthContainer` overrides initialization. These are concrete reasons to verify receiver behavior before assuming uniform `CurrentHealth <= MaxHealth` and initialization semantics. The boss filter uses the concrete `IsBoss` flag. Enum labels alone establish neither elite status nor hostility. Physical despawn and pool reuse remain UNKNOWN.

## Existing binding surface

**VERIFIED** against pinned GameAssembly and global metadata fingerprints and hash-matched generated assemblies. Generated MethodDef rows were rechecked locally. Original token/RVA and side-effect evidence are from the accepted SI-T008/SI-T009 inspection. No additional generated or native binding is proposed for immediate use.

| Existing read | Generated method and accepted native evidence |
| --- | --- |
| Registry and index access | `Runtime` G `0x060023A5` → N `0x06001308`, RVA `0x02915460`. Reads the static registry after possible type initialization. `Il2Cppmscorlib` G `0x06004A54/0x06004A5A` → N `0x06002DD4/0x06002DDA`, shared RVAs `0x006B4360/0x01171780`. Count load and bounds-checked index load. |
| Type and linked receiver | `Runtime` G `0x060023A6` → N `0x06001309`, RVA `0x0194C720`, enum load. G `0x060023C6` resolves and wraps the configured hitbox reference. G `0x06003DB4` → N `0x06001FA5`, RVA `0x006C7040`, assigned health reference. |
| Ownership, spawn and common ID | `Unity.Netcode.Runtime` G `0x0600013A/0x0600012E/0x0600013F` → N `0x060000A6/0x0600009A/0x060000AB`, RVAs `0x007550E0/0x024C83E0/0x0070DB40`. Field loads. Existing adapter additionally checks scene, Unity object liveness and compound identity. |
| Materialized current and maximum HP | `Runtime` G `0x06003CBE/0x06003CBF` → N `0x06001F27/0x06001F28`, RVAs `0x026226C0/0x026226F0`. Reads closed `NetworkVariable<float>.Value` through getter slot 18 at RVA `0x0148AD10`. The underlying path loads a float. G `0x0600250D/0x06002512` map to configured boss flag and base HP reads, RVAs `0x0290AE80/0x01554CD0`. |
| Cached source contact | `Runtime` G `0x060023A7` → N `0x0600130A`, RVA `0x007439F0`, cached reference. Generated DamageInfo float getter G `0x060011FE` and configured contact getter G `0x060023C8` perform metadata-resolved field reads. Missing payload stays missing. Projectile, special attack and applied damage are separate. |

Effective max HP is the materialized linked receiver value. SI-T008 identified instance-dependent configuration and world, difficulty, cycle, progression and party factors in initialization. Those relationships explain why type alone need not determine max HP. Base HP and inferred scaling remain outside any authoritative catalog number. [Full SI-T008 binding and scaling evidence](ENEMY_INTELLIGENCE.md) · [Admitted SI-T009 acquisition](ENEMY_RUNTIME_VALIDATION.md)

## Proposed shared-budget design

The accepted target search takes the retained slot first and stops once the preferred target is found. Changing its cursor or fallback order would affect future replacements. An additive design keeps its visit order, stopping point and cursor unchanged. It stages eligible reads already obtained by that search, then uses a separate rotating cursor for unvisited entries within the remaining portion of the same 32-entry budget. All work remains on the single nominal 2 Hz acquisition path. Supplemental catalog failure clears catalog state without turning an already completed, validated target sample into a catalog-dependent outcome. Existing target read faults retain their accepted behavior.

When the retained target stays in the expected slot, the remaining budget permits rotating observations even with a stable target. When the accepted search repeatedly consumes the entire budget, additional-archetype coverage can stall if the primary reads still return only Crabling vitals. Guaranteeing progress in that case would require a reviewed shared read that admits catalog candidates without allowing them to change target selection, or an approved change to the scan allocation. Neither trade-off is applied at this checkpoint.

A candidate design uses a fixed 128-entry primitive store keyed by the run lifecycle and the existing compound identity. An observation records timestamp, type, materialized max HP, and optional cached source contact after positive current HP and consistency checks. Replace an identity's old values on fresh observation, invalidate confirmed ineligible or replaced identities, and expire unseen entries after a proposed three seconds on the monotonic clock. A changed slot or missing revisit alone does not identify a dead or removed actor. Use deterministic oldest-entry eviction under capacity pressure and report evictions. Clear on run or scene change, invalid registry count change, or acquisition fault.

Build output in ascending verified type ID order. Scan the fixed store for minimum and maximum effective HP across unexpired observations, and compute contact minimum and maximum independently over entries with valid cached contact. Collapse equal endpoints to one value. Retain contact sample count separately from HP count. Recompute extrema after updates, eviction or expiration. The model exposes latest observation age, valid observations this acquisition, visited slots versus observed registry count and cache pressure. Unexpired rows indicate **recent observed presence**. Freshly revalidated observations are the only evidence of current eligibility. A bounded scan cannot establish an exhaustive live inventory or show that an absent type disappeared.

## Validation gate

Establish a second concrete build-matched prefab and its linked, spawned and owned health receiver, and review its max/current HP behavior and optional payload before admission. A future approved test should exercise multiple type IDs, equal and varying maxima, changing current HP, missing and varying contact, zero-HP invalidation, identity replacement, count changes, rotation at the visit limit, expiration and deterministic bounded output. Fault and scene cases must clear catalog state while preserving the accepted target policy.

After separate implementation and runtime authorization, one normal owner-operated solo mission can record bounded per-acquisition evidence. Include observed type, approved display name, fresh versus recent counts, min/max HP and contact, ages, evictions, visit count, registry count, accepted target outcome and total acquisition time. Compare changing current HP against stable effective max, group same-type values, check rotation while a retained target is stable and observe natural exit clearing. Report initial costs separately and use 0.25 ms for steady active acquisition p95. Mark absent natural cases unverified.

## SI-T017-R01 diagnostic evidence path

SI-AR-017 approved an alternate experiment while the static prefab gate remains unresolved. Candidate enum IDs 1 FleshCrab, 2 Tripod and 3 Snipjaw enter an opt-in diagnostic review path. ID 0 Crabling remains the target provider's sole admitted type and also serves as a discovery reference. See [SI-TR-017-R01](../reports/SI-TR-017-R01.md) for the exact receiver gate, shared-budget implementation, retention and staged approval. Production admission and type aggregation remain pending.

## SI-T017-R02 catalog

The functional catalog accepts only enum IDs 0 Crabling and 1 FleshCrab after exact-class attestation on the build-matched linked health receiver. It stores the latest materialized maximum HP and optional cached source contact by compound identity. Current HP gates admission and is absent from the catalog snapshot. Rows have fixed type order and separate HP and contact counts, ranges, and current-acquisition counts. Equal endpoints expose a single-value state.

The 128-entry store expires rows at three seconds from their last observation. An updated key replaces its prior values. A fully confirmed replacement of the same enemy instance ID supersedes the previous compound key. Positive evidence of ineligibility can invalidate the matching key. Absence or movement between registry slots leaves an observation to expire. Eviction chooses the least recently observed entry with observation order breaking ties. Each snapshot reports registry size, primary and supplemental visits, expiry and eviction.

The catalog uses the exact-class subset of already-read primary observations and at most eight unvisited supplemental slots from the remaining shared budget. The separate rotating cursor advances independently of target selection. Historical verbose discovery can still use its existing residual budget and broader diagnostic whitelist. The catalog continues to enforce its own two-type scope. The independent catalog marker enables bounded timing and snapshot export. [Implementation and proposed runtime gate](../reports/SI-TR-017-R02.md)
