# Local environment — SI-T002

| Item | Verified local evidence |
| --- | --- |
| Execution and isolation | Microsoft Windows 10.0.26300, host x64. Workspace on C:, game on D:. Steam executable, library mapping, manifest and game files were readable. Full machine paths are omitted. |
| Steam identity | `steamapps/appmanifest_2904000.acf` reports App ID `2904000`, build ID `27031902`, and install directory `The Spell Brigade`. Independent game version UNKNOWN. `TheSpellBrigade_Data/app.info` gives publisher/product identifiers and no version in the inspected text. |
| Unity and native architecture | `UnityPlayer.dll` and `TheSpellBrigade.exe` both report product version `6000.0.74f1 (7685f01dc6be)`. Main executable, Unity player and `GameAssembly.dll` have PE machine `0x8664` (AMD64). |
| Backend | Native `GameAssembly.dll` and `TheSpellBrigade_Data/il2cpp_data/Metadata/global-metadata.dat` establish IL2CPP. Metadata magic `FAB11BAF`, version `31`. The scripting assembly manifest lists names including `Assembly-CSharp.dll`. Names in the manifest establish no on-disk managed references. |
| Loader and profiles | No BepInEx directory or matching core/interop DLLs found in the game tree. The search covered `BepInEx*.dll`, `0Harmony.dll`, `Il2CppInterop*.dll`, `Assembly-CSharp.dll` and runtimeconfig files. Targeted per-user manager checks found Vortex and Overwolf directories, with no matching game profile in the inspected locations. Active manager, profile, loader version/architecture, generated references, Harmony and Il2CppInterop identities, and installed game mods remain UNKNOWN outside that scope. |
| Toolchain | `.NET SDK 10.0.400`. .NETCore runtimes 8.0.14, 8.0.25, 9.0.17, 10.0.11. PowerShell performed PE and IL2CPP table inspection. Git, ripgrep and Python were on PATH. No ILSpy/ilspycmd, ildasm, dumpbin or llvm-objdump resolved on PATH, and the inspected per-user tool directories provided no matching inspector. |

## SHA-256 fingerprints

| Install-relative file | SHA-256 |
| --- | --- |
| `GameAssembly.dll` | `bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19` |
| `TheSpellBrigade_Data/il2cpp_data/Metadata/global-metadata.dat` | `eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642` |
