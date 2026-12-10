"""Check the insufficiency of the live snapshot as an Armor counterfactual."""
import sys
import unittest
from pathlib import Path
sys.path.insert(0, str(Path(__file__).resolve().parents[1] / "evidence"))
from armor_counterexample import Witness, armor_only, evidence


class ArmorEvidenceTests(unittest.TestCase):
    def test_common_observed_state_and_distinct_outcomes(self):
        cases = evidence()["cases"]
        self.assertEqual(len({x["before"]["armor_only_ehp"] for x in cases}), 1)
        self.assertEqual({x["before"]["armor"] for x in cases}, {100})
        self.assertEqual({round(x["after"]["armor"], 4) for x in cases}, {100, 118, 136})

    def test_same_mode_and_base_do_not_establish_override_absence(self):
        a = Witness("add", 80, 20)
        b = Witness("add", 80, 20, 100)
        self.assertEqual(a.result(0), b.result(0))
        self.assertNotEqual(a.result(36), b.result(36))

    def test_isolated_effect_is_monotonic(self):
        rows = [armor_only(a, 1350) for a in (0, 100, 118, 136)]
        for first, second in zip(rows, rows[1:]):
            self.assertLess(first["reduction"], second["reduction"])
            self.assertLess(first["armor_only_ehp"], second["armor_only_ehp"])
        self.assertEqual(rows[0]["armor_only_ehp"], 1350)


if __name__ == "__main__":
    unittest.main()
