# SI-TR-020 | Spell Mechanics and Statistics Discovery

**REVIEW**, 2026-12-04. Offline only. Phase 4, Spell and Element Intelligence.

## Baseline and evidence

**VERIFIED.** Local HEAD is the accepted SI-T019-R01 commit `f9528c63f7551aff72434dec3e58aeef70e00def` with SI-T018 parent `f5cd902a4e01d62dbedddac2bc08b1adcb7119b1`. Phase 3 was [ACCEPTED WITH DEFERRED SCOPE](../ROADMAP.md#phase-3-closure). The Steam manifest records app 2904000 and build 27031902. The installed binaries and preserved interop matched the accepted hashes below. The inspection used Windows x64 IL2CPP and the pinned Unity 6000.0.74f1 analysis context. Runtime source, tests, historical evidence and prior plugin artifacts stayed outside the SI-T020 change set.

| Verified local input | SHA-256 |
| --- | --- |
| Original GameAssembly.dll | `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` |
| Original global-metadata.dat | `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642` |
| Generated Runtime.dll | `8bcba96916c5ed517bc9a00fdef44ad24be35bad002660b346c0d8ae619af5e5` |
| Generated Il2Cppmscorlib.dll | `66cf0995c518ae3cfdc3e94736da4216e81c6617038f2b91f0447c649a2df006` |
| Generated UnityEngine.CoreModule.dll | `4a5bdbf42b19fd54828c456d8ee70dc5b51be03608f9f29d24b28ffebf68db2c` |

Reuse details are in [Approved analysis toolchain](../research/ANALYSIS_TOOLCHAIN.md) and [Objective Timing reproduction](../research/OBJECTIVE_TIMING.md#reproduce-offline). This audit used reconstructed declarations for signatures and enum literals, PE metadata for generated method bodies, and the existing `inspect_clock.py` PE/metadata reader plus bundled Capstone for original bodies. It matched each original type and method index to the `Runtime.dll` module registration, used PE unwind ranges or verified branch bounds, and resolved the Unity time and mscorlib GUID calls through their own module pointer tables. No game assembly was loaded for execution. Only inspected signatures, token/RVA identifiers and interpreted findings enter the review package.

## Findings and binding decision

The [spell mechanics and binding dossier](../research/SPELL_MECHANICS.md) records the owned roster, active instance evidence, the stat mapping, Arrow and EnergyZone damage families, and the initial element path.

- **VERIFIED.** The smallest candidate route is the accepted local player owner gate followed by concrete `PlayerStats.GetEquippedSpells`, then per-type level and owned element. This records equipped inventory. Exact `List<SpellType>` element conversion and cost are runtime gates even though the shared list approach was validated for other element types.
- **VERIFIED.** Normal effective stats are dynamically reduced from a stored base and applicable modifiers, with special override, missing-value and overload behavior. The calculation calls virtual modifier code and can allocate. Do not use the effective getter as a blanket direct read. Materialized source payloads represent individual casts or hits when correctly attributed.
- **DERIVED.** Arrow and EnergyZone require different throughput models. The Arrow hit budget and split behavior invalidate a generic projectile multiplier. EnergyZone supports only an explicitly idealized single-zone, continuous single-target tick rate from an independently validated source payload and rate. Neither establishes actual combat DPS.
- **UNKNOWN.** A validated bounded owner-to-activator chain, complete spell replacement and level rules, exact closed dictionary lookup wrapper and enum-list compatibility, damage attribution and overkill, and comprehensive element behavior. The proposed initial runtime scope leaves these unavailable unless separately validated.

## Proposed primitive snapshot

Use one Unity-thread acquisition after the accepted run and scene gate and concrete local owner validation. Maintain a short-lived sweep of the game-owned equipped list and publish only scalar copies. A snapshot identifies the run lifecycle, scene handle, player identity/actor/stat instance keys and matching owner/network keys. Each spell row uses an admitted enum type, an owned-lifecycle revision, sample time, level and owned infusion. Active instance identity and cast payload identity are separate optional fields. Names and display formatting come from managed mappings, with unknown IDs represented as unknown. Neither `PlayerSpell` wrappers nor live dictionaries survive acquisition.

Stat records should carry type, applicability, unit, provenance and observations separately. `StoredBase`, `CastSource`, `Effective` and `Estimate` are distinct optional float fields or tagged observations. A base value specifies whether it came from a template or owner attributes. The effective value specifies the exact reduction path and observation state. Modifier records may carry bounded plain-data contributions, class identifiers and mode for an independently verified subset. Record an explicit completeness flag to prevent partial composition from becoming an effective result. Keep evidence classification separate from runtime availability. Useful availability values are available, missing, unsupported, ambiguous, stale and faulted. A verified zero remains zero. Unknown or inapplicable values remain absent.

Future upgrade simulation may take a copied, complete and verified set of base values, calculation modes and admitted modifier inputs and project a hypothetical extra contribution in a managed pure function. Preserve verified ordering, the override branch, float behavior and family-specific rounding. Exclude dynamic or incomplete modifier sets and unsupported effects. No call to `AddSpellImprovement`, `AddInfusion`, an RNG function or a live game modifier is needed or proposed.

## Proposed first runtime test

After separate approval, run a diagnostic-only roster probe during one owner-operated solo mission. Prefer a configuration in which Arrow or EnergyZone may appear naturally. Exact availability under any proposed starting setting and the complete spell roster remain **UNKNOWN**. Observe initial equip, naturally occurring acquisition or improvement when available, and clearing after mission exit. Compare type, level and equipped infusion with the normal UI where visible, accounting for uncertain observation timestamps. A second representative type is useful if it appears naturally. No forced acquisition, active-object scan, damage instrumentation or HUD changes.

Provisional budgets are nominal 2 Hz and at most eight roster slots per acquisition. Read the count, reject an oversized or unstable roster, validate indices and types, and recheck count and ownership before publication. Clear the prior snapshot on invalid run, scene, duplicate or stale identity. Latch faults only for the new provider. Measure first use separately, report median, nearest-rank p95, maximum and managed allocations for steady acquisition, and use the existing 0.25 ms p95 budget as a provisional target. Static review does not establish runtime compatibility or performance. A later bounded attribute lookup and one family's configured base values can be considered only after the closed lookup and stat-list bindings are verified. Effective calculation, active cast observation and actual DPS are separate gates.

## Review handoff

The source-only ZIP includes this report, the task, the mechanics and read-surface dossier, the roadmap and decision record, and a SHA-256 manifest. No game files or generated assemblies are packaged. Stop at REVIEW with changes uncommitted. No provider, HUD, build, deployment, runtime test, dependency acquisition or successor task was started.

## SI-AR-020 management acceptance

**ACCEPTED, 97/100**, 2026-12-04, for offline spell mechanics and statistics discovery on Steam build 27031902. Management independently verified the review archive SHA-256 `854166d48032d9b91b29fb53834ba21958a3b33a5ac948f8913703aa43b4e3f7`, ZIP integrity, unique safe paths and all five manifest-listed lengths and hashes.

The audit accepted the ownership architecture, stat modes, override precedence, overload differences, Arrow and EnergyZone damage models and initial element architecture as build-matched research. Management reviewed the five documents. Independent native disassembly, local Git verification and game execution were outside the audit scope. Spell runtime compatibility, effective-stat polling and actual combat DPS remain unverified. The preceding REVIEW findings and source archive are preserved.
