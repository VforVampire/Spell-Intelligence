# SI-T019 enemy archetype matrix

**VERIFIED** identifiers and ordinals from the pinned generated `Runtime.dll` `EnemyType` TypeDef `0x020002A3`, read through the local PE metadata reader and compared with [SI-T017 discovery](../reports/SI-TR-017.md). Build 27031902, Unity 6000.0.74f1, Windows x64 IL2CPP. The symbol map and diagnostic disposition cover all 44 literal identifiers.

`V` indicates runtime evidence for the accepted instrumented solo scope. `E` indicates an identifier encountered in the R01 registry without receiver validation. `U` means UNKNOWN for the corresponding field. Receiver covers the linked hitbox, linked health, matching identity and exact native class. HP covers materialized finite max and positive consistent current HP in observed eligible samples. Contact covers availability of the optional cached source payload in observed eligible samples. HUD means the reviewed English project display label is established, while Enum means only the literal identifier is verified and no game-facing name mapping has been established.

| ID | Verified identifier | Evidence family or triage label | Registry / lifecycle | Receiver | HP | Contact | Name | Disposition |
| ---: | --- | --- | --- | --- | --- | --- | --- | --- |
| 0 | `Crabling` | Accepted exact class | V | V | V | V | HUD | Production |
| 1 | `FleshCrab` | Accepted exact class | V | V | V | V | HUD | Production |
| 2 | `Tripod` | Prior diagnostic candidates | U | U | U | U | Enum | Guarded only |
| 3 | `Snipjaw` | Prior diagnostic candidates | U | U | U | U | Enum | Guarded only |
| 4 | `TeethyWorm` | Ordinary-looking label | E | U | U | U | Enum | Excluded |
| 5 | `ShieldCrab` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 6 | `ExplodingTick` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 7 | `Crablodon` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 8 | `Spitter` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 9 | `Buffer` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 10 | `Squid` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 11 | `SneakyBug` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 12 | `HuntTargetDefault` | Hunt label | U | U | U | U | Enum | Excluded |
| 13 | `TeethyWorm_Baby` | Named variant | E | U | U | U | Enum | Excluded |
| 14 | `FlyingManta` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 15 | `Mole` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 16 | `LineEvent` | Event label | E | U | U | U | Enum | Excluded |
| 17 | `MobEvent` | Event label | U | U | U | U | Enum | Excluded |
| 18 | `ConvergentEvent` | Event label | U | U | U | U | Enum | Excluded |
| 19 | `Toad` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 20 | `Stinkbug` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 21 | `StaticShooter` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 22 | `BounceEvent` | Event label | U | U | U | U | Enum | Excluded |
| 23 | `Spawner` | Spawn-chain label | U | U | U | U | Enum | Excluded |
| 24 | `SpawnerEgg` | Spawn-chain label | U | U | U | U | Enum | Excluded |
| 25 | `SpawnerHatchling` | Spawn-chain label | U | U | U | U | Enum | Excluded |
| 26 | `EliteTeethyWorm` | Elite label | U | U | U | U | Enum | Excluded |
| 27 | `EliteExplodingTick` | Elite label | U | U | U | U | Enum | Excluded |
| 28 | `EliteBuffer` | Elite label | U | U | U | U | Enum | Excluded |
| 29 | `Hydra` | Exceptional or special label | U | U | U | U | Enum | Excluded |
| 30 | `ExplodingTickFast` | Named variant | U | U | U | U | Enum | Excluded |
| 31 | `BufferFast` | Named variant | U | U | U | U | Enum | Excluded |
| 32 | `SpitterSpread` | Named variant | U | U | U | U | Enum | Excluded |
| 33 | `TeethyWormFast` | Named variant | U | U | U | U | Enum | Excluded |
| 34 | `TeethyWorm_BabyFast` | Named variant | U | U | U | U | Enum | Excluded |
| 35 | `Hoarder` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 36 | `HydraHealer` | Exceptional or special label | U | U | U | U | Enum | Excluded |
| 37 | `HuntTargetBig` | Hunt label | U | U | U | U | Enum | Excluded |
| 38 | `HuntTargetPregnant` | Hunt label | U | U | U | U | Enum | Excluded |
| 39 | `HuntTargetBaby` | Hunt label | U | U | U | U | Enum | Excluded |
| 40 | `CursedArtifact` | Exceptional or special label | U | U | U | U | Enum | Excluded |
| 41 | `Jellyfish` | Ordinary-looking label | U | U | U | U | Enum | Excluded |
| 42 | `MindFlayer` | Exceptional or special label | U | U | U | U | Enum | Excluded |
| 43 | `ShieldCrabGibbing` | Exceptional or special label | U | U | U | U | Enum | Excluded |

The accepted family groups 0 and 1 by direct scoped evidence of registry participation, linked spawned and locally owned objects, compatible scene and network identity, exact native `EnemyHealthContainer`, non-boss state, finite consistent HP and cached contact. Positive results establish individual read compatibility in the sampled solo scope. Pool reuse, exhaustive lifecycle behavior, and game localization mapping remain UNKNOWN.

IDs 2 and 3 are eligible for diagnostic reads because SI-CR-017-R01 reviewed their explicit guarded path on this build. Their runtime receiver, health, cached contact, lifecycle and name mapping are still UNKNOWN. The next test may establish positive single-identity witnesses or document specific rejection gates. Inheritance and enum membership supply no positive receiver evidence.

The remaining labels are **DERIVED triage groupings** from identifiers, with no claim that enemies in a group share a native class, ordinary lifecycle, or exceptional semantics. IDs 4, 13 and 16 warrant targeted evidence collection because R01 saw their identifiers. Those encounters provide no reviewed receiver path. Shields, explosive behavior, splits, healing, elite status, bosses, invulnerability, objectives, events, summons and destruction intermediates require concrete prefab and receiver evidence before broadening the allowlist. The checked `IsBoss` field rejects observed bosses at the existing gate. Name fragments do not establish boss, elite, scripted or event behavior. A derived `MindFlayerHealthContainer` with an overheal path is present in the build. Its mapping to ID 42 and concrete runtime behavior are UNKNOWN, and the exact-class gate would reject a derived receiver.

Primary references are the [build-matched binding and enum analysis](ENEMY_TYPE_INTELLIGENCE.md), [R01 retained observations and acceptance](../reports/SI-TR-017-R01.md), and [accepted SI-T018 two-type session](../reports/SI-TR-018.md).

## SI-T019-R01 encounter disposition

R01 accounts for all 44 identifiers with the existing enum reads. ID 4 TeethyWorm had 33 retained historical visits and ID 13 TeethyWorm_Baby had nine. Both remain receiver UNKNOWN and identifier-only because their visits ended at the archetype gate and the local serialized declarations did not resolve their prefab-to-hitbox-to-receiver links. ID 16 LineEvent had 1,249 archetype-only visits and remains excluded from additional health acquisition. IDs 2 and 3 had zero retained historical visits and retain their separately reviewed diagnostic-candidate scope. Counts are visits, and the historical ring overwrote 1,662 rows. See [SI-TR-019 revision findings](../reports/SI-TR-019.md#si-t019-r01--efficient-archetype-discovery-revision).
