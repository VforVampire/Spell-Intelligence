# Spell Intelligence project handoff

## Proje sahibi özeti

Kabul edilmiş son sürüm SI-T045 v0.33.0.0. Steam 27205166 yapısında tek oyunculu doğrulamada görev süresi, düşman ve savunma bilgileri, büyü ve element ayrıntıları, koşullu yükseltme önizlemeleri ve kayıtlı hasar payları gözlemlendi. Üç zorunlu performans eşiği SI-T045 oturumunda geçti. Quick Stats çakışmasını ele alan SI-T046 v0.34.0.0 çevrimdışı incelemeye hazırlandı; güncel aday SI-T048 v0.36.0.0. Oyun içi sağ yerleşim, performans ve güvenli kaldırma doğrulaması açık.

Devir için başlangıç noktası SI-T045 kaynak commit’i ve bu belge. SI-T046 inceleme arşivi ile bekleyen R02 çalışması ayrı durumdadır. Kayan DPS için SI-T047; savaş özeti, vuruş sayısı ve yerleşim ayarları için SI-T048 çevrimdışı adayları var, oyun içinde doğrulanmadı. Efektif büyü istatistikleri, kesin yükseltme sonuçları, XP ve bir sonraki görev zamanı ürün kapsamının tamamlanmamış parçalarıdır.

## Start here

Spell Intelligence is a read-only gameplay HUD and diagnostics project for The Spell Brigade on Windows x64. Product scope is local, owner-operated solo play on the verified Steam build. The project uses BepInEx IL2CPP and build-pinned generated interop. Installation, game launch, evidence export and rollback belong to separately authorized steps under Development Protocol v2.1. [Charter](PROJECT_CHARTER.md) · [Development protocol](DEVELOPMENT_PROTOCOL.md) · [Roadmap](ROADMAP.md) · [Decision register](DECISIONS.md)

| State | Reference | Meaning |
| --- | --- | --- |
| Accepted source baseline | `b38d2176421f5439d79cac57ff70d9f867bef076`, SI-T045 v0.33.0.0 | Latest scoped runtime acceptance. Steam build 27205166. |
| Prior detail baseline | `3a6d88adc0a5b63f17ab1575dc03977df034947d`, SI-T043 v0.32.0.0 | Accepted selectable enemy, spell and element detail views and guarded Tripod evidence. |
| Review candidate | SI-T046 v0.34.0.0, parent SI-T045 | Right-side preset, startup HUD settings, production preview opt-in, external detail control and bounded estimate-text reuse. Built and tested offline. Candidate files are in the local review archive. |
| Review candidate | SI-T046-R02 v0.34.2.0 | Reimplemented right-side preset, preview and detail settings and view selector on SI-T045, with regenerated interop pins. Offline only. The SI-T046 archive below was not found on the current machine. [Report](reports/SI-TR-046-R02.md) |
| Review candidate | SI-T047 v0.35.0.0, on SI-T046-R02 | Observed damage rate, F7/F8/F9 keys and HUD scale, each off by default. Offline only. [Report](reports/SI-TR-047.md) |
| Review candidate | SI-T054 v0.39.2.0 | Game stats frame on the left panels; not yet run. [Report](reports/SI-TR-054.md) |
| Review candidate | SI-T053 v0.38.0.0 | Readable left panel, on top of the SI-T052 layout fix; not yet run. [Report](reports/SI-TR-053.md) |
| Review candidate | SI-T050, no plugin change | Release tool, guide and handover-roadmap status. [Report](reports/SI-TR-050.md) |
| Review candidate | SI-T049 v0.37.0.0, on SI-T048 | Values on upgrade cards and game-styled HUD. Offline tested; installed 2026-12-26, runtime unconfirmed. [Report](reports/SI-TR-049.md) |
| Review candidate | SI-T048 v0.36.0.0, on SI-T047 | Hits-to-death, combat view, HUD offsets and section toggles. Offline tested; installed 2026-12-26, runtime unconfirmed. [Report](reports/SI-TR-048.md) |
| Pending research | SI-T024-R02 | Private local work and evidence on a separate older working tree. It has no runtime approval. SI-T024-R03 provides the accepted boundary. |
| Blocked research | SI-T044 | Objective and XP reader compatibility and lifecycle are unresolved. No feature candidate. |

The source baseline and review candidate have different approval status. Begin routine development from the accepted baseline. To resume SI-T046 review, verify the archived digest and apply its reviewed patch in an isolated checkout, then compare the packaged source identities. Keep R02 separate. [SI-T045 source report](reports/SI-TR-045.md) · [SI-T045 runtime report](reports/SI-TR-045-RUNTIME.md) · [SI-T043 runtime report](reports/SI-TR-043-RUNTIME.md) · [SI-T024-R03](reports/SI-TR-024-R03.md)

## Milestones and accumulated evidence

| Work | Result |
| --- | --- |
| SI-T001–T007 | Recovered project baseline, validated the loader and a bounded read-only mission clock. Initial HUD incompatibility was corrected in the scoped retest. Future objective scheduling stayed unknown. [Clock](reports/SI-TR-006.md) · [Objective timing](reports/SI-TR-007.md) |
| SI-T008–T019 | Added guarded enemy and player-defense acquisition, combined HUD, bounded enemy discovery and catalog aggregation. Startup profiling remained opt-in. [Defense](reports/SI-TR-011.md) · [Discovery and aggregation](reports/SI-TR-018.md) |
| SI-T020–T027 | Validated equipped spell ownership and stored stats, migrated to Steam build 27205166, added elemental ownership, multiple spells and offer observation, and consolidated render telemetry. [Migration](reports/SI-TR-025-R01.md) · [Multi-spell runtime](reports/SI-TR-026-RUNTIME.md) · [HUD and telemetry](reports/SI-TR-027-RUNTIME.md) |
| SI-T028–T035 | Established conditional Armor and Max HP/EHP previews, generalized spell-specific contributions, and added recorded-damage totals and approximate shares. Effective damage and cast-rate discovery and counter continuity remain unresolved. [Defense counterfactual](reports/SI-TR-028.md) · [Generalized spell upgrades](reports/SI-TR-033.md) · [Recorded damage](reports/SI-TR-035.md) |
| SI-T036–T041 | Reduced rendering and offer costs, added infusion previews and kept bounded cache comparisons, then expanded the enemy catalog. Scoped sessions still recorded mandatory failures. [Cache analysis](reports/SI-TR-039-RUNTIME.md) · [Catalog runtime](reports/SI-TR-040-RUNTIME.md) |
| SI-T042–T045 | Added selectable detail views and character-wide nominal upgrade gains. Validated Tripod and a mixed Wizard's Edge screen. Closed mission progression research as blocked. [Enemy detail](reports/SI-TR-042-RUNTIME.md) · [Expanded detail](reports/SI-TR-043-RUNTIME.md) · [Character upgrades](reports/SI-TR-045-RUNTIME.md) |
| SI-T046 | Prepared a right-aligned HUD alternative for Quick Stats overlap, controller commands and a consolidated capability matrix, release roadmap and runtime plan. Release status remains open. |

## What a user can see

| Area | Supported evidence and boundaries |
| --- | --- |
| Mission | Observed elapsed solo mission time and lifecycle clearing. Authoritative XP to next level and next-objective onset remain UNKNOWN. Existing XP reader is cumulative, with unresolved receiver and lifecycle gates for safe progression acquisition. |
| Enemy | Bounded recent observed maximum HP and source-contact ranges. Crabling, FleshCrab and Tripod have scoped runtime evidence. Snipjaw lacks a guarded runtime witness. Source contact is distinct from actual HP loss and projectile or special-attack damage. |
| Defense | Observed player stats plus derived armor-only damage reduction and EHP. Optional contact estimate uses compatible enemy and player snapshots. Dodge, shields, special attacks and other mitigation are outside that estimate. |
| Spell | Guarded owned spell roster and supported stored stat values, modes and infusion. SI-T043 verified seven Talon Slash detail values and modes. Effective Damage and Cast Rate, effective interval, actual projectile count and generalized modifier/cap forecasting remain unresolved. |
| Element | Twenty pinned configuration variants support configured summaries and qualified offer outcomes. Acid detail and Ice/Acid previews were observed. There is no runtime evidence for every double or mixed case. Owned infusion does not establish cast payload or realized damage. |
| Offers | Raw inputs and fallback, conditional Armor/Max HP and EHP, supported spell-specific nominal gains and conditional elemental identity. Character Damage and Cast Rate use `B × U / 100` when the sampled spell and reducer agree. Critical inputs are percentage points. Wizard's Edge showed Smg nominal +10 pp with nearby compatible Stage B samples. The evidence is window-level. Other new character categories and recipient-specific cache reuse remain runtime-unverified. |
| Analytics | Observed spell counters and approximate within-roster shares. Counter decreases and continuity limitations remain recorded. A recorded-damage rate (SI-T047) and a run summary (SI-T048) are offline, runtime-unverified candidates. Elemental damage attribution and prevented damage remain deferred. |
| Usability | Classic compact HUD, cached offers and Enemy, Spell and Element views. SI-T045 exposed overlap with native Quick Stats. SI-T046 offers a startup-selectable Right layout and a PowerShell view selector. SI-T048 candidate adds a Combat view, hits, offsets and section toggles. Right layout needs visual sign-off in game. |

[Enemy and detail evidence](reports/SI-TR-043-RUNTIME.md) · [Element configuration](reports/SI-TR-038.md) · [Exact offer and limitation evidence](reports/SI-TR-045.md)

## Performance and validation boundaries

The mandatory gates are p95 ≤ 0.25 ms for aggregate charged acquisition, positive-offer charged acquisition, and all-HUD paint. The optional HUD reference is 0.20 ms. Preserve complete histograms, first-positive inclusion, independent first-use records, shared-owner charges, allocation attribution and raw-buffer accounting. Keep expanded/hidden paint and refresh/CacheHit measurements separate for diagnosis. Exact raw p95 and histogram upper bounds are labeled differently below.

| Session on Steam 27205166 | Aggregate charged, ms | Positive-offer charged, ms | HUD paint, ms | Review outcome |
| --- | ---: | ---: | ---: | --- |
| SI-T037 | 0.2037 | 0.1906 | 0.235 | Mandatory PASS. Optional HUD target missed. |
| SI-T038 | 0.1678 | 0.8873 | ≤0.226 | Positive-offer FAIL. Elemental functions accepted in scope. |
| SI-T039 | 0.1205 | 0.1781 | ≤0.203 | Mandatory PASS. Historical allocation attribution remained open. |
| SI-T040 | 0.1857 | 0.2943 | 0.2987 | Positive-offer and paint FAIL. |
| SI-T041 | 0.1168 | 0.7330 | ≤0.213 | Positive-offer FAIL. Targeted experiment closed. |
| SI-T042 | 0.1256 | 0.2281 | ≤0.238 | Mandatory PASS. Detail-visible paint ≤0.270 ms exceeded the reference. |
| SI-T043 | ≤0.118 | ≤0.224 | ≤0.239 | Mandatory PASS. Detail-visible paint ≤0.255 ms, open preparation ≤0.267 ms. |
| SI-T045 | 0.1544 | 0.1989 | 0.1925 | Mandatory and optional PASS in compact HUD scope. |

**DERIVED from retained runtime traces and complete histograms.** SI-T045 sample counts were 392, 138 and 12,093 respectively, with zero active acquisition and raw paint losses. All 111 positive CacheHits met budget, with zero managed allocations in raw presentation, projection and residual. First positive acquisition was 12.9551 ms and first HUD paint was 588.8089 ms. Thirteen refresh samples included that first offer. SI-T043 open detail preparation recorded 1,564,168 steady managed bytes over 347 allocating observations. These are specific observed workloads and boundaries. Preserve the SI-T039 bounded comparisons and investigate new runtime changes within the same cohorts. [SI-T037](reports/SI-TR-037-RUNTIME.md) · [SI-T038](reports/SI-TR-038-RUNTIME.md) · [SI-T039](reports/SI-TR-039-RUNTIME.md) · [SI-T040](reports/SI-TR-040-RUNTIME.md) · [SI-T042](reports/SI-TR-042-RUNTIME.md) · [SI-T043](reports/SI-TR-043-RUNTIME.md) · [SI-T045](reports/SI-TR-045-RUNTIME.md)

## Repository and build map

- `ProbePlugin.cs` verifies Steam build, native image, metadata, Unity and loader/interop bindings. `ClockProbeComponent.cs` coordinates Unity-thread observations, lifecycles, diagnostics and painting. [Project sources](../src/SpellIntelligence.Probe/)
- `SpellProbe.cs`, `SpellRosterProvider.cs` and `SpellStoredStats.cs` perform bounded roster sampling. `UpgradeOfferPresentation.cs` combines conditional cards and caches their text. `MissionClockHud.cs`, `HudLayout.cs` and `IntelligenceDetail.cs` own draw layout and optional details. [Project sources](../src/SpellIntelligence.Probe/)
- The accepted project targets .NET 6 and builds with SDK 10.0.400 using pinned local loader and interop references. Set `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` before any authorized SDK invocation. Provide verified `LoaderCore` and `GameInterop` directories. Build or restore through the approved local feed only. SI-T046 evidence records two matching Release builds and PDB source digests. [Project file](../src/SpellIntelligence.Probe/SpellIntelligence.Probe.csproj) · [Migration and interop provenance](reports/SI-TR-025-R01.md)
- The offline .NET executable runs all suites. The 11 standard Python tests cover spell observation, telemetry wiring, the view selector and the release tool. Runtime capture and offline regression answer separate questions. [Tests](../tests/)

## Artifact inventory for the handoff

The archives and generated binaries are retained separately from Git. Verify the exact payload from the authorized local evidence store. Review ZIP manifests enumerate their members and source/package identities.

| Artifact | SHA-256 |
| --- | --- |
| `SpellIntelligence_SI-T045_REVIEW.zip` | `bb7cdee99e46b4d0223e55693e26e131560d4ce448d04e14d166050e6685662b` |
| `SpellIntelligence_SI-T045_RUNTIME_REVIEW.zip` | `6becccd693acabdafd72b2f8bcfaa520ab80b99d7cac092390b5b7bc2516f7bd` |
| `SpellIntelligence_SI-T046_REVIEW.zip` | `ab397cfaba6713a85613421ce367fc106cced03f2141a5d37624e920689eea70` |
| SI-T046 build-a DLL, 308,224 bytes | `8649468564a898fdf76ee12e6ca134b1a4ad775629dcad83e5d53a34f6e51597` |
| SI-T046 build-a PDB | `629e1a2be6cc349d8accdd5d1607a5cb8b0d890f074c339be13a92185bb89475` |
| Required interop-c inventory | `fee93ba084de2a4e72933baf1edff5603689d0916ae675d6a092c75810ce12ba` |

Keep game assets, loader binaries and generated interop, local logs and screenshots, credentials and pending R02 work in their existing evidence stores according to the repository rules. Existing review hashes are the cross-check for authorized transfers. [Ignore rules](../.gitignore)

## First action for the incoming maintainer

1. **Review SI-T052 first.** The open items are in [SI-TR-052](reports/SI-TR-052.md); in 0.37.1 the game style loaded with wrong padding and text sizes. **Also review SI-T049 and SI-T050.** Confirm the build hashes in [the latest reports](reports/SI-TR-050.md) and get approval for installation, rollback, settings, telemetry files and the separate launch. The SI-T046 archive steps apply only if that archive is recovered.
2. **Run the [SI-TR-050 checklist](reports/SI-TR-050.md) once authorized,** with all four detail views. Keep naturally absent cases unverified. Preserve failures and avoid repeating a session merely to obtain a passing percentile.
3. **Close installation and removal gates before personal-use release.** [The release tool](RELEASE_GUIDE.md) is tested on a fake folder only. Use closed-process validation, pinned loader and interop, typed config ownership, exact inventory and verified cleanup. Preserve existing user files. Review the mandatory p95 gates and readability in scope. Handle startup, refresh and expanded-panel costs only with bounded, attributable changes.
4. **Record the release decision and separate deferred research.** Keep effective Damage/Cast Rate, broad forecasting, XP, future objectives and Snipjaw evidence on their own tracks. SI-T044 should be reopened only with materially new receiver/lifecycle evidence.
