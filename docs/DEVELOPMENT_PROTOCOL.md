# Spell Intelligence development protocol v2.1

Owner direction recorded in [SI-T024-R03](tasks/SI-T024-R03.md). The [project charter](PROJECT_CHARTER.md) continues to govern safety and evidence.

- Package closely related functional changes and their validation together. Choose routine technical approaches autonomously, investigate independent areas in parallel when practical, and stop an approach when further work will not resolve its material uncertainty.
- Reuse accepted evidence, code, tests and artifacts. Repeat an investigation only when new evidence or a material uncertainty warrants it. Keep reports reproducible and proportional to risk.
- Preserve read-only gameplay, verified native bindings, bounded work, independent failure isolation, rollback integrity and the 0.25 ms steady fully attributed spell-provider p95 target. Escalate safety gates that remain unresolved.
- Distinguish observed display or gameplay, derived outputs, estimates and unknowns. Observational consistency can support a bounded diagnostic. It cannot establish invocation safety, atomicity or authoritative upgrade predictions.
- Keep distinct approvals for deployment, game execution, dependency acquisition and commits. A successful earlier check cannot start a later runtime action automatically. Set `DOTNET_GENERATE_ASPNET_CERTIFICATE=false` before any authorized SDK invocation.

SI-T024-R03 supersedes the proposed R02 metadata-only deployment plan. The reviewed probe and archive remain available as evidence. Its runtime execution requires a fresh decision if later work needs it.

## SI-T029 empirical evidence amendment

Collect bounded empirical evidence from ordinary owner-operated gameplay when the observation surface is already proven safe. Comprehensive reconstruction of the game system is unnecessary for this evidence. Keep the existing requirements for native access and separate runtime approval.

Record which values were observed, which outputs were derived and which relationships remain hypotheses. Require independent evidence of selection before associating an offer with an outcome. Describe a coherent before-and-after pair without selection evidence as an unassociated transition. Verified counterfactuals still require complete applicable inputs and known effects of the operation.
