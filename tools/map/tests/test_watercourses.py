"""The waters on the ground: every brook, river and mill stream that names the water it joins meets it within a few
metres, each has its width, and none runs along inside the pound's own band.
"""
from __future__ import annotations

import json
import math
import unittest
from pathlib import Path

from tools.map.set_backs import footOnSegment

REPOSITORY_ROOT = Path(__file__).resolve().parents[3]
MAP_FOLDER = REPOSITORY_ROOT / "Assets" / "StreamingAssets" / "map"
TRACED_RIVERS = REPOSITORY_ROOT / "docs" / "map" / "traced" / "river.json"
MEETS_WITHIN_METRES = 2.0
POUND_BAND_HALF_WIDTH_METRES = 14.5
LONGEST_RUN_UNDER_THE_POUND_METRES = 60.0
SPACING_METRES = 10.0

Point = tuple[float, float]


def linesOf(layer: str) -> list[dict]:
    return json.loads((MAP_FOLDER / f"{layer}.json").read_text(encoding="utf-8"))["lines"]


def placesOf(line: dict) -> list[Point]:
    points = line["points"]
    return list(zip(points[0::2], points[1::2]))


def distanceTo(curve: list[Point], place: Point) -> float:
    return min(math.dist(footOnSegment(place, start, end), place) for start, end in zip(curve, curve[1:]))


class WatercoursesTest(unittest.TestCase):
    def setUp(self) -> None:
        self.traced = json.loads(TRACED_RIVERS.read_text(encoding="utf-8"))["lines"]
        self.laid = [placesOf(line) for line in linesOf("river")]
        self.byName = {feature["name"]: places for feature, places in zip(self.traced, self.laid)}

    def test_every_mouth_meets_its_river(self) -> None:
        for feature in (feature for feature in self.traced if "joins" in feature):
            mouth = self.byName[feature["name"]][0]
            self.assertLess(distanceTo(self.byName[feature["joins"]], mouth), MEETS_WITHIN_METRES, feature["name"])

    def test_every_mill_stream_leaves_its_river(self) -> None:
        for feature in (feature for feature in self.traced if "leaves" in feature):
            offtake = self.byName[feature["name"]][-1]
            self.assertLess(distanceTo(self.byName[feature["leaves"]], offtake), MEETS_WITHIN_METRES, feature["name"])

    def test_every_water_has_its_width(self) -> None:
        for line in linesOf("river"):
            self.assertGreater(line["width"], 0)

    def test_no_brook_runs_along_the_pound(self) -> None:
        pound = placesOf(linesOf("pound")[0])
        for feature in (feature for feature in self.traced if "joins" in feature):
            under = [place for place in self.byName[feature["name"]] if distanceTo(pound, place) < POUND_BAND_HALF_WIDTH_METRES]
            self.assertLess(len(under) * SPACING_METRES, LONGEST_RUN_UNDER_THE_POUND_METRES, feature["name"])
