# SI-TR-026 | Consolidated runtime validation

**REVIEW** · 2026-12-10 · Steam app 2904000, build 27205166 · Spell Intelligence 0.16.0.0

The single authorized Steam launch passed the main-menu gate. One normal owner-operated solo mission followed. The loader brought in 176 interop assemblies, loaded the probe and completed startup. The game window was responsive and the native menu was observed before and after the mission. The retained clock reached 353.57825 s. The spell sampling span was 462.103 s of wall time and includes time spent in upgrade screens. Both retained-sample performance gates passed.

## Functional observations

- **OBSERVED, offers and generic invocation.** 172 active samples contained offers, with three offers in 161 samples and two in 11 samples. The 00:05 owner's image shows the same three slots in the HUD and native cards. Phantom Blades Cast rate +25, Phantom Blades Damage +15 and Character Damage +10 correspond to the displayed 25%, 15% and 10% inputs. This is evidence that the exact guarded singleton and list calls succeeded on live receivers. The HUD labels the amounts as raw inputs. At 04:57 the HUD's EnergyZone +38 Size input corresponds to the visible Necro Whirl card. The HUD uses the internal name EnergyZone. The other two native cards in that frame are partially animated.
- **OBSERVED, roster and stored stats.** 868 available Stage A+B batches supplied 7,081 ordinary stored scalar rows across three owned spell types. All available batches link to the sampled roster. Phantom Blades / Shotgun (ID 5) produced 494 batches, EnergyZone (ID 2) 295 and Dice (ID 22) 79. At 01:18 two independently refreshed rows show stored Damage / Rate / Size 330 / 0.485 / 0.95 and 40 / 0.25 / 2. At 04:29 a third row shows Dice 120 / 0.225 / --. Its missing Size does not erase valid Damage or Rate. The run exercised numeric rotation, roster revisions, owner unavailability and resumption. Same-type successful-sample p95 gaps were 1.567 s, 1.578 s and 1.584 s respectively. Those gaps and the simultaneous rows support scoped freshness. An isolated five-second expiry of one spell while other rows retained valid detail was unverified.
- **OBSERVED, infusion and panel clearing.** At 02:01 a transitional frame shows conditional Ice to Ice and Acid to Acid on the previously uninfused Phantom Blades, with native card text absent. A gameplay frame with the same displayed mission second shows the ordinary roster and owned Lightning with configured ricochet count 2. The roster records None to Lightning at 121.148 s and Lightning to Acid + Lightning at 347.769 s, immediately after a two-offer period. The build-matched composition table agrees with this observed owned identity. Direct visual comparison of the ultimately selected two-core preview against its native card is unverified. The transient frame demonstrates that cached offers can be visible while the native card text is absent during a transition. Clearing was observed after return to gameplay and across all 47 retained post-run spell rows. Exact frame-level close latency is unverified.
- **OBSERVED, existing providers.** Mission Time, the enemy catalog and Defense remained visible in gameplay and during offers. Crabling and FleshCrab were both rendered, with effective max HP 462 and 825 and contact value 405. The catalog stayed within 16 visits and ended NoRun. Defense retained 434 rows with valid Armor and Dodge, observing Armor 100 and Dodge 20%. Clock ended unavailable and the final native menu had no mission HUD. Mission progress and the native objective countdown remain separate.
- **OBSERVED, layout.** At 1920 × 1080 the three-spell screenshot shows 18 GUI labels and 21 visible text lines, including both archetypes and the infusion footer. The 00:05 offer frame shows 16 GUI labels and 16 lines. Stored values remain visually distinct from raw offer inputs. All calculations and visual comparisons are scoped to the observed window size and workload.

## Performance

**DERIVED from the archived CSVs** using nearest rank, with sampled active rejection rows retained. The charged spell window includes Stage A/B, presentation, upgrade observation and shared-owner attribution. Diagnostic publication and general clock gating are outside that window. No upgrade time was subtracted. Paint uses all retained steady Repaint records because the first paint was overwritten.

| Window | n | p95 rank | Median ms | p95 ms | Max ms | Above 0.25 ms |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Fully attributed spell, all steady active | 889 | 845 | 0.0618 | 0.1037 | 14.0159 | 6 |
| Charged spell, positive offers | 172 | 164 | 0.0751 | 0.1983 | 4.9985 | 3 |
| Charged spell, zero offers | 717 | 682 | 0.0593 | 0.0914 | 14.0159 | 3 |
| Upgrade observation, positive offers | 172 | 164 | 0.0171 | 0.1335 | 4.9167 | 3 |
| Retained steady HUD paint | 16,384 | 15,565 | 0.1421 | 0.2446 | 3.3939 | 743 |

Steady sampled cadence was 1.9238 Hz, median interval 516.804 ms, with a maximum cumulative skipped count of two. Stage A p95 was 0.0491 ms, successful Stage B 0.0310 ms, and cached projection 0.0020 ms. 442 steady rows were co-due with shared owner work. Publication totaled 1.0942 ms across the recorded session and zero managed bytes. Charged allocation median/p95 were 544/784 B overall and 704/1,384 B in positive-offer rows. Upgrade-only allocation median/p95 in those rows was 160/840 B. All 16,384 retained paints measured zero managed bytes.

The first sampled active acquisition cost 4.3892 ms and 74,632 B with the owner unavailable. The first valid fully attributed sample cost 14.0159 ms and 240,264 B. The first positive offer cost 4.9167 ms and 78,416 B for observation alone, and 4.9985 ms fully attributed. Keep first-use costs as deferred Phase 7 evidence. Paint retained 16,384 of 27,396 records, losing the first 11,012, including the first paint. The paint pass applies to that retained tail. The spell work stream overwrote 49 rows ahead of the retained first active sample. The retained ordinary active subset includes that sample, which is excluded by the established steady methodology. The offer-active acquisition split uses sampled presence. Paint rows do not carry offer state or label counts.

Clock, catalog and defense steady p95 values were 0.0318, 0.1732 and 0.0858 ms. Published metrics use CSV-defined units. The two primary p95 gates are 0.25 ms. Individual outliers remain visible in the calculations.

## Fault evidence and rollback

The upgrade fault latch stayed false in retained rows. No matching generic-binding exception or historical Shotgun projectile-despawn NullReferenceException was found in the preserved bounded loader and game-owned log inspection. The loader still logged the Class::Init substitute warning, one serialization-layout message, ten missing NetworkObject prefab messages, two EOS validation messages and four broad exception/fault text matches. Their relationship to this candidate remains **UNKNOWN**. The observed success path does not directly exercise forced-fault isolation.

The verified graceful-exit rollback removed 230 reviewed files, all six temporary markers and three positively identified runtime additions. The journal accounted for the BepInEx.cfg startup rewrite. Current game fingerprints, both interop profiles, generation markers, companion databases and persistent DLL/PDB were reverified along with all 372 historical evidence files. Eight diagnostic CSVs and the visual evidence are in the archive. Raw private logs and the results frame containing the display alias were kept out of the archive.

**Open:** fully marker-free operation, maximum HUD workload, alternate display sizes, direct visual proof of the selected two-core preview, isolated per-row expiry, authoritative effective statistics and numeric counterfactual gains.

## SI-AR-026 scoped management acceptance

On 2026-12-10 management accepted SI-T026 at 95/100. Independent archive verification confirmed 30 manifest entries, 29,979 CSV records, reproducible performance calculations and ten game images. Management accepted 868 successful Stage B batches and 7,081 scalar records across three spell types, three synchronized native card matches, 172 positive-offer samples, zero observed upgrade faults and 47 cleared post-run offer rows.

The charged spell, positive-offer charged and retained paint p95 values were 0.1037, 0.1983 and 0.2446 ms. All 16,384 retained paints had zero managed allocations. Paint acceptance applies to the retained tail. The ring overwrote 11,012 of 27,396 records, including the first paint measurement.

Isolated one-row expiry, selected two-core preview correspondence, maximum workload, marker-free operation and automatic effective statistics remain open.
