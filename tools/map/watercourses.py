"""The waters that join another: a brook, a river or a mill stream is traced mouth first, so its line runs upstream
from where it meets the water it joins, and a mill stream ends where it leaves the river again. The sheet draws a
brook as one thin line, so its traced ends stand a few metres off the river; each is settled here onto the middle of
the water it names, before the line is smoothed, so that no brook stops short of the river on the ground.
"""
from __future__ import annotations

import math

from .curves import smoothThrough
from .set_backs import footOnSegment
from .standing_rows import metresOf

NAME = "name"
JOINS = "joins"
LEAVES = "leaves"
MOUTH = 0
OFFTAKE = -1

Point = tuple[float, float]


def nearestOn(curve: list[Point], place: Point) -> Point:
    feet = [footOnSegment(place, start, end) for start, end in zip(curve, curve[1:])]
    return min(feet, key=lambda foot: math.dist(foot, place))


def settledPoints(feature: dict, joinedCurves: dict[str, list[Point]]) -> list[Point]:
    points = metresOf(feature["pixels"])
    if JOINS in feature:
        points[MOUTH] = nearestOn(joinedCurves[feature[JOINS]], points[MOUTH])
    if LEAVES in feature:
        points[OFFTAKE] = nearestOn(joinedCurves[feature[LEAVES]], points[OFFTAKE])
    return points


def settledCurves(features: list[dict], spacingMetres: float) -> list[list[Point]]:
    joinedNames = {feature[end] for feature in features for end in (JOINS, LEAVES) if end in feature}
    joined = [feature for feature in features if feature.get(NAME) in joinedNames]
    joinedCurves = {feature[NAME]: smoothThrough(metresOf(feature["pixels"]), spacingMetres) for feature in joined}
    return [smoothThrough(settledPoints(feature, joinedCurves), spacingMetres) for feature in features]
