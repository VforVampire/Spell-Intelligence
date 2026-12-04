"""Classify retained owned infusion evidence and optionally record a native panel witness."""
import argparse
from collections import Counter, defaultdict
import csv
import hashlib
import io
import json
from pathlib import Path
import re
import zipfile


# Native ElementCombiner initializer, Steam build 27031902. Core IDs are
# preserved in each pair. A double is distinct from two effects being applied.
ELEMENTS = (
    ("None", ()), ("Fire", (1,)), ("FireDouble", (1, 1)),
    ("Lightning", (3,)), ("LightningDouble", (3, 3)), ("FireLightning", (1, 3)),
    ("Acid", (6,)), ("AcidDouble", (6, 6)), ("AcidFire", (6, 1)), ("AcidLightning", (6, 3)),
    ("Ice", (10,)), ("IceDouble", (10, 10)), ("FireIce", (10, 1)), ("AcidIce", (10, 6)),
    ("IceLightning", (10, 3)), ("Dark", (15,)), ("DarkDouble", (15, 15)), ("DarkFire", (15, 1)),
    ("DarkLightning", (15, 3)), ("AcidDark", (15, 6)), ("DarkIce", (15, 10)),
)
CORE_IDS = frozenset((1, 3, 6, 10, 15))
PAIR_IDS = {tuple(sorted(pair)): i for i, (_, pair) in enumerate(ELEMENTS) if len(pair) == 2}
OWNER_FIELDS = (
    "run", "scene", "run_instance", "identity", "actor", "health", "owner",
    "identity_net", "actor_net", "health_net", "stats", "stats_net", "revision",
)
MAX_BYTES = 8 * 1024 * 1024
MAX_ROWS = 32768
BUILD = 27031902


def describe_element(element):
    if type(element) is not int or not 0 <= element < len(ELEMENTS):
        return {"id": element, "name": None, "cores": None, "evidence": "UNKNOWN"}
    name, cores = ELEMENTS[element]
    return {"id": element, "name": name, "cores": [ELEMENTS[i][0] for i in cores], "evidence": "VERIFIED"}


def combine_pair(first, second):
    """Translate two core IDs using the pinned table. Excludes inventory rules."""
    if type(first) is not int or type(second) is not int or first not in CORE_IDS or second not in CORE_IDS:
        return None
    return PAIR_IDS[tuple(sorted((first, second)))]


def read_bounded(file, limit):
    content = file.read(limit + 1)
    if len(content) > limit:
        raise ValueError("input exceeds the evidence size limit")
    return content


def unique_entry(names, ending):
    matches = [name for name in names if name.endswith(ending)]
    if len(matches) != 1:
        raise ValueError(f"expected exactly one {ending} member")
    return matches[0]


def read_records(data):
    stream = io.StringIO(data.decode("utf-8-sig"), newline="")
    first = stream.readline()
    match = re.fullmatch(
        r"# ticks_per_second=([0-9]+),utc_origin=([^,]+),origin_tick=([0-9]+),total=[0-9]+,overwritten=([0-9]+)\s*",
        first,
    )
    if match is None or int(match[1]) == 0:
        raise ValueError("missing diagnostic timebase")
    rows = csv.DictReader(line for line in stream if not line.startswith("#"))
    fields = rows.fieldnames
    if not fields or len(fields) != len(set(fields)) or not {"record", "tick"}.issubset(fields):
        raise ValueError("ambiguous diagnostics header")
    samples = []
    for i, row in enumerate(rows):
        if i >= MAX_ROWS or None in row or None in row.values():
            raise ValueError("invalid or oversized diagnostics")
        if row["record"] == "sample":
            samples.append(row)
    return match.groups()[:3], int(match[4]), samples


def summarize(work_rows, roster_rows):
    by_tick = {}
    visits = defaultdict(list)
    for row in work_rows:
        tick = int(row["tick"])
        if tick < 0 or tick in by_tick:
            raise ValueError("duplicate or invalid work tick")
        by_tick[tick] = row
    for row in roster_rows:
        visits[int(row["tick"])].append(row)

    combined = Counter()
    boundaries = set()
    incomplete = 0
    for tick, row in sorted(by_tick.items()):
        if row["status"] != "Available" or row["sampled"] != "True":
            if tick in visits:
                raise ValueError("roster payload contradicts the recorded work state")
            continue
        identity = tuple(row[field] for field in OWNER_FIELDS)
        count = int(row["count"])
        if not all(identity) or not 1 <= count <= 8:
            raise ValueError("available row lacks exact owner or bounded roster count")
        slots = visits.pop(tick, [])
        if len(slots) < count:
            incomplete += 1
            continue
        slots = sorted(slots, key=lambda item: int(item["index"]))
        types = [int(item["type"]) for item in slots]
        if [int(item["index"]) for item in slots] != list(range(count)) or len(set(types)) != count:
            raise ValueError("inconsistent or duplicate roster index/type")
        if any(not 0 <= value <= 26 for value in types):
            raise ValueError("invalid spell identifier")
        boundaries.add(identity)
        for spell, slot in zip(types, slots):
            combined[(spell, int(slot["infusion"]))] += 1
    # Partial retention can leave orphaned samples. They carry no matched ownership.
    return {
        "evidence": "OBSERVED",
        "meaning": "Retained slot samples of an owned infusion. Counts are neither casts nor unique spells.",
        "complete_samples": sum(row["status"] == "Available" and row["sampled"] == "True" for row in work_rows)
        - incomplete,
        "incomplete_samples": incomplete,
        "unmatched_roster_ticks": len(visits),
        "observed_owner_revision_contexts": len(boundaries),
        "owned": [
            {"spell_type": spell, "owned_element": describe_element(element), "slot_samples": count}
            for (spell, element), count in sorted(combined.items())
        ],
    }


def panel_result(witness, phase):
    fields = {"sha256", "displayed_clock", "level", "spell", "damage", "cast_speed_per_second", "size"}
    if set(witness) != fields:
        raise ValueError("panel witness must contain exactly the documented fields")
    if not re.fullmatch("[a-f0-9]{64}", witness["sha256"]):
        raise ValueError("invalid panel witness hash")
    entries = phase.get("native_ui_witnesses", [])
    matched = [
        item for item in entries if item.get("sha256") == witness["sha256"]
        and item.get("displayed_clock") == witness["displayed_clock"]
    ]
    if len(matched) != 1:
        raise ValueError("panel reference is absent or ambiguous in the archived phase record")
    if not re.fullmatch(r"[0-9]{2,4}:[0-5][0-9]", witness["displayed_clock"]):
        raise ValueError("invalid displayed clock")
    if not re.fullmatch(r"[A-Za-z][A-Za-z0-9 '\-]{0,59}", witness["spell"]):
        raise ValueError("invalid public spell label")
    if type(witness["level"]) is not int or not 1 <= witness["level"] <= 999:
        raise ValueError("invalid panel level")
    for field in ("damage", "cast_speed_per_second", "size"):
        if not isinstance(witness[field], str) or not re.fullmatch(r"[0-9]{1,9}(?:\.[0-9]{1,4})?", witness[field]):
            raise ValueError(f"invalid displayed number for {field}")
    return {
        **witness, "evidence": "OBSERVED", "source": "reviewer transcription of the native panel",
        "meaning": "Displayed values at the observed panel. No row-level roster join or effective gameplay claim.",
    }


def analyze(path, witness=None):
    with path.open("rb") as input_file:
        archive_bytes = read_bounded(input_file, 32 * 1024 * 1024)
    with zipfile.ZipFile(io.BytesIO(archive_bytes)) as z:
        names = z.namelist()
        if len(names) > 256 or len({name.casefold() for name in names}) != len(names):
            raise ValueError("oversized or ambiguous archive")

        def member(name):
            if z.getinfo(name).file_size > MAX_BYTES:
                raise ValueError("oversized archive member")
            with z.open(name) as file:
                return read_bounded(file, MAX_BYTES)

        manifest = json.loads(member("manifest.json"))
        inventory = {entry["path"]: entry for entry in manifest["entries"]}
        if len(inventory) != len(manifest["entries"]):
            raise ValueError("duplicate manifest paths")

        def verified(name):
            data = member(name)
            entry = inventory[name]
            if entry["size"] != len(data) or entry["sha256"] != hashlib.sha256(data).hexdigest():
                raise ValueError(f"manifest mismatch for {name}")
            return data

        work_name = unique_entry(names, "-work.csv")
        roster_name = unique_entry(names, "-roster.csv")
        if work_name.removesuffix("-work.csv") != roster_name.removesuffix("-roster.csv"):
            raise ValueError("work and roster session names differ")
        work_clock, work_lost, work = read_records(verified(work_name))
        roster_clock, roster_lost, roster = read_records(verified(roster_name))
        if work_clock != roster_clock:
            raise ValueError("different roster and work timebases")
        phase = json.loads(verified("phase-observations.json"))
        if phase.get("build") not in (BUILD, str(BUILD)):
            raise ValueError("unverified game build")
        report = {
            "steam_build": BUILD, "archive_sha256": hashlib.sha256(archive_bytes).hexdigest(),
            "roster_overwritten": roster_lost, "work_overwritten": work_lost,
            "ownership": summarize(work, roster),
        }
        if witness is not None:
            report["native_panel"] = panel_result(witness, phase)
        return report


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("archive", type=Path, nargs="?")
    parser.add_argument("--panel", type=Path, help="optional reviewer transcription JSON")
    parser.add_argument("--pair", nargs=2, type=int, metavar=("CORE_ID", "CORE_ID"),
                        help="describe one pair of base elements for the pinned build")
    args = parser.parse_args()
    if args.pair:
        if args.archive or args.panel:
            parser.error("--pair is independent of archive input")
        result = combine_pair(*args.pair)
        if result is None:
            parser.error("--pair requires two core element IDs")
        print(json.dumps({"steam_build": BUILD, "composition": describe_element(result)}, indent=2))
        return
    if not args.archive:
        parser.error("provide an archive or --pair")
    try:
        witness = None
        if args.panel:
            with args.panel.open("rb") as file:
                witness = json.loads(read_bounded(file, 4096))
        report = analyze(args.archive, witness)
    except (ValueError, TypeError, KeyError, OSError, zipfile.BadZipFile) as error:
        parser.exit(1, f"Evidence unavailable ({type(error).__name__})\n")
    print(json.dumps(report, indent=2))


if __name__ == "__main__":
    main()
