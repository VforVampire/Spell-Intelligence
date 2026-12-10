# SI-TR-025-R01 | Consolidated runtime review

**REVIEW** · 2026-12-10 · Steam app 2904000, build 27205166 · Spell Intelligence 0.15.1.0

One controlled Steam launch reached a usable main menu. BepInEx 6.0.788 preloaded 176 interop assemblies from the configured isolated profile, loaded the expected plugin and completed chainloader startup. No regeneration marker or probe initialization/diagnostic fault was detected in the scoped log checks. The startup log did include a Unity serialization-layout error, invalid network-prefab messages and native EOS argument validation. The menu and tested solo run remained usable. Their causes are **UNKNOWN**.

The owner played one normal Hardcore solo run in The Verdant Meadows, Cycle 1. The native result screen showed **Mission Abandoned** at **02:28** and the owner exited normally. The result screen and later telemetry showed the HUD and provider data clearing after the run. The native screen containing the owner alias was excluded from the visuals.

## Observed functionality

- Mission time advanced in play and remained at the displayed time on representative pause and infusion-selection frames. The last sampled active game timer reached 147.902 s, consistent with the native 02:28 result at display precision. The clock ended unavailable.
- The bounded catalog admitted Crabling at 462 maximum HP and FleshCrab at 825, each with cached source contact 405. It retained 4,418 and 276 eligible observations respectively, visited at most 16 slots per sample and cleared both observations after the run. A no-recent-observation display is the result of the sampled catalog and its freshness window.
- Defense recorded 201 rows with both Armor 100 and Dodge 20 valid. HP changed normally. Samples after the run cleared HP and stat fields. HUD and native HP are independently sampled and rounded.
- Stage A produced 403 available and six active owner-unavailable rows. Phantom Blades (Shotgun ID 5) progressed from level 1 to level 7, and Splinter (ID 23) appeared later and reached level 2. Stage B produced 282 Phantom Blades and 121 Splinter batches, with 3,345 usable ordinary scalar rows. Batches matched an owned spell at the same acquisition and used at most nine visits. Phantom Blades displayed stored Damage 330, Rate 0.485 and Size 0.95. The HUD retained the first-slot detail, while the acquisition rotated across both spells.
- The natural Acid infusion changed the owned value from ID 0 to 6 and generated **Acid duration 3s**, matching the exact target-build configuration. That value describes a configured parameter. The test did not measure realized effect duration or damage. Native end-panel spell statistics have separate provenance from Stage B stored base values.
- At 1920 × 1080, gameplay, pause and infusion/upgrade frames remained readable. The defense block sat above Resume. Visible HUD workload ranged from 16 to 19 labels in the retained active screenshots, with the 19-label frame showing the footer. The complete paint stream contains timing and byte counts. It does not carry a per-paint label count. The observed roster and footer transitions, absence-of-recent-enemy display and 59 cleared ordinary spell samples validate sampled freshness behavior and run exit. Forced stale-input expiry and unusual scene transitions remain unverified.

## Performance

Both **0.25 ms** nearest-rank p95 targets passed for the observed instrumented session.

| Metric | Steady samples | Rank | p95 ms | Median ms | Maximum ms |
| --- | ---: | ---: | ---: | ---: | ---: |
| Fully attributed spell acquisition | 408 | 388 | 0.0862 | 0.05825 | 12.1007 |
| HUD Repaint | 12,622 | 11,991 | 0.2317 | 0.1382 | 3.3591 |
| Spell Stage A | 408 | 388 | 0.0527 | 0.03695 | 5.2986 |
| Successful Stage B | 403 | 383 | 0.0316 | 0.0203 | 6.3278 |
| Spell projection | 408 | 388 | 0.0019 | 0.0009 | 0.4743 |
| Mission clock | 815 | 775 | 0.0336 | 0.0241 | 0.1098 |
| Catalog functional | 408 | 388 | 0.1773 | 0.11895 | 0.4903 |
| Defense, both stats valid | 200 | 190 | 0.0978 | 0.0692 | 0.3564 |

Primary spell timing uses ordinary sampled active rows and excludes only the first active. Owner-unavailable active rows are included after that exclusion. HUD timing excludes first paint. There were no overwrites. The first active spell sample was owner-unavailable at 4.302 ms and 71,288 bytes. The first successful sample remained in the steady cohort at 12.1007 ms and 222,424 bytes. Two spell rows and 395 paint rows exceeded 0.25 ms. The median charged allocation was 544 bytes and the projection p95 was zero bytes. No shared-owner charge occurred in the steady set. Median cadence was 516.743 ms. Spell diagnostic publication accumulated 0.91 ms and zero measured bytes. Later paint allocated zero bytes on 12,621 of 12,622 rows. The single later allocation was 8,560 bytes on the 3.3591 ms row. First paint took 914.1169 ms and 111,592 bytes. The first-use costs remain Phase 7 evidence.

One game-owned NullReferenceException recurred through PlayerSpell.IsOwnedByLocalPlayer, the Shotgun projectile-despawn callback and ProjectileController.Destroy. No plugin frame appeared in the recorded stack. Cause and indirect contribution remain **UNKNOWN**. Sanitized counts and method names are retained in the package.

## Evidence and rollback

Eight diagnostic CSVs and seven representative privacy-preserving game frames are included. Platform identities and raw logs are excluded. The calculations, phase observations, preserved-file checks and manifest accompany them.

Scoped rollback verified all 230 deployed files, removed those files, five approved diagnostic markers and three timestamped, positively identified loader artifacts. BepInEx rewrote its configuration on startup while preserving the staged settings. After rollback the nine original root entries, current native and element fingerprints, both 176-DLL interop sets with their generation markers and companion databases, the persistent DLL/PDB and all 344 historical evidence files were reverified. The isolated profile remains available with its 253 verified files.

## SI-AR-025-R01 | Management acceptance

Accepted at 96/100 on 2026-12-10 for scoped runtime validation on Steam build 27205166. Independent review confirmed the archive, eight CSVs, seven images, and both p95 calculations. The recurring game-owned exception and startup warnings remain unresolved. First-use costs remain Phase 7 evidence. Automatic effective statistics, realized element outcomes, maximum HUD workload and marker-free validation remain open.
