# SI-TR-043 | Spell & Element Detail Intelligence

**REVIEW.** Steam build 27205166. Baseline fdd8b87ad209f6f06b71f1e14c87b26c1c35c6f4 (SI-T042). Reviewed candidate 0.32.0.0.

## External selection and bounded rendering

The existing passive panel keeps the same safe-area region beneath Defense. The compact HUD retains its existing positions and behavior. No new Unity, gameplay or input binding is introduced. The panel uses the existing Update and IMGUI Repaint integration. An opt-in, empty si-t043-intelligence-detail-control marker arms the control before launch. In the existing private Bootstrap/SI-T005 directory, absence of si-t043-intelligence-detail-open collapses the panel, an empty file selects the enemy view, and ASCII spell 1 or element 1 selects the corresponding view for owned roster slot 1. The selector accepts slots 1–8 and an optional LF or CRLF. Malformed, oversized or unavailable input closes the panel. The same single file selects one mutually exclusive view. It is read only on the one-second armed poll, up to 12 bytes. No catch-up polls are scheduled. A fault that escapes the optional presentation or rendering path disables that path independently.

The enemy pane prepares one cached multiline text block. Its deadline is the earliest visible enemy row, relevant armor estimate or clock context deadline. Between that deadline and the next Update, prebound per-row labels preserve independently valid rows and fall back to source-only contact when Armor expires. Expired rows are suppressed without rebuilding strings. Spell and element panes use one cached multiline label with prebound unavailable alternatives. Each addresses one owned spell at a time. The original enemy fallback stays bounded at six native labels. The combined path uses one. Text and GUIContent binding are prepared in Update. Paint acquires no gameplay data and builds no strings.

The closed fast path now bypasses presentation preparation and its measurement when no poll is due. The armed closed case still measures due filesystem probes. This changes the incidence of measured closed preparation rows. Compare comparable poll rows explicitly and keep the original session percentiles as historical measurements.

## Stored spell statistic matrix

| Exact identifier | Label | Mode and interpretation |
| --- | --- | --- |
| 0 Damage | Damage | Display observed mode with stored base. Cast payload, hit damage and effective damage remain unresolved. |
| 2 FireRate | Cast Rate | Display observed mode with stored base. Burst and scheduler behavior remain outside the displayed value. |
| 1 Range | Range | Raw range parameter. Geometry and units can vary by family. |
| 6 Size | Size | Preserve observed mode, including Trail PercentAdd and ordinary PercentAddLogarithmic observations. No area calculation. |
| 4 LifeTime | Lifetime | Raw lifetime parameter. Applicability and consumer behavior depend on the spell family. |
| 20 Projectiles | Projectiles | Raw stored float, including fractional values. Consumer rounding and emitted counts remain outside scope. |
| 12 CriticalChance | Critical Chance | Stored percentage points, observed mode. Actual hit chance remains outside scope. |
| 13 CriticalDamage | Critical Damage | Stored percent of hit damage, observed mode. Actual crit payload remains outside scope. |

Stage B supplies the actual PercentAdd (0), Flat (1) or PercentAddLogarithmic (2) mode. Only unique, supported, finite Available entries appear. Missing, duplicate, invalid, ambiguous or unsupported fields are suppressed. The full existing run, roster revision, owner, selected slot, type, level and infusion form the display context. The roster expires at 1.5 s and the latest successful selected Stage B batch at 5 s. Another spell's rotating sample does not refresh the selected batch. A failed selected batch or a context change invalidates the batch. The pane can recover on the next eligible selected sample. No Stage B receiver, rotation, visit bound or additional stat read was added. The compact HUD acquisition and spell timing boundaries are retained.

## Owned element configuration

The twenty build-matched configuration records come from the byte-identical SI-T038 evidence. Each infused slot presents the supported configured fields for its currently owned infusion. Burn count and interval, ricochet count, durations, damage/resistance inputs, freeze and immunity parameters, knockback and corruption mode remain separately labeled. Fire and Dark single/double comparisons show only configured inputs for supported identities. Mixed variants keep their base and variant-specific fields separate. Values are rounded to their verified configured precision. The displayed owned infusion is a roster observation, separate from a cast payload. Hit/target effects, scheduling, stacking, realized damage, guaranteed per-cast totals, rolling DPS and automatic effective spell stats are outside the calculation.

## Performance and validation

SI-T042 on the same Steam build measured these p95 values in ms: detail-hidden full paint 0.195, visible full paint 0.270, isolated draw 0.047, armed hidden preparation 0.149 and armed open preparation 0.224. The one-label path addresses compatible rows without changing the mandatory aggregate charged, positive-offer charged or steady HUD paint 0.25 ms p95 cohorts. It does not establish a runtime cost reduction. Raw paint adds the selected view while retaining the same complete established histograms, first-positive inclusion, first-use records, shared-owner charges, allocations and raw-loss accounting. Existing detail-hidden/visible and isolated detail cohorts remain available as descriptive comparators. Keep preparation, isolated drawing and enclosing paint separate, and retain the timer/allocation observer overhead inside its recorded boundaries.

**VERIFIED offline.** 14 .NET suites and 6 Python tests passed. Cases include exclusive selector parsing and actual bounded file reads, all 20 elemental summaries, real stored mode labels, fractional projectile storage, duplicate/invalid suppression, roster and batch invalidation, cached equality, expiration with preserved unaffected enemy rows and safe-area bounds. The first build exposed a generated extension method ambiguity on byte-span equality. Explicit BCL calls resolved it without adding references. Two independent SDK 10.0.400 Release builds produced byte-identical artifacts and all 42 PDB source hashes matched. See the benchmark appendix for five 100,000-iteration warmed managed batches. The benchmark measures four-row enemy preparation plus block caching and paint lookup only. It excludes Unity calls, content binding and file probes and is not a runtime acceptance measurement. All five batches allocated zero managed bytes within both measured intervals. The median stable four-row preparation was 97.6 ns/op and the first timed batch was 1,001.0 ns/op. The repeated invariant lookup is a synthetic micro-check.

| Build-a artifact | Identity |
| --- | --- |
| Probe DLL | 0.32.0.0, 305,152 B, SHA-256 9fc746991e139295d2ccccfa8e8db31f2988c8d02667f05bc0135d6791e061dd |
| Probe PDB | SHA-256 fbeb705d0d772acc44d2931605c23366206e7759a0f30bf186c8d9e2a06d9b75 |
| Interop-c inventory | SHA-256 fee93ba084de2a4e72933baf1edff5603689d0916ae675d6a092c75810ce12ba |

## One consolidated runtime proposal

After separate deployment and launch authorization, recheck the exact candidate, closed-process and rollback state, build and pinned asset fingerprints. Preserve earlier exports and prepare collision-free SI-T043 outputs, six accepted diagnostic markers and the optional arm marker. Start with the open marker absent and include both control paths in rollback. Keep R02, startup profiling, hooks and legacy family diagnostics disabled.

The owner plays one normal multi-spell solo mission. Capture compact HUD before opening. Use the external marker to select enemy, spell and element views and collapse again. Record selector and focus changes as context. Obtain screenshots of the enemy pane with its displayed conditional armor-only estimate and of the new panes. Compare against compatible catalog and Armor samples, stored IDs/base/modes and owned infusion configuration. Capture expiry and unavailable fallback where naturally observable. Use an owned infused spell if naturally available. Report unencountered cases, including Tripod and Snipjaw. Preserve existing element offer, defense projection, spell contribution, recorded-damage and clearing evidence.

Report the three original p95 gates over the entire established cohorts. Retain the first positive and all valid expensive samples. Report view counts, safe-area and workload differences, hidden/visible full paint, isolated draw and armed preparation, with first use, allocation and raw losses. Do not select exposure durations to optimize the result. Preserve prior SI-T040 and SI-T041 failures and SI-T042's above-reference detail-visible paint. End after normal exit and scoped rollback for review.
