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

[BepInPlugin("spellintelligence.clock.probe", "Spell Intelligence", "0.39.2")]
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
            HudPreset preset = Config.Bind("HUD", "Layout", HudPreset.Classic,
                "Classic (left) or Right. Right leaves the left side to the native Quick Stats panel. Read at game start.").Value;
            bool previews = Config.Bind("HUD", "UpgradePreviews", false,
                "Show read-only previews on upgrade cards. Read at game start.").Value;
            bool details = Config.Bind("HUD", "DetailControl", false,
                "Let tools/Set-SpellIntelligenceView.ps1 open the detail panels. Read at game start.").Value;
            float scale = Config.Bind("HUD", "Scale", 1f,
                "HUD size multiplier from 0.5 to 1.5. Sections that no longer fit are not drawn. Read at game start.").Value;
            bool keys = Config.Bind("HUD", "Hotkeys", false,
                "F7 cycles the detail view, F8 the spell slot, F9 hides the HUD. Read at game start.").Value;
            float offsetX = Config.Bind("HUD", "OffsetX", 0f,
                "Move the HUD right (negative: left), in HUD units. Kept on screen. Read at game start.").Value;
            float offsetY = Config.Bind("HUD", "OffsetY", 0f,
                "Move the HUD down (negative: up), in HUD units. Kept on screen. Read at game start.").Value;
            HudSections shown = HudSections.None;
            if (Config.Bind("HUD", "ShowEnemy", true, "Show the enemy section. Read at game start.").Value)
                shown |= HudSections.Enemy;
            if (Config.Bind("HUD", "ShowDefense", true, "Show the defense section. Read at game start.").Value)
                shown |= HudSections.Defense;
            if (Config.Bind("HUD", "ShowSpells", true, "Show the spell list. Upgrade previews have their own setting. Read at game start.").Value)
                shown |= HudSections.Spells;
            bool rate = Config.Bind("HUD", "ObservedDps", false,
                "Show the recorded-damage change per mission second for each spell. Read at game start.").Value;
            float panel = Config.Bind("HUD", "PanelOpacity", 0f,
                "Dark panel behind the HUD with bold headings, from 0 (off) to 1. Read at game start.").Value;
            bool gameStyle = Config.Bind("HUD", "GameStyle", true,
                "Draw the HUD with the game's fonts and frame and write values on upgrade cards. Read at game start.").Value;
            long? configure = startup?.Begin(StartupAnchor.Configure);
            component.Configure(Log, telemetry.Hud ? new HudDiagnostics(work) : null, telemetry.Hidden,
                telemetry.Defense ? work : null,
                Directory.Exists(catalog) ? catalog : null,
                Directory.Exists(family) ? family : null, spellEnabled ? spells : null,
                spellEnabled && File.Exists(Path.Combine(work, SpellDiagnostics.StoredMarker)),
                previews || File.Exists(Path.Combine(work, UnityUpgradeObservation.Marker)),
                details || File.Exists(Path.Combine(work, IntelligenceDetailSwitch.ArmMarker))
                    ? Path.Combine(work, IntelligenceDetailSwitch.OpenMarker) : null,
                preset, scale, keys, rate, shown, offsetX, offsetY, panel,
                gameStyle);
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
        Verify(typeof(RunManager).Assembly, "5f37651a70ec3899d7247544feffde08211ba615688ad698e502ca4f6a7c2b6c");
        Verify(typeof(Il2CppSystem.Object).Assembly, "85f6e8ddd76ca694cba1f1c37f4deba904a462beaf69147dc3270b397b06e60c");
        Verify(typeof(MonoBehaviour).Assembly, "13af75b143247ac030f20030172ab048bcf7ff6f181413d967eb835bddea27be");
        Verify(typeof(UnityImgui::UnityEngine.GUI).Assembly, "45f6bcc19881501f4dd366a136cb40267e4e639f5f0cb73bbc6db7199fdcf5e6");
        Verify(typeof(Unity.Netcode.NetworkBehaviour).Assembly, "99e3df6510754c61916d2eb1df3166fdb278d4c787133d13cdb9e28654a2d5df");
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
