# SI-TR-045 | Upgrade Intelligence Completion

**REVIEW** · Steam build 27205166 · Candidate v0.33.0.0 · Parent `3a6d88adc0a5b63f17ab1575dc03977df034947d`

## Coverage and semantics

| Ordinary offer or calculation | Before | SI-T045 |
| --- | --- | --- |
| Character Damage, ID 0 | Raw | Conditional nominal gain for the named owned spell in the current Stage B sample. Admitted inputs 5, 10, 15, 20. |
| Character Cast Rate, ID 2 | Raw | Same sample scope. Admitted inputs 6, 9, 12, 18. |
| Character Critical Chance and Critical Damage, IDs 12 and 13 | Raw | Conditional percentage-point contribution to the sampled spell's respective statistic. Admitted inputs 4, 6, 9, 12 and 10, 20, 35, 50. |
| Spell-specific Damage, Cast Rate, supported Range and Lifetime | Conditional | Existing 66 admitted pairs and tier exceptions preserved. |
| Spell-specific critical or projectile count, ID 20 for projectiles | Raw where observed | No matching ordinary spell card in the 74-record inventory. None of the 13 ordinary character cards is a projectile offer. Spell detail continues to show supported stored projectile scalars. Integer output, caps, augments and dynamic projectile behavior remain outside projection scope. |
| Size, ID 6, and other unsupported inputs | Raw | Size is nonlinear. Remaining character categories outside accepted HP and Armor remain raw. No new current/after effective values. |
| Armor, Max HP, elemental identity and configuration | Previously supported conditional subsets | Preserved. |

**VERIFIED static.** The replay checks build, GameAssembly and metadata identities, the four serialized asset hashes, the exact MonoScript, field order and enabled configuration records. The character card constructor copies the identifier and tier value. The ordinary shop branch forwards both into the character StaticStatModifier pathway and its RPC. Character stat construction includes Damage and Cast Rate entries and the two Flat critical entries. On the matching spell-stat route, `PlayerStats.GetSpellValue` passes the character stat to `SpellAttributes.GetValueWithExtraModifiers`. When both entries exist, the matching character modifier list is supplied to the spell stat reducer. The read-only replay follows the already reviewed spell asset joins and reducer mode checks. Runtime acquisition continues through the existing exact item class and local owner gates.

**DERIVED.** With an unchanged stored base B, all other inputs fixed and no override, the mode-0 nominal contribution is B × U / 100. The calculation uses Double on Single inputs and rounds the text. The difference between separately evaluated native Float32 endpoints can differ by rounding. For a stored Damage of 138 and a configured +5 offer, the nominal contribution is +6.9. For a stored Cast Rate of 0.75 and configured +9, it is +0.0675 in the stored rate's units. This supplies neither an effective rate nor an effective cast interval.

For a matching mode-1 critical stat, an additive U contributes U percentage points on that stat's percentage scale. For example, +6 pp Critical Chance is an additive input to the statistic. It provides no effective probability, relative percent gain, clamp result or guarantee about a hit. +20 pp Critical Damage is an additive input on that statistic's percentage scale, with actual damage still dependent on the combat path. Missing, duplicate, non-finite or incompatible rows suppress the gain. Automatic effective Damage and Cast Rate and rolling DPS remain unresolved.

## Presentation and verification

The compact offer block reuses the existing renderer and expiry. Each newly projected card names the one sampled spell. A multispell roster can show different named previews as Stage B rotates. No claim is made about unobserved slots or whole-roster totals. Character cards do not affect Stage B priority, visit bounds or native reads. Ordinary spell-target priority and the five existing cache variants are retained. Character previews key the bounded cache by recipient and revalidate the current sample before use. Existing scalar gain comparisons preserve NaN equality and offer invalidation. A new contribution adds at most one line to its card. The unsupported or unavailable state clears the numeric result rather than carrying a result forward.

Two independent Release net6.0 builds using SDK 10.0.400, pinned local references and certificate generation disabled produced matching DLL/PDB identities. The manifest and build evidence carry exact hashes and portable PDB source identities for the build-a outputs. Fourteen .NET suites and six Python tests passed. Regression coverage includes exact tiers, Flat and PercentAdd modes, recipient rotation and cached equal gains, unavailable and stale samples, explicit ownership and unsupported projectile or logarithmic input. The build uses the local package feed only.

No candidate runtime measurement was taken. Existing acquisition, projection, shared-owner and paint boundaries remain in place. SI-T043's complete p95 upper bounds were 0.118 ms aggregate, 0.224 ms positive-offer and 0.239 ms paint. In that accepted session, detail-visible full paint and open preparation were 0.255 ms and 0.267 ms. These are historical measurements. They carry no claim about the new candidate, and all earlier failures remain in the record.

## Consolidated solo validation proposal

After separate deployment and launch approvals, preflight the exact build-a pair, build and asset fingerprints, interop-c inventory, diagnostic and rollback scopes. Use one normal owner-operated solo mission with multiple spells where naturally available. Keep the established diagnostic markers, a fresh collision-free session destination and default detail-hidden state. Leave new hooks and unrelated diagnostics disabled. Compare any naturally encountered character Damage, Cast Rate and critical cards against native card input, captured nominal row and matching owned-spell Stage B scalars/mode. Observe recipient rotation, compact text fit and expiry, unavailable targets and panel clearing. Check ordinary spell, defense and elemental projections where encountered. Omit unencountered cases from runtime claims.

Evaluate all three mandatory 0.25 ms cohorts with full histograms and the established first-positive inclusion. Retain phase timing, managed allocation, first-use records, raw losses, positive-offer counts, roster widths and repeated cache-hit and refresh costs. Compare ordinary paint separately from any detail-visible paint. Use screenshot and acquisition timestamps as separate evidence unless the association is established by existing telemetry. End the session naturally and perform verified scoped rollback. No deployment, launch or commit occurred during SI-T045.
