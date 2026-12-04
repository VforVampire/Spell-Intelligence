# Native spell panel and element evidence

Steam app 2904000 build 27031902. Original MethodDefs use N. RVAs identify inspected code in the [fingerprinted local build](LOCAL_ENVIRONMENT.md). [Accepted spell mechanics](SPELL_MECHANICS.md) and [modifier binding review](SPELL_MODIFIER_CLOSED_BINDING.md) remain the baseline.

## Current spell-stat sources

| Approach | Evidence and disposition |
| --- | --- |
| A. Materialized caches | **VERIFIED.** `CachedStat` contains StatType, numeric Value, summed modifiers and display text. N `06001B5D` at `0071B250` is a leaf Value read. `CachedSpellStat` also carries spell identity, level and element. `PlayerStats.BuildCachedSpellStat` N `06003391` at `026F77F0` produces a new record at `026F79A8`, following the stat projection and list materialization at `026F7914–026F7950`. `CreateCachedSpellStats` N `06003383` goes through `GetEquippedSpellStats` and a list projection. `PlayerEquipmentPanel.SetValues` at `02870F00` consumes `EndOfRunRecord.LocalPlayerData` and its spell list. `LocalPlayer.GetStatsSnapshot` N `060022A1` calls `EnsureInitialized` before loading its retained snapshot. These are real cached values in scoped UI/record lifetimes. A current-owner cache with proved publication, replacement and refresh remains **UNKNOWN**. Exclude always-on polling of these caches. |
| B. Native spell panel | **VERIFIED.** `SpellStatSelector.Set` N `060055EC` at `028BC9C0` assigns cached spells via `SpellStatButton.Show` at `028BCAC5`. The button stores the record at `028BB4E2`. `StatButtonsPanel.OnSpellClicked` N `060055FD` reaches `SpellStatDetailsPanel.Show` at `028BDD3E`. Its fetch state machine N `06005602` uses an async wait and also has an EndOfRunRecord branch. Panel visibility, re-selection and a stable pointer do not prove a new snapshot was made. `SetStats` N `060055DF` locates records by stat ID, applies display visibility conditions, and reads cached Value at `028BBFF8` before formatting. Choose owner-observed native UI evidence for individual visible rows. Automatic cache sampling remains gated on safe exact panel ownership, selection, freshness and receiver binding. |
| C. Narrow native calculation | **VERIFIED.** `PlayerStats.GetStatsForSpell` N `06003392` projects through `<GetStatsForSpell>b__48_0`, which resolves the character stat at `026F94C5` and reaches `Stat.ToCachedStatWithExtraModifiers` at `026F950E`. That builder materializes lists and calls `StatCalculator.Calculate` at `02708DA2` and in a display branch at `02708F5A`. `ToCachedStat` also calls the reducer. Candidate live spell getters can take those reducer/virtual paths. Existing findings show lazy receiver writes in conditional modifiers. A safe and complete exact calculation path is **UNKNOWN**, so exclude these methods. |
| D. Primitive acquisition | The existing pure calculator can accept complete ordered primitive inputs. It still needs safe returned-reference conversion for the exact closed collection and exclusions for unsupported dynamic modifiers. R03 allows bounded repeated observation as numerical evidence after native safety is established. It does not lift that gate. Reserve this route for later work requiring numeric reducer parity, conditional breakdowns or hypothetical changes. |
| E. Cast or hit records | A naturally materialized, correctly attributed payload would represent a cast or hit, and family scheduling/size state would represent another decision point. The accepted roster does not expose a safe owner-to-payload path. Do not invoke a factory, reducer or RNG to generate evidence. Use historical or separately authorized visual observations for current displayed values. |

N `060055A2` `BaseSpellStatEntry.SetStatValue` at `028A8B90` uses an integer branch for Damage (ID 0), literal `{0:F2}/s` for FireRate (ID 2) and the default `{0:F2}` for Size (ID 6). These literals were resolved from original usage slots `04E97CC0/04E97BC0`. Total Damage and DPS displayed by the panel access separate record fields. A displayed number cannot establish unrounded reducer output, real cast intervals, final object scale or HP lost. The accepted Mine and EnergyZone work already identifies additional downstream transforms. A current visible panel value needs only a qualified observation; an upgrade prediction additionally requires complete inputs, rules for a hypothetical change and evidence that the resulting model matches game semantics.

### Numerical observation policy

An automatic read would first need safe binding of the exact native object path. For a future observational diagnostic, bound lists before indexing and recheck size, selected slot, type, owner and lifecycle within the original visit budget. Compare two complete same-identity acquisitions, index/type order, and finite primitive bits where applicable. Require independently justified freshness for the source. Reject unavailable, unstable, unsupported, stale or partial samples. An unchanged pair can be useful observational evidence even without an atomic snapshot guarantee. It cannot establish memory safety or rule out ABA changes. Preserve the two-pass R02 ceiling if that path is pursued and skip when a repeated read cannot fit.

## Element identity and combination

**VERIFIED.** `ElementCombiner..cctor` N `06000CA2`, RVA `0289A180`, builds the five core IDs 1 (Fire), 3 (Lightning), 6 (Acid), 10 (Ice) and 15 (Dark). Each two-element key leads to a distinct enum result. `AreListsEquivalent` N `06000CA1`, `02899980`, checks size, copies and sorts both lists, then calls SequenceEqual (spec 255821). A pair is order-independent and retains multiplicity. Singletons pass through the singleton branch of N `06000C9F`, `0289A12F`, and the empty list branch returns 0 (None). Pair semantics do not establish inventory eligibility, stack count, proc counts or what another infusion will do to an already mixed spell.

| Core IDs | Fire | Lightning | Acid | Ice | Dark |
| --- | ---: | ---: | ---: | ---: | ---: |
| Fire | 2 | 5 | 8 | 12 | 17 |
| Lightning | 5 | 4 | 9 | 14 | 18 |
| Acid | 8 | 9 | 7 | 13 | 19 |
| Ice | 12 | 14 | 13 | 11 | 20 |
| Dark | 17 | 18 | 19 | 20 | 16 |

**VERIFIED.** Owned infusion is the Stage A value from the checked spell entry. `DefaultElementDeterminer.Determine` N `06000CAB` reads the owned context. The factory selects alternate per-spell random determiners where applicable. `RandomElementDeterminer.Determine` N `06000CC4` enters core-element and combined/random branches at `028A1E3D–028A1EA5`. A cast payload then stores the determiner output. No such random path, payload constructor or effect method was called for this work. Observed ownership gives no unconditional cast or applied-effect attribution.

## Effect families and values

| Branch | Verified material operation | Missing for an observed result |
| --- | --- | --- |
| Fire | `FireEffect.Execute` N `06000DA4`, `028DA180`, multiplies the input damage by its burn factor at `028DA204`, uses the effectiveness path and reads burn count and seconds between burns before handing off the burn. | Actual configured factors, burn intervals/refresh/termination, responder state and realized ticks. |
| Lightning | N `06000E7C`, `028E1220`, multiplies by its LightningDamageFactor at `028E1293` and dispatches a ricochet path with a configured limit. | Eligible targets, ricochet count achieved, per-bounce rules and damage outcomes. |
| Acid | N `06000CD1`, `028CB7B0`, passes configured ResistanceReduction through effectiveness at `028CB81E–028CB834` and reads AcidDuration at `028CB863`. It is a resistance/status path and the inspected branch does not establish direct DPS. | Target behaviour, stacking and actual reduced damage taken per hit. |
| Ice | N `06000E38`, `028DE410`, multiplies by ChillDamageFactor at `028DE483` and passes ChillDuration at `028DE4D5` with the scaled scalar. | Actual chill/freeze thresholds, expiry, triggered damage and applicability. |
| Dark | N `06000D3F`, `028D32F0`, multiplies by CorruptionDamageFactor at `028D335E` and delegates using the configured corruption behaviour. | Exact target-dependent behaviour, timing, trigger and health removed. |
| Mixed | FireIce N `06000DDF` has separate burn and chill factors plus a branch using target MaxHealth. FireLightning N `06000E01` scales separate payload components and invokes ricochet. | A mixed or double enum value selects its own configured effect path. Summing base effects or assuming double duration/damage would be unsupported. |

`ElementEffectivenessCalculator.CalculateEffectiveness` N `06000D9D` uses conditional source-strength and target-weakness multiplication at `028D5FC4/028D605F`. Its caller supplies a target/context and effect-specific scalar. Exact live coefficients, serialized configurations, immunity, refresh/stack caps and actual outcomes remain **UNKNOWN**. The offline tool implements identity/composition only and never evaluates effects or converts a configuration factor into observed combat damage.
