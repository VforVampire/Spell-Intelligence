# SPELL INTELLIGENCE
## SI-PR-001 | Project Initialization Report

**Document Version:** 1.1  
**Date:** 2026-12-02  
**Game:** The Spell Brigade  
**Platform:** Windows / Steam  
**Project Type:** Non-invasive, read-only gameplay intelligence mod  
**Current Phase:** Phase 0 — Technical Discovery  
**Document Authority:** Project Management & Audit  

---

## 1. PROJECT VISION

Spell Intelligence is a modular gameplay intelligence and analytical mod designed to expose, contextualize, and explain gameplay information that The Spell Brigade does not provide directly or presents with insufficient numerical detail.

Its purpose is not to increase the player's power, but to increase the player's ability to make informed decisions.

The mod shall provide accurate runtime statistics, upgrade outcome projections, mathematical explanations, and insights into interactions between gameplay mechanics without altering the underlying game state.

The ultimate objective is to transform otherwise opaque gameplay mechanics into an accessible, mathematically transparent decision-support system.

### Core Quality Standard

Every numerical value presented by Spell Intelligence should have an identifiable source, an understandable interpretation, and an appropriate level of verification.

When a value cannot be reliably determined, uncertainty must be communicated rather than concealed.

---

## 2. PROJECT GOVERNANCE

### Project Owner — User

Responsibilities:

- Define the project vision.
- Establish feature priorities.
- Approve scope changes.
- Evaluate the actual gameplay experience.
- Provide final acceptance and authorization.

### Project Management & Audit — ChatGPT

Responsibilities:

- Define project architecture and development strategy.
- Prepare implementation tasks and acceptance criteria.
- Conduct independent research.
- Review technical reports and source code.
- Audit mathematical accuracy and architectural quality.
- Identify defects, risks, and unnecessary complexity.
- Recommend acceptance, revision, or rejection.

### Technical Development — Codex

Responsibilities:

- Inspect the local development environment.
- Conduct technical discovery.
- Investigate game data structures and runtime behavior.
- Implement approved features.
- Build, test, debug, and optimize the software.
- Maintain project documentation.
- Produce evidence-based technical reports.

Codex may make routine implementation decisions within the boundaries of an approved task.

Significant architectural changes, scope expansions, deviations from project principles, and decisions carrying material compatibility or safety risks must be submitted for management review.

Task completion must not be determined solely by Codex's own assessment.

---

## 3. FUNCTIONAL SCOPE

### SI-M01 — Mission Intelligence

Provide access to mission progression and scheduling information.

Target capabilities:

- Current mission elapsed time.
- Time remaining until the next objective.
- Objective sequence and progression.
- Boss encounter timing.
- Wave and special event scheduling, where accessible.
- Synchronization with the game's authoritative mission clock.
- Appropriate handling of pauses, mission transitions, and multiplayer timing.

### SI-M02 — Enemy Intelligence

Expose relevant enemy statistics and scaling behavior.

Target capabilities:

- Current and maximum health by enemy type.
- Base and effective attack damage.
- Attack types and attack frequency.
- Scaling based on elapsed time, difficulty, player count, and other relevant factors.
- Resistances, immunities, and active debuffs.
- Separate treatment of normal enemies, elites, minibosses, and bosses.
- Identification of meaningful differences between individual enemy instances and enemy archetypes.

Enemy damage must be associated with its corresponding attack or damage source whenever applicable.

### SI-M03 — Defense Intelligence

Explain the player's effective defensive capabilities.

Target capabilities:

- Current defensive statistics.
- Conversion of Armor into effective percentage-based damage reduction.
- Enemy raw damage versus final incoming damage.
- Damage prevented by defensive mechanics.
- Effective Health (EHP).
- Estimated survivability against relevant enemy attacks.
- Hits-to-death calculations under explicitly stated assumptions.
- Dodge, shields, healing, regeneration, and other defensive mechanics.
- Interactions between multiple defensive modifiers.

The mod must distinguish deterministic damage mitigation from probabilistic or conditional survival effects.

### SI-M04 — Spell Intelligence

Expose detailed numerical statistics for each equipped spell.

Where applicable:

- Base damage.
- Effective damage.
- Cast speed.
- Cast interval.
- Spell size and area of effect.
- Projectile count.
- Projectile speed.
- Pierce.
- Duration.
- Critical hit chance.
- Critical damage.
- Accumulated upgrade bonuses.
- Augments.
- Soft caps and hard caps.
- Theoretical DPS.
- Observed DPS.
- Relevant source values, modifiers, and multipliers.

Statistics must be interpreted according to the actual mechanics of each spell.

A generic DPS formula must not be assumed to apply universally.

### SI-M05 — Element Intelligence

Explain elemental infusions, effects, and interactions.

Target capabilities:

- Active elemental infusions.
- Elemental damage coefficients.
- Damage per tick.
- Tick intervals.
- Effect duration.
- Stacking behavior.
- Refresh and overwrite behavior.
- Proc chances and application conditions.
- Elemental resistances and immunities.
- Element combinations and synergies.
- Interactions with spell damage, cast frequency, and other modifiers.
- Observed elemental contributions to combat performance.
- Transparent mathematical explanations.

Mechanics must be verified against the installed game version before being treated as authoritative.

### SI-M06 — Upgrade Preview

Provide numerical projections before the player selects an upgrade.

For each supported upgrade, display:

- Current stat value.
- Projected post-upgrade value.
- Absolute numerical difference.
- Relative percentage change.
- Effective rather than merely nominal improvement.
- Relevant soft-cap and hard-cap effects.
- Indirect effects on dependent statistics.
- Interactions with active scrolls, augments, and elemental infusions.
- Changes in theoretical DPS, EHP, and other relevant derived metrics where reliable.

Example:

Damage: 240 → 276 (+36 / +15%)

The preview system must account for the game's actual modifier ordering, dependencies, caps, and rounding behavior.

Upgrade simulation must never temporarily apply an upgrade to the live player state.

If a reliable projection cannot be generated, the affected result must be identified as unavailable or uncertain.

### SI-M07 — Combat Analytics

Measure and contextualize actual combat performance.

Target capabilities:

- Total observed DPS.
- Spell-specific observed DPS.
- Elemental damage contribution.
- Incoming and prevented damage.
- Overkill analysis.
- Combat performance history.
- Short-term and long-term measurement windows.
- Separation of theoretical performance from observed combat outcomes.

Metrics must have clearly defined measurement windows, aggregation rules, and attribution methods.

---

## 4. USER INTERFACE

The interface shall follow a two-layer information architecture.

### 4.1 Compact HUD

A small, unobtrusive, readable, movable, and configurable panel intended for normal gameplay.

Potential information:

- Time until the next objective.
- Relevant enemy health.
- Relevant enemy attack damage.
- Effective damage reduction.
- Current combat performance.
- Other critical contextual information.

The HUD should prioritize actionable information while minimizing visual noise and cognitive load.

### 4.2 Expanded Intelligence Panel

A more comprehensive interface accessible on demand.

Potential sections:

- Mission.
- Enemies.
- Defense.
- Spells.
- Elements.
- Combat analytics.
- Mathematical breakdowns.

The user should be able to investigate how individual values are calculated without permanently occupying substantial screen space.

### 4.3 Upgrade Selection Integration

Where technically feasible, Upgrade Preview should integrate with the existing upgrade selection interface.

The player should be able to understand the consequences of an upgrade before selecting it.

### 4.4 Configuration

Features should be independently configurable wherever practical.

The interface should support appropriate visibility controls, positioning, scaling, and information density settings.

Prioritize clarity, usability, and low cognitive load over decorative complexity.

---

## 5. NON-NEGOTIABLE DEVELOPMENT PRINCIPLES

### 5.1 Read-Only Gameplay

Spell Intelligence must not manipulate:

- Player or enemy statistics.
- Damage outcomes.
- Random number generation.
- Upgrade outcomes.
- Mission progression.
- Save files.
- Rewards.
- Multiplayer synchronization.

UI creation, local configuration, passive observation, and non-gameplay analytical calculations are permitted.

Runtime instrumentation must preserve original gameplay behavior.

Read-only design must not be interpreted as automatic authorization for multiplayer use.

### 5.2 Single Source of Truth

Prefer the game's authoritative data sources and verified calculation mechanisms.

Avoid duplicating gameplay logic when a reliable, side-effect-free alternative exists.

Do not invoke game methods merely because they appear to be getters or calculators. Their behavior and potential side effects must be assessed.

When independent calculation models are required, document their sources, assumptions, version compatibility, and validation results.

### 5.3 Mathematical Integrity

Verify relevant:

- Source values.
- Modifier ordering.
- Coefficients.
- Additive and multiplicative relationships.
- Caps.
- Rounding.
- Conditional behavior.
- Special cases.
- Interactions between systems.

Do not present an unverified mathematical formula as an established game mechanic.

### 5.4 Evidence Classification

Classify data and calculations appropriately:

- VERIFIED: Authoritatively established through relevant game evidence.
- DERIVED: Calculated from verified values and validated relationships.
- OBSERVED: Measured from actual gameplay events.
- ESTIMATED: Dependent on assumptions or incomplete evidence.
- UNKNOWN: Not sufficiently established.

Evidence classification should reflect the strength of the actual supporting evidence, not the confidence of the developer.

A method name, field name, or metadata signature alone does not establish its complete runtime behavior.

### 5.5 Performance First

Avoid:

- Unnecessary per-frame entity scanning.
- Repeated expensive reflection.
- Excessive memory allocations.
- Redundant calculations.
- Unbounded event histories.

Prefer:

- Event-driven data collection.
- Caching.
- Controlled update intervals.
- Incremental calculations.
- Explicit resource management.

Performance decisions should be supported by measurements whenever feasible.

### 5.6 Modularity

Maintain clear separation between:

- Game integration.
- Data acquisition.
- Domain models.
- Mathematical calculations.
- Upgrade simulation.
- Combat analytics.
- User interface.
- Configuration.

Avoid unnecessary coupling between feature modules.

Prefer the simplest architecture that satisfies verified requirements and remains maintainable.

### 5.7 Compatibility and Fail-Safe Behavior

Game updates may invalidate integration points, data sources, or calculation models.

If a feature can no longer establish reliable data, it should degrade gracefully or disable the affected functionality.

Displaying incorrect information silently is unacceptable.

Avoid destabilizing the game because an optional analytical feature fails.

### 5.8 Privacy and Distribution

Do not introduce unnecessary:

- Telemetry.
- Network communication.
- External data transmission.
- Collection of personal information.

Do not commit or distribute proprietary game assemblies, extracted game assets, credentials, personal system information, or other restricted content.

Third-party code and assets must be used in accordance with their licenses.

Do not bypass protection mechanisms or assume that technical feasibility implies permission.

---

## 6. PRELIMINARY TECHNICAL HYPOTHESIS

Potential technology stack:

- C#
- Unity
- IL2CPP
- BepInEx IL2CPP
- Harmony / HarmonyX
- Il2CppInterop
- Git
- .NET SDK

This stack is provisional.

Exact versions, target frameworks, dependencies, and integration strategies must be established through technical discovery rather than assumed.

### Existing Ecosystem References

Potential technical references include:

- Better Stats Menu.
- Mission Timer.
- Mod Menu.
- DamageMeter.
- Brigade Essentials.

Existing mods may provide evidence that particular features are technically feasible.

Their existence does not establish compatibility with the current installed game version, permission to reuse their code, or the correctness of any particular implementation.

Source availability, licensing, dependencies, and compatibility must be evaluated independently.

---

## 7. DEVELOPMENT ROADMAP

### Phase 0 — Technical Discovery

Establish the environment, inspect accessible game data structures, assess feasibility, identify risks, and document unknowns.

### Phase 1 — Core Architecture

Establish the minimal project architecture, build pipeline, integration layer, and validation strategy.

### Phase 2 — HUD & Mission Intelligence

Implement the initial compact HUD and verified mission timing information.

### Phase 3 — Enemy & Defense Intelligence

Expose enemy statistics, defensive mechanics, damage mitigation, and survivability analysis.

### Phase 4 — Spell & Element Intelligence

Establish verified spell statistics, elemental mechanics, and mathematical explanations.

### Phase 5 — Upgrade Simulation

Implement isolated, read-only upgrade outcome projections and dependency analysis.

### Phase 6 — Advanced Combat Analytics

Implement observed performance metrics, combat attribution, and historical analysis.

### Phase 7 — Optimization & Release

Conduct performance profiling, compatibility testing, regression testing, usability evaluation, and release preparation.

The roadmap is provisional and may be revised based on verified technical findings and Project Owner approval.

---

## 8. TASK MANAGEMENT AND QUALITY ASSURANCE

Each task shall have a unique identifier:

SI-TXXX

Technical reports shall use:

SI-TR-XXX

Management audit reports shall use:

SI-AR-XXX

### Task Lifecycle

PROPOSED → APPROVED → IN DEVELOPMENT → REVIEW → ACCEPTED

Additional states:

- REVISION REQUIRED
- BLOCKED
- REJECTED

A completed implementation must enter REVIEW before it can be accepted.

Do not initiate the next development task without appropriate approval.

### Technical Reporting Requirements

Every completed task must report:

- Work performed.
- Decisions made.
- Supporting evidence.
- Files created or modified.
- Tests executed.
- Test results.
- Known limitations.
- Unresolved questions.
- Blockers.
- Proposed next steps.

Do not claim that functionality is working when it has not been tested.

Clearly distinguish static inspection, compilation, unit testing, and actual in-game validation.

### Management Audit

Initial audit criteria:

- Technical and mathematical correctness: 30%.
- Evidence reliability: 20%.
- Compliance with approved scope: 15%.
- Architectural quality and maintainability: 15%.
- Safety and gameplay integrity: 10%.
- Performance: 5%.
- Documentation quality: 5%.

Critical mathematical defects, safety violations, or unauthorized gameplay manipulation may result in rejection regardless of the aggregate score.

---

## 9. PROJECT LANGUAGE STANDARD

English shall be used for:

- Technical instructions.
- Source code.
- Code comments.
- Repository documentation.
- Technical reports.
- Commit messages.
- Initial in-game interface text.

Turkish shall be used for:

- User-facing executive summaries.
- Project Owner communication.
- Management-level discussion and audit summaries.

Localization may be introduced later if approved.

Technical terminology should remain consistent across documentation and implementation.

---

## 10. RESOURCE EFFICIENCY

Optimize for the total resources required to produce a reliable, accepted result.

Avoid unnecessary exploration, premature implementation, architectural overengineering, and repeated work.

Use existing project documentation as persistent context instead of repeatedly reconstructing established decisions.

Perform focused research and testing proportional to the uncertainty and consequences of the task.

Report meaningful obstacles early rather than spending excessive resources on speculative approaches.

---

## 11. CURRENT PROJECT STATUS

At the time of this report:

- The installed game environment has not yet been inspected.
- Actual game classes and methods have not yet been established.
- Runtime data access has not yet been validated.
- Gameplay formulas have not yet been verified.
- No working Spell Intelligence implementation exists.

The immediate priority is technical discovery and evidence-based feasibility assessment, not full implementation.

---

## 12. INITIAL HANDOFF INSTRUCTION

Treat this document as the provisional project charter.

Acknowledge your understanding of the project vision, governance, scope, constraints, and reporting requirements.

Provide a concise acknowledgment in Turkish and identify any material ambiguities that could affect the initial discovery task.

Do not begin implementation, create project files, modify the game installation, install dependencies, or initiate extensive technical discovery solely on the basis of this document.

The first authorized technical task will be provided separately as SI-T001.

Wait for that task before proceeding.

---

**End of SI-PR-001**

Accuracy before assumptions. Evidence before conclusions. Reliable foundations before unnecessary implementation.