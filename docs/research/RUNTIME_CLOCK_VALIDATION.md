# Mission-clock validation — SI-T005

## Build inputs

Use SDK 10.0.400 and its implicit net6.0 targeting-pack resolution, `Microsoft.NETCore.App.Ref 6.0.36`. No direct package reference or third-party test framework is needed. The approved official NUPKG is in the local feed. Its Microsoft author and NuGet.org repository signatures verified with dotnet nuget verify --all. The SDK resolved exactly version 6.0.36 from that feed during restore. [Pinned Microsoft package](https://www.nuget.org/packages/Microsoft.NETCore.App.Ref/6.0.36)

Use the preserved BepInEx 6.0.788 archive and interop from Steam build 27031902. The package assembly identities and hashes are recorded in the [loader inventory](LOADER_ENVIRONMENT.md). All seven compile references are explicit, non-copy-local inputs. The build directories and cache use the approved non-synchronized path. The verified commands below run from the repository root using the approved local package:

```powershell
$bootstrap = Join-Path $env:LOCALAPPDATA 'SpellIntelligence/Bootstrap'
$work = Join-Path $bootstrap 'SI-T005'
$env:DOTNET_CLI_HOME = Join-Path $work 'cli'
$env:NUGET_PACKAGES = Join-Path $work 'packages'
$env:NUGET_HTTP_CACHE_PATH = Join-Path $work 'http-cache'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$core = Join-Path $bootstrap 'Package/BepInExPack/BepInEx/core'
$interop = Join-Path $bootstrap 'Spell Intelligence - Bootstrap/interop'
$feed = Join-Path $work 'feed'
$out = Join-Path $work 'artifacts'
$probe = 'src/SpellIntelligence.Probe/SpellIntelligence.Probe.csproj'
$test = 'tests/SpellIntelligence.Probe.Offline/SpellIntelligence.Probe.Offline.csproj'
dotnet restore $probe --source $feed --artifacts-path $out
dotnet build $probe -c Release --no-restore --artifacts-path $out -p:LoaderCore="$core" -p:GameInterop="$interop"
dotnet restore $test --source $feed --artifacts-path $out
dotnet build $test -c Release --no-restore --artifacts-path $out
dotnet (Join-Path $out 'bin/SpellIntelligence.Probe.Offline/release/SpellIntelligence.Probe.Offline.dll')
Get-FileHash (Join-Path $out 'bin/SpellIntelligence.Probe/release/SpellIntelligence.Probe.dll')
```

The pure test runner uses the installed net10.0 SDK/runtime and shares the provider and cadence source. The plugin targets net6.0. No game or generated assemblies are loaded by the test runner.

## Availability and lifecycle

Use the concrete singleton wrapper. Until runtime validation, the active-run gate is a conservative candidate. Require the native start flag through the typed read-only use of the verified interop getter, a live Unity receiver, a spawned and enabled network component, a loaded active owner scene, and a spawned same-scene GameplayEndManager whose IsEndingRun is false. Static analysis matched IsEndingRun to a comparison of the end-state field against zero. Collect no Unity object references between samples. Clear the provider value before each acquisition and at component destruction. A changed scene, instance, or unavailable state changes the local lifecycle identity. Inconsistent backward time within the same identity and invalid readings latch a fault. An additive scene layout or unexpected singleton lifecycle can cause a conservative unavailable result. Test those assumptions before exposing the provider to another consumer.

## Test phases and independent comparison

Conduct this only after a successful build, separately authorized temporary deployment, and explicit owner approval for a single launch and normal solo play. Explain before the mission that Steam or the game may record normal settings, play time, progression and rewards. The owner performs normal game actions. Record phase boundaries using UTC time with sufficient precision to align them with the sample file's UTC origin.

| Phase | Observation |
| --- | --- |
| Menu | An unavailable sample with no time value. |
| First solo start | Identify the first valid lifecycle and initial clock. Compare to the independently visible native timer if present. |
| Progression | Confirm finite nonnegative values and align a native timer observation to the nearest sample. |
| Pause/resume | Verify the native time actually freezes, then compare samples within that interval and immediately after resuming. |
| Natural upgrade | Record upgrade screen entry and exit. Compare freeze only if independently observed. |
| Exit or completion | Confirm stale values clear and the ending state becomes unavailable. |
| Second solo start | Confirm a new lifecycle and reset relative to the initial native display. |
| Menu and exit | Confirm unavailable values and graceful exit with a bounded CSV export. |

Record display precision and observation alignment uncertainty. For a synchronized observation the provisional tolerance is one native display unit plus 250 ms. Add an explicit alignment allowance or decline to compare if the timestamp uncertainty warrants it. No independent timer yields partial accuracy evidence. No observed scenario yields no evidence for that scenario.

## Diagnosis and stopping

SI-T004 logged a 52/3660-byte Unity scripted-object layout error after loader startup. Available sanitized diagnostics do not provide a type or stack. Treat cause and gameplay impact as UNKNOWN. During an approved test monitor recurrence and any relevant game-state or UI symptom. Stop on material repetition or worsening associated with validity, a critical loader/interop error, game malfunction, invalid access, binding or fingerprint mismatch, unexpected files or dependency requests. Preserve sanitized event summaries and reconcile only authorized additions once the game closes.

Sampling uses monotonic wall time, no catch-up bursts, and an 8,192-record ring. Export once at teardown into the authorized SI-T005 folder. The rows contain lifecycle, availability, optional seconds, elapsed timestamp, sampling work duration and allocation delta. Match test phases to these rows using the observation timestamps. Report sample count, skipped intervals, overwritten rows, interval distribution and p95 measured read/validation work against the provisional 0.25 ms goal. This measurement covers sample work, with separate frame impact evidence needed for any frame-overhead claim.

## Source inventory and compiled dependencies

- `src/SpellIntelligence.Probe/SpellIntelligence.Probe.csproj`
- `src/SpellIntelligence.Probe/ProbePlugin.cs`
- `src/SpellIntelligence.Probe/MissionClockProvider.cs`
- `src/SpellIntelligence.Probe/ClockProbeComponent.cs`
- `tests/SpellIntelligence.Probe.Offline/SpellIntelligence.Probe.Offline.csproj`
- `tests/SpellIntelligence.Probe.Offline/Program.cs`

Assembly references are BepInEx.Core and BepInEx.Unity.IL2CPP 6.0.0.0, Il2CppInterop.Runtime 1.5.3.0, generated Runtime, UnityEngine.CoreModule and Unity.Netcode.Runtime 0.0.0.0, and Il2Cppmscorlib 4.0.0.0. Framework references are System.Runtime, System.Collections, System.Runtime.InteropServices.RuntimeInformation, System.Text.RegularExpressions, System.Security.Cryptography.Algorithms and System.Security.Cryptography.Primitives, all 6.0.0.0. The .NET 6.0.7 member screen matched 69 of 69 keys.

## Reversible deployment plan

The final inventory is `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/SI-T005/deployment-inventory.json`. Every row names a game-root relative destination, length and SHA-256. The destination is the installed Steam app 2904000 root for build 27031902. The 230 planned files cover the six approved-candidate root additions:

| Root addition | Contents |
| --- | --- |
| `BepInEx/` | The 38 prior core/config files and `plugins/SpellIntelligence.Probe.dll`. Patchers remains empty. |
| `dotnet/` | The previous 187 packaged-runtime files. |
| `.doorstop_version`, `changelog.txt`, `doorstop_config.ini`, `winhttp.dll` | The same four pinned package files. |

The staged `SI-T005/BepInEx.cfg` points to the preserved external interop profile and uses the offline Unity ZIP. It sets UpdateInteropAssemblies to false to reuse the validated cache. Config SHA-256 is `7f28559956dd5906054855cd399e150092647e749c34bbc19030dc9b40d56e5e`. Probe SHA-256 is `bff50eb9c8d70e703caebd3d28c51898887d76549fb5284a8084964c8d17cda7`. No other plugin, PDB or build dependency is deployed. The inspected 230 game file targets and six root additions were absent. Both source hashes and all 176 preserved interop DLL hashes matched.

Before separately authorized deployment, verify the closed process, Steam build, source and interop hashes, cache marker, game-root baseline and absent targets again. Create files exclusively. Verify deployed hashes and contents before requesting separate launch and normal solo play authorization. Expected test writes are temporary BepInEx logs/config/cache and a bounded probe CSV under SI-T005 on graceful teardown. Stop on stale interop, regeneration, unexpected dependency requests, critical failure or file changes. Keep Steam launch settings and existing profiles as found.

After the authorized test and graceful close, preserve the external references and bounded sanitized diagnostic data. Compare outputs with the before-launch inventory. Remove only the reviewed 230 temporary files and identified test-generated additions, with empty-directory removal and resolved-path checks. Reconcile the root and verify both source fingerprints. Ordinary gameplay persistence remains separate from binary rollback.

## Management review and deployment checkpoint

SI-CR-005 scored source review at 93/100 and approved temporary controlled testing. The reviewed and actual inventory entries matched. All 230 authorized file lengths and SHA-256 values passed after deployment. The original game hashes and generation marker matched. The owner has authorized the scoped rollback. The owner approved one repeat after the previous process closed and rollback was verified. The repeat produced two solo missions in a single process. The resulting samples, observations and rollback are reported in SI-TR-005.

During the test, record false-unavailable observations at scene boundaries and check same-instance reuse across runs. Treat missing teardown export as missing evidence. Derive actual cadence from timestamps independently of the skipped count. Stop for native failure or critical runtime or binding symptoms. Keep the reviewed gates until runtime evidence and management review establish a change.

## Observed repeat

The two Mission Stats endpoints were 105 s and 27 s. Last valid probe values were 104.65479 s and 27.079384 s. The new lifecycle started near zero after an unavailable interval. Both pause and upgrade observations aligned with constant samples. The two snapshot comparisons and sample cadence measurements are detailed in the [runtime report](../reports/SI-TR-005.md#10-runtime-test-results-by-scenario). The external probe CSV and sanitized summary were retained after rollback.

## SI-AR-005 scoped acceptance

Management accepted SI-T005 at 96/100 after independently matching both evidence SHA-256 values and inspecting all 1,570 samples. SI-CR-005 remains the separate 93/100 source review. The sample audit confirmed 950 available and 620 unavailable readings, no faults, no negative or non-finite available values, no active-lifecycle regression, no stale unavailable seconds and no overwritten records. Both endpoints met 1.25 s. The 119-sample pause plateau lasted 30.335 s and the 93-sample upgrade plateau lasted 23.911 s. Continuous in-run absolute accuracy remains partial under AC-06.

Sample-work p95 was 0.031 ms, and average actual frequency was approximately 3.84 Hz. Three samples exceeded 0.25 ms at initial observation, first inactive acquisition and first valid run acquisition. Their cause remains unverified. The other 1,567 samples maxed at 0.1884 ms. The three largest allocation events accounted for approximately 99.64% of measured allocation. The first mission's final reading was constant for 43 samples over 10.803 seconds. The exact game state during that interval remains unknown. The prior Unity serialization-layout error recurred once.

SI-T006 reuses the accepted provider and conservative gates at nominal 4 Hz. Its UI, optional diagnostic capture and independent runtime procedure are documented separately. [HUD architecture](HUD_ARCHITECTURE.md)
