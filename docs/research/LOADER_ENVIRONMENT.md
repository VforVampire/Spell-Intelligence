# Loader environment — SI-T004

## Historical SI-T004 preflight baseline

Steam app 2904000, build 27031902, Unity 6000.0.74f1, Windows AMD64 and IL2CPP metadata header 31. Both SHA-256 fingerprints match the [local environment inventory](LOCAL_ENVIRONMENT.md). Cpp2IL layout 31.1 is from SI-T003 on these same inputs.

At preflight the game root contained D3D12, TheSpellBrigade_Data, baselib.dll, EOSBootstrapper.exe and its INI, GameAssembly.dll, TheSpellBrigade.exe, UnityCrashHandler64.exe and UnityPlayer.dll. No populated LaunchOptions entry was found for the target app in the scoped Steam check. Neither Steam nor the game was observed running at preflight. No active Spell Brigade profile or supported installed manager was established. The expected Unity LocalLow game path was absent at preflight.

## Archive and assembly identities

Owner-authorized archive `BepInEx-BepInExPack_IL2CPP-6.0.788.zip` is 34,380,045 bytes. Locally computed SHA-256 is `ce25d925f9eaba817214f5d6b2083b8e135ed0592b5a61b9f75ea5d4c02f5300`. The pinned publisher listing and manifest agree on version 6.0.788, publisher BepInEx, and zero declared Thunderstore package dependencies. No publisher SHA-256 or detached signature was found. ZIP CRC validation passed. Doorstop's PE reports Authenticode NotSigned. [Pinned listing](https://thunderstore.io/c/the-spell-brigade/p/BepInEx/BepInExPack_IL2CPP/v/6.0.788/) · [Official archive](https://thunderstore.io/package/download/BepInEx/BepInExPack_IL2CPP/6.0.788/)

| Component | Observed from archive |
| --- | --- |
| Doorstop | `winhttp.dll`, AMD64 PE 0x8664, version 4.5.0. Targets `BepInEx/core/BepInEx.Unity.IL2CPP.dll` via `doorstop_config.ini`. |
| Packaged CLR | `dotnet/coreclr.dll` and `hostpolicy.dll`, both AMD64. Runtime metadata reports `net6.0`, `win-x64`, hostpolicy 6.0.7, runtime commit `0ec02c8c96e2eda06dc5b5edfdbdba0f36415082`. |
| BepInEx | Core, Preloader.Core, Unity.Common and Unity.IL2CPP all assembly version 6.0.0.0, product build `6.0.0-be.788+5b766a3b7f6c164d4798924a93f3acf4db769d06`. Host metadata contains `.NETCoreApp,Version=v6.0`. |
| Il2CppInterop | Runtime, Generator, Common and HarmonySupport 1.5.3.0, revision `dbda1cb353b0f4253345dc45136d170b9e50a5a0`. Runtime targets .NET 6. |
| Bundled Cpp2IL | Cpp2IL.Core and LibCpp2IL assembly version 2022.1.0.0, product `2022.1.0-development.1452+558ddd9`. The pack keeps these bundled versions. |
| Other core components | 0Harmony 2.10.2.0, Iced 1.21.0.0, AsmResolver family 6.0.0.0 (product beta.5), AssetRipper.CIL 1.2.2.0, AssetRipper.Primitives 3.2.0.0, Gee.External.Capstone 2.3.2.0, Mono.Cecil family 0.11.4.0, MonoMod.RuntimeDetour and Utils 22.7.31.1, Backports 1.1.2.0, ILHelpers 1.1.0.0, SemanticVersioning 2.0.2.0, StableNameDotNet 0.1.0.0, Disarm and WasmDisassembler 2022.1.0.0, native AMD64 Dobby. |

Offline identity inspection used PE headers, version resources and `AssemblyName.GetAssemblyName`. The archive contains no named license or third-party notice files. Upstream sources provide license terms for the components. Review the full dependency notice set before any redistribution. [BepInEx terms](https://github.com/BepInEx/BepInEx/blob/5b766a3/LICENSE) · [Doorstop LGPL-2.1](https://github.com/NeighTools/UnityDoorstop#license) · [Il2CppInterop license](https://github.com/BepInEx/Il2CppInterop/blob/dbda1cb353b0f4253345dc45136d170b9e50a5a0/LICENSE) · [.NET MIT license](https://github.com/dotnet/runtime/blob/v6.0.7/LICENSE.TXT) · [Cpp2IL license](https://github.com/SamboyCoding/Cpp2IL/blob/558ddd98642010897d54316b51fbaa7889fda093/LICENSE)

## Unity base libraries

The shipped configuration enables interop regeneration and uses `https://unity.bepinex.dev/libraries/{VERSION}.zip`. The upstream code derives `6000.0.74` from the game's Unity version. The publisher index lists `6000.0.74.zip` at 2.3 MiB. This pack includes no Unity base library archive. No published digest or signature was located. The owner approved acquisition and the ZIP was cached at the profile path below. Local SHA-256 is `f6053fdf4ed845aa976a3d8c763f562ad96d943b905394d148efeac1a189e4de`. CRC, flat safe paths, unique names and PE magic checks passed for 73 DLLs (7,167,488 uncompressed bytes), including UnityEngine.CoreModule.dll. Validation read ZIP members without loading them. [Publisher library index](https://unity.bepinex.dev/libraries/) · [Exact archive](https://unity.bepinex.dev/libraries/6000.0.74.zip) · [Pinned interop manager source](https://github.com/BepInEx/BepInEx/blob/5b766a3/Runtimes/Unity/BepInEx.Unity.IL2CPP/Il2CppInteropManager.cs)

The verified ZIP is stored in `%LOCALAPPDATA%/SpellIntelligence/Bootstrap/Spell Intelligence - Bootstrap/unity-libs/6000.0.74.zip`. The staged test config sets `IL2CPPInteropAssembliesPath` to that profile's base directory (the parent of `unity-libs`) and `UnityBaseLibrariesSource` to the bare ZIP filename. This makes a missing local ZIP an error and places generated references in the adjacent `interop` folder. Leave regeneration enabled and dummy dumps disabled.

## Historical SI-T004 deployment plan and rollback

The proposed manual loader-only profile uses the pinned publisher's root layout. The final local `Bootstrap/Spell Intelligence - Bootstrap/deployment-inventory.json` enumerates 229 payload files with relative destination, length and SHA-256, excluding the three Thunderstore wrapper files. Root destinations are:

| Destination | Payload |
| --- | --- |
| `BepInEx/` | 38 files under core/config and empty patchers/plugins directories. Use the staged profile config for both overrides. Its SHA-256 is `765e3341d6596ce58b478abb0e8042ef38c3d6f1a37cb9d9aaf8dbb009b540bc`, recorded in the final deploy manifest. |
| `dotnet/` | 187 files of packaged CLR and managed runtime. |
| `.doorstop_version`, `changelog.txt`, `doorstop_config.ini`, `winhttp.dll` | Four exact packaged root files. |

All 229 file destinations and six root destinations were checked and absent. Game root ancestry showed no reparse point. Immediately before any authorized deployment, repeat collision checks and save the pre-test root inventory and both game fingerprints. Deploy only listed additions. Steam launch arguments and user profiles require no changes for this manual route. Obtain separate approval for temporary root writes and cleanup, then separate approval for a single loader-only menu launch. Game root logs and cache may be generated under the new BepInEx directory, while interop and Unity libraries are directed to the external bootstrap profile. Inventory generated files before preservation or cleanup.

After a graceful exit, compare launch selection, arguments and the game-root inventory against baseline. Preserve approved generated references and selected diagnostics in the bootstrap profile. Remove only recorded additions under the authorized cleanup scope, with resolved-path checks. Verify both original fingerprints. If a pre-existing file differs or cleanup encounters an unaccounted file, stop and report it. [Publisher manual installation](https://thunderstore.io/c/the-spell-brigade/p/BepInEx/BepInExPack_IL2CPP/v/6.0.788/)

## Development prerequisites

The packaged host and interop runtime confirm `net6.0`. The installed SDK is 10.0.400 and the checked .NETCore targeting-pack directory contains 10.0.11 only. The bundled CLR enables loader hosting and supplies no SDK reference pack. Before compiling a probe, provide the .NET 6 targeting references through a separately approved local pack or minimal restore. Build against the pinned BepInEx core/IL2CPP host, Il2CppInterop runtime and the build-matched generated Unity and game references needed for the probe. Keep references and future deployment output outside synced folders. RunManager binding compatibility awaits first launch.


## Temporary deployment verification

The owner approved deployment and scoped rollback. Immediately before copying, the game and its bootstrapper were closed, Steam build 27031902 and both fingerprints matched, and all manifest targets and directories were absent. Exclusive file creation was used. All 229 deployed file lengths and SHA-256 hashes matched the final manifest. The six additions were the only new root entries. The original root files and both game fingerprints matched after deployment. Both plugin and patcher directories are empty. The isolated profile contains predeployment-baseline.json for the authorized post-test comparison. The separately approved launch terminated normally after the main menu test. Rollback restored the original root entries and fingerprints.

## Test-generated interop and reference identities

Steam build 27031902, selected metadata 31.1, package 6.0.788 and local Unity 6000.0.74 cache. The single controlled launch generated and preloaded 176 DLLs. Preserved interop, cache files, per-DLL inventory and sanitized summary reside in the approved bootstrap profile. No generated file is in Git.

| Reference | Assembly version | SHA-256 |
| --- | --- | --- |
| BepInEx.Core | 6.0.0.0 | 1d492eeecd40cd4feb7dc35aff7f08839928ac1637d4993bbde0060de36b7e0a |
| BepInEx.Unity.IL2CPP | 6.0.0.0 | 46cf1ef802bdf8cb6587fc1e4d98f7af1073a60487b39a64e230e6f6e4c23aec |
| Il2CppInterop.Runtime | 1.5.3.0 | 65ab051a681c2c1e52df7596ff738be401aae72cff882ff18241cf54a3ea38a4 |
| Il2CppInterop.Generator | 1.5.3.0 | 95364bf2686f50d114784e482a0e78c472f6a649d07ea31a075328b2b756899d |
| Generated Runtime | 0.0.0.0 | 8bcba96916c5ed517bc9a00fdef44ad24be35bad002660b346c0d8ae619af5e5 |
| Generated UnityEngine.CoreModule | 0.0.0.0 | 4a5bdbf42b19fd54828c456d8ee70dc5b51be03608f9f29d24b28ffebf68db2c |
| Generated Unity.Netcode.Runtime | 0.0.0.0 | eff7c99e3e6ef57ee4faa4b9e0b2d1c6d7e8897d8dc48f0e934c67abfeb3d624 |
| Generated Il2Cppmscorlib | 4.0.0.0 | 66cf0995c518ae3cfdc3e94736da4216e81c6617038f2b91f0447c649a2df006 |

Runtime.dll exposes the concrete RunManager clock methods and generic singleton binding. The separate IRunManager wrapper is absent from the concrete CLR interface table. The run used the bundled net6.0 host. The checked development targeting-pack locations lacked net6.0. [Binding evidence and development assessment](../reports/SI-TR-004.md#10-runmanager-binding-validation)

SI-T005 rechecked the approved package, cache and seven compile assembly hashes. SDK 10.0.400 pins Microsoft.NETCore.App.Ref 6.0.36 for net6.0. The owner approved acquisition and the isolated build path. The exact signed package restored and the net6.0 build passed. [Probe build inputs](RUNTIME_CLOCK_VALIDATION.md#build-inputs)
