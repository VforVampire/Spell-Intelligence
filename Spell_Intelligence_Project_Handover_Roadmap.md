# Spell Intelligence
## Project Handover & Completion Roadmap

**Handover date:** 26 December 2026  
**Project:** Spell Intelligence — read-only gameplay intelligence for The Spell Brigade  
**Last evidenced candidate:** SI-T045 · v0.33.0.0 · Steam build 27205166  
**Next recommended work:** SI-T046 — Product Consolidation & Release Readiness  
**Decision status:** Proposed handover roadmap; not an authorization to change, deploy or release the software.

---

## 0. Proje sahibi için yönetici özeti

Spell Intelligence artık bir fizibilite çalışması değil. Oyun içindeki gerçek gözlemlerle beslenen, düşük maliyetli bir HUD, büyü ve element analizi, düşman/defans bilgisi ve yükseltme karşılaştırmaları sunan işlevsel bir aday durumunda.

**Hedefimiz artık her mümkün veriyi toplamak değil; güvenilir olan bilgiyi iyi bir kullanıcı deneyimine dönüştürmek.** Son aday SI-T045, tek normal solo oturumda üç zorunlu performans eşiğini geçti. Buna rağmen anlık maliyet sıçramaları, panel açıkken performans ve bazı teklif çeşitlerinin canlı doğrulaması tamamlanmadı.

Önerilen yol, iki ayrı hedefi birbirinden ayırır:

| Hedef | İçerik |
|---|---|
| **v1.0 — kişisel kullanıma hazır kararlı sürüm** | Var olan doğrulanmış özellikleri koruyan, okunaklı ve ayarlanabilir HUD; izlenebilir kurulumu, geri alımı ve performans doğrulaması olan sürüm. |
| **Uzun vadeli tam vizyon** | Efektif Damage/Cast Rate, güvenilir hasar hızı, sonraki seviyeye kalan XP, gelecek objektif zamanları ve ileri savaş analitiği. Yalnızca güvenli kaynaklar kanıtlanırsa eklenir. |

### Devir alan geliştiricinin izleyeceği yön

1. Önce gerçek Git çalışma ağacını, bekleyen R02 değişikliklerini ve SI-T045'in yönetim/commit durumunu doğrula. Aday arşivi tam repo yedeği değildir.
2. SI-T046 ile mevcut arayüzü sadeleştir: Quick Stats çakışmasını gider, yerleşim ve görünürlüğü ayarlanabilir hale getir, ayrıntı panelinin kontrolünü kolaylaştır.
3. İlk kullanım ve yenileme maliyetlerini ölç, yalnızca kanıtlanan maliyetleri optimize et. Açık paneli ayrı değerlendir.
4. Doğal olarak karşılaşılan eksik teklif ve düşman örneklerinin doğrulamasını kontrollü testlerle tamamla.
5. Kişisel sürümün kapsamını dondur; dağıtım, geri alma, sürüm uyumluluğu ve kullanıcı kılavuzunu tamamla.
6. Efektif hasar, DPS ve görev ilerleme tahmini gibi engellenmiş araştırmaları ayrı, kanıt koşullu işlere taşı. Güvenilir kaynak bulunmazsa UNKNOWN olarak bırak.

**Değişmez prensip:** Salt okunur çalışma, oyunun davranışını değiştirmeme, doğru kaynak anlamı, eski kanıtları koruma ve her canlı işlem için açık onay. Belirsiz bir değer göstermektense o değeri gizlemek tercih edilir.

Bu belge teknik devir için İngilizce devam eder. Bu tercih mevcut repository talimatlarıyla uyumludur; bu yönetici özeti Türkçedir.

---

# Technical handover

## 1. Product purpose and scope

Spell Intelligence exists to improve a player's in-run decisions without altering gameplay. It should answer: What is happening now? Which spell contributes what? What does an offered upgrade conditionally add? What is known about recent enemies and defense? Which effects are genuinely supported by data?

It is **not** an automated player, an optimization bot, a game-state editor, a replacement statistics engine, or a promise of compatibility with every game version or multiplayer configuration.

### Non-negotiable engineering boundaries

- Gameplay observation stays read-only. Do not mutate live game state, apply and revert upgrades, change saves/rewards, alter RNG, send gameplay commands, modify network state or manipulate synchronization.
- Use only build-matched, reviewed acquisition paths. A harmless leaf getter does not prove that its receiver is safe, compatible, current or correctly associated.
- Validate active run, scene, local ownership, concrete receiver, identity and age where relevant. Fail closed for stale, unavailable, duplicate, incompatible, invalid or non-finite observations.
- No unreviewed hooks, direct native calls by historical RVA, input interception, broad scans, interop regeneration, downloads, installations, profile changes or game launches. Scope and approvals govern these actions.
- Preserve game files and historical evidence. Keep proprietary game assemblies, generated references, raw local logs, machine-specific paths and credentials outside Git.
- Technical work/reports are English; Project Owner summaries are Turkish. Follow the actual repository's charter, task protocol and decision register as the governing authority.

Evidence vocabulary: **VERIFIED** (traceable confirmed fact, with static/runtime qualifier when needed), **DERIVED** (calculation from admitted inputs), **OBSERVED** (limited runtime witness), **ESTIMATED** (explicit approximation), **UNKNOWN** (insufficient evidence). A static finding is not a live observation; a single screenshot is not proof of every case.

## 2. Establish the actual baseline before touching code

| Identity | Current evidence |
|---|---|
| Game | The Spell Brigade — Steam App ID 2904000 |
| Last validated Steam build | 27205166 |
| Candidate | SI-T045 v0.33.0.0, build-a |
| Parent recorded in review archive | `3a6d88adc0a5b63f17ab1575dc03977df034947d` (SI-T043 baseline) |
| Runtime stack, as recorded historically | Windows x64, Unity 6000.0.74f1, IL2CPP; BepInEx 6.0.788 / Doorstop 4.5.0; packaged .NET 6.0.7 |
| Build stack | SDK 10.0.400; Release/net6.0 plugin; isolated interop-c reference profile; local feed only |
| Candidate tests | 14 .NET offline suites; 6 Python tests reported passing; two identical DLL/PDB builds |
| Last runtime deployment | Scoped temporary installation rolled back; 230 staged files, six markers and three verified runtime additions removed; 988 historical evidence files rechecked |
| R02 | Pending changes preserved; candidate verification records 44 source files checked. Exact intent and current diff must be recovered from the real repository. |
| Current status | Latest supplied packages say REVIEW. Management has reviewed SI-T045 in conversation, but the actual final Git commit and current worktree have not been inspected in this handover. Do not assume a commit or release occurred. |

### Handover preflight checklist

- [ ] Obtain the owner's actual Windows repository, not merely a review ZIP. Keep the local game installation separate.
- [ ] Read `AGENTS.md`, `docs/PROJECT_CHARTER.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md` and the task/report history.
- [ ] Obtain `git status --short`, branch, HEAD, recent history, staged/unstaged/untracked changes. Preserve R02, including untracked evidence or source; do not reset, clean or overwrite.
- [ ] Determine whether the accepted SI-T045 source has actually been committed. If not, reconcile the reviewed patch against its recorded parent, obtain/confirm the owner's commit authorization, and keep unrelated changes out of that commit.
- [ ] Verify the two SI-T045 archives against §10, manifests and build identities. Recover the approved local loader/interop references and historical evidence without copying them into Git.
- [ ] Reconfirm the actual installed game build and approved asset fingerprints. If they changed, stop before native acquisition; perform a separately reviewed compatibility migration.
- [ ] Reproduce baseline tests/builds using the pinned local feed and isolated output directories; compare hashes. Do not rebuild existing historical evidence in place.
- [ ] Obtain a specifically authorized next task. SI-T046 is the recommendation, not a standing permission.

**Recovery note:** The SI-T045 review ZIP contains a source snapshot, Git patch, tests, helper scripts, reports, evidence and manifest. It does **not** contain the actual DLL/PDB or the complete repository/docs, loader or proprietary reference profile. The runtime ZIP contains observations, not an installable mod. Do not distribute either as a production installer.

## 3. Current feature ledger

Status describes the evidenced scope, not a claim that every case has been observed. Feature entries below reflect SI-T034–T045 history, the SI-T045 source/report and runtime package, and SI-T044 blocked report.

| Capability | Status | What is delivered / what remains |
|---|---|---|
| Mission clock | Supported / OBSERVED | Run-scoped elapsed time, formatted MM:SS. Preserve existing validity and pause/lifecycle handling. Future events are not predicted. |
| Local player defense | Supported subset | Guarded HP/Armor and conditional damage reduction/projection; full effective HP is conditional, not actual HP loss in combat. |
| Enemy intelligence | Supported subset | Compact: recent two types, maximum HP and source contact damage ranges. Details: up to four valid observed types, conditional armor-only estimate. Catalog capped at 16 visits; clear at run end. |
| Enemy coverage | Partial | Tripod was witnessed in SI-T043; Snipjaw static mapping exists but remains without an eligible runtime witness. Do not identify other screenshot creatures by inference. |
| Owned spell roster and base stats | Supported subset | Stored Damage, Cast Rate, Size and supported detail scalars/modes; partial/stale data suppressed. These are not effective combat stats. |
| Recorded damage | OBSERVED / limited | Built-in per-spell cumulative counter, rounded agreement with Total Damage in historical sessions. Safe ownership gate; read at most once per eligible sample, fault isolation. Drops/zeroes exist; counter semantics are not enemy HP loss. |
| Approximate recorded share | DERIVED / OBSERVED | Denominator requires coherent samples for **every** owned spell, age at most 3 s and skew at most 2 s in source. Zero/invalid denominator or incomplete set hides share. |
| Element intelligence | Supported subset / partial live coverage | 20 verified configuration outcomes; Fire/Dark comparisons; active infusion shown where supported. Ice/Acid witnessed; double/mixed combinations require natural evidence where feasible. Config coefficients are not measured combat damage. |
| Spell-specific upgrades | Supported subset | Conditional contribution for admitted Damage, Cast Rate, Range and Lifetime pairs/tier exceptions (66 in SI-T045 report); unknown offers stay raw. |
| Character-wide ordinary upgrades | Partial runtime evidence | Damage, Cast Rate, Critical Chance and Critical Damage nominal contribution to the named, currently sampled owned spell. Wizard's Edge +10 pp witnessed; remaining three categories and recipient-specific reuse not directly witnessed. No whole-roster projection. |
| Armor / Max HP / elemental offers | Supported conditional subsets | Examples witnessed historically and during SI-T045; preserve owner/snapshot compatibility and fallbacks. |
| Projectile Count / nonlinear Size | Raw or stored-only | No verified ordinary projectile offer; nonlinear Size remains raw. No fabricated projection for caps, augments or output integers. |
| Optional intelligence panel | Supported / performance caveat | Enemy, Spell, Element views; default closed. SI-T043 witnessed all views; historical open-panel full paint above reference budget. SI-T045 tested closed only. |
| Effective Damage / Cast Rate | UNKNOWN | Cast payload and timer paths not safe enough; do not relabel stored values or nominal gains as effective. |
| Rolling DPS / actual HP loss / combat attribution | UNKNOWN | Counter temporal/identity continuity not proven; signed decreases retained diagnostically. No derived DPS or observed final damage claim. |
| Level, XP remaining, next objective | BLOCKED / UNKNOWN | SI-T044 found static getters but receiver and lifecycle gate unresolved. XP getter is cumulative; current/required pair absent. Future deadline/onset unknown. |

Formula semantics to retain:
- For an admitted PercentAdd mode with fixed stored base **B** and configured input **U**, nominal contribution = B × U / 100. Not the effective endpoint or effective cast frequency. Native Float32 rounding may differ.
- For admitted Flat critical inputs, the contribution = U percentage points (pp). No claim of effective critical probability, caps, relative percent gain or final damage.
- Approximate recorded share = 100 × each compatible recorded total / sum of every compatible roster total. Display only when the cohort conditions above hold. Do not clamp away a signed counter decrease in diagnostics.
- Armor-only contact estimates exclude Dodge, projectiles, special attacks and other mitigation. Do not equate them with actual lost HP.

## 4. Reading the codebase

Conceptual flow:

```text
Reviewed IL2CPP getters / local-owner gates
    → run-scoped provider snapshots (cadence, bounds, expiry)
    → pure/conditional calculations and bounded offer cache
    → cached presentation blocks (compact HUD OR offer preview; optional detail view)
    → passive IMGUI paint
    → opt-in bounded diagnostic exports and offline replay
```

Primary source directory: `src/SpellIntelligence.Probe/`. The table is a navigation guide rather than a claim about a new architecture.

| Area | Entry files |
|---|---|
| Plugin, build gate, setup | `ProbePlugin.cs`, `SpellIntelligence.Probe.csproj` |
| Scheduling, lifecycle, integration | `ClockProbeComponent.cs`, `MissionClockProvider.cs`, `MissionClockPresentation.cs` |
| Spell acquisition / owner & roster | `UnitySpellAcquisition.cs`, `SpellRosterProvider.cs`, `SpellProbe.cs`, `SpellStoredStats.cs` |
| Projections / offers | `UnityUpgradeObservation.cs`, `UpgradeOfferPresentation.cs`, `SpellUpgradeContribution.cs`, `PrimitiveSpellCalculation.cs`, `ArmorProjection.cs`, `MaxHealthProjection.cs` |
| Defense | `UnityDefenseAcquisition.cs`, `DefenseSnapshotProvider.cs`, `DefenseSelection.cs`, `DefenseProbe.cs` |
| Enemy discovery/catalog | `UnityEnemyRegistry.cs`, `EnemyDiscovery.cs`, `EnemyCatalogAcquisition.cs`, `EnemySnapshotProvider.cs`, `EnemyTypeCatalog.cs` |
| HUD / detail | `MissionClockHud.cs`, `HudLayout.cs`, `CombinedHudPresentation.cs`, `SpellHudPresentation.cs`, `IntelligenceDetail.cs`, `SpellIntelligenceDetail.cs`, `ElementIntelligence.cs`, `ElementDetailConfiguration.cs` |
| Diagnostics | `HudDiagnostics.cs`, `SpellDiagnostics.cs`, `EnemyCatalogDiagnostics.cs`, `DefenseDiagnostics.cs`, `TimingHistogram.cs`, `StartupProfiler.cs` |
| Offline regression | `tests/SpellIntelligence.Probe.Offline/` (executable offline runner); Python `tests/test_spell_observation.py`, `tests/test_spell_timing_wiring.py` |
| Offline research / analysis | `tools/inspect_native_build.py`, `tools/verify_enemy_prefabs.py`, `tools/extract_element_configuration.py`, `tools/spell_observation.py`, `tools/read_timing_histogram.py` |

Current detail controls: passive armed external-file selection. In source, `si-t043-intelligence-detail-control` arms control; `si-t043-intelligence-detail-open` is the open marker. Missing/invalid marker closes; empty open marker selects Enemy; exact ASCII `spell N` or `element N` selects a one-based slot 1–8 (valid data/roster still required). The product should make this easier without hijacking game input. These are existing implementation identifiers, not instructions to enable them without approval.

### Reproducibility entry points

The reviewed archive carries `evidence/deterministic-build.ps1` with explicit prerequisites: local verified loader core, interop-c inventory and targeting pack, SDK version 10.0.400, source scope checks, isolated CLI/NuGet dirs, local feed only, PathMap, Release builds with warnings as errors, and offline runner. Inspect the script and adapt only reviewed machine paths. Do not execute it blindly against a live checkout or copy an unreviewed binary.

The plugin project requires `LoaderCore` and `GameInterop` pointing to verified local references. Keep reference files out of artifacts. Distinguish the 178-entry build reference inventory (including non-DLL entries), 176 interop assemblies and 253-file profile inventory; they refer to different scopes.

## 5. Performance baseline and acceptance contract

SI-T045 runtime: nearest-rank p95, complete raw samples:

| Mandatory cohort | N | Exact p95 | Limit | Result |
|---|---:|---:|---:|---|
| Charged aggregate acquisition (established steady active cohort) | 392 | 0.1544 ms | 0.25 ms | PASS |
| Charged positive-offer acquisition (first positive included) | 138 | 0.1989 ms | 0.25 ms | PASS |
| All established steady HUD paint (detail hidden throughout) | 12,093 | 0.1925 ms | 0.25 ms | PASS |

The two archives and 73/35 manifest entries were independently checked during handover preparation. These three p95 values were also independently recalculated from their supplied raw CSVs using the established cohort rules (aggregate first-active duplicate removed; positive-offer includes first positive; paint first-use tracked separately). No game session or build was executed for this handover.

**Tail evidence must remain visible:**
- First positive: 12.9551 ms / 113,456 B; first active: 4.0114 ms / 82,064 B; first paint: 588.8089 ms / 99,240 B. First paint is a distinct first-use record, not part of the established steady paint p95.
- Maximum steady aggregate 15.2448 ms. Seven aggregate, five positive and 253 steady paint samples exceeded 0.25 ms. A passing p95 does not mean zero spikes.
- All 111 positive CacheHits met the threshold (p95 0.1347 ms, max 0.1884 ms); raw presentation, projection and residual upgrade management allocated zero managed bytes. Refreshed samples remain more expensive; first positive and later refreshed max 1.4574 ms must remain visible.
- SI-T042 detail-visible full paint p95 upper bound 0.270 ms; SI-T043 0.255 ms. SI-T045 did not test open detail. A passing overall or closed-panel cohort does not establish open-panel success.
- Historical positive-offer failures: SI-T034 0.428, T035 1.1795, T036 0.2636, T038 0.8873, T040 0.2943 and T041 0.7330 ms. T039 and T045 passed their respective sessions; historical root causes are not thereby proven.

**Acceptance policy:** preserve all three mandatory 0.25 ms p95 gates and their exact established sampling/cohort definitions. Retain first-use costs separately and include the first positive offer. Report phase histograms, sample counts, allocation, dropped/overwritten records, roster size, CacheHit/Refreshed outcomes, active/closed state and high-cost tails. Do not cherry-pick. Compare detail-open full paint separately against the 0.25 ms reference; the roadmap recommends making that an explicit v1.0 quality criterion, subject to owner approval (not a retroactive change to mandatory gates). Optional stretch target for paint: 0.20 ms, not a mandatory historical gate. No root-cause claim without attribution evidence.

## 6. Roadmap from SI-T046 to v1.0

The following phase IDs are proposed, not approved task assignments. Advance only after the applicable review/decision; the owner may combine or split them. Prioritize P0 (release-critical), then P1 (bounded verification) and only then P2 (research with new evidence).

| Sequence | Work package | Priority | Completion condition |
|---|---|---|---|
| 0 | Baseline reconciliation | P0 | Actual Git state/R02/commit resolved; review artifacts and environment pinned |
| 1 | SI-T046 · Product consolidation | P0 | Readable non-overlapping configurable HUD; safe panel controls; offline gates passed |
| 2 | Controlled runtime validation & performance hardening | P0 | Three mandatory gates, visual behavior, separate detail/first-use evidence; bounded fixes if justified |
| 3 | Coverage closure & scope freeze | P1 | Natural witnesses captured where possible; explicit exclusions/limits approved |
| 4 | Release candidate & personal-use packaging | P0 | Reproducible candidate, validated staging/rollback, instructions, version-specific compatibility |
| 5 | v1.0 owner acceptance | P0 | All release criteria accepted; approved distribution/install scope only |
| 6 | Research backlog | P2 | Separate entry gates; no fabricated functionality and no open-ended reruns |

### WP1 — SI-T046: Product Consolidation & Release Readiness

**Goal:** Turn the current experimental presentation into a usable product without changing the accepted game-data semantics.

Deliverables:
- Audit `visual/mixed-critical-0122-quick-stats.png` and the companion screenshots. The game's Quick Stats panel overlaps the left HUD in SI-T045. Resolve with layout, anchor and visibility choices; discover no new native Quick Stats getter unless separately scoped and justified.
- Provide configurable position/scale/visibility for compact and detail blocks, with safe defaults, bounds, reset behavior and invalid-settings fallback. Preserve the native-looking but distinct passive overlay; do not intercept game controls.
- Make Enemy/Spell/Element selection understandable via an external managed control/configuration mechanism. Preserve default closed, read-only activation, stale suppression, and no new gameplay-input binding. Define precedence for compact view, offer view, detail view and native menus.
- Preserve cached combined text and allocation-free unchanged-text paths where already established. Avoid adding scans, per-frame formatting, polling every draw, unbounded storage, or unnecessary native calls.
- Document configuration options and add offline layout/freshness/caching/error tests (1080p primary; smaller safe areas and scaled resolutions; single/multispell, long names, 3–4 offers where supported, no data, closed/end-run). Config corruption must fail safe.
- Study initial/native and refilled-cache costs using existing diagnostics first. If attribution warrants a code fix, make one bounded change with before/after evidence, not speculative prewarming of game methods.

**Exit:** preserved source and semantics, regression suite, two clean deterministic builds, manifest and build evidence, screenshot/layout plan and one scoped runtime validation proposal. Stop in REVIEW or BLOCKED. No deployment/launch/commit merely on task completion.

### WP2 — Controlled runtime validation and performance hardening

**Dependency:** independently reviewed candidate and explicit separate approvals for temporary deployment/rollback and launch.

- Preflight exact binary pair, installed Steam build/four asset fingerprints, loader/interop profile, game closed, patcher dir empty, generation disabled, collision-free targets, authorized marker/output scope and rollback ledger.
- One normal owner-operated multi-spell solo session. Main-menu load gate before mission; stop on mismatch, loader failure, unexpected game interaction, integrity or safety concern.
- Verify placement against Quick Stats and normal play, readable spell and offer rows, detail open/close and all three views where available, stale/unavailable rows and post-run clear. Do not force enemies, rewards, offers or RNG.
- Measure three mandatory cohorts plus detail-open/closed, first-use and refresh/cache tails. Record sample counts, actual cohort conditions and loss records; report optional target separately.
- Use the exact source/build and visible native offer evidence. A screenshot timestamp must not be asserted to match a precise acquisition/draw tick unless telemetry establishes that association.
- Perform verified scoped rollback and preserve diagnostics, screenshots, manifests, analytical replays and their hashes. Stop for review.
- If a gate fails, distinguish real source defect from unconfirmed hypothesis; inspect retained telemetry, propose narrowly supported remediation, and obtain separate approval for any retest. No automatic retry loops.

### WP3 — Coverage closure and feature freeze

**Goal:** eliminate high-value ambiguous claims, not force 100% random encounter coverage.

| Item | Acceptance witness | If not naturally encountered / source missing |
|---|---|---|
| Character Damage/Cast Rate/Critical Chance | Native card + tier, same-frame named nominal preview, compatible owned sample/mode; no effective claim | Retain static/offline support, explicitly unobserved |
| Recipient rotation/cache key reuse | Current recipient changes correctly; newly keyed projection does not reuse stale recipient output | Keep explicit runtime limitation |
| Snipjaw | Naturally encountered exact supported prefab/receiver + guarded HP/contact observation | Catalog mapping remains static only |
| Double/mixed element outcomes | Natural offer/config and compatible owned infusion view | Retain static-supported subset, do not overclaim |
| Spell naming | Hex Bomb, Vengeful Sprout/other known labels where available | Source-tested, live witness pending |
| Defense / panel | Armor/Max HP native offer vs conditional preview; open panel readability/cost | Separate scope caveat, or release block for core UX |

Keep the existing 16-visit limit, sample age gates, fail-closed behavior and raw fallback. The owner decides whether naturally unobserved but statically supported cases can ship as explicitly scoped features. Do not add a new runtime session solely to produce an arbitrary missing witness without authorization.

### WP4 — Release candidate and packaging

1. Freeze a versioned feature matrix; accepted capabilities and evidence classes are named in the release notes.
2. Record compatible Steam build, loader/interop inputs, reproducible build instructions, hashes, source revision and test results.
3. Prepare an installable personal-use artifact only after licensing/distribution review and validation. Do not include proprietary game files/generated interop references or the owner's raw local evidence/credentials. Keep necessary local references separate.
4. Create a concise installation/configuration/update/uninstall guide with tested rollback. Describe incompatible build behavior, default markers off, panel controls, semantics and known limitations. Do not overwrite existing user modifications.
5. Define default performance/privacy settings, logs opt-in and bounded, and support procedures for missing data or new builds. Diagnostics remain off by default outside authorized tests.
6. Complete release-candidate manifest, build identities, final tests, controlled runtime report and decision record. Stop for owner release approval.

### WP5 — Definition of done for the scoped personal-use v1.0

- [ ] Owner-approved release scope and version; actual reviewed source committed/reconciled, pending R02 protected.
- [ ] Latest intended release candidate successfully builds twice with identical artifacts, all applicable offline checks pass, manifest and source identity match.
- [ ] All three 0.25 ms runtime gates pass on the release candidate under an approved normal solo session. Detail-open subcohort separately evaluated; owner accepts any explicitly documented residual deviation or blocks release.
- [ ] HUD remains legible, configurable, non-overlapping in tested layouts; offers and three detail modes behave and clear safely.
- [ ] No unsupported metric promoted to effective, exact or whole-roster. Missing witnesses and known first-use spikes explicitly disclosed.
- [ ] Build/asset guard and no-game-mutating behavior preserved; documented safe install/update/uninstall/rollback and local-only dependency setup.
- [ ] Exact artifact and evidence inventory retained; post-test restoration verified.
- [ ] Owner authorizes release/distribution and any persistent installation separately. Solo validation does not imply multiplayer support or publisher approval.

Release recommendation: **do not make all P2 research a precondition of v1.0**. Deliver the useful and reliable subset first. A release candidate is not yet a release.

## 7. Gated research backlog — not part of the v1.0 critical path

| Research track | Why blocked | Re-entry criterion |
|---|---|---|
| Effective Damage and Cast Rate | Prior payload and timer routes do not safely establish effective values. | Build-matched static semantics + guarded receiver and owned lifecycle + no side effects + natural comparison plan distinguishing stored rate, actual interval and final effective values. |
| Damage rate / rolling DPS | Counter resets/decreases and instance identity continuity unresolved; recorded total is not enemy HP loss. | Stable per-instance/run identity, demonstrated counter semantics, reset behavior and appropriate time base. Signed differences, time window and unavailable states tested. At most describe a *recorded* rate if that is the validated meaning. |
| XP to next level | Gathered XP is cumulative, not current level numerator; no verified compatible current/required pair. | SI-T044 static receiver compatibility and run association resolved, meaningful new decision value, guarded current/required snapshot + natural level-transition witness. |
| Active objective progress/timer | ObjectiveDirector singleton resolution and active tracker lifecycle unresolved; native UI already provides much of the data. | Build-matched compatible acquisition and activation/replacement/clearing; type-specific progress units; independently visible native progress/time comparison. |
| Future objectives / boss/wave timeline | Nominal historical waiting configuration is not an actual deadline; weighted selection and scheduling are distinct. | A safe authoritative scheduled deadline or explicitly bounded, validated forecast with uncertainty and clear utility. Otherwise UNKNOWN. |
| Projectile projections, nonlinear stats, elemental combat behavior, richer enemy scaling / combat events | Insufficient supported offers, effect ordering, caps or dynamic combat semantics. | New specific configuration/native evidence and guarded observation with isolated regression / natural runtime comparison; no temporary apply-revert of game state. |

**Stop rule:** SI-T044 is BLOCKED, not unfinished coding. Reopen only when a new qualifying source/proof changes the eligibility matrix. Do not duplicate research just to advance a task number.

## 8. Operating procedure for every subsequent task

```text
Owner-approved scope
  → review baseline + characterize the problem
  → minimal evidence-driven implementation OR BLOCKED report
  → offline tests + deterministic builds + review manifest
  → REVIEW (stop)
  → independent source/management decision
  → separately approved temporary deployment + verified preflight
  → separately approved one normal solo launch and menu gate
  → runtime evidence + scoped rollback + integrity check
  → runtime REVIEW (stop)
  → owner decision / scoped commit approval
  → next task
```

A blocked task must report missing preconditions and the minimal evidence that would unblock it, with no speculative candidate. A failed performance threshold must be explicitly recorded as FAIL; no relaxed thresholds, excluded first positive rows, unapproved retries or revision of prior failures.

Each engineering handoff should include: task ID, actual parent and candidate version/build, exact code paths/changes, static and runtime evidence classifications, tests/build hashes, package manifest, limitations, prior evidence preservation, proposed next step and precise approvals requested. Do not use an audit score as a substitute for acceptance decisions.

## 9. First work session: recommended task brief

**SI-T046 — Product Consolidation & Release Readiness (proposed).**  
Use SI-T045 as the reviewed candidate baseline, after verifying actual Git state and resolving its scoped commit status. Preserve pending R02 and historical evidence.

**Authorized scope to request:** read-only project inspection, offline implementation/tests within the repository, isolated reproducible build and review package creation. No runtime install, game launch, profile change or commit without applicable approval.

**Deliver:** a narrowly scoped patch for HUD usability (Quick Stats overlap, configurable visibility/position, easier passive detail selection); regression and layout tests; performance attribution notes and any justified minimal change; two identical DLL/PDB builds; manifest/evidence; one consolidated normal solo validation plan; explicit remaining feature limitations. Stop at REVIEW or BLOCKED.

**Do not:** reopen XP/next objective or effective Damage/Cast Rate research without new evidence, broaden enemy scans, relabel stored stats, weaken the performance contract, or remove historical failed runs. If the project already contains SI-T046 or later work, reconcile that state first instead of blindly implementing this proposal.

## 10. Evidence and recovery index

These links are owner-library references to retained evidence, not production downloads. Share the actual access-controlled files with the receiving developer through the owner's approved channel. Preserve the exact bytes.

| Artifact | Use |
|---|---|
| [SI-T045 REVIEW archive](https://chatgpt.com/library?file_id=libfile_1b4ef13b983481919de9165006b9d615&account_id=personal) | Source snapshot, `SI-T045.patch`, `docs/reports/SI-TR-045.md`, deterministic build recipe, evidence/manifest and tests |
| [SI-T045 RUNTIME REVIEW archive](https://chatgpt.com/library?file_id=libfile_f2754ccb893881918b56cfba9fe0a376&account_id=personal) | `SI-TR-045-RUNTIME.md`, 12 diagnostic CSVs, five screenshots, raw-tail and session analyses, rollback and preservation summaries |
| [SI-T044 BLOCKED report](https://chatgpt.com/library?file_id=libfile_87a6ed9f0dc08191b188ab2c26074b33&account_id=personal) | Progression getter source matrix and receiver/lifecycle blockers |
| [SI-T043 Runtime Review](https://chatgpt.com/library?file_id=libfile_18e94ad863ac8191bab896fcc602f150&account_id=personal) | Historical detail-view and Tripod evidence; per conversation/report references |
| [SI-T039 Runtime Review](https://chatgpt.com/library?file_id=libfile_490f2a0a77308191a54d637e56b5b70d&account_id=personal) | Historical cache-path and performance improvement evidence |
| [Original SI-T001 v1.1 task](https://chatgpt.com/library?file_id=libfile_717791d681848191a792ce9f556e362e&account_id=personal) | Seven-module discovery scope and original feasibility intent |
| [Repository AGENTS.md](https://chatgpt.com/library?file_id=libfile_343e756d3a4c8191a3b5f698f42f0418&account_id=personal) | Repository working rules and report language |

Exact identity ledger (SI-T045):

| Artifact | SHA-256 |
|---|---|
| Review ZIP | `bb7cdee99e46b4d0223e55693e26e131560d4ce448d04e14d166050e6685662b` |
| Runtime review ZIP | `6becccd693acabdafd72b2f8bcfaa520ab80b99d7cac092390b5b7bc2516f7bd` |
| Build-a DLL (recorded; binary not supplied) | `758bd7476c3073d17c52e3b6aa3375a309c8a25ed35f199e9fe956b1ff0a6531` |
| Build-a PDB (recorded; binary not supplied) | `eb1709ba0bc3db99791daed90d5497f5c1e22c7f7b000662f113f16e6ec5e4a8` |
| Interop-c build reference ledger (recorded) | `fee93ba084de2a4e72933baf1edff5603689d0916ae675d6a092c75810ce12ba` |
| Deployment inventory (recorded in runtime rollback summary) | `6cfc60e71e80cf08d06289963ddcda5cece7505f43cd24c0a0c02f85b4beb513` |

Supply to the successor: actual repository and current branch/HEAD/diff (including R02), governing documents, current source and build scripts, authorized access to the pinned local loader/interop profile, retained archives/evidence directory and ledgers, and the current owner approval/decision history. Do not share credentials or machine-specific secrets. Review ZIPs are partial recovery artifacts, not a substitute for this handoff.

## 11. Handover limitations and decisions

- This roadmap is based on the latest supplied SI-T045 packages, direct inspection of their contents and source, SI-T044 report, the original discovery task and repository instructions, plus prior reported milestones. Both latest ZIP hashes and all manifest entries matched; raw performance calculation reproduced.
- The original local Windows repository, current `docs/PROJECT_CHARTER.md`, `docs/ROADMAP.md`, `docs/DECISIONS.md`, actual binaries, game installation and R02 diff were not available in this workspace. No claim is made that the real repository, artifacts or deployment state were freshly verified.
- The reported historical acceptance results remain scoped to their sessions. Tests/builds were not rerun, and no code, game, Git or installation changes were made while preparing this document.
- Proposed task sequencing, personal-use v1.0 freeze, open-panel quality criterion and research deferral are management recommendations for owner approval, not previously approved policy.
- No date or percentage of total completion is assigned: work remaining in the research tracks depends on technical feasibility and evidence, not just implementation time.

**Guiding principle:** ship what is trustworthy; preserve what is uncertain; never turn uncertainty into a displayed fact.

