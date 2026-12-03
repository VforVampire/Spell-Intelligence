# SI-TR-013 | Targeted Startup Delay Investigation

2026-12-03 · Steam build 27031902 · **REVIEW (offline feasibility)**

## Baseline and independent evidence

VERIFIED locally. The accepted SI-T012 commit `cb80725ba70b14ddd738c335093611d461babe28` has expected SI-T011 parent `c1315a72250dcd5173e95478bbfac9b4bd28d454`. SI-AR-012 accepted the scoped result at 96/100. SI-CR-012 remains 97/100. The original GameAssembly and metadata SHA-256 values, Unity 6000.0.74f1 and the build-pinned SI-T012 0.5.0.0 DLL SHA-256 matched. The accepted source, prior reports, SI-AR-011 audit correction and runtime evidence are preserved. [SI-AR-012](SI-TR-012.md#si-ar-012-scoped-acceptance)

Management independently matched the startup CSV and runtime summary SHA-256 values. A read-only recheck matched both hashes and reproduced all 64 records, consisting of 13 anchors, 43 contiguous checkpoint intervals and eight paint/event-gate rows for four completed natural paints. Management assessed the other runtime streams and rollback evidence through the earlier local report. That audit did not independently inspect those raw streams or rollback artifacts.

| SI-T012 finding | Recorded result |
| --- | --- |
| First draw and first label | OBSERVED 171.3876 ms DrawTotal and 160.2742 ms in the first IdentityLabel interval. DERIVED share 93.5156%, leaving 11.1134 ms in the rest of DrawTotal. |
| Initialization | DERIVED content, style construction and style-state intervals 4.6153 ms combined. |
| First-to-second paint | DERIVED draw-start gap 182.7892 ms, including 11.4016 ms outside the first draw. |
| Later attempts | OBSERVED 0.0559, 0.0832 and 0.0533 ms. |
| Managed allocation | OBSERVED first paint 80,200 B on the instrumented managed thread. |
| Provider ordering | DERIVED the first selected enemy and first successful defense stat anchors began after the first paint ended, at 256.1228 ms and 2,816.9290 ms from its start, respectively. |

The interval containing the delay was established for that session. Root cause and absolute measurement overhead remain UNKNOWN. [Prior evidence and measurement scope](SI-TR-012.md#controlled-startup-attribution-result)

## Feasibility decision

**Conditionally viable.** Installed Windows Performance Recorder exposes kernel scheduling and sampled-stack events. The exact packaged CoreCLR image contains the CLR ETW provider GUIDs and EventPipe support. A narrowly scoped WPR profile was recognized by offline enumeration. Its activation and event delivery from the game remain unverified. External-profile detail queries returned 0x80070002 on this installation. The current shell is unelevated, and the proposed kernel capture is system-wide. No trace was started.

One separately approved cold-start capture can materially distinguish observed CLR JIT/GC/stub activity and, with sufficient kernel data and a reliably identified Unity thread, on-CPU execution from off-CPU time. Neither an installed EventPipe client library nor the prior UTC anchor establishes live IPC access, event delivery, exact TID correlation or native stack resolution. Module samples and CLR stub events cannot establish specific Unity internal work. If the profile, privileges, timestamps, decode or thread attribution fail, report the affected result as unknown rather than repeat or expand collection. [Tool matrix, exact profile and capture procedure](../research/STARTUP_TRACE_FEASIBILITY.md)

The future gate calls for one normal owner-operated solo mission, the unchanged accepted SI-T012 binary and visible HUD, the first natural Repaint window, a 120-second trace ceiling and a named memory-mode session. It uses no prewarm, profiler changes or persistent system setting. Authorization must explicitly cover the elevated system-wide capture, private external evidence handling, temporary deployment, one Steam launch and rollback. Prior reports and artifacts remain outside the trace's mutation scope.

## Scope and handoff

The zero-HP threat-selection issue, Configure exposure warning and unresolved Unity serialization diagnostic remain open. No source or test code changed. No builds, deployments, launches, tracing sessions, dependency acquisition, profiling changes or optimizations were performed. SI-T013 is **REVIEW**, uncommitted, and awaits independent review of the proposed single experiment.

## SI-AR-013 scoped acceptance

On 2026-12-03 the Project Owner accepted SI-T013 at **96/100** for offline startup trace feasibility. The historical REVIEW handoff above is preserved. Management considers the narrow WPR experiment conditionally viable. Profile activation, live event delivery, reliable Unity thread attribution, decoding and absolute tracing overhead remain unverified. Trace collection requires separate authorization.
