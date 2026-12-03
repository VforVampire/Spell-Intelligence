# Game Data Map

## Historical SI-R001 recovery snapshot

At recovery, this section was reconstructed from the preserved [SI-TR-001](../reports/SI-TR-001.md). The original map was unavailable. The classifications below retain the report's LIKELY and UNKNOWN labels for the documented slices. All candidate identifiers and package references come from external evidence summarized by that report. SI-R001 located the installation. No member, signature, runtime behavior, or formula was verified against the installed build.

| Module | Historical classification | External evidence and exact identifiers retained | Local verification pending |
| --- | --- | --- | --- |
| SI-M01 Mission | LIKELY for elapsed time. UNKNOWN for future scheduling. | SI-TR-001 §§3–4, 12. DamageMeter source references `RunManager.currentRunTimeInSeconds` through a float wrapper. Mission Timer 1.0.0 describes a clock that freezes during solo pause and upgrades. Exact objective identifiers are UNKNOWN. | Match declaring type, namespace, assembly, member kind, data type and access path. Schedule representation and actual clock behavior remain UNKNOWN. |
| SI-M02 Enemy | UNKNOWN for attack-specific scaled stats. | SI-TR-001 §§4–5. DamageMeter identifies an enemy health type. Exact identifier is UNKNOWN from the available material. | Identify archetypes, live and maximum HP, attack definitions, and scaling inputs. |
| SI-M03 Defense | UNKNOWN. | SI-TR-001 §§4, 6. DamageMeter's outgoing accounting provides no incoming damage pair. Incoming member names and armor formula are UNKNOWN. The EHP and hits-to-death expressions in §6 are conditional arithmetic. Game applicability is UNKNOWN. | Locate raw, absorbed, and applied damage stages. Establish order, rounding, and conditional defense effects. |
| SI-M04 Spell | LIKELY for display of some stats. UNKNOWN for effective DPS. | SI-TR-001 §§3–4, 6. Better Stats Menu 2.0.2 describes displayed bonuses, caps, augments and total DPS. Exact game members, provenance, cadence, and formulas are UNKNOWN. | Match definitions to equipped instances, modifiers and units. Verify spell-specific hit and cast behavior before modeling DPS. |
| SI-M05 Element | UNKNOWN for numeric mechanics. | SI-TR-001 §§3–4, 6. The external TI reference identifies combination and execution targets. Exact identifiers and pinned revision are UNKNOWN from the supplied report. | Locate effect definitions and attribution. Validate ticks, stacking, refresh, immunity, and interactions under separate authorization. |
| SI-M06 Upgrade | UNKNOWN. | SI-TR-001 §§3–4, 6. The external UU reference identifies offer filtering and offer limits. Exact identifiers and pinned revision are UNKNOWN from the supplied report. Numerical caps, dependencies and purity are UNKNOWN. | Locate materialized offers and relevant modifiers. Establish side-effect-free projections, ordering, caps, and rounding. |
| SI-M07 Combat | LIKELY for selected outgoing sources. UNKNOWN for complete attribution, incoming damage, and prevention. | SI-TR-001 §§3–6, 9. DamageMeter 1.1.1 static source at `0640e7de8272ca45b8e636f79614c44096495014`. Enemy accounting postfix consumes an amount and `DamageInfo`. The report distinguishes Unity damage-bucket time from run time and notes skipped unknown sources. Exact hooked method, its return type and overkill semantics are UNKNOWN. | Match event signature, clock, amount, owner, and target against the installed build. Reconcile totals with actual health changes during separately authorized validation. |

## Cross-module external references

- SI-TR-001 §§3, 8 record community pack `BepInExPack_IL2CPP` 6.0.788 and DamageMeter's `net6.0` target. Installed backend, architecture, loader, interop and SDK compatibility remain UNKNOWN.
- SI-TR-001 §3 records Zamos Mod Menu 1.0.2 API identifiers `BrigadeModMenu.dll`, `BrigadeModMenu.Menu.AddPage` and `HudEditor.Register`. These identify external mod interfaces. Installed availability and compatibility remain UNKNOWN.
- SI-TR-001 §3 records Brigade Essentials 1.0.0 as a community modpack reference. Local profile contents and coexistence remain UNKNOWN.

No installed-build formula is VERIFIED. Identifiers missing from the available source remain UNKNOWN.

## SI-T002 installed-build snapshot for SI-M01

For Steam build 27031902, metadata v31 identifies the logical image `Runtime.dll`, empty namespace, type `RunManager` (0x02000968), and field `currentRunTimeInSeconds` (0x0400269C). The parameterless public instance method `GetCurrentRunTimeInSeconds` (0x06003CAA) returns `System.Single`. Field type and access flags, body, instance acquisition, time domain, reset and pause semantics remain UNKNOWN. Elapsed time stays LIKELY. [Evidence and reproduction](../reports/SI-TR-002.md#9-mission-clock-discovery)

Local metadata also identifies `ObjectiveDeterminer.waveNumbersForObjectives`, eligibility and cooldown fields, selection methods, and `ObjectiveDirector` active state and lifecycle event names. Countdown classification remains D. UNKNOWN pending trigger and schedule evidence. [Schedule discovery](../reports/SI-TR-002.md#10-objective-schedule-discovery)

Management supplied BrigadeDps as an additional external mission-clock lead. It was carried forward without independent source review. [BrigadeDps](https://thunderstore.io/c/the-spell-brigade/p/Slikfoul/BrigadeDps/)

## Current SI-M01 evidence — SI-T003, build 27031902

| Evidence level | Finding |
| --- | --- |
| Local metadata and reconstructed layout | Global Runtime.dll type RunManager derives from NetworkSingleton<RunManager> and implements IRunManager. The run and cycle fields are private instance floats. GetCurrentRunTimeInSeconds() is a public final virtual instance method returning System.Single. |
| Native static implementation | The concrete getter reads the run field and returns. The cycle getter reads a different field. Update gates on runHasStarted and accumulates UnityEngine.Time.deltaTime separately into both. A client-RPC branch clears the cycle counter. |
| Candidate integration | Acquire the concrete singleton at a verified lifecycle boundary and use the ordinary getter on a valid object. A second IRunManager implementer exists. Scene lifetime, singleton clearing and total-clock reset await validation. |
| Objective timing | StartWave calls Determine and can call StartObjective. Determine branches on wave inputs and can change cooldowns and select an identity. The elapsed-time deadline remains D. UNKNOWN. |
| Feasibility and validation | Elapsed display remains LIKELY. The concrete read is VERIFIED statically for these fingerprints. Pause, upgrade screens and second-run reset have no runtime observations. Implementation has not started. |

[Build evidence, native mapping and limitations](../reports/SI-TR-003.md)

## SI-T004 interop confirmation

Generated Runtime.dll for build 27031902 exposes the concrete RunManager, both System.Single clock getters and the generic singleton Instance binding. IRunManager is a separate generated wrapper. The menu-only launch exercised loader startup and interop generation. Runtime clock semantics and objective countdown remain at their prior evidence levels. [Bootstrap and binding report](../reports/SI-TR-004.md)

## SI-T005 provider status

The mission-clock provider uses the verified ordinary getter and conservative start, end, scene and liveness gates. The net6.0 build and managed state, cadence and diagnostic buffer tests passed offline. The native getter's evidence classification is unchanged. Two solo mission-summary endpoints agreed within the provisional 1.25 s tolerance. Pause and natural upgrade plateaus, clearing and second-run reset were OBSERVED in the repeat. Continuous accuracy, untested transition paths and countdown remain UNKNOWN. [Probe status](../reports/SI-TR-005.md)

## SI-T006 presentation

The proposed HUD displays elapsed mission time from the accepted provider. It hides unavailable and faulted snapshots and truncates valid seconds for display. The provider and its acquisition gates remain intact. The build and formatting checks are offline evidence. Continuous in-run absolute accuracy remains partial under SI-T005 AC-06. Countdown remains D. UNKNOWN. [HUD draft](../reports/SI-TR-006.md)

The SI-T006 controlled launch observed a valid clock stream with the HUD hidden after a renderer fault. This did not validate visible timer presentation or change the prior clock accuracy classification. [Runtime report](../reports/SI-TR-006.md)

## SI-T007 objective timing

SI-T006-R01 later validated visible elapsed-time presentation in two solo runs. Its native top-center countdown was OBSERVED during an active objective.

VERIFIED on build 27031902, the wave iterator uses the configuration's nominal duration divided by its selected cycle list count. Objective selection occurs at wave start. Side-objective candidate indices are 3, 7, 11 and 15, with final-wave boss precedence. The determiner can use unlocked state, cooldowns, party weights and RNG. The active objective panel consumes the concrete timer's remaining seconds. Objective receiver acquisition and the getter chain still require scoped runtime validation. Future objective onset remains **D. UNKNOWN**. [Method and binding evidence](OBJECTIVE_TIMING.md)

## SI-T008 enemy and defense evidence

On build 27031902, VERIFIED static evidence separates configured enemy HP from the synchronized maximum and current HP written on owner initialization. The enemy registry and health link are candidate reads with spawn, receiver and run gates. Ordinary contact damage is stored in a source-side payload. The inspected projectile path computes its payload at hit time. The player's armor stage is a verified part of a broader hit-specific mitigation and removal sequence. Per-prefab values, runtime binding behavior and comprehensive enemy coverage remain open. [Enemy acquisition and scaling](ENEMY_INTELLIGENCE.md)

## SI-T009 minimal runtime probe

The offline-verified implementation follows `Enemy.hitbox → Hitbox.HealthContainer → EnemyHealthContainer`. It gates on the accepted run state, current Unity scene, live linked receivers and shared spawned/owned network identity. The opt-in provider observes at most one Crabling candidate and reports configured base HP, materialized maximum/current HP and configured/cached contact source data. Runtime linkage, pool reuse, performance and broader archetype coverage remain UNKNOWN. Active-objective timing stays deferred and future-objective onset remains D. UNKNOWN. [Acquisition and validation](ENEMY_RUNTIME_VALIDATION.md)

## SI-T010 player defense

VERIFIED statically on build 27031902. The concrete owner health container exposes synchronized current/max HP. Its effective Armor source is character stat 14 through the injected stats receiver. The ordinary contact path includes admission, isolated armor, payload-dependent modifiers, dodge, target multipliers, resistance, a damage floor, defensive upgrades and overrides. `DamageResult`, display amount and clamped owner HP loss are separate. Armor-only reduction and EHP are DERIVED under the isolated model. General incoming HP loss and guaranteed survivability remain UNKNOWN. [Player defense and effective HP](DEFENSE_INTELLIGENCE.md)

SI-T011 adds an offline-verified candidate probe for the active run, local spawned owner actor, linked health and assigned owner stats. It separately gates direct HP/flags and effective Armor/Dodge. Isolated EHP remains conditional on valid active HP and Armor. Live defense reads and runtime costs are UNKNOWN. [Defense runtime plan and bindings](DEFENSE_RUNTIME_VALIDATION.md)
