extern alias UnityCore;
extern alias UnityImgui;

using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using BepInEx;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.InteropTypes;
using UnityCore::UnityEngine;

namespace SpellIntelligence;

[BepInPlugin("spellintelligence.clock.probe", "Spell Intelligence", "0.5.0")]
public sealed class ProbePlugin : BasePlugin
{
    public override void Load()
    {
        try
        {
            ValidateBuild();
            string work = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SpellIntelligence", "Bootstrap", "SI-T005");
            bool diagnostics = File.Exists(Path.Combine(work, "si-t006-hud-diagnostics"));
            bool hideHud = diagnostics && File.Exists(Path.Combine(work, "si-t006-hud-hidden"));
            string? enemyDirectory = File.Exists(Path.Combine(work, "si-t009-enemy-diagnostics")) ? work : null;
            string? defenseDirectory = File.Exists(Path.Combine(work, "si-t011-defense-diagnostics")) ? work : null;
            bool defenseStats = defenseDirectory is not null &&
                File.Exists(Path.Combine(work, "si-t011-defense-stats"));
            StartupProfiler? startup = null;
            if (File.Exists(Path.Combine(work, "si-t012-startup-diagnostics")))
            {
                try
                {
                    startup = new StartupProfiler(work);
                }
                catch (Exception error)
                {
                    Log.LogError($"Startup diagnostic initialization failed ({error.GetType().Name}).");
                }
            }
            long? add = startup?.Begin(StartupAnchor.AddComponent);
            ClockProbeComponent component = AddComponent<ClockProbeComponent>();
            startup?.End(StartupAnchor.AddComponent, add);
            component.Startup = startup;
            long? configure = startup?.Begin(StartupAnchor.Configure);
            component.Configure(Log, diagnostics ? new HudDiagnostics(work) : null, hideHud,
                enemyDirectory, defenseDirectory, defenseStats);
            startup?.End(StartupAnchor.Configure, configure);
        }
        catch (Exception error)
        {
            Log.LogError($"Clock probe disabled during initialization ({error.GetType().Name}).");
        }
    }

    private static void ValidateBuild()
    {
        if (!OperatingSystem.IsWindows() || RuntimeInformation.ProcessArchitecture != Architecture.X64)
            throw new InvalidOperationException();

        DirectoryInfo? steamApps = Directory.GetParent(Paths.GameRootPath)?.Parent;
        string manifest = File.ReadAllText(Path.Combine(steamApps?.FullName ?? throw new InvalidOperationException(),
            "appmanifest_2904000.acf"));
        if (!Regex.IsMatch(manifest, "^\\s*\"appid\"\\s+\"2904000\"\\s*$", RegexOptions.Multiline) ||
            !Regex.IsMatch(manifest, "^\\s*\"buildid\"\\s+\"27031902\"\\s*$", RegexOptions.Multiline))
            throw new InvalidOperationException();

        Check(Path.Combine(Paths.GameRootPath, "GameAssembly.dll"),
            "bf596fbc2b6ac13f55e285564bbd5fa5ca2cf5624f656c604208eafee9623b19");
        Check(Path.Combine(Paths.GameRootPath, "TheSpellBrigade_Data", "il2cpp_data", "Metadata", "global-metadata.dat"),
            "eea7bf1417fbe211d39c85157174a4e27e6f0f1ae3e6988f42113eefbab56642");

        Verify(typeof(BasePlugin).Assembly, "46cf1ef802bdf8cb6587fc1e4d98f7af1073a60487b39a64e230e6f6e4c23aec");
        Verify(typeof(BepInPlugin).Assembly, "1d492eeecd40cd4feb7dc35aff7f08839928ac1637d4993bbde0060de36b7e0a");
        Verify(typeof(Il2CppObjectBase).Assembly, "65ab051a681c2c1e52df7596ff738be401aae72cff882ff18241cf54a3ea38a4");
        Verify(typeof(RunManager).Assembly, "8bcba96916c5ed517bc9a00fdef44ad24be35bad002660b346c0d8ae619af5e5");
        Verify(typeof(Il2CppSystem.Object).Assembly, "66cf0995c518ae3cfdc3e94736da4216e81c6617038f2b91f0447c649a2df006");
        Verify(typeof(MonoBehaviour).Assembly, "4a5bdbf42b19fd54828c456d8ee70dc5b51be03608f9f29d24b28ffebf68db2c");
        Verify(typeof(UnityImgui::UnityEngine.GUI).Assembly, "f53720eb376e176b703696d19ef187010f888cbd9d302b35fb8a2f35555e59c0");
        Verify(typeof(Unity.Netcode.NetworkBehaviour).Assembly, "eff7c99e3e6ef57ee4faa4b9e0b2d1c6d7e8897d8dc48f0e934c67abfeb3d624");
    }

    private static void Verify(Assembly assembly, string expected) => Check(assembly.Location, expected);

    private static void Check(string path, string expected)
    {
        using var stream = File.OpenRead(path);
        using var hasher = SHA256.Create();
        if (!Convert.ToHexString(hasher.ComputeHash(stream)).Equals(expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException();
    }
}
