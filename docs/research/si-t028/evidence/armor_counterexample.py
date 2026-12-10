"""Illustrative Float32 witnesses. No inputs are read from the installed game."""
from dataclasses import dataclass
import json
from struct import pack, unpack


def f32(value):
    return unpack("<f", pack("<f", value))[0]


def armor_only(armor, hp):
    numerator = f32(1 + f32(f32(0.007) * armor))
    denominator = f32(1 + f32(f32(0.016) * armor))
    multiplier = f32(numerator / denominator)
    return {"armor": armor, "reduction": f32(1 - multiplier),
            "current_hp": hp, "armor_only_ehp": f32(hp / multiplier)}


@dataclass(frozen=True)
class Witness:
    mode: str
    base: float
    sum_modifier: float
    override: float | None = None

    def result(self, appended: float):
        if self.override is not None:
            return f32(self.override)
        total = f32(self.sum_modifier + appended)
        if self.mode == "add":
            return f32(self.base + total)
        if self.mode == "percent_add":
            return f32(self.base * f32(1 + f32(total / 100)))
        raise ValueError(self.mode)


def evidence():
    inputs = [Witness("add", 80, 20), Witness("add", 80, 20, 100),
              Witness("percent_add", 50, 100)]
    offer = 36.0
    hp = 1350.0
    return {"classification": "DERIVED illustrative counterexamples; branches are not claims about live Armor templates",
            "same_visible_offer": offer, "same_visible_hp": hp,
            "cases": [{"mode": x.mode, "base": x.base, "existing_modifier_sum": x.sum_modifier,
                       "override": x.override, "before": armor_only(x.result(0), hp),
                       "after": armor_only(x.result(offer), hp)} for x in inputs]}


if __name__ == "__main__":
    print(json.dumps(evidence(), indent=2))
