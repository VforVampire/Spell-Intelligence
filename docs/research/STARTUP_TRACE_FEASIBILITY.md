# First-label trace feasibility

## Finding

A single, separately authorized WPR capture could distinguish CLR events and on/off-CPU time around the first Label interval. It requires a short **system-wide** kernel capture, an elevated token and sufficient event coverage to identify the actual Unity thread. It can narrow hypotheses. No installed tool establishes the underlying Unity operation from a wall-clock residual. The accepted SI-T012 binary is sufficient for the proposed time boundary.

## Installed capabilities

VERIFIED on the local Windows host (OS build 26300.9974) by executable versions, read-only help, provider enumeration and pinned runtime inspection. These commands queried configuration only. The current shell is not elevated, its Administrators group is deny-only, and relevant profile privileges were not present in its listed token privileges. WPR reported no active recording. Trace activation, event delivery from the game, and decoding of a game ETL were not attempted.

| Method and installed evidence | Scope, permissions and limits |
| --- | --- |
| **WPR 10.0.26100**, executable 10.0.26100.9818. Built-in CPU profiles expose ProcessThread, Loader, CSwitch, ReadyThread and SampledProfile. CPU.Light.Memory requests 1,629 1-MiB kernel buffers and extra providers. CPU.Verbose adds sampled, switch and ready stacks. DotNET.Verbose also includes disk, file, network and unrelated provider activity. | A narrower custom WPR profile is the preferred candidate. It needs explicit system-wide permission and an elevated Windows token. Process/thread lifetime and scheduler payload TIDs permit execution, blocked and ready intervals to be separated if events are complete. CPU samples provide addresses, with symbolization and stack completeness conditional. Kernel events and sample stacks may contain other processes' names, code addresses and module paths. |
| **CLR ETW**, enabled through installed WPR or Logman. The local runtime provider GUID is `E13C0D23-CCBC-4E12-931B-D9CC2EEE27E4`. Logman enumerates GC `0x1`, Loader `0x8`, JIT `0x10` and Interop `0x2000`. | In the proposed profile, level 5 and mask `0x2019` request those families across the machine. Filter by process lifetime and PID at analysis. The CLR provider can identify JIT and GC/suspend activity when delivered; the local schema also lists IL stub events. There is no scheduler visibility in a CLR-only capture. CLR loader or stub events do not represent the Unity/IL2CPP native binder. |
| **EventPipe**, packaged capability present. The SDK 10.0.400 ships `Microsoft.Diagnostics.NETCore.Client` assembly 0.2.14.38015. No `dotnet-trace`, `dotnet-counters`, PerfView or `dotnet-dump` executable was found in PATH or the inspected tool locations. | The library is not an installed end-user streaming collector. The game's IPC endpoint and target ACL are unverified. Even a working process-scoped EventPipe capture would provide selected CLR events and runtime stack data, with no kernel CSwitch or ReadyThread. Attaching after launch may miss cold work. A new collector, diagnostic-port suspension and environment-triggered startup dumps are outside the proposed experiment. |
| **Local ETL reading.** PowerShell `Get-WinEvent -Path ... -Oldest`, Tracerpt (file 10.0.26100.1; banner 10.0.26100.9818) and Wevtutil 10.0.26100.8115 are installed. Tracerpt advertises ETL XML and raw timestamps. WPA and Xperf were absent from PATH and standard toolkit directories were absent. | Analyze offline from the same restricted location, without a symbol server. Stream and keep required PID/time fields. Classic kernel event decoding, stack payload availability and symbol resolution remain capture/decoder gates. The current token received Access Denied for a Wevtutil publisher-metadata query. An installed CLR manifest supplies reference IDs; it does not prove this token or tool can decode every emitted event. |

### Pinned .NET 6.0.7 and host

VERIFIED from the installed package. Doorstop 4.5.0 configuration points to the packaged `dotnet/coreclr.dll` and BepInEx.Unity.IL2CPP 6.0.0-be.788. The Doorstop image contains the `coreclr_initialize` and `coreclr_create_delegate` entry-point names. The paired `hostpolicy.dll` identifies .NET 6.0.7, runtime commit `0ec02c8c96e2eda06dc5b5edfdbdba0f36415082`. The pinned CoreCLR image SHA-256 `04377968c540f704aae92ecb0ec9bbfd5fddfe226dfca30aa3eeb52006a44fd8` contains the runtime and rundown ETW provider GUIDs, EventPipe and diagnostic IPC identifiers. This is static evidence that the packaged runtime contains both ETW and EventPipe support. It establishes neither a live provider registration nor an accessible pipe for the embedded game process. The relevant diagnostics variables tested unset in this shell. The Steam launch environment was not inferred from this.

The registered CLR provider's local manifest reference uses GC start/end IDs 1/2, suspension and restart IDs 3/7/8/9, JIT start 145, load 141/143, module load 152 and IL stub generation/cache IDs 88/89. Decode by actual provider, event version and fields before using them. Match method loads to starts with method/CLR instance identity where available. Track GC phase and suspension separately. A CLR suspension event on the GC thread is process context, while target-thread blocking needs scheduler evidence. Missing records or events that overlap a broad window alone cannot establish or exclude causation.

## Proposed bounded profile

Save this profile only as part of an explicitly authorized capture. Offline, `wpr -profiles <temporary-profile>` recognized SI013. `wpr -profiledetails` for an external path returned 0x80070002 even for the exported built-in CPU profile. Built-in detail queries worked. The proposed XML passed enumeration, while activation and effective collector settings require the pre-launch gate below.

```xml
<?xml version="1.0" encoding="utf-8"?>
<WindowsPerformanceRecorder Version="1.0" Author="Spell Intelligence">
  <Profiles>
    <SystemCollector Id="Kernel" Name="SI013 Kernel">
      <BufferSize Value="256" />
      <Buffers Value="128" />
    </SystemCollector>
    <EventCollector Id="Clr" Name="SI013 CLR">
      <BufferSize Value="128" />
      <Buffers Value="64" />
    </EventCollector>
    <SystemProvider Id="Scheduler">
      <Keywords>
        <Keyword Value="ProcessThread" />
        <Keyword Value="Loader" />
        <Keyword Value="CSwitch" />
        <Keyword Value="ReadyThread" />
        <Keyword Value="SampledProfile" />
      </Keywords>
      <Stacks><Stack Value="SampledProfile" /></Stacks>
    </SystemProvider>
    <EventProvider Id="Runtime" Name="E13C0D23-CCBC-4E12-931B-D9CC2EEE27E4" Level="5">
      <Keywords><Keyword Value="0x2019" /></Keywords>
    </EventProvider>
    <Profile Id="SI013.Verbose.Memory" Name="SI013" Description="Short CLR and scheduler correlation"
             LoggingMode="Memory" DetailLevel="Verbose">
      <Collectors>
        <SystemCollectorId Value="Kernel"><SystemProviderId Value="Scheduler" /></SystemCollectorId>
        <EventCollectorId Value="Clr"><EventProviders><EventProviderId Value="Runtime" /></EventProviders></EventCollectorId>
      </Collectors>
    </Profile>
  </Profiles>
</WindowsPerformanceRecorder>
```

This requests 32 MiB kernel and 8 MiB CLR buffering before WPR adjustments and ETL merge overhead. It omits network, file I/O, heap dumps, context-switch stacks and extra built-in providers. The memory rings may overwrite early data under system load. Coverage and lost-event checks are required. Sampling, per-event emission, stack walking, startup anchoring and buffer pressure can perturb the session. The historical SI-T012 session provides an observational comparison of paint/clock timings. The proposed capture cannot isolate absolute trace overhead.

## One matched cold-start capture, if separately authorized

1. Obtain management review and specific owner approval for the system-wide provider scope, elevation, exclusive evidence subdirectory outside OneDrive, temporary deployment/markers, one Steam launch, restricted raw retention and scoped rollback. Keep the approved build and exact SI-T012 0.5.0.0 DLL, five diagnostic markers and visible HUD configuration. Verify the game, cache and deployment fingerprints, closed game processes, idle WPR and unique unused instance name and output path. Use a dedicated non-synchronized subdirectory such as `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/SI-T013` subject to that approval. Reserve at least 256 MiB of free local space as a planning budget for the merged ETL and scratch. Memory-mode buffers and the time ceiling bound collection. The merged file size is not a parameter guaranteed by WPR. Avoid full-trace XML dumps.
2. Save the exact profile as `SI013.wprp` in that directory. In an authorized elevated shell, with paths substituted as absolute paths, run `wpr -start "<profile path>!SI013.Verbose" -recordtempto "<evidence directory>" -instancename SI-T013`. Use default memory mode. Verify the named instance with `wpr -status profiles collectors -details -instancename SI-T013`. Require the intended narrow collectors. If start or confirmation fails, cancel only this instance if it exists and stop before Steam launch. Do not substitute a broader built-in profile.
3. With capture running, bracket a UTC read with two Stopwatch readings near trace start and stop. Record frequency, the two tick bounds, UTC and the exact game process lifetime/PID from Steam and process-start evidence. Start the game once through Steam using the accepted deployment. The owner proceeds directly through menu/lobby into one normal solo mission. Aim to stop collection within three seconds of the visible HUD, allowing the first four natural Repaints. At 120 seconds from trace start stop regardless of progress. The recorder stop trigger is an observation, as the startup CSV is exported at teardown. No synthetic event, render call, mod change or gameplay action is needed.
4. Stop only the named session using `wpr -stop "<evidence directory>/si-t013-startup.etl" "SI-T013 first natural Repaint" -skipPdbGen -compress -instancename SI-T013`. Confirm it is inactive. On cancellation, use `wpr -cancel -instancename SI-T013` for this session. Let the owner exit gracefully and retain exports. No automatic repeat if pre-roll or focus interval was overwritten or late. Mark the result partial or inconclusive if the cap, evidence, privilege or decoding gates fail.
5. Decode locally with `Get-WinEvent -Path <ETL> -Oldest` and stream-filter, retaining only the game's relevant events in a short window. No symbol-server, download, unrelated process inspection or unfiltered extract is proposed. Verify process lifetime, event versions, clock basis, session lost-event/coverage evidence and whether scheduler subject TIDs are present. If the installed reader cannot decode the required payload or time basis, report it as unavailable. Report raw ETL hashes and the sanitized extraction scope. Keep raw traces private and excluded from Git, OneDrive and shared artifacts.
6. Stop tracing before rollback. Verify the game is closed. Remove only inventoried temporary loader files, approved markers and positively identified runtime artifacts. Verify original game root and fingerprints and full interop integrity. Preserve authorized sanitized evidence and previous evidence. Remove the temporary WPRP and any scratch data created for the trace under the agreed rollback scope. Raw trace retention or deletion follows separate approval and no persistent tracing/system setting is changed.

### Correlation and attribution rules

- **Clock.** The local Stopwatch is high-resolution at 10,000,000 ticks/s, matching the SI-T012 startup CSV. For raw direct comparison require ETL header/decoder evidence of QPC units, origin and frequency preserved across the merge. Validate with the UTC/QPC brackets and process timeline. If the reader only exposes UTC, convert using CSV `utc_origin + (tick − origin_tick)/frequency` and carry anchor/clock uncertainty. The CSV's UTC and monotonic reads are successive. Check the two external brackets for drift or a wall-clock step. Reject confident ordering when uncertainty is too large for the compared interval.
- **Window.** Use the first completed IdentityLabel interval (previous ColorSet checkpoint to first label return) and the enclosing DrawTotal. Examine a bounded two-second pre-roll and up to two seconds after for matched context, within actual capture coverage. Report measured wall time and time bounds independently of all inferred CPU work.
- **Unity thread.** The accepted profiler records neither OS TID nor managed thread ID. The launch PID and earliest thread are insufficient. Require a unique game TID corroborated by decoded CLR methods on the clock HUD/OnGUI path or attributable stack frames, relevant module/address ranges and local scheduling consistency. A JIT event can be on a different thread, and a delayed event header can identify an emitting thread rather than the scheduler subject. If corroboration fails, retain process-wide CLR observations and mark Unity-thread timing UNKNOWN.
- **Execution versus waiting.** Pair switch-in/switch-out using old/new TID and verify boundary state. Split off-CPU time into blocked and runnable delay only if ready events and switch states cover the interval. Missing bracketing switches, lost events or trace ring overwrite leave affected time unattributed. CPU samples show where the thread was sampled, without providing exact time per frame or call.
- **Interpretation.** Correlate supported JIT start/load, CLR suspension/resume, and observed stub activity with attributed thread intervals. Quantify overlap and keep uncertainty and unattributed time separate. Module loads and CLR P/Invoke stub events cannot by themselves prove Unity binding resolution. Unresolved native addresses can indicate on-CPU execution in a module if address mapping is available; they cannot prove what Unity did. A temporal overlap or absence of an event never establishes the sole cause.
