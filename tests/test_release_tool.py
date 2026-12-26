import hashlib
import json
import sys
import tempfile
import unittest
from pathlib import Path
from unittest import mock

sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "tools"))
import spell_intelligence_release as release

CONFIG = (b"[IL2CPP]\nUpdateInteropAssemblies = true\n"
          b"UnityBaseLibrariesSource = https://unity.bepinex.dev/libraries/{VERSION}.zip\n"
          b"[Logging.Console]\nEnabled = true\n")


def write(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_bytes(data)


class ReleaseToolTests(unittest.TestCase):
    """Runs against a fake game folder. The real game folder is never touched."""

    def setUp(self):
        temporary = tempfile.TemporaryDirectory()
        self.addCleanup(temporary.cleanup)
        running = mock.patch.object(release, "game_is_running", return_value=False)
        self.running = running.start()
        self.addCleanup(running.stop)
        self.root = Path(temporary.name)
        self.game, self.loader, self.interop = (self.root / n for n in ("game", "loader", "interop"))
        self.record = self.root / "state" / "install-record.json"
        write(self.game / "GameAssembly.dll", b"game")
        write(self.loader / "winhttp.dll", b"doorstop")
        write(self.loader / release.LOADER_CONFIG, CONFIG)
        write(self.interop / "interop" / "Game.dll", b"interop")
        write(self.interop / "unity-libs" / "UnityEngine.dll", b"unity")
        self.old, self.new = self.package("0.1.0.0", b"old"), self.package("0.2.0.0", b"new")
        self.plugin = self.game / release.PLUGIN / release.BINARIES[0]

    def package(self, version, content):
        source = self.root / f"source-{version}"
        write(source / "src/SpellIntelligence.Probe/SpellIntelligence.Probe.csproj",
              f"<Version>{version}</Version>".encode())
        digest = hashlib.sha256(b"game").hexdigest()
        write(source / "src/SpellIntelligence.Probe/ProbePlugin.cs",
              (r'"^\\s*\"buildid\"\\s+\"27205166\"\\s*$"' + f'\n"GameAssembly.dll"),\n "{digest}");').encode())
        for name in ("tools/spell_intelligence_release.py", "tools/Set-SpellIntelligenceView.ps1",
                     "docs/RELEASE_GUIDE.md"):
            write(source / name, b"text")
        for name in release.BINARIES:
            write(source / "build" / name, content + version.encode("utf-16-le"))
        return release.make_package(source / "build", self.loader, self.interop,
                                    self.root / f"package-{version}", source)

    def install(self, package=None):
        return release.install(package or self.old, self.game, self.loader, self.interop, self.record)

    def test_package_holds_no_loader_interop_or_game_files(self):
        manifest = json.loads((self.old / "manifest.json").read_text())
        self.assertEqual(sorted(p.name for p in self.old.iterdir()), sorted([*manifest["files"], "manifest.json"]))
        self.assertIn("BepInEx/interop/Game.dll", manifest["inputs"])
        self.assertEqual((manifest["version"], manifest["steam_build"]), ("0.1.0.0", 27205166))

    def test_install_update_rollback_uninstall(self):
        self.install()
        config = (self.game / release.LOADER_CONFIG).read_bytes()
        self.assertNotIn(b"= true", config)
        write(self.game / release.PLUGIN_CONFIG, b"[HUD]\nScale = 1.2\n")

        release.update(self.new, self.record, self.root / "backup-1")
        self.assertTrue(self.plugin.read_bytes().startswith(b"new"))
        self.assertEqual((self.game / release.PLUGIN_CONFIG).read_bytes(), b"[HUD]\nScale = 1.2\n")
        release.update(self.old, self.record, self.root / "backup-2")
        self.assertTrue(self.plugin.read_bytes().startswith(b"old"))

        write(self.game / "BepInEx/LogOutput.log", b"log")
        write(self.game / "BepInEx/plugins/Other/other.dll", b"someone else")
        result = release.uninstall(self.record)
        self.assertIn("BepInEx/plugins/Other/other.dll", result)
        self.assertEqual(sorted(release.tree(self.game)), ["BepInEx/plugins/Other/other.dll", "GameAssembly.dll"])
        self.assertEqual(self.record.with_name("spellintelligence.clock.probe.cfg.saved").read_bytes(),
                         b"[HUD]\nScale = 1.2\n")

    def test_refusals_change_nothing(self):
        write(self.game / "winhttp.dll", b"user file")
        with self.assertRaises(release.Refused):
            self.install()
        self.assertEqual((self.game / "winhttp.dll").read_bytes(), b"user file")
        (self.game / "winhttp.dll").unlink()

        write(self.game / "GameAssembly.dll", b"updated game")
        with self.assertRaises(release.Refused):
            self.install()
        write(self.game / "GameAssembly.dll", b"game")

        write(self.interop / "interop" / "Game.dll", b"regenerated")
        with self.assertRaises(release.Refused):
            self.install()
        write(self.interop / "interop" / "Game.dll", b"interop")

        self.running.return_value = True
        with self.assertRaises(release.Refused):
            self.install()
        self.running.return_value = False
        self.assertEqual(sorted(release.tree(self.game)), ["GameAssembly.dll"])
        self.assertFalse(self.record.exists())

    def test_update_refuses_a_changed_plugin_or_package(self):
        self.install()
        write(self.plugin, b"edited by the user")
        with self.assertRaises(release.Refused):
            release.update(self.new, self.record, self.root / "backup")
        self.assertEqual(self.plugin.read_bytes(), b"edited by the user")
        self.assertFalse((self.root / "backup").exists())
        write(self.new / release.BINARIES[0], b"tampered")
        with self.assertRaises(release.Refused):
            release.load_package(self.new)


if __name__ == "__main__":
    unittest.main()
