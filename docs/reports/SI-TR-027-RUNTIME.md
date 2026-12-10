# SI-TR-027 | Consolidated runtime validation

**REVIEW** · 2026-12-10 · Steam build 27205166 · corrected assembly 0.17.0.1

One authorized Steam launch loaded the verified plugin and 176 isolated interop assemblies. The loader completed startup and the pre-mission menu was visually observed. BepInEx continued to display its metadata version 0.17.0. The deployed assembly and SHA-256 were verified independently. One owner-operated solo mission followed, reaching a retained sampled mission time of 552.39526 seconds.

## Runtime observations

- **OBSERVED.** Mission, Enemy, Defense and Spell rendered together. The grouped left column preserved Crabling and FleshCrab values of 462 and 825 max HP and their cached contact values of 405. A captured unavailable Crabling row retained the FleshCrab lines. The defense section displayed current and max HP, Armor, Dodge and armor-only fields. The catalog visited at most 16 slots and transitioned to NoRun.
- **OBSERVED.** The roster and stored-data streams retained 3,612 ordinary roster rows and 11,321 available stored scalar rows from 1,369 distinct sampled batches. All scalar batch keys match roster keys. The four spell types were Phantom Blades, Splinter, Slash and EnergyZone. Necro Whirl rendered as the public name at 07:09 with 40 / 0.25 / 2 stored base values. A 07:49 frame shows its detail temporarily withheld while the other three still have detail. The isolated five-second TTL condition remains unverified. The four-spell frame with both enemy types and footer corresponds to 14 GUI labels and 23 text lines from the presentation path. Alternate resolutions and maximum supported workload remain open.
- **OBSERVED.** At 01:39, three ordered raw HUD inputs matched native cards. Phantom Blades damage +15, character base damage +5 and Dodge +4 correspond to the 15%, 5% and 4% native descriptions. At 01:53, the synchronized Lightning and Acid infusion cards displayed the corrected arrow in both HUD rows. A later gameplay frame shows Lightning owned and the former offer block cleared. Phantom Blades later recorded and displayed Fire + Lightning as owned. No retained synchronized frame joins the selected two-core preview with its native card. At 03:16, unsupported augmentations kept their slots using the generic choice text.
- **OBSERVED.** The post-run results screen cleared the HUD. The retained work trace had zero observed upgrade fault latch and all 61 post-run rows cleared. Raw input and stored base remain distinct from effective values.

## Full-session performance

**DERIVED** nearest-rank intervals from complete sampled timing histograms. The first qualifying global record is retained independently and excluded from each steady distribution. Each subgroup also retains its own first observation, which remains included in the steady counts when it is later than the excluded global first. A finite bin reports an open lower edge and a conservative inclusive upper edge.

| Cohort | Steady n | Rank | p95 interval ms | Above 0.25 ms |
| --- | ---: | ---: | ---: | ---: |
| Charged spell, all | 1,397 | 1,328 | (0.108, 0.109] | 9 |
| Charged spell, positive offers | 281 | 267 | (0.169, 0.170] | 4 |
| Charged spell, zero offers | 1,116 | 1,061 | (0.099, 0.100] | 5 |
| Upgrade observation only, positive offers | 281 | 267 | (0.052, 0.053] | 3 |
| HUD paint, all | 43,291 | 41,127 | (0.212, 0.213] | 848 |
| HUD with visible offers | 8,606 | 8,176 | (0.190, 0.191] | 118 |
| HUD without visible offers | 34,685 | 32,951 | (0.217, 0.218] | 730 |

Both **0.25 ms** gates passed. The optional **0.20 ms** HUD target was missed overall. Full steady paint had one allocating record, totaling 4,728 B. All 16,384 retained raw paints had zero measured managed allocations. The raw-tail paint p95 was 0.2241 ms, compared with historical SI-T026 raw-tail p95 0.2446 ms. The raw-tail charged p95 was 0.1050 ms. Run lengths, native workload and offers vary across sessions. The comparison does not establish the cause of the difference.

The raw paint buffer overwrote 26,908 of 43,292 records. The raw work ring overwrote 520 records, including 435 sampled active acquisitions. Full counts, cohorts, and the retained raw paint bins reconcile. The first paint survived in the histogram metadata at 1,030.296 ms / 99,080 B. The first sampled active spell charge was 0.0190 ms / 40 B with no usable owner, and the first valid charge was 15.3615 ms / 241,432 B. The first positive offer cost 5.7007 ms charged, including 5.6145 ms for offer observation. Keep these first-use results for deferred Phase 7 evidence.

Charged acquisition includes functional observation and shared-owner attribution. Publication follows the functional ending timestamp. Spell telemetry publication totaled 2.3923 ms and zero measured managed bytes across recording. Paint histogram publication and export occur outside the draw window; no separate paint-publication timer is available. Paint offer cohorts use actual visible offer blocks and spell cohorts use acquisition observations. These cohorts do not imply one-to-one timing correspondence. Greatest raw steady durations and all exceedance counts remain in the evidence. Clock, catalog and defense raw steady p95 were 0.0364, 0.1403 and 0.0873 ms.

## Faults and rollback

No plugin error, binding-specific fault or historical Shotgun NullReferenceException matched in the loader evidence. The loader still produced four classes of unresolved signals: a serialization-layout message, ten missing NetworkObject messages, two EOS validation messages and 148 broad exception/fault text matches. The broad matches are a text count, and their provenance and causal relationship to the candidate remain unknown. Harmony observation and numeric effective-stat acquisition remain blocked.

After graceful exit, the rollback removed all 230 temporary game files, six markers and three positively identified runtime files. The known loader configuration rewrite was accounted for. The restored game fingerprints, both interop profiles including their marker and companion databases, persistent artifacts and all 408 pre-existing evidence files were verified. The archive includes ten CSV exports and privacy-preserving images. The results frame containing the owner alias was excluded. No repeat launch was used.

## SI-AR-027 scoped management acceptance

On 2026-12-10 management accepted the corrected 0.17.0.1 assembly at 96/100. Independent review verified all 32 manifest entries, 38,551 CSV records, 11 visual hashes and all seven histogram ranks. Accepted coverage includes four spell types, 1,369 successful batches, 11,321 scalar records, three synchronized upgrade-card matches and 61 cleared post-run offer samples.

The complete sampled charged spell, positive-offer charged and paint p95 upper bounds were 0.109, 0.170 and 0.213 ms. Both mandatory 0.25 ms gates passed. The optional 0.20 ms paint target was missed. The first-use records, raw-buffer losses, publication measurement boundaries, unresolved loader signals and validation limits remain part of the record. Automatic effective statistics, numerical upgrade predictions and Harmony observation remain blocked.
