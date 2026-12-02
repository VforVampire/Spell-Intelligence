# Offline analysis toolchain

## Validated configuration

Steam app 2904000, build 27031902. Windows x64 IL2CPP, Unity 6000.0.74f1. The metadata file header is 31. Cpp2IL selects layout 31.1 for this Unity version. Both source hashes must match the [environment inventory](LOCAL_ENVIRONMENT.md) before reusing any mapping.

Cpp2IL `2022.1.0-pre-release.21` is the pinned MIT-licensed upstream CLI. Its banner reports revision suffix `58fc404ac503f4e512055cafc48c03088fc6e224`. Release 20 documents v31 fixes and release 21 fixes registration lookup. The Windows non-ARM executable is a self-contained .NET 9 win-x64 publish. The tool ran without installing a runtime or SDK. [Release history](https://github.com/SamboyCoding/Cpp2IL/releases) · [License](https://github.com/SamboyCoding/Cpp2IL/blob/2022.1.0-pre-release.21/LICENSE) · [Pinned build recipe](https://github.com/SamboyCoding/Cpp2IL/blob/2022.1.0-pre-release.21/do-release.ps1)

The owner approved acquisition and offline execution of the official Windows executable. Its measured SHA-256 matched the GitHub asset digest `663fb432433b4371fd1ee0ebc321a8fff2a9aac5ac4230c843f9e03ddee4e04c`. Windows reported Authenticode status `NotSigned`. The comparison authenticates the downloaded bytes against the release listing. [Official asset](https://github.com/SamboyCoding/Cpp2IL/releases/download/2022.1.0-pre-release.21/Cpp2IL-2022.1.0-pre-release.21-Windows.exe) · [Published digest](https://github.com/SamboyCoding/Cpp2IL/releases/expanded_assets/2022.1.0-pre-release.21)

## Reproduction

From the ignored workspace directory `local/analysis`, set the game root to the install directory identified by the manifest. The commands below use PowerShell. `$gameRoot` must point to that verified directory.

```powershell
$tool = '.\Cpp2IL-2022.1.0-pre-release.21-Windows.exe'
$env:DOTNET_BUNDLE_EXTRACT_BASE_DIR = Join-Path (Get-Location) 'bundle'
Get-FileHash -Algorithm SHA256 $tool
& $tool --version
& $tool --list-output-formats
& $tool --game-path $gameRoot --exe-name TheSpellBrigade --output-as diffable-cs --output-to signatures
python inspect_clock.py RunManager.GetCurrentRunTimeInSeconds RunManager.GetCurrentCycleTimeInSeconds
python inspect_clock.py RunManager.Update RunManager.StartRunOnClientRpc
python inspect_clock.py RunManager.StartWave ObjectiveDeterminer.Determine
```

The CLI located both registrations and reported 169,953 mapped method definitions. This tests parsing and reconstruction on the fingerprinted build. Its built-in formats include diffable C#, several dummy/empty DLL formats, experimental IL recovery, ISIL and WebAssembly mappings. Use signatures for type/field layout. Review the actual executable instructions before making a behavior claim. The CLI emitted its standard declaration set (16,925 files, 27,603,576 logical bytes). Only the scoped clock, lifecycle and scheduling leads were investigated.

The local helper uses Python 3.14.5, the standard library and Capstone 4.0 from the approved executable's extracted bundle. It reads files offline, checks both hashes and scopes token matching to the selected image and types. It lives alongside the local executable and generated artifacts under the ignored directory. When reproducing in a fresh checkout, the equivalent mapping is:

1. Read PE32+ image base and section table. Map a preferred VA into a file offset using the containing section RVA and raw-file pointer. Locate the codegen module whose name pointer references the exact NUL-terminated image name. Require a unique plausible module with a bounded method count and a mapped pointer table.
2. In metadata, locate the named image's type range, declaring type and member as described in [SI-TR-002 §12](../reports/SI-TR-002.md#12-evidence-and-reproduction-instructions). Check the method row owner and token prefix. In the image's method-pointer array use the token's low 24 bits minus one as the index.
3. Disassemble the selected target in x86-64 mode. For a leaf getter, follow the entry through the return. For longer methods inspect branches and direct call targets. Match field operands against the reconstructed offsets. Resolve direct calls through the appropriate image's method-pointer table. Scope all conclusions to the concrete implementation and build.

Local tool files, native dependencies and generated declarations are excluded by `local/`. Nothing from the game or reconstructed declarations is needed in Git. On a changed build, re-establish metadata layout, registration, tokens, method mapping, field layout and semantics.

## Portable inspection helper

The project-authored helper takes explicit game and Capstone paths. Use Python 3.14.5 (x64) and Capstone 4.0 from the hash-verified Cpp2IL Windows bundle. The build fingerprints are required by the helper. The repository contains the script under tools. Use the verified copy at `%LOCALAPPDATA%/SpellIntelligence/Analysis` for current local work. The prior OneDrive workspace copy remains pending separate cleanup approval. The SI-T003 commands above describe the historical run.

```powershell
python tools/inspect_clock.py --game-root $gameRoot --capstone $capstoneDll RunManager.GetCurrentRunTimeInSeconds RunManager.GetCurrentCycleTimeInSeconds
```

[Artifact isolation and loader preflight](LOADER_ENVIRONMENT.md)
