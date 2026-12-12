# SI-TR-038 | Elemental intelligence expansion

**REVIEW.** Candidate 0.28.0.0 targets Steam build 27205166. Accepted baseline `1b6f5dd179d934eb515742a3475b5b2f0ac98e13`. Candidate runtime performance and visual layout are UNKNOWN.

An eligible infusion offer now adds one compact, cached `Config |` line below its conditional result. The existing validated offer and owned roster supply the recipient and element. An uninfused recipient can preview the offered core. A recipient with one supported core can preview an unordered pair, including doubles. Already combined, missing or unknown owned elements and unsupported offer identities retain a raw choice without result or configuration. The native observer, ordinary combined HUD renderer, owned infusion footer, acquisition cadence, freshness and lifecycle rules retain their existing behavior. Configuration text is prepared only when a cached offer row changes. Raw, spell-only and defense-enhanced presentations count the configuration line and continue to use the same single offer-body label.

## Supported feature matrix

**VERIFIED configuration, build 27205166.** SI-T025-R01 and SI-T026 contain matching serialized records for all twenty results. The default line displays selected fields to fit the existing column. A line marked `Config` describes the indicated result if chosen.

| Result IDs and variants | Fields shown |
| --- | --- |
| 1 Fire | Burn branch input factor, scheduled count and interval |
| 2 Double Fire | Fire → Double Fire input factor and scheduled count, with the shared interval |
| 3 Lightning | Ricochet input factor and configured count |
| 4 Double Lightning | Extra-strike input factor and configured ricochet count |
| 5 Fire + Lightning | Burn input factor and configured ricochet count |
| 6 Acid | Acid duration and resistance reduction input |
| 7 Double Acid | Acid duration and damage reduction input |
| 8 Acid + Fire | Burn input factor and Acid duration |
| 9 Acid + Lightning | Acid duration and configured ricochet count |
| 10 Ice | Chill duration and input factor |
| 11 Double Ice | Freeze duration and freeze immunity duration |
| 12 Fire + Ice | Burn input factor and Chill duration |
| 13 Acid + Ice | Acid and Chill durations |
| 14 Ice + Lightning | Chill duration and configured ricochet count |
| 15 Dark | Corruption input factor |
| 16 Double Dark | Dark → Double Dark corruption input factor |
| 17 Dark + Fire | Burn and corruption input factors |
| 18 Dark + Lightning | Configured ricochet count and corruption input factor |
| 19 Acid + Dark | Acid duration and corruption input factor |
| 20 Dark + Ice | Chill duration and corruption input factor |

## Mathematical semantics and limits

The input scalar `D` belongs to a particular native effect branch. SI-T025 traced core handlers and SI-T025-R01 checked the corresponding operations on build 27205166. For a fixed `D` in the traced branches, Fire forms `D × 0.33` and Double Fire supplies `D × 0.45` before effectiveness processing. The coefficient difference is approximately 0.12, with a scheduled count change from 3 to 5 at 0.5 s. Dark and Double Dark supply nominal corruption coefficients of 1.5 and 2.625. Their configured coefficient difference is 1.125 and their behavior settings also differ. These comparisons use rounded display values from Float32 configuration. The structured evidence reproduces the actual stored coefficient deltas.

Fire application retains the greater of the prior magnitude and the incoming absolute magnitude, reapplies the incoming sign, caps summed scheduled counts at 20 and can retain an active deadline. Tick count and spacing therefore describe schedule parameters. The HUD publishes no total burn damage. Lightning's configured count governs search and dispatch and realized contacts depend on eligible targets. Acid resistance reduction passes through effectiveness. The displayed coefficient cannot determine final resistance or damage mitigation. Chill and freeze timers describe configuration. Freeze probability and immunity interactions remain dynamic. Mixed variants show selected component fields, and the data do not establish simultaneous application or proc frequency. Additional splash, ricochet-effect and knockback fields, behavior modes and trigger parameters are retained in the structured evidence. Their outcome comparisons are withheld.

**OBSERVED prior runtime.** SI-T026 recorded owned None → Lightning → Acid + Lightning. It also showed the offer and roster changing at different instants during a transition. An owned infusion describes roster state. Actual cast payload, element application, hit damage, counter continuity, automatic effective Damage and Cast Rate remain UNKNOWN. Rolling recorded-damage rates remain deferred.

See [build-matched effect research](../research/ELEMENT_CONFIGURATION.md) and [element identity and composition evidence](../research/SPELL_PANEL_AND_ELEMENTS.md). The pinned archival replay in `evidence/verify_element_previews.py` reconciles the build-matched revision, derived comparison fields, all twenty shown summaries and the SI-T037 name evidence.

## Spell naming

Spell type 15 uses **Vengeful Sprout** in both roster and offers. SI-T037 photographs at 00:46 and 00:49 link the native Vengeful Sprout cards to the Plant roster and numeric type 15. The raw diagnostic identity remains Plant. Existing public names were checked against the preserved observations for Necro Whirl (SI-T027), Phantom Blades (SI-T022 and SI-T026), Magic Missile (SI-T029 and SI-T033-R01), Hex Bomb (SI-T036), Chthonic Charge (SI-T021), Talon Slash (SI-T031) and Wicked Buzzsaw (SI-T034). Uncorroborated aliases retain their existing labels.

## Offline verification and runtime proposal

Twelve .NET offline suites and six Python tests passed. Focused checks cover the five uninfused results and all 25 ordered core pairs, unknown or unsupported configurations, offer clearing and expiry, cached zero-allocation steady presentation, and a mixed four-slot layout with elemental, spell, Armor and Max HP rows. The maximum accepted four-Armor height bound still passes. Actual widths, wrapping and readability in the native renderer remain runtime-unverified.

Two independent Release/net6.0 builds with SDK 10.0.400, the pinned interop-c inventory, local-only restore and `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` produced matching DLL and PDB bytes. `evidence/build-evidence.json` records version, size, hashes and 39 PDB source digests.

After separate deployment and launch approvals, use the established six diagnostics and one normal owner-operated multi-spell solo mission. Capture naturally offered core or combination choices alongside their native cards and owned infusion, then check the config line, conditional identity, mixed-offer layout and clearing. Check Vengeful Sprout, recorded damage and complete-roster shares where naturally available. Include ordinary spell and defense projections when observed. Leave missed offers and unsupported scenarios unverified. Preserve full sampled histograms, established first-use and steady-cohort boundaries, all positive offers including the first, acquisition phase and allocation splits, shared-owner charges, workload widths and raw-buffer losses. Compare aggregate charged acquisition, positive-offer charged acquisition and HUD paint independently against the mandatory **0.25 ms p95** limits. SI-T037 passed all three on its validated workload. Its optional HUD target and unresolved tails remain historical findings. No forced offers, faults or repeat launches are part of the proposal. Close normally and perform the scoped rollback and fingerprint checks.
