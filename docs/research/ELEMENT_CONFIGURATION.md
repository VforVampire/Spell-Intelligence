# Build-matched element configuration

**VERIFIED** unless indicated. Steam app 2904000, build 27031902, Unity 6000.0.74f1. This work extends the [accepted element identity and combination evidence](SPELL_PANEL_AND_ELEMENTS.md) without executing the game.

## Serialized source

`ElementEffectConfigurationRepository..cctor` (original MethodDef `06000ABE`, RVA `0289BB80`) resolves the literal `ElementEffectConfigurations/ElementEffectConfiguration` at `0289BBA5` before its generic load at `0289BBC6`. The pinned ResourceManager (class 147, path ID 13) maps the lowercase name to PPtr (7, 13796), which points to a class 114 object in `resources.assets`. The object is 428 bytes. Its script PPtr (1, 4846) resolves to the class 115 MonoScript `ElementEffectConfiguration` in `globalgamemanagers.assets`, assembly `Runtime.dll`. The extractor uses the build-matched declarations to decode the fields in serialized order and checks exact consumption of the object. Prefab fields are recorded as pointer identifiers.

Run `python tools/extract_element_configuration.py "<local game root>"`. The program uses read-only mappings and rejects a mismatched asset fingerprint. The review contains its machine-independent JSON output with full Float32 precision and all pointer fields.

| Asset | SHA-256 |
| --- | --- |
| `globalgamemanagers` | `4ca3bc5c068fb63f86e116c8bf21774ae42d034cc267a90eed19cdc7459d2645` |
| `globalgamemanagers.assets` | `dec366d0bdf0849822907a864bdd942e8a95259f595654d6b382edd1b7c8f068` |
| `resources.assets` | `8a4b256e789f6b437aad86516fda409f22079b919b4b957883fa76e8ad90a69c` |

## Values by configured variant

Values below are rounded for reading. Burn triples are (input factor, configured count, interval in seconds). Lightning pairs are (input factor, configured ricochet count). Acid pairs are (duration in seconds, resistance reduction coefficient). Chill pairs are (duration in seconds, input factor). Corruption behavior is a serialized enum number. Radius and knockback force are engine configuration scalars. Their conversion to player-visible distance or displacement remains **UNKNOWN**.

| ID | Variant | Serialized configuration |
| ---: | --- | --- |
| 1 | Fire | Burn (0.33, 3, 0.5). |
| 2 | Double Fire | Burn (0.45, 5, 0.5). |
| 3 | Lightning | Lightning (0.5, 2). |
| 4 | Double Lightning | Lightning (0.5, 2), extra strike factor 1.45. |
| 5 | Fire + Lightning | Lightning (0.5, 2), burn (0.33, 3, 0.5), ricochet burn factor 0.2. |
| 6 | Acid | Acid (3, 0.5). |
| 7 | Double Acid | Acid (3, 0.5), damage reduction 0.1. |
| 8 | Acid + Fire | Burn (0.33, 3, 0.5), acid (3, 0.5), splash factor 0.25 and radius 2. |
| 9 | Acid + Lightning | Acid (3, 0.5), lightning (0.5, 2), ricochet resistance reduction 0.25. |
| 10 | Ice | Chill (4, 0.001). |
| 11 | Double Ice | Chill (4, 0.001), freeze chance base 0.5, freeze 2 s and freeze immunity 2 s. |
| 12 | Fire + Ice | Burn (0.33, 3, 0.5), chill (4, 0.001), knockback force 8 and duration 0.4 s. |
| 13 | Acid + Ice | Acid (3, 0.5), chill (4, 0.001), knockback force 8, radius 2 and duration 0.4 s. |
| 14 | Ice + Lightning | Lightning (0.5, 2), chill (4, 0.001), ricochet chill factor 0.25. |
| 15 | Dark | Corruption factor 1.5, behavior 1. |
| 16 | Double Dark | Corruption factor 2.625, behavior 2, corrupted-enemy factor 1.0. |
| 17 | Dark + Fire | Corruption factor 1.5, burn (0.33, 3, 0.5), behavior 0. |
| 18 | Dark + Lightning | Corruption factor 1.5, lightning (0.5, 2), behavior 1, ricochet corruption factor 0.25. |
| 19 | Acid + Dark | Corruption factor 1.5, acid (3, 0.5), behavior 0. |
| 20 | Dark + Ice | Corruption factor 1.5, behavior 0, chill (4, 0.001). |

## Governing operations and interpretation

Let `D` be the damage scalar entering the particular native effect branch. The following formula inputs are **DERIVED** from native operations and pinned serialized coefficients. A HUD stored value describes a spell stat record and supplies no evidence for `D`.

| Branch | Native evidence and quantitative applicability |
| --- | --- |
| Fire | `FireEffect.Execute` N `06000DA4`, RVA `028DA204` forms `D × BurnDamageFactor` before effectiveness processing and sends the resulting scalar, count and seconds into the burn data. `FireEffectHandler.Burn` N `06000DC1`, RVA `028D99E8–028D9A18`, keeps the larger of the prior magnitude and incoming absolute magnitude, reapplies incoming sign, caps summed scheduled counts at 20 and replaces the stored interval. The scheduler preserves a pending deadline when already in the future at `028D9A74–028D9A8B`. Do not add isolated burn totals across hits. The downstream tick has critical and health-removal branches. |
| Lightning | `LightningEffect.Execute` N `06000E7C`, RVA `028E1293`, forms `D × 0.5` with the standard configuration. Ricochet count governs search/dispatch and does not establish actual contacts. Double Lightning carries a separate extra strike parameter, with target and trigger conditions outside this calculation. |
| Acid | `AcidEffect.Execute` N `06000CD1`, RVA `028CB81E–028CB834`, passes the configured resistance reduction scalar through the effectiveness calculation. The effect reads the 3 s duration at `028CB863`. A scalar of 0.5 cannot establish final incoming damage, status uptime, stacking, or a universal armor percentage. |
| Ice | `IceEffect.Execute` N `06000E38`, RVA `028DE483`, forms `D × 0.001` before the chill branch and supplies duration at `028DE4D5`. Double Ice's chance base and timers are configuration. Actual freeze probability and threshold behavior remain **UNKNOWN**. |
| Dark | `DarkEffect.Execute` N `06000D3F`, RVA `028D335E`, forms `D × CorruptionDamageFactor` on the traced branch and hands off the configured behavior. The result is a corruption input. Trigger, target state and realized health loss remain **UNKNOWN**. |
| Mixed | Fire + Lightning N `06000E01`, RVAs `028DAED7` and `028DAF0F`, computes separate scaled components before downstream work. Fire + Ice N `06000DDF`, RVA `028DA84E`, includes an independent burn scale and a separate target-MaxHealth-sensitive branch. Each variant has its own configuration and effect path. The serialized radius, strength, timers and extra-effect factors alone cannot establish when those effects occur. |

`ElementEffectivenessCalculator.CalculateEffectiveness` N `06000D9D` conditionally multiplies by source-strength and target-weakness inputs at `028D5FC4` and `028D605F`. Immunity, critical state, eligible targets, refresh, health state and downstream modifiers prevent an authoritative outcome prediction. An owned infusion is roster context. A spell may use an alternate determiner when it casts. The type and effect actually applied are **UNKNOWN** absent corresponding cast or hit evidence.

The shipped pure managed component maps owned infusion identity to an English label and an explicitly configured parameter. It has no gameplay dependencies and accepts unknown identities as unavailable. The quantitative provenance stays in the report and structured assets evidence. No gameplay effect, factory, RNG or reducer was called.
