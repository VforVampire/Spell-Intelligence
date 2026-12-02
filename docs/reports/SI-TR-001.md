# SI-TR-001 · Technical discovery and feasibility audit

Spell Intelligence · SI-T001 v1.1 · 2 December 2026 · **REVIEW**

## 1. Executive Summary

The best first target is elapsed mission time. A published mod reads a specific run-time member and another documents a clock that pauses during upgrades. A second traceable lead is enemy damage accounting. Neither lead establishes what the owner's installed game returns. Local Windows discovery was blocked because the selected workspace runs Debian and exposes no Windows Steam library. The installed build, authoritative schedule, damage semantics and upgrade calculations remain open.

The project repository, evidence map and conditional architecture are ready for independent review. No game formula or complete feature reached CONFIRMED.

## 2. Environment Report

| Item | Finding | Evidence and scope |
| --- | --- | --- |
| Target and product identity | The Spell Brigade, Windows/Steam, public app ID 2904000 | [Official Steam listing](https://store.steampowered.com/app/2904000/The_Spell_Brigade/). Local manifest unavailable. |
| Inspection host | Debian 13, Linux x86_64 | OS release and uname. Host architecture describes the inspection machine only. |
| Installation directory, game version, build ID | UNKNOWN | No Windows drive or Steam library in the checked locations. Local appmanifest_2904000.acf unavailable. |
| Unity version, backend, process architecture | UNKNOWN for installed game | IL2CPP/x64 is a candidate from package dependencies. Resolve using UnityPlayer version/log, game executable PE machine field and backend-specific file layout. |
| Relevant binaries, metadata | Local paths and presence UNKNOWN | No supplied game executable, UnityPlayer.dll, GameAssembly.dll, global-metadata.dat or managed assemblies. |
| BepInEx version, interop, mods, manager profile | UNKNOWN on Windows | Need both game directory and active profile inventory. A profile can supply dependencies absent from the installation directory. |
| Available here | Git 2.56.1, ripgrep 15.2.0, Python 3.12.14, file, curl, GNU objdump 2.44 | Shell tool checks. File and objdump could inspect PE type if available. |
| Managed tools | dotnet, mono, csc, msbuild, ildasm, ilspycmd and PowerShell unavailable on PATH | Installed Windows SDKs and tools UNKNOWN. For a future C# build a compatible SDK is required. Static documentation needs none. |

## 3. Technical Findings

The package inventory establishes declared dependencies, not installed versions. The four Zamos packages have empty website fields in that inventory. Their public pages document features, but a source release and reuse license could not be established. Archive requests returned HTTP 403. Treat their documentation as design references only. Compatibility with the owner's build is UNKNOWN for all five packages. [Thunderstore community package API](https://thunderstore.io/c/the-spell-brigade/api/v1/package/)

| Reference and inspected release | Documented approach and dependencies | Interoperability or conflict |
| --- | --- | --- |
| [Better Stats Menu 2.0.2](https://thunderstore.io/c/the-spell-brigade/p/Zamos/Better_Stats_Menu/) | Extends stats overlay with cap indicators, spell bonuses, augments, total DPS, scroll and party pages. Declares BepInExPack_IL2CPP 6.0.788. Mod Menu optional. | Potential comparison display. Formula, rounding and DPS window unspecified. Duplicate panels may overlap. |
| [Mission Timer 1.0.0](https://thunderstore.io/c/the-spell-brigade/p/Zamos/Mission_Timer/) | Mission-bar time and objective markers. Author describes a game clock frozen on solo pause and upgrades. Requires pack 6.0.788 and Mod Menu 1.0.0. | Compare marker timing and placement. A visual marker alone cannot distinguish a stored deadline from an estimate. |
| [Mod Menu 1.0.2, Zamos](https://thunderstore.io/c/the-spell-brigade/p/Zamos/Mod_Menu/) | BepInEx config discovery and HUD layout API in BrigadeModMenu.dll, including BrigadeModMenu.Menu.AddPage and HudEditor.Register. Requires pack 6.0.788. | Optional UI integration. Verify registration lifetime and HUD ownership. The similarly named Everelsu package uses another loader. |
| [DamageMeter 1.1.1](https://thunderstore.io/c/the-spell-brigade/p/girthy_mods/DamageMeter/) | Host-side damage accounting, rolling DPS (default 10 s), per-player and per-spell views. Requires pack 6.0.788. Public source, MIT. | Reference points for a solo observer. It also reads native field offsets and sends network snapshots. Shared hooks, F3/F4 and HUD placement can conflict. No implementation imported. [License](https://github.com/kamikaze-skynet/DamageMeter/blob/0640e7de8272ca45b8e636f79614c44096495014/LICENSE) |
| [Brigade Essentials 1.0.0](https://thunderstore.io/c/the-spell-brigade/p/Zamos/Brigade_Essentials/) | Modpack declares 14 dependencies including pack 6.0.788, Mission Timer 1.0.0, Mod Menu 1.0.0, Better Stats Menu 2.0.0 and Mission Bar Fix 1.0.0. | Useful future coexistence profile. Its components share the HUD and may change mission-bar visibility. Pack membership confers no code license or compatibility guarantee. [Dependency list](https://thunderstore.io/c/the-spell-brigade/p/Zamos/Brigade_Essentials/required) |

DamageMeter's pinned source uses a float wrapper for run seconds, a separate Unity time source for damage buckets and a postfix on an enemy accounting method. Substituting either clock for the authoritative mission timeline requires validation. Its classifier skips unrecognized sources, so matching its per-spell total would be insufficient to prove complete attribution. Two additional MIT source references identify offer filtering and elemental execution targets. Their gameplay-changing behavior makes them references for static identification only. [Game Data Map and pinned sources](../research/GAME_DATA_MAP.md)

## 4. Feature Feasibility Matrix

Statuses apply to the specified slice. Complexity is a planning estimate contingent on local metadata and a compatible loader. No runtime or installed-build confirmation exists.

| Module | Status and evidence | Approach and dependencies | Complexity, risk and validation gate |
| --- | --- | --- | --- |
| SI-M01 Mission | LIKELY for elapsed time, UNKNOWN for future schedule. DM and Mission Timer. | Read validated run clock and inspect objective definitions. | Low for display, higher for conditional events. Compare pause, shop, transition and objective onset. |
| SI-M02 Enemy | UNKNOWN for attack-specific scaled stats. DM identifies an enemy health type. | Match archetype, live HP and individual attack definitions. | High. Separate scaling and instance effects across enemy tiers and difficulty. |
| SI-M03 Defense | UNKNOWN. Enemy accounting supplies no incoming damage pair. | Trace player raw, absorbed and applied stages with attack context. | High. Validate armor order, shields, dodge, healing and rounding. |
| SI-M04 Spell | LIKELY for displaying some spell stats, UNKNOWN for effective DPS. Better Stats Menu. | Match definitions to equipped instances and verified modifier sources. | Medium for display, high for models. Check each spell's unit, cadence, caps and hits. |
| SI-M05 Element | UNKNOWN for numeric mechanics. TI names combination and execution paths. | Locate effect definitions, active status and attributed ticks. | High. Verify reapplication, immunity and multi-source ownership. |
| SI-M06 Upgrade | UNKNOWN. UU identifies offer checks only. | Read materialized offers and snapshot current modifiers. Evaluate only proven pure relationships. | High. Test caps, rounding and dependent stats against real choices. |
| SI-M07 Combat | LIKELY for selected outgoing sources, UNKNOWN for complete attribution, incoming and prevention. DM static source. | Verify event amount, target, ownership and clock. Aggregate finite windows locally. | Medium for totals, high for attribution. Compare lethal hits, ticks and unknown sources with HP deltas. |

## 5. Game Data Map

The [seven-module map](../research/GAME_DATA_MAP.md) records exact external identifiers, semantics claimed or demonstrated by their consumers, missing data, lifecycle assumptions and validation gates. For example, DamageMeter's postfix takes an amount and DamageInfo. Its signature does not establish the original method's return type or whether the amount includes overkill.

## 6. Mathematical Integrity

No installed-game formula is VERIFIED. The following assessments use the [data map](../research/GAME_DATA_MAP.md). Each gate describes future validation. No experiment was executed.

| Question | Conclusion and supporting evidence | Approach, uncertainty and validation gate |
| --- | --- | --- |
| 1 Armor → reduction | UNKNOWN. No incoming formula or denominator. | Hold attack, difficulty and other modifiers fixed. For positive raw damage compare matched raw and post-armor values over several armor levels. An observed ratio applies only to that stage and context. |
| 2 Raw vs final | UNKNOWN. DM observes outgoing credited damage. | Identify player input and final HP application for the same hit. Check shield absorption, overkill and minimum-damage cases. |
| 3 Defensive order | UNKNOWN. No applicable implementation. | Compare single and combined modifiers at values where candidate orders predict distinguishable rounded results. Reject an order if any matched sample disagrees. |
| 4 EHP and hits to death | Conditional arithmetic, game applicability UNKNOWN. | For positive current HP H and constant actual HP loss d per hit, hits = ceil(H/d), assuming death at zero. For constant retained fraction f>0, raw-damage EHP = H/f before per-hit rounding. Exclude regeneration, shields, avoidance and death prevention unless modeled. With zero loss give no finite hit count. |
| 5 Base vs modifier vs effective | UNKNOWN. Better Stats Menu displays bonuses, without proving provenance. | Trace one definition and runtime instance before/after a natural upgrade. Require independently sourced base and resolved values. |
| 6 Spell damage and cadence | UNKNOWN. No body or cast trace. | Measure per-hit damage, interval, burst and downtime separately by spell and variant. Confirm units and distinguish casts from projectiles. |
| 7 Theoretical DPS | UNKNOWN per spell. Displayed total lacks a model definition. | For a proven repeating cycle use expected credited damage per cycle / cycle duration. State target count, hits, crit probability, range and uptime. Validate first on a single target with stable modifiers. |
| 8 Element tick rules | UNKNOWN. TI names an execution hook. | Follow one source on a fixed target. Record application, first/last tick, interval and damage. Repeat just before expiry to distinguish refresh/stack/overwrite. |
| 9 Element interactions | UNKNOWN. TI names combiners, with altered behavior. | Compare one element and one spell modifier alone and together. Verify application rate as well as amount; control resistances and crits. |
| 10 Element attribution | UNKNOWN. DM recognizes tornadoes and explosions, skips unknown kinds. | Require owner and originating effect through delayed ticks. In ambiguous cases preserve an unattributed total. |
| 11 Side-effect-free preview | UNKNOWN. Offer eligibility is the only numeric-upgrade-adjacent lead. | Snapshot an already offered choice. Use a pure evaluator only after implementation inspection, otherwise an independently validated model. Compare to the naturally selected outcome. |
| 12 Dependent projections | UNKNOWN. No dependency graph. | Vary one scroll, augment or infusion at a time. Invalidate affected outputs when dependencies cannot be captured. |
| 13 Caps/order/rounding | UNKNOWN. UU targets offer limits. These differ from numeric stat caps. | Test below, at and above each threshold and at rounding boundaries. Compare underlying precision and displayed rounding separately. |
| 14 Observed attribution | UNKNOWN for this build, plausible outgoing observer from DM. | Match one event to one hit, target and source. Include lethal hits, damage over time, simultaneous hits and excluded sources. Reconcile counts and credited amounts independently. |
| 15 Metric separation | Feasible by definition at the model layer. Game inputs UNKNOWN. | Label theory with assumptions. Define observed DPS as accepted event damage in (t−w,t] / w for a full positive window of active mission time. Withhold partial windows or label their actual duration. Reset at run boundaries and exclude paused time only after clock validation. |

Release a derived value only when inputs and relationships are validated for its build and context. Missing raw damage, a zero baseline for relative change, or a stale snapshot yields unavailable for the affected output. No general armor curve, proc rate or universal spell DPS is assumed.

## 7. Compatibility & Safety

Bind each provider to the inspected build and member types. On a mismatch, invalidate that provider, clear its cached snapshot and show unavailable with a diagnostic reason. Keep a reliable clock usable if damage attribution fails. Identical signatures across builds still require behavioral regression checks.

A future installation test would use an approved isolated manager profile. First inventory loader, profile and files. Deploy only the project's plugin into its own profile subdirectory, after a separate deployment approval. To remove, close the game, disable the plugin/profile, remove only project-owned files and restore original launch selection. Check normal startup and the profile inventory. Avoid manual loader replacement and avoid mixing loaders. No such procedure was run.

Keep observers synchronous only long enough to copy necessary primitive data. Bound counters, history and diagnostics. Measure allocations, frame time and dropped events against a baseline in a later authorized solo run. Network authority can change which events are visible. Multiplayer requires separate assessment of host/client ownership, duplicate events, missing client data and authorization. Reusing DamageMeter's snapshot broadcasts would expand scope. Keep binaries, assets, generated references and personal logs local. Review each dependency license before distribution.

## 8. Architecture Recommendation

Start with one build-specific clock provider. The adapter owns loader lifecycle, typed references, cleanup and a per-feature compatibility check. It emits immutable observations with unit, run identity, sample time, build, evidence class, source and validity reason. The UI consumes observations or analytical results. It displays unknown/stale states and never reaches through to live game objects. Update the clock display at a controlled interval, invalidate on run or scene changes and verify behavior on pause before choosing the sampling clock.

Pure C# services can later accept snapshots for spell-specific calculations and isolated upgrade projections. Combat analytics can accept copied events into bounded time buckets. Give the HUD and expanded panel the same view data. Keep configuration and rate-limited diagnostics at the adapter/UI boundary. A separate service process, database and plugin framework have no current justification.

| Dependency decision | Evidence and gate |
| --- | --- |
| Candidate loader and interop | BepInEx IL2CPP x64 is supported by the listed community pack. Confirm the installed backend and architecture first. If IL2CPP is established, inspect loader core, Il2CppInterop runtime and matching generated interop assemblies. If Mono is established, assess managed assemblies and the corresponding loader instead. [Pack description](https://thunderstore.io/c/the-spell-brigade/p/BepInEx/BepInExPack_IL2CPP/) |
| Target and references | DamageMeter targets net6.0 and uses local loader core and interop references with copy-local disabled. Its use of UnityEngine, Unity.Collections and Unity.Netcode reflects its own features. Determine the minimum game/Unity core and later UI references from the actual profile. Select an SDK/target matching that loader. [Pinned project file](https://github.com/kamikaze-skynet/DamageMeter/blob/0640e7de8272ca45b8e636f79614c44096495014/src/DamageMeter.csproj) |
| Observation | Prefer a verified read or existing event. HarmonyLib is used by the reference mod. Identify the actual Harmony/HarmonyX assembly identity and compatibility before considering any patch. Il2CppInterop and Harmony versions are unresolved. |
| Build and inspection | For an approved implementation use a local reference directory, disable automatic deployment and pin validated public dependencies. Required for a C# build: compatible SDK and reference set. Optional: existing assembly browser for signatures, PE tools for machine type. Generated interop alone cannot establish native method behavior. No installation requested in this audit. |

See the [decision register](../DECISIONS.md) for approval status.

## 9. Tests & Evidence

| Inspection actually performed | Reproduction or observed result |
| --- | --- |
| Workspace and mounts | In the parent workspace, ran pwd, ls -la, rg --files with hidden and ignored files included (excluding Git internals), and git rev-parse --show-toplevel. Git reported no repository. Two supplied text documents were present. /mnt and /media listed no entries. /mnt/c, /mnt/d, /run/media and the two common Linux Steam steamapps directories were absent. A findmnt query for Windows/network filesystem types returned no entries. This is a scoped access check. |
| Tool inventory | uname -srm, /etc/os-release, command -v for the tools in §2, git --version, rg -V, python3 -V and objdump --version. Results in §2. The Steam and Wine commands were also absent from PATH. |
| Public evidence | Read the Steam listing and Thunderstore author pages. Queried the community package API and inspected version_number, dependencies and website_url. Consult the versioned records when reproducing, as package pages can change. |
| Static source review | Read MIT DamageMeter's Plugin.cs, Tracker.cs, project file and LICENSE at 0640e7de8272ca45b8e636f79614c44096495014. Compared its postfix parameter list, class filtering, run lifecycle and time sources. Inspected the MIT-listed TI and UU hook declarations at the revisions in the map. No third-party implementation was copied. |
| Repository checks | Checked the complete non-Git file inventory, internal document links, canonical input byte equality, required report sections, module/criterion coverage and representative ignore patterns. See §11 for the expected file set. |
| Runtime, build and unit tests | None executed. No production code or test binary was created. Windows game and SDK evidence was unavailable, and runtime probes are outside this authorization. No gameplay measurements or player data were collected. |

## 10. Blockers & Unknowns

The critical missing input is the owner's installed Windows build. Inspect Steam's library mapping and appmanifest_2904000.acf for appid, buildid and installdir. Within that installation, inspect executable PE machine type, UnityPlayer file version, backend binaries and metadata layout. Inspect the active mod-manager profile separately, including existing loader version, plugin inventory and generated references. Record only sanitized names, versions, relative paths and necessary signatures. Avoid publishing log contents, account paths or binaries. On Windows, dotnet --list-sdks would distinguish available SDKs from loader-provided runtimes.

The purity of accessors, meaning of the clock during shops, origin of objective timestamps, survivability pipeline and completeness of damage attribution are unresolved. Static discovery should come first. If it proves insufficient, a separately approved probe could sample only a validated mission-clock read at 4 Hz and cache the last sample in memory. Use solo missions, normal pause/resume, one upgrade choice and a second run. Pass if the clock follows the independently visible elapsed progression to display precision, freezes during verified game freezes and resets at the next run. If no independent clock comparison exists, record partial evidence. Check collection overhead and frame time against an uninstrumented run. Stale object references, callback errors and extra allocations are potential side effects. Disable on read failure, release subscriptions and remove only the probe from the test profile after exit. No probe approval or implementation is implied.

## 11. Files Changed

| File | Purpose |
| --- | --- |
| AGENTS.md | Practical repository instructions |
| README.md | Project entry point and links |
| .gitignore | Local references, game content, credentials and output exclusions |
| docs/PROJECT_CHARTER.md | Original SI-PR-001 v1.1 |
| docs/ROADMAP.md | Phases and decision gates |
| docs/DECISIONS.md | Approved constraints and proposed/open decisions |
| docs/tasks/SI-T001.md | Original approved task v1.1 |
| docs/research/GAME_DATA_MAP.md | Build-specific unknowns and externally identified sources |
| docs/reports/SI-TR-001.md | This technical audit |

All nine are new documentation or repository policy files. Git metadata was initialized locally. The game installation, saves, mod profiles and production code were untouched. No remote was created.

## 12. Proposed Next Task

**SI-T002 · Verify the Windows build and mission-clock candidate.** Priority P0, Phase 0, PROPOSED. Owner/management approval and read access to the target Windows library and relevant active profile, or an equivalent sanitized local inspection record, are prerequisites.

1. Capture manifest build ID, Unity evidence, executable architecture, backend, loader/profile inventory and SDK availability with reproducible read-only checks.
2. Inspect already available metadata or generated references for RunManager.currentRunTimeInSeconds. Record exact assembly, namespace, declaring type, member kind, data type and access path if present. Check lifetime and possible side effects against accessible implementation evidence.
3. Examine any adjacent objective schedule representation. Classify direct time, derived forecast or UNKNOWN. Keep runtime validation as a separate approval request.

Acceptance requires a traceable installed-build identity and a source for each reported environment fact. For the clock, supply a locally matched signature or a reproducible negative search in the relevant artifacts. Record schedule and clock semantics with their evidence level, and document any missing prerequisites. No game launch, installation, live patch or production HUD is needed for this proposed static task.

## 13. Acceptance Status

| Criterion | Assessment | Basis |
| --- | --- | --- |
| AC-01 Environment identification | SATISFIED | §2 and §9 document the explicit access-limitation branch of the criterion. Installed environment remains unknown. |
| AC-02 Development stack | PARTIALLY SATISFIED | §8 identifies the candidate stack, locally unavailable tools and dependency gates. An installed-build-specific recommendation awaits Windows evidence. |
| AC-03 Game data mapping | SATISFIED | All seven modules mapped with external member provenance or explicit UNKNOWN. Local metadata matching remains open. |
| AC-04 Mathematical assessment | SATISFIED | §6 addresses all 15 questions, conditional arithmetic and validation requirements. |
| AC-05 Risk and compatibility | SATISFIED | §§3, 7 and 10 identify version, attribution, profile, multiplayer, licensing and performance risks. |
| AC-06 Persistent documentation | SATISFIED | §11 inventories the required tree and §9 records the documentation checks. |
| AC-07 Evidence-based next step | SATISFIED | §12 defines a bounded Windows investigation with prerequisites and acceptance criteria. |

**Task status: REVIEW.** Management assessment and owner acceptance are pending.
