import hashlib
import json
from pathlib import Path
import tempfile
import unittest
import zipfile

from tools import spell_observation as obs


class SpellObservationTests(unittest.TestCase):
    def test_table_and_order(self):
        expected = (
            (2, 5, 8, 12, 17),
            (5, 4, 9, 14, 18),
            (8, 9, 7, 13, 19),
            (12, 14, 13, 11, 20),
            (17, 18, 19, 20, 16),
        )
        for a, row in zip(sorted(obs.CORE_IDS), expected):
            for b, value in zip(sorted(obs.CORE_IDS), row):
                self.assertEqual(obs.combine_pair(a, b), value)
        self.assertEqual(obs.describe_element(0)["cores"], [])
        self.assertEqual(obs.describe_element(2)["cores"], ["Fire", "Fire"])
        self.assertIsNone(obs.combine_pair(0, 1))
        self.assertEqual(obs.describe_element(99)["evidence"], "UNKNOWN")

    def work(self, count="1", **overrides):
        return {**dict.fromkeys(obs.OWNER_FIELDS, "1"), "tick": "10",
                "status": "Available", "sampled": "True", "count": count, **overrides}

    def roster(self, **overrides):
        return {"tick": "10", "index": "0", "type": "5", "infusion": "12", **overrides}

    def test_join_and_unavailable(self):
        summary = obs.summarize([self.work()], [self.roster()])
        self.assertEqual(summary["owned"][0]["owned_element"]["name"], "FireIce")
        summary = obs.summarize([self.work(count="2")], [self.roster()])
        self.assertFalse(summary["owned"])
        self.assertEqual(summary["incomplete_samples"], 1)
        with self.assertRaises(ValueError):
            obs.summarize([self.work(status="NoRun")], [self.roster()])

    def test_bad_identity_duplicate_and_visit_limit(self):
        for work, roster in [
            ([self.work(identity="")], [self.roster()]),
            ([self.work(count="9")], []),
            ([self.work(), self.work()], [self.roster()]),
            ([self.work(count="2")], [self.roster(), self.roster(index="1")]),
        ]:
            with self.assertRaises(ValueError):
                obs.summarize(work, roster)

    def test_duplicate_headers_are_rejected(self):
        data = (b"# ticks_per_second=1,utc_origin=unit,origin_tick=1,total=1,overwritten=0\n"
                b"record,tick,tick\nsample,1,2\n")
        with self.assertRaises(ValueError):
            obs.read_records(data)

    def test_archive_provenance_and_panel(self):
        digest = "a" * 64
        phase = {"build": 27031902, "native_ui_witnesses": [
            {"sha256": digest, "displayed_clock": "02:47", "private_path": "discard"}
        ]}
        witness = {"sha256": digest, "displayed_clock": "02:47", "level": 8, "spell": "Phantom Blades",
                   "damage": "693", "cast_speed_per_second": "0.66", "size": "1.17"}
        header = "# ticks_per_second=1,utc_origin=unit,origin_tick=1,total=1,overwritten=0\n"
        work = self.work(record="sample")
        members = {
            "session-work.csv": (header + ",".join(work) + "\n" + ",".join(work.values()) + "\n").encode(),
            "session-roster.csv": (header + "record,tick,index,type,infusion\nsample,10,0,5,1\n").encode(),
            "phase-observations.json": json.dumps(phase).encode(),
        }
        manifest = {"entries": [
            {"path": name, "size": len(data), "sha256": hashlib.sha256(data).hexdigest()}
            for name, data in members.items()
        ]}
        with tempfile.TemporaryDirectory() as d:
            path = Path(d) / "fixture.zip"

            def write_archive():
                with zipfile.ZipFile(path, "w") as z:
                    for name, data in members.items():
                        z.writestr(name, data)
                    z.writestr("manifest.json", json.dumps(manifest))

            write_archive()
            result = obs.analyze(path, witness)
            self.assertEqual(result["ownership"]["complete_samples"], 1)
            self.assertEqual(result["native_panel"]["damage"], "693")
            self.assertIn("No row-level", result["native_panel"]["meaning"])
            self.assertNotIn("private_path", result["native_panel"])
            with self.assertRaises(ValueError):
                obs.analyze(path, {**witness, "displayed_clock": "02:48"})
            members["phase-observations.json"] += b" "
            write_archive()
            with self.assertRaises(ValueError):
                obs.analyze(path, witness)


if __name__ == "__main__":
    unittest.main()
