# SI-TR-014 | Final bounded startup trace experiment

**Status: BLOCKED at the final deadline gate.** The temporary deployment was rolled back and integrity was verified. No recorder elevation, real capture, Steam launch or mission occurred.

## Final authorization and deadline gate

The Project Owner authorized one bounded named capture and revised the latest stop and cancel request times to T+90 s and T+100 s. The hard cutoff remained T+120 s. **VERIFIED** before rollback: accepted SI-T013 commit and parent, Steam build 27031902, the 230 staged lengths and hashes, plug-in 0.5.0.0, five temporary markers, absent hidden-HUD marker, empty patchers and idle global and named WPR status. The pinned profile SHA-256, protected owner/SYSTEM ACL, non-synchronized evidence path and reopened original and interop fingerprints also matched.

**OBSERVED** revised inert test results from separate PowerShell watchdog processes on a 10 MHz Stopwatch, at 0.05 time scale. The test copy requested stop and cancel at nominal T+89 s and T+99 s to allow polling margin. The scaled latest request times were 4,500 ms and 5,000 ms, with a 6,000 ms cutoff. All stop and cancel requests used the simulated SI-T014 name. Times are measured elapsed milliseconds.

| Scenario | Stop request (ms) | Cancel request (ms) | Result (ms) |
| --- | ---: | ---: | --- |
| Normal stop | 223.04 | | Inactive at 281.18 |
| Simulated hung recorder client | 223.03 | 4,957.03 | Inactive at 5,004.95 |
| Coordinator process exited | 4,461.40 | | Inactive at 4,506.12 |
| Unconfirmed ownership | | | Deadline unconfirmed at 6,020.53 |
| Unconfirmed termination after named cancel | 4,466.00 | 4,956.88 | Deadline unconfirmed at 6,015.33 |

The recovery logic issued both requests within the revised limits. In the unconfirmed-termination case it could only report deadline failure. In the unconfirmed-ownership case it issued no stop or cancel, as required. Ownership depends on positive confirmation after WPR activation. A stalled activation can therefore leave the watchdog with no positively owned target for cleanup. The installed WPR 10.0.26100 command help exposed no independent collection-duration cutoff for this invocation. Both shutdown paths use the same WPR control interface. The larger margin did not provide an independent collector cutoff or a way to verify shutdown when the interface fails. The mandatory gate remained closed. The revised watchdog copy was run only in inert mode. The earlier controller file remains as preparation evidence.

## Final rollback and evidence availability

**VERIFIED** while the game and bootstrapper were closed. All 230 temporary files matched the approved inventory before removal. The six temporary directories were removed once empty, and all five zero-byte markers were removed. The original root inventory and root file hashes, GameAssembly and global metadata SHA-256 values, all 176 interop DLLs, the generation marker and the two companion databases matched the baseline afterward. Global and named WPR status both reported no recording before and after rollback. The restricted profile, preparation controller, rollback journal and prior evidence were preserved.

SI-T014 produced no ETL, startup CSV, game phase anchors or game-specific trace events. CLR JIT, GC/suspension, managed interop, Unity-thread attribution, blocked and runnable time, sampled native module activity, event loss, trace coverage, clock uncertainty and unattributed interval duration are **UNKNOWN** for this experiment. The accepted SI-T012 measurements remain historical. No startup mitigation is supported by this checkpoint.

## Historical preparation results


- **VERIFIED** SI-T013 acceptance commit `4add5d6a0a9992e734ca0d11b4b7416bdadbd22b` and its direct SI-T012 parent `cb80725ba70b14ddd738c335093611d461babe28`. Both uncommitted SI-T014 documents matched their prior hashes before this documentation update.
- **VERIFIED** for build 27031902. All 230 deployed files matched the reviewed lengths and hashes following exclusive creation. The five authorized zero-byte markers were created exclusively. The hidden marker was absent, patchers was empty, interop regeneration was disabled and game/bootstrapper processes were closed. The original root entries and source fingerprints and the 176 interop DLLs, generation marker and two cache databases matched before and after deployment.
- **VERIFIED** the evidence path beneath the established external `Bootstrap/SI-T005/SI-T014` had a protected owner/SYSTEM ACL, no reparse points and no configured sync-root overlap. The installed `SI013.wprp` enumerated offline and matched SHA-256 `ac13228a8aa35f7ea86928005e38f63c3ba7e59071fbb245b1f5a6b1778b3f66`.
- **VERIFIED** the fresh `si-t014-deployment-rollback.json` records the reviewed paths, marker scope, historical config rewrite, root baseline and interop/cache identities under the restricted evidence directory. SHA-256 `73d8ed2835949eb9e58f4647afda324cc37aae401d1f74ffb198f0df90a7b29b`. No rollback was required at this checkpoint.

### Independent watchdog simulation

**OBSERVED** with separate normal-user PowerShell watchdog processes, a 10 MHz Stopwatch, and inert recorder responses. The simulation uses a 0.05 time scale, with a 5,500 ms fallback stop, 5,750 ms escalation and 6,000 ms deadline. Times are elapsed from watchdog initialization, in milliseconds.

| Scenario | Stop | Named cancel | Result |
| --- | ---: | ---: | --- |
| Normal stop | 177.65 | | Inactive at 221.21 |
| Simulated hung client | 181.65 | 5,765.61 | Inactive at 5,812.77 |
| Coordinator process exited | 5,520.86 | | Inactive at 5,562.21 |
| No owned-session confirmation | | | Deadline unconfirmed at 6,006.96. No stop or cancel issued. |
| Stop and cancel fail to confirm inactivity | 5,516.59 | 5,758.96 | Deadline unconfirmed at 6,009.40 |

The hung-client branch used a simulated command response. Real WPR process termination, event delivery and shutdown latency remain **UNKNOWN**. The measured deadline notifications include polling and scheduling delay. These results verify decision logic and independence from the interactive coordinator. Evidence of actual collector cutoff must come from the authorized live session.

The restricted directory contains `watchdog.ps1` with SHA-256 `a59b9a023b470d18700cc56aba170da8cd8691d367b1a23233f3e6b07e6faba6`. For the future authorized capture, start it as a separate recorder process with `-Directory <verified-evidence-directory> -Lease <fresh-32-lowercase-hex-token> -Mode Live`. Require its matching `<lease>.armed` file before starting WPR. Its timer starts at initialization, before WPR start. The recorder supervisor publishes `<lease>.owned` containing the token only after successful activation and positive confirmation of the expected named collectors. Publish `<lease>.hud` with the same token upon visible HUD. The watchdog writes `<lease>.result.json`. Use the watchdog as the sole normal stop requester. Retain separate supervisor cleanup for ambiguous or late activation before launch, and never cancel an unowned session. The live pre-launch gate still requires positive named-session confirmation, a running armed watchdog and sufficient time remaining.

## Initial preparation checkpoint

The following records the original blocked attempt. At that point no deployment, marker creation, privilege elevation, recording or launch occurred.

## Baseline and deployment checks

- **VERIFIED** from the local repository. HEAD remains accepted SI-T012 at `cb80725ba70b14ddd738c335093611d461babe28`, with SI-T011 parent `c1315a72250dcd5173e95478bbfac9b4bd28d454`. SI-AR-013 acceptance at 96/100 is owner-provided. The SI-T013 changes remain in the working tree. The previous commit attempt was blocked by write access to `.git/index.lock`. Verify an actual SI-T013 acceptance commit with SI-T012 as its direct parent before deployment.
- **VERIFIED** against the SI-CR-012 review archive. Archive SHA-256 `d0fea28e53fee139aa630fe64c6beb9994ea4c604613a7b9640cb74a9be03a7d`. The embedded deployment inventory matches SHA-256 `6cd9ce539afd7f25926a84404947934a73d42f407bfce21fac9f00eec2e86e1d`. All 230 on-disk inputs match the reviewed lengths and hashes. Assembly metadata identifies `SpellIntelligence.Probe` 0.5.0.0. Its 87,040 bytes match SHA-256 `d1aa9619d6b9489c3e0ab988cb4f9c0173f5ff66d6183c56bd314f53ad494929`. The reviewed configuration sets `UpdateInteropAssemblies = false`.
- **VERIFIED** against the historical [SI-T012 deployment and rollback](SI-TR-012.md). Build 27031902, root entry names, GameAssembly and global metadata hashes, all 176 interop DLL lengths and hashes, the generation marker and both companion databases match. All 230 destinations were absent when checked, including within the six absent root additions. The five authorized markers and hidden-HUD marker were absent. The game and its bootstrapper were closed at inspection. Repeat these checks immediately before any deployment.

## Profile and recorder

**VERIFIED** offline with installed Windows Performance Recorder 10.0.26100. The default and named read-only status queries returned `WPR is not recording`. Local help recognizes `-instancename` as the last argument for session commands. The exact SI013 XML from the [reviewed feasibility study](../research/STARTUP_TRACE_FEASIBILITY.md), encoded as UTF-8 without BOM with LF and one final newline, enumerated successfully from a temporary scratch file as `SI013`. SHA-256 `ac13228a8aa35f7ea86928005e38f63c3ba7e59071fbb245b1f5a6b1778b3f66`. The scratch copy was removed. Live activation, isolation and named collector identification remain **UNKNOWN**.

Use a new `SI-T014` subdirectory of the established external `Bootstrap/SI-T005` tree. **VERIFIED** the proposed parent is outside the configured OneDrive roots visible locally. The Windows volume returned 141,330,272,256 available bytes via `DriveInfo` at the space check. The proposed local folder could not be created with a protected ACL because access was denied. Its final resolved path, protected ACL and installed profile hash are pending checks. Require a fresh non-reparse directory outside configured sync roots, a protected ACL limited to the owner's SID and SYSTEM, and exclusive creation of the profile and evidence. Use the real owner Local AppData path. The sandbox redirects its environment variable.

Use the following PowerShell commands only after the appropriate approvals. The path below is relative to the normal Windows user's Local AppData and expands to an absolute path in the recorder process. Pass the full verified path explicitly if the recorder runs under another account. Keep WPR in memory mode.

```powershell
$evidence = Join-Path $env:LOCALAPPDATA 'SpellIntelligence\Bootstrap\SI-T005\SI-T014'
$profile = Join-Path $evidence 'SI013.wprp'
$etl = Join-Path $evidence 'si-t014-startup.etl'
wpr -status
wpr -status profiles collectors -details -instancename SI-T014
wpr -start "${profile}!SI013.Verbose" -recordtempto $evidence -instancename SI-T014
wpr -status profiles collectors -details -instancename SI-T014
wpr -stop $etl 'SI-T014 first natural Repaint' -skipPdbGen -compress -instancename SI-T014
wpr -status profiles collectors -details -instancename SI-T014
```

The stop fallback for the owned instance is `wpr -cancel -instancename SI-T014` followed by named status. Before start, require an idle global status, an unused instance name, an unused output path and a unique controller lease in the restricted directory. After start, require successful activation attributable to that invocation and the intended SI013 kernel and CLR collectors. Any ownership ambiguity blocks launch and automated cancellation.

## Deadline and launch gate

Use a separate recorder-only watchdog process with the recorder permissions and an independent monotonic wait. Arm it before starting WPR. Set the origin to a shared Stopwatch timestamp taken before the start invocation, using the recorded frequency. The watchdog confirms the deadline and lease to the controller. Its operation must survive loss of the interactive coordinator or a hung WPR client. Keep Steam and game launch in the standard user session.

| Trigger | Recorder action |
| --- | --- |
| Visible HUD | Record the observation and signal the watchdog immediately. Issue the scoped stop within three seconds if the capture is still active. |
| T+110 s or earlier | The watchdog requests the same scoped stop even if the interactive coordinator is unreachable. |
| Stop error or still active or unconfirmed at T+115 s | Terminate only the watchdog's own hung WPR client if necessary and invoke named cancel for the positively owned instance. Preserve any failure status and usable evidence. |
| T+120 s | Require proof recording ceased by the deadline. If it cannot be established, treat enforcement as failed, complete scoped cleanup and report the test inconclusive. |

Before any game launch, demonstrate watchdog arming and the stop-to-cancel path with a simulated hung client and disconnected coordinator using inert commands. Require an armed independent watchdog, attributable live named collectors and time remaining in its window. On activation timeout, terminate the experiment's hung start client, check the named instance for a late activation attributable to this invocation, and cancel only if ownership is established. These are proposed controls. No operational watchdog or live enforcement has been verified at this checkpoint. Windows command response and collector shutdown latency are unknown. If the absolute capture cutoff cannot be enforced, the launch gate stays closed.

## Evidence handling and scoped rollback

The **DERIVED** configured kernel and CLR buffer budgets are 32 MiB and 8 MiB from the reviewed XML. Reserve at least 256 MiB of local free space for ETL and scratch planning. WPR merge output can exceed the configured memory buffer budget. Preserve full raw ETL only in the restricted folder through management review, with a separate decision for continued retention or deletion. Use local decoding only and include only sanitized game-process evidence in review artifacts.

Bracket UTC anchors with Stopwatch reads around start and stop and retain frequency, ticks and UTC uncertainty. Match the game process lifetime and PID and identify the Unity thread with corroborating evidence before interpreting scheduler events. Record capture coverage, lost events and possible ring overwrite, decoder limitations and time left unattributed. Use the first completed IdentityLabel interval. The historical [SI-T012 result](SI-TR-012.md) is a measured interval, with underlying cause and absolute instrumentation overhead **UNKNOWN**. An inconclusive result closes this experiment without a repeat.

After baseline clearance and before any launch, create each approved game file and marker exclusively with a new SI-T014 rollback journal recording ownership and expected bytes. Six root additions are `BepInEx/`, `dotnet/`, `.doorstop_version`, `changelog.txt`, `doorstop_config.ini` and `winhttp.dll`. Keep patchers empty. The external markers are `si-t012-startup-diagnostics`, `si-t011-defense-diagnostics`, `si-t011-defense-stats`, `si-t009-enemy-diagnostics` and `si-t006-hud-diagnostics`. Verify all staged lengths and hashes, markers, original game fingerprints and cache. The historical journal is provenance for checks, not ownership evidence for SI-T014.

On cancellation or after graceful exit, verify closed processes and resolved paths. Preserve approved diagnostics. Use the new journal to remove owned game additions, five new markers and positively identified runtime files only, followed by empty temporary directories. Validate any startup rewrite of the deployed `BepInEx.cfg` against the historical 7,688-byte rewrite with SHA-256 `6b668355cac5b2540ff5c5f1e9544adf021c0d57c01c1c5e564d50937d1cd6af` and the approved settings before removal. Leave unexpected files for review. Verify restored root inventory, both original game fingerprints, all 176 interop DLLs, the generation marker and the two cache databases.
