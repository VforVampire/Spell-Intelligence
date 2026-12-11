# SI-TR-032 | Conditional spell upgrade intelligence

**REVIEW.** Candidate 0.22.0.0 targets Steam build 27205166 and is based on accepted SI-T031 commit `063c665950c20e3f8dd0b66c78bb02c0aae3d953`. The right-edge offer block now displays conditional absolute Damage and Cast rate contributions for ordinary Talon Slash cards. It reuses the existing optional observer and Stage B primitives. Automatic current effective spell stats remain unresolved.

## Admitted reducer context

**VERIFIED on the pinned build.** Serialized SpellImprovementData records 14442 (SlashDamage) and 14443 (SlashFireRate) link to SlashConfiguration 149316 with type 17. They target stat 0 or 2, each with +10, +15, +25 and +35 raw points. The ordinary ChooseShopItem spell-improvement branch reads the configured spell type and copies the card's stat identifier and Single value into StaticStatModifier, exact TypeDef 2106. The RPC preserves those primitives and calls the IPlayerStats AddSpellImprovement slot. PlayerStats creates the same static class again and routes by the spell type. SpellAttributes.AddImprovement locates the matching stat identifier and appends the modifier. StaticStatModifier.GetValue reads the stored Single leaf. The reducer's override predicate targets a separate OverrideModifier class. The common no-override path sums modifier values and calls the mode helper. The Damage and FireRate mode table entries use mode 0, PercentAdd. Size uses mode 2, logarithmic, and remains raw.

The upstream branch checks the new spell level for infusion after dispatch. The mutation route can also notify listeners and advance spell state. The preview isolates the one modifier's contribution, strictly conditional on fixed base, fixed other contributions, no override and the same applicable reducer context. It cannot establish that a natural level change holds those inputs fixed. No new native observer or live reducer call was introduced.

**OBSERVED, historical SI-T031.** The retained type-17 Stage B rows show Damage base 138 and FireRate base 0.75 in mode 0. Each has 415 ordinary rows plus one first-stored anchor. Inspected native Talon Slash cards advertised Damage +10, +15 and +25. SI-T031 did not measure current or projected effective Damage or FireRate after a selection.

| Raw input | Damage contribution at base 138 | Cast rate stat contribution at base 0.75 |
| ---: | ---: | ---: |
| +10 | +13.8 | +0.075 |
| +15 | +20.7 | +0.1125 |
| +25 | +34.5 | +0.1875 |
| +35 | +48.3 | +0.2625 |

**DERIVED.** In real arithmetic, `B × (1 + (S + U)/100) − B × (1 + S/100) = B × U/100` for mode 0 if the same non-overridden reducer applies. For Flat mode the corresponding real-arithmetic difference is `U`; this candidate admits no Flat spell card. The visual uses a rounded nominal contribution computed in Double from stored Single inputs. A subtraction of separately evaluated Single endpoints can vary with the unknown prior sum and intermediate rounding. The evidence JSON includes synthetic Single examples, never live rollouts. The preview is a stat contribution in reducer units. Cast rate is displayed without a casts-per-second unit. The candidate does not calculate hit damage, effective endpoints, realized DPS or relative improvement.

## Freshness and Armor regression

The observer admits an exact ordinary spell descriptor already linked to the owned roster and a coherent available Stage B batch for that same type in the same sampled Update. A fresh batch for another spell leaves this card raw until rotation returns to Talon Slash. Invalid, ambiguous, duplicate, unrecognized and unsupported inputs remain raw. Offer expiry and boundary clearing are unchanged. Armor and Max HP arithmetic is unchanged, and the mixed cached block can fall back to the independent spell text when defense is invalidated or expires. Projection assumptions appear alongside the existing right-edge offer rows without new labels or GUI calls. Public names Talon Slash, Luck and Critical Chance are supported by the synchronized SI-T031 images.

**DERIVED from SI-T031.** The first +16 window has 25 retained positive samples, one refresh, three offers in each row and valid Armor 112 in the preceding Defense samples. At acquisition the paired defense values were inside 1.25 s. Applying the paint rule to the held timestamp and next observed acquisition yields 13 possible expiry gaps, up to 66.76 ms. This is a timing hypothesis. The still at mission 00:16 has no monotonic capture timestamp or per-draw projection state, so the cause of the missing text remains unknown.

The work CSV adds a bounded per-sample defense status and block projection state. Defense statuses distinguish unavailable identity, mismatch, staleness, invalid defense, invalid arithmetic and readiness. Block state distinguishes reuse of usable cached text, a refresh with usable text, ineligibility and unsupported sets. The diagnostics describe sampled updates. Paint-only expiry and between-sample invalidation remain outside the acquisition interval and are not separately timed. Existing native read, raw-presentation, projection, shared-owner and residual timing boundaries remain. Full-session histograms and first-use anchors are unchanged.

Run `python -B evidence/check_spell_contribution.py GAME_ROOT PINNED_CAPSTONE_DLL SI_T031_RUNTIME_ARCHIVE` to reproduce the pinned asset and instruction checks, observed stored rows, rounding examples and historical timing window. The focused .NET tests cover admitted quantities, zero and invalid bases, incorrect mode/type, malformed or duplicate rows, filtering to regular spell descriptors, cache reuse, mixed blocks, defense suppression and lifecycle clearing.

## Consolidated runtime proposal

Use one separately authorized controlled Steam launch and one normal owner-operated solo mission with the accepted interop-c profile, six existing markers, a fresh SI-T032 export directory and scoped rollback. Prefer Talon Slash if available through normal play. Capture natural +Damage or +Cast Rate offers with synchronized base-stat, native-card and conditional-label evidence. Include an ordinary Armor or Max HP panel if naturally encountered and verify freshness and clearing through normal play. Correlate any raw-only Armor frame with retained defense status and sample timing where possible. Compare all three complete sampled p95 values with 0.25 ms, report split-phase refresh and cache-hit cohorts and preserve first use and losses. Resolve only cases supplied by the session. No forced or repeat gameplay, deployment, launch or commit occurred for this review.
