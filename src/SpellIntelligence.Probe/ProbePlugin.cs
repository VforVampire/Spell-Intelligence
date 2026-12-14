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

[BepInPlugin("spellintelligence.clock.probe", "Spell Intelligence", "0.33.0")]
public sealed class ProbePlugin : BasePlugin
{
    public override void Load()
    {
        try
        {
            ValidateBuild();
            string work = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SpellIntelligence", "Bootstrap", "SI-T005");
            HudTelemetry telemetry = HudTelemetry.Read(marker => File.Exists(Path.Combine(work, marker)));
            string? catalog = EnemyCatalogDiagnostics.Destination(work, File.Exists);
            string? family = EnemyFamilyDiagnostics.Destination(work, File.Exists);
            string? spells = SpellDiagnostics.Destination(work, File.Exists);
            bool spellEnabled = Directory.Exists(spells);
            StartupProfiler? startup = null;
            if (telemetry.Startup)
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
            component.Configure(Log, telemetry.Hud ? new HudDiagnostics(work) : null, telemetry.Hidden,
                telemetry.Defense ? work : null,
                Directory.Exists(catalog) ? catalog : null,
                Directory.Exists(family) ? family : null, spellEnabled ? spells : null,
                spellEnabled && File.Exists(Path.Combine(work, SpellDiagnostics.StoredMarker)),
                File.Exists(Path.Combine(work, UnityUpgradeObservation.Marker)),
                File.Exists(Path.Combine(work, IntelligenceDetailSwitch.ArmMarker))
                    ? Path.Combine(work, IntelligenceDetailSwitch.OpenMarker) : null);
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
            !Regex.IsMatch(manifest, "^\\s*\"buildid\"\\s+\"27205166\"\\s*$", RegexOptions.Multiline))
            throw new InvalidOperationException();

        Check(Path.Combine(Paths.GameRootPath, "GameAssembly.dll"),
            "9fdc1336297bc86f643b39a2d48886b1e03242397624822638760968cd95a24a");
        Check(Path.Combine(Paths.GameRootPath, "TheSpellBrigade_Data", "il2cpp_data", "Metadata", "global-metadata.dat"),
            "d14a92d183caa76ea40565ef3ba52c3e638307f457eb5ef683198e8c705ff0f1");

        Verify(typeof(BasePlugin).Assembly, "46cf1ef802bdf8cb6587fc1e4d98f7af1073a60487b39a64e230e6f6e4c23aec");
        Verify(typeof(BepInPlugin).Assembly, "1d492eeecd40cd4feb7dc35aff7f08839928ac1637d4993bbde0060de36b7e0a");
        Verify(typeof(Il2CppObjectBase).Assembly, "65ab051a681c2c1e52df7596ff738be401aae72cff882ff18241cf54a3ea38a4");
        Verify(typeof(RunManager).Assembly, "d31239ae34e67d7821aa22e590755fefa469c502e316a8807226cf673d3019f9");
        Verify(typeof(Il2CppSystem.Object).Assembly, "6d77bf29c9ff5efd8f08cd2e33ec82588b30872d67f63b3cfd47e639071cd38c");
        Verify(typeof(MonoBehaviour).Assembly, "96739ad95b123c2341b844cbbdc4f2f0ec40f3d3cd6658a1e39e253f1b438dd6");
        Verify(typeof(UnityImgui::UnityEngine.GUI).Assembly, "9250afda7f27f0f5e1c6b4bca019bb93c0748d01b92b25bbbbf2ecf4f2f2ea01");
        Verify(typeof(Unity.Netcode.NetworkBehaviour).Assembly, "ffca1db16dcd5c0fb72d7054f8e0f16b7bedefd2ea1c71120f67c37c022663c5");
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
