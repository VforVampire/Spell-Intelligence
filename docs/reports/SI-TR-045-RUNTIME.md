# SI-TR-045 | Runtime review

One normal owner-operated solo session used the approved v0.33.0.0 build-a candidate on Steam build 27205166. The four asset fingerprints and interop-c inventory were verified in deployment preflight. Scoped rollback removed 230 staged files, six diagnostics markers and three verified runtime additions and rechecked 988 historical evidence files. Twelve new diagnostic CSVs were preserved. Detail controls stayed disabled. The startup gate confirmed plugin load, 176 preloaded interop assemblies and a completed chainloader. The sanitized loader summary retains Unity, EOS and game exception signals without establishing their cause.

## Performance

DERIVED by nearest rank from the complete samples. The histogram upper bounds agree with the complete raw traces.

| Established cohort | Samples | Exact p95, ms | Histogram upper bound, ms | 0.25 ms gate |
| --- | ---: | ---: | ---: | --- |
| Aggregate charged | 392 | 0.1544 | 0.155 | PASS |
| Positive-offer charged | 138 | 0.1989 | 0.199 | PASS |
| All HUD paint | 12,093 | 0.1925 | 0.193 | PASS |

All paint belonged to the detail-hidden cohort. The positive cohort included 32 one-spell and 106 two-spell observations, all with three offer slots. The first positive acquisition remained in the cohort at 12.9551 ms and 113,456 B. The first sampled active acquisition measured 4.0114 ms and 82,064 B. The first paint measured 588.8089 ms and 99,240 B. The most expensive steady aggregate sample measured 15.2448 ms. Seven aggregate and five positive observations exceeded 0.25 ms. Spell sampled-active and raw paint losses were both zero. Full exports retain tails and attribution, including shared ownership charges and first-use evidence.

All 111 positive CacheHits were within the budget. Their charged p95 was 0.1347 ms and maximum 0.1884 ms. Their raw presentation, projection and upgrade residual all reported zero managed bytes. Projection p95 was 0.0051 ms and its maximum 0.117 ms. Thirteen positive Refreshed samples included the first positive offer, giving 12.9551 ms charged p95 and 7.1264 ms projection p95. The 12 later Refreshed rows had a maximum charged time of 1.4574 ms. The two Ineligible and 12 NoSupportedOffer rows are retained separately. This session does not resolve historical attribution or replace any earlier failed result.

## Observed behavior and limits

- **OBSERVED** at mission 01:22. The Common Wizard's Edge card reads +10% Base Critical Damage. The same screenshot's compact offer block shows character Critical Damage input +10 and **Smg: nominal +10 pp**. The pinned CharacterCriticalDamage configuration confirms the Common input of 10. Nearby three-slot samples include owned Smg/ID 7 with a compatible Critical Damage stored base of 150 and Flat mode, plus stored Cast Rate 1.455 in PercentAdd mode. This is window-level context. Existing telemetry does not identify the exact draw tick or export the per-card descriptors and recipient cache key.
- **DERIVED** in that mixed layout, the visible Smg spell-specific Cast Rate +15 gives 1.455 × 15 / 100 = +0.21825. Vitality Forge input +200 shows Max HP 1350 → 1550. The separate 01:00 capture shows Talon Slash +13.8 conditional Damage, raw-only character Size and Armor 112 → 138. The full 01:22 card capture shows a readable offer block. In screenshots with the game's Quick Stats open, that panel visually overlaps the left HUD.
- The nearby timing window contains ordinary Stage B rotation between Smg and Talon Slash and both Refreshed and CacheHit samples. Both critical-offer captures show Smg. Recipient-specific reuse and a different named character preview were not directly witnessed. Character Damage, character Cast Rate and Critical Chance remain visually unverified. The nominal +10 pp provides neither effective crit probability nor an effective Critical Damage prediction.
- At 01:25 the offer block is absent and the two-spell HUD is visible. All 101 post-run offer samples cleared. The screenshot pair shows a native Critical Damage change from 192% to 222%; available evidence cannot isolate its cause or assign that whole change to Wizard's Edge. Approximate recorded shares are readable for both spells. The retained sequence has counter decreases within compatible sampled contexts, so continuous accounting remains unresolved.
- Crabling and FleshCrab remain visible in the compact HUD. The 16-visit maximum was retained. Neither Tripod nor Snipjaw had an eligible witness in this session.

The package is for REVIEW. No separate rerun or product change was made.
