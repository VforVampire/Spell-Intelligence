# SI-T023-R01 calculation appendix

Run the block with the existing Python 3.10+ interpreter from the repository root, beside the three retained runtime archives. It reads CSVs directly from the verified ZIP bytes, checks both manifest and preservation hashes, and prints JSON. It does not access game logs, extract archives or write files. Timing fields in the JSON are milliseconds unless marked otherwise. Provider cohorts and time alignment are described in [SI-TR-023-R01](../reports/SI-TR-023-R01.md).

```python
import bisect
import collections
import csv
import datetime
import hashlib
import io
import json
import math
import pathlib
import statistics
import zipfile

ARCHIVES = {
    "021": "3b0ba6d7cb484d101d8ff292ec434a34c8ea24213b40e71d2bfc0aea9baf86d1",
    "022": "020e7498737b23956788fcde4378cb13a134f47d4ed38e4157eaa8e5c162f693",
    "023": "757f3dc365554d544f7dba9c19f2940cd5672a8c00f2381d8e4851ed88fed967",
}


def sha(data):
    return hashlib.sha256(data).hexdigest()


def distribution(values):
    values = sorted(values)
    if not values:
        return None
    rank = math.ceil(len(values) * 0.95)
    return dict(n=len(values), rank=rank, median=statistics.median(values),
                p95=values[rank - 1], maximum=values[-1])


def describe_time(values):
    result = distribution(values)
    if result:
        result["above_025"] = sum(x > 0.25 for x in values)
    return result


def open_evidence(session, expected):
    archive = pathlib.Path(f"SpellIntelligence_SI-T{session}_RUNTIME_REVIEW.zip")
    raw = archive.read_bytes()
    assert sha(raw) == expected, session
    with zipfile.ZipFile(io.BytesIO(raw)) as z:
        assert z.testzip() is None
        manifest = json.loads(z.read("manifest.json"))
        for item in manifest["entries"]:
            data = z.read(item["path"])
            assert len(data) == item["size"] and sha(data) == item["sha256"]
        saved = json.loads(z.read("preservation.json"))
        names = {pathlib.PurePosixPath(n).name: n for n in z.namelist() if n.endswith(".csv")}
        assert set(names) == {item["name"] for item in saved["csv"]} and len(names) == 8
        evidence = {}
        for item in saved["csv"]:
            data = z.read(names[item["name"]])
            assert len(data) == item["size"] and sha(data) == item["sha256"]
            evidence[item["name"]] = data.decode("utf-8-sig").splitlines()
    return evidence


def get_csv(evidence, match):
    lines, = [v for name, v in evidence.items() if match in name]
    comments = [x.removeprefix("# ") for x in lines if x.startswith("#")]
    metadata = dict(kv.split("=", 1) for x in comments for kv in x.split(",") if "=" in kv)
    return list(csv.DictReader(x for x in lines if not x.startswith("#"))), metadata


def samples(rows):
    return [x for x in rows if x["record"] == "sample"]


def nearest_index(sorted_times, target):
    i = bisect.bisect_left(sorted_times, target)
    return min((j for j in (i - 1, i) if 0 <= j < len(sorted_times)),
               key=lambda j: abs(sorted_times[j] - target))


def examine(session, expected):
    evidence = open_evidence(session, expected)
    work, wm = get_csv(evidence, "-work.csv")
    roster, rm = get_csv(evidence, "-roster.csv")
    stored, sm = get_csv(evidence, "-stored.csv")
    clock, cm = get_csv(evidence, "si-t006-clock")
    paint, pm = get_csv(evidence, "si-t006-paint")
    defense, dm = get_csv(evidence, "si-t011-defense")
    catalog, em = get_csv(evidence, "-samples.csv")
    history, _ = get_csv(evidence, "-history.csv")
    frequency = int(wm["ticks_per_second"])
    assert frequency == int(dm["ticks_per_second"]) == int(em["ticks_per_second"])
    tick_ms = 1000 / frequency
    origin = int(wm["origin_tick"])
    tick_time = lambda x: (int(x["tick"]) - origin) * tick_ms
    utc = lambda v: datetime.datetime.fromisoformat(v)
    offset = (utc(cm["start_utc"]) - utc(wm["utc_origin"])).total_seconds() * 1000
    assert cm["start_utc"] == pm["start_utc"]
    hud_time = lambda x: offset + float(x["elapsed_ms"])
    status = lambda collection, key: dict(collections.Counter(x[key] for x in collection))
    active = [x for x in samples(work) if x["sampled"] == "True" and x["scene"]]
    ordinary_stored = samples(stored)
    real_scalar_ticks = {x["tick"] for x in ordinary_stored if x["availability"] == "Available"}
    first_valid = next(x for x in active if x["status"] == "Available")
    steady = active[1:]
    steady_valid = [x for x in steady if x["status"] == "Available"]
    steady_after_first_valid = [x for x in steady if x["tick"] != first_valid["tick"]]
    success = [x for x in steady_valid if x["tick"] in real_scalar_ticks and x["stage_b"] == "Available"]
    assert {x["tick"] for x in success} == real_scalar_ticks.intersection(x["tick"] for x in steady)
    unavailable = [x for x in steady if x["status"] != "Available"]
    eligible_only = [x for x in steady_valid if x["stage_b"] == "NoRepresentative"]
    shared = [x for x in steady_valid if x["shared_owner"] == "True"]
    standalone = [x for x in steady_valid if x["shared_owner"] == "False"]
    assert all(int(x["total_ticks"]) + int(x["shared_owner_ticks"]) == int(x["charged_total_ticks"])
               and int(x["total_bytes"]) + int(x["shared_owner_bytes"]) == int(x["charged_total_bytes"]) for x in work)
    timer = lambda rows, key: describe_time([int(x[key]) * tick_ms for x in rows])
    allocation = lambda rows, key: distribution([int(x[key]) for x in rows])
    groups = ("stage_a", "stage_b", "shared_owner", "total", "charged_total")

    def cohort(rows):
        return {"timing_ms": {g: timer(rows, g + "_ticks") for g in groups},
                "managed_bytes": {g: allocation(rows, g + "_bytes") for g in groups}}

    clock_active = [x for x in clock if x["status"] == "Available"]
    catalog_active = [x for x in catalog if x["scene"]]
    defense_valid = [x for x in samples(defense) if x["armor_status"] == "Valid" and x["dodge_status"] == "Valid"]
    paint_steady = paint[1:]
    providers = {
        "clock": describe_time([float(x["sampling_ms"]) for x in clock_active[1:]]),
        "clock_presentation": describe_time([float(x["presentation_ms"]) for x in clock_active[1:]]),
        "sections": describe_time([float(x["sections_ms"]) for x in clock_active[1:]]),
        "catalog": timer(catalog_active[1:], "functional_ticks"),
        "defense": timer(defense_valid[1:], "total_ticks"),
        "paint": describe_time([float(x["render_ms"]) for x in paint_steady]),
    }

    # Match timestamps only within the same process. Clock/paint use a separately captured UTC origin.
    clock_times = [hud_time(x) for x in clock_active]
    paint_times = [hud_time(x) for x in paint_steady]
    cat_by_tick = {x["tick"]: x for x in catalog_active}
    defense_by_tick = {x["tick"]: x for x in samples(defense)}
    joined = {"spell_over_budget": [], "spell_within_budget": []}
    clock_errors = []
    for spell in steady:
        timestamp = tick_time(spell)
        idx = nearest_index(clock_times, timestamp)
        error = abs(clock_times[idx] - timestamp)
        clock_errors.append(error)
        clock_match = clock_active[idx] if error <= 2 else None
        e = cat_by_tick.get(spell["tick"])
        d = defense_by_tick.get(spell["tick"])
        i = bisect.bisect_left(paint_times, timestamp)
        next_paint = paint_steady[i] if i < len(paint_times) and paint_times[i] - timestamp <= 35 else None
        prev_paint = paint_steady[i - 1] if i > 0 and timestamp - paint_times[i - 1] <= 35 else None
        elapsed = int(spell["charged_total_ticks"]) * tick_ms
        joined["spell_over_budget" if elapsed > .25 else "spell_within_budget"].append(dict(
            clock=float(clock_match["sampling_ms"]) if clock_match else None,
            catalog=int(e["functional_ticks"]) * tick_ms if e else None,
            defense=int(d["total_ticks"]) * tick_ms if d else None,
            defense_direct=int(d["direct_ticks"]) * tick_ms if d else None,
            paint_next=float(next_paint["render_ms"]) if next_paint else None,
            paint_prior=float(prev_paint["render_ms"]) if prev_paint else None))
    overlap = {g: {k: describe_time([r[k] for r in rows if r[k] is not None])
                   for k in ("clock", "catalog", "defense", "defense_direct", "paint_next", "paint_prior")}
               for g, rows in joined.items()}

    # Paint near successful Stage B within the active sampled interval. This is a proximity bin, not frame identity.
    successful_times = [tick_time(x) for x in success]
    lo, hi = tick_time(active[0]), tick_time(active[-1])
    near, other = [], []
    for timestamp, row in zip(paint_times, paint_steady):
        if lo <= timestamp <= hi:
            i = bisect.bisect_right(successful_times, timestamp)
            target = near if i and timestamp - successful_times[i - 1] <= 35 else other
            target.append(float(row["render_ms"]))
    spell_times = [tick_time(x) for x in active]
    clock_on_spell, clock_elsewhere = [], []
    for row in clock_active[1:]:
        timestamp = hud_time(row)
        i = nearest_index(spell_times, timestamp)
        (clock_on_spell if abs(spell_times[i] - timestamp) <= 2 else clock_elsewhere).append(float(row["sampling_ms"]))

    # Secondary fixed-progress trim. It retains paused samples in the selected game-time band.
    restricted_clock = [row for row in clock_active[1:] if 1 <= float(row["seconds"]) <= 45]
    progress_spells = []
    for row in steady:
        timestamp = tick_time(row)
        i = nearest_index(clock_times, timestamp)
        if abs(clock_times[i] - timestamp) <= 2 and 1 <= float(clock_active[i]["seconds"]) <= 45:
            progress_spells.append(row)
    progress_paint = [float(row["render_ms"]) for t, row in zip(paint_times, paint_steady)
                      if hud_time(restricted_clock[0]) <= t <= hud_time(restricted_clock[-1])]
    active_intervals_ms = [(int(b["tick"]) - int(a["tick"])) * tick_ms for a, b in zip(active, active[1:])]
    window = lambda x: {g: {"ms": int(x[g + "_ticks"]) * tick_ms, "bytes": int(x[g + "_bytes"])} for g in groups}
    return dict(
        records={k: len(v) for k, v in (("work", work), ("roster", roster), ("stored", stored),
                 ("clock", clock), ("catalog", catalog), ("catalog_history", history), ("defense", defense), ("paint", paint))},
        active_status=status(active, "status"), stage_b_status=status(active, "stage_b"),
        roster_profiles=sorted({(x["label"], int(x["level"]), int(x["infusion"])) for x in samples(roster)}),
        stored_rows=len(ordinary_stored), usable_scalar_rows=sum(x["availability"] == "Available" for x in ordinary_stored),
        matched_expected_store_rows=len(real_scalar_ticks),
        workload=dict(catalog=[(x["archetype"], int(x["eligible_observations"])) for x in history],
                      clock_last_seconds=max(float(x["seconds"]) for x in clock_active),
                      active_wall_seconds=(hi - lo) / 1000, cadence_hz=1000 / statistics.mean(active_intervals_ms),
                      cadence_ms=distribution(active_intervals_ms), spell_skipped=max(int(x["skipped"]) for x in work),
                      coverage={name: int(m["overwritten"]) for name, m in
                                (("work", wm), ("roster", rm), ("stored", sm), ("clock", cm),
                                 ("paint", pm), ("defense", dm), ("catalog", em))}),
        publication=dict(spell_ticks=wm.get("publication_ticks"), spell_bytes=wm.get("publication_bytes"),
                         catalog_ticks=em.get("publication_ticks"), catalog_bytes=em.get("publication_bytes"),
                         ordinary_work_rows=len(samples(work))),
        first_active=window(active[0]), first_valid=window(first_valid),
        first_paint=dict(ms=float(paint[0]["render_ms"]), bytes=int(paint[0]["allocated_bytes"])),
        cohorts={k: cohort(v) for k, v in
                 (("steady", steady), ("valid", steady_valid), ("success", success), ("unavailable", unavailable),
                  ("eligible_only", eligible_only), ("shared_valid", shared), ("standalone_valid", standalone),
                  ("without_first_valid", steady_after_first_valid))},
        providers=providers, provider_allocations={
            "paint": distribution([int(x["allocated_bytes"]) for x in paint_steady]),
            "clock": distribution([int(x["allocated_bytes"]) for x in clock_active[1:]]),
            "catalog": allocation(catalog_active[1:], "functional_bytes"),
            "defense_measured_direct_plus_stat": distribution([int(x["direct_bytes"]) + int(x["stat_bytes"])
                                                                for x in defense_valid[1:]])},
        progress_sensitivity=dict(spell=timer(progress_spells, "charged_total_ticks"),
                                  paint=describe_time(progress_paint),
                                  clock=describe_time([float(x["sampling_ms"]) for x in restricted_clock])),
        joins=dict(clock_sampling_on_spell_update=describe_time(clock_on_spell),
                   clock_sampling_other_update=describe_time(clock_elsewhere), clock_within_2ms=sum(e <= 2 for e in clock_errors), clock_max_error_ms=max(clock_errors),
                   exact_catalog=sum(x["tick"] in cat_by_tick for x in steady),
                   exact_defense=sum(x["tick"] in defense_by_tick for x in steady),
                   co_due=sum(x["shared_owner"] == "True" for x in steady), overlap=overlap,
                   paint_within_35ms_after_success=describe_time(near),
                   paint_elsewhere_in_active_interval=describe_time(other)))


print(json.dumps({session: examine(session, expected) for session, expected in ARCHIVES.items()}, indent=2))
```
