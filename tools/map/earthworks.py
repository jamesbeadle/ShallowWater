"""The long section of a railway: how high its rails run above the natural ground beside them, read off the surveyed
heights at each traced point, so that an embankment is a positive figure and a cutting a negative one. A traced line
that carries no levels runs on the ground. The levels are carried onto the smoothed curve here, a viaduct's two ends are
turned into metres, and the rows of houses stand back from the foot of the bank or the lip of the cutting.
"""
from __future__ import annotations

import math

from .ground import toDecimetres
from .set_backs import Obstacle, footOnSegment, obstacle
from .standing_rows import metresOf

LEVELS = "levels"
VIADUCTS = "viaducts"
ENDS = "ends"
NAME = "name"
ON_THE_GROUND = 0.0
BATTER_RUN_FOR_EACH_METRE_OF_RISE = 1.5
POINTS_PER_OBSTACLE = 12
SHARED_POINT = 1

Point = tuple[float, float]


def levelBeside(place: Point, traced: list[Point], levels: list[float]) -> float:
    segments = list(zip(traced, traced[1:]))
    feet = [footOnSegment(place, start, end) for start, end in segments]
    nearest = min(range(len(feet)), key=lambda segment: math.dist(feet[segment], place))
    start, end = segments[nearest]
    share = math.dist(start, feet[nearest]) / math.dist(start, end)
    return levels[nearest] + (levels[nearest + 1] - levels[nearest]) * share


def levelsAlong(feature: dict, curve: list[Point]) -> list[float]:
    if LEVELS not in feature:
        return [ON_THE_GROUND for _ in curve]
    traced = metresOf(feature["pixels"])
    return [toDecimetres(levelBeside(place, traced, feature[LEVELS])) for place in curve]


def earthworkReach(levels: list[float]) -> float:
    return max(abs(level) for level in levels) * BATTER_RUN_FOR_EACH_METRE_OF_RISE


def standingClearOf(feature: dict, curve: list[Point], setBackMetres: float) -> list[Obstacle]:
    levels = levelsAlong(feature, curve)
    starts = range(0, len(curve) - 1, POINTS_PER_OBSTACLE - SHARED_POINT)
    spans = [slice(start, start + POINTS_PER_OBSTACLE) for start in starts]
    return [obstacle(curve[span], setBackMetres + earthworkReach(levels[span])) for span in spans]


def viaductRecord(viaduct: dict) -> dict:
    ends = [coordinate for end in metresOf(viaduct["pixels"]) for coordinate in end]
    return {NAME: viaduct[NAME], ENDS: ends}


def earthworkFields(feature: dict, curve: list[Point]) -> dict:
    if LEVELS not in feature:
        return {}
    viaducts = [viaductRecord(viaduct) for viaduct in feature.get(VIADUCTS, [])]
    return {LEVELS: levelsAlong(feature, curve), VIADUCTS: viaducts}
