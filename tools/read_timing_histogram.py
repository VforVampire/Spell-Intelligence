"""Recalculate conservative nearest-rank p95 from SI-T027 timing histogram exports."""
import argparse
import csv
import json
from pathlib import Path


def summarize(path):
    fields = {}
    rows = []
    params = {}
    with path.open(encoding="utf-8-sig", newline="") as stream:
        for line in stream:
            if line.startswith("# "):
                values = dict(piece.split("=", 1) for piece in line[2:].strip().split(","))
                if "cohort" in values:
                    name = values.pop("cohort")
                    if name in fields:
                        raise ValueError(f"duplicate cohort: {name}")
                    fields[name] = {key: int(value) for key, value in values.items()}
                else:
                    params.update({key: int(value) for key, value in values.items()})
            else:
                rows.append(line)
    overflow = params["overflow_bin"]
    buckets = {name: {} for name in fields}
    for row in csv.DictReader(rows):
        bins = buckets[row["cohort"]]
        index, count = int(row["upper_microseconds"]), int(row["count"])
        if index in bins or not 0 <= index <= overflow or count <= 0:
            raise ValueError("invalid bucket")
        bins[index] = count
    result = {}
    for name, values in fields.items():
        count = values["steady_total"]
        bins = buckets[name]
        if sum(bins.values()) != count or sum(n for i, n in bins.items() if i > 250) != values["over_250_us"]:
            raise ValueError(f"count mismatch: {name}")
        rank = (95 * count + 99) // 100
        cumulative = 0
        chosen = None
        for index, n in sorted(bins.items()):
            cumulative += n
            if cumulative >= rank:
                chosen = index
                break
        result[name] = {
            **values,
            "first_ms": values["first_duration_ticks"] * 1000 / params["ticks_per_second"],
            "rank": rank,
            "p95_lower_us": min(1000, max(0, chosen - 1)) if chosen is not None else None,
            "p95_upper_us": chosen if chosen != overflow else None,
            "steady_gate_250_us": None if chosen is None else chosen <= 250,
            "optimization_target_200_us": None if chosen is None else chosen <= 200,
        }
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("histogram_csv", type=Path)
    print(json.dumps(summarize(parser.parse_args().histogram_csv), indent=2))
