import shutil
import subprocess
import tempfile
import unittest
from pathlib import Path

SCRIPT = Path(__file__).resolve().parents[1] / "tools" / "Set-SpellIntelligenceView.ps1"
SHELL = shutil.which("powershell") or shutil.which("pwsh")


@unittest.skipUnless(SHELL, "PowerShell not available")
class ViewSelectorTests(unittest.TestCase):
    def run_selector(self, root, *arguments):
        subprocess.run([SHELL, "-NoProfile", "-ExecutionPolicy", "Bypass", "-File", str(SCRIPT),
                        "-Root", str(root), *arguments], check=True, capture_output=True, timeout=60)

    def test_marker_bytes_match_the_plugin_parser_and_close_removes_only_the_marker(self):
        with tempfile.TemporaryDirectory() as temporary:
            root = Path(temporary) / "SI-T005"
            marker = root / "si-t043-intelligence-detail-open"
            self.run_selector(root, "-View", "Enemy")
            self.assertEqual(marker.read_bytes(), b"")
            self.run_selector(root, "-View", "Spell", "-Slot", "8")
            self.assertEqual(marker.read_bytes(), b"spell 8")
            self.run_selector(root, "-View", "Element")
            self.assertEqual(marker.read_bytes(), b"element 1")
            self.run_selector(root, "-View", "Combat")
            self.assertEqual(marker.read_bytes(), b"combat")
            other = root / "keep"
            other.write_bytes(b"x")
            self.run_selector(root, "-View", "Close")
            self.run_selector(root, "-View", "Close")
            self.assertFalse(marker.exists())
            self.assertTrue(other.exists())


if __name__ == "__main__":
    unittest.main()
