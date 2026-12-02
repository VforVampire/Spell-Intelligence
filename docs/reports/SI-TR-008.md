# SI-TR-008 | Enemy Health, Attack Damage & Scaling Discovery

2026-12-02 · Steam build 27031902 · Phase 3 · **REVIEW**

## Previous milestone

SI-AR-007 accepted the offline SI-T007 discovery at **96/100**. The local commit `fb86f43f0acaf2cce0ce695008ed5fe614ecea9f`, `docs: complete objective timing discovery`, contains the seven accepted documentation files and has SI-T006 commit `a0d4953df768ec8c18f79434011a972e58f5df50` as its verified parent. The preceding REVIEW report and deferred objective timing items remain recorded. [SI-AR-007 closure](SI-TR-007.md#5-si-ar-007-scoped-acceptance)

## Build and analysis provenance

VERIFIED from the installed manifest and binaries. Steam app 2904000 is build 27031902. UnityPlayer reports 6000.0.74f1 (7685f01dc6be). GameAssembly is PE AMD64 (0x8664). The paired metadata header is 31 with magic FAB11BAF. The analysis uses the established Cpp2IL 31.1 layout for these same files.

| Input | Verified SHA-256 |
| --- | --- |
| Original GameAssembly.dll | `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` |
| Original global-metadata.dat | `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642` |
| Cpp2IL 2022.1.0-pre-release.21 Windows executable | `663fb432433b4371fd1ee0ebc321a8fff2a9aac5ac4230c843f9e03ddee4e04c` |
| Preserved Capstone 4 DLL | `f03321188a1615d044314b1183dcd9a7ffda09286c31c369d109165d4892dcbb` |
| Generated Runtime.dll, 0.0.0.0 | `8bcba96916c5ed517bc9a00fdef44ad24be35bad002660b346c0d8ae619af5e5` |
| Generated Unity.Netcode.Runtime.dll, 0.0.0.0 | `eff7c99e3e6ef57ee4faa4b9e0b2d1c6d7e8897d8dc48f0e934c67abfeb3d624` |
| Generated Il2Cppmscorlib.dll, 4.0.0.0 | `66cf0995c518ae3cfdc3e94736da4216e81c6617038f2b91f0447c649a2df006` |
| Generated Networking.Shared.dll, 0.0.0.0 | `9c0f0dbfb6432ec71d8164e395fbf67f2ab9ba91de91924a2305bdaa60c5bd66` |
| Generated UnityEngine.CoreModule.dll, 0.0.0.0 | `4a5bdbf42b19fd54828c456d8ee70dc5b51be03608f9f29d24b28ffebf68db2c` |
| Preserved interop generation marker | `435274c959e6a601c01b7ac913e5ff8232f38d0600135dfa1de0531b55a44c0a` |

The existing isolated declarations were cross-checked with native bodies, original metadata slots, constant bytes and generated PE IL. Native inspection used the fingerprint gate in the existing project helper and an in-memory extension. Closed generic registration identified the actual Single getter used by the two health paths. All evidence for this milestone is static. No proprietary binaries or tool output were copied to the workspace.

## Findings

| Question | Result |
| --- | --- |
| Enemy acquisition | `Enemy.AllEnemies` is a concrete existing registry. Its Start/OnDestroy boundaries differ from spawn/depletion/despawn. Use a bounded read within a validated current run, with live Netcode and linked receiver checks. Confirm pooled/reused actors separately. |
| Base versus live health | The base getter loads the configured HP. Owner initialization computes the scaled HP on the inspected path and writes both network variables. The ordinary health getters read the materialized maximum and current values. Closed float getter code is a scalar load. Runtime linkage, initialization and ownership remain to be validated. |
| Ordinary contact attack | `Enemy.DamageInfo.Damage` holds the materialized source-side contact payload after the world, difficulty, cycle/time and instance multipliers used by that producer. Target-specific branches and defenses can change what happens on a hit. |
| Projectile comparison | The configured projectile scalar is directly readable. The ordinary hit path calculates its scaled payload at contact using the common attack multiplier. The contact path's additional elapsed-cycle and instance factors are absent from this producer. |
| Scaling and defense | The health initialization and representative attack formulas, flags and native constant tables were reconstructed. The player-side armor stage is distinct from damage overrides, avoidance, depletion and actual HP subtraction. Cached contact and configured projectile damage alone are insufficient to predict final incoming HP loss. |

The [enemy intelligence note](../research/ENEMY_INTELLIGENCE.md) contains the object map, separate acquisition matrices, method and token evidence, exact scope of the formulas, and reproduction steps. Remaining unknowns include per-prefab numeric values, broad elite/boss coverage, separate shields or barriers, pool registration/reuse on the representative path, runtime wrapper costs, non-owner prediction and the exact coverage of health or contact recalculation after later state changes.

## Acceptance and review handoff

| Criterion | Result |
| --- | --- |
| AC-01 | Satisfied. SI-T007 acceptance and the seven-file local milestone commit verified. |
| AC-02 | Satisfied. Build, architecture, metadata, original hashes and local analysis/toolchain identities verified. |
| AC-03 | Satisfied for the representative path. Concrete archetype, registry, health ownership and lifecycle mapped. Pool reuse awaits runtime evidence. |
| AC-04 | Satisfied statically. Base, materialized maximum and current HP separated, including the concrete native float value body. |
| AC-05 | Satisfied for contact and a scoped projectile comparison. Nominal, source-side and target-side values separated. |
| AC-06 | Satisfied for the inspected formulas and modifiers. Serialized per-archetype values and universal coverage remain unknown. |
| AC-07 | Satisfied statically. Generated IL, native bodies and read prerequisites documented. |
| AC-08 | Satisfied. The elapsed-clock provider, HUD and tests are unchanged. |
| AC-09 | Satisfied. Offline file-only inspection. No runtime implementation, game launch, deployment, downloads or interop regeneration. |
| AC-10 | Satisfied. Reproduction and one bounded ordinary-enemy read-only probe are proposed for separate approval. |

**SI-T008 status: REVIEW.** The SI-T008 work is uncommitted. SI-T009 remains unstarted.

## SI-AR-008 scoped acceptance

The owner accepted SI-T008 at **97/100** for offline discovery on build 27031902. The original REVIEW handoff above is retained as a historical record. The acceptance covers the documented static findings and their stated limits. Runtime binding behavior, pool reuse and broader archetype coverage remain open.
