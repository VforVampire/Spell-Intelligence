"""Pin the production timing wiring and exercise it with distinct synthetic stamps."""
from pathlib import Path
import re
import unittest


class SpellTimingWiring(unittest.TestCase):
    def test_offer_cost_partition(self):
        root = Path(__file__).resolve().parents[1]
        probe = (root / "src/SpellIntelligence.Probe/SpellProbe.cs").read_text()
        ordered = ("long split =", "upgrades?.Observe(", "long rawEnd =", "stored.Sample(",
                   "long statEnd =", "Presentation.Apply(", "long projected =",
                   "Offers?.UpdateProjection(", "long projectionEnd =", "armorTransitions.Observe(",
                   "long end =", "Record(new(roster.Snapshot, true")
        positions = [probe.index(marker) for marker in ordered]
        self.assertEqual(positions, sorted(positions))
        for names, sums, expected in [
            (("begin", "split", "ReadEnd", "rawEnd", "statEnd", "projected", "projectionEnd", "end"),
             (0, 10, 17, 23, 41, 52, 57, 61), (7, 6, 5, 4)),
            (("bytes", "splitBytes", "ReadEndBytes", "rawEndBytes", "statBytes", "projectedBytes",
              "projectionEndBytes", "endBytes"), (2, 8, 19, 37, 68, 87, 94, 104), (11, 18, 7, 10)),
        ]:
            begin, split, read, raw, stat, projected, finish, end = names
            expressions = re.findall(r"splitOffer \? ([^?:\n]+?) : null", probe)[:6]
            offset = int(read.endswith("Bytes"))
            measured = expressions[offset::2]
            self.assertEqual(measured, [f"upgrades!.{read} - {split}",
                                        f"{raw} - upgrades!.{read}", f"{finish} - {projected}"])
            upgrade = f"({raw} - {split}) + ({end} - {projected})"
            self.assertIn(f"upgrades is null ? 0 : {upgrade}", probe)
            for expr in (f"{stat} - {raw}", f"{projected} - {stat}", f"{end} - {begin}"):
                self.assertIn(expr, probe)
            stamps = dict(zip(names, sums))
            parts = [eval(expr.replace("upgrades!.", ""), {"__builtins__": {}}, stamps) for expr in measured]
            total = eval(upgrade, {"__builtins__": {}}, stamps)
            self.assertEqual((*parts, total - sum(parts)), expected)
            self.assertEqual(total + (stamps[split] - stamps[begin]) +
                             (stamps[stat] - stamps[raw]) + (stamps[projected] - stamps[stat]),
                             stamps[end] - stamps[begin])


if __name__ == "__main__":
    unittest.main()
