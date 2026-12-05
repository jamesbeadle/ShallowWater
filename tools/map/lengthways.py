"""Distances along a traced line: how far each of its points is from its start, the place a given distance along it, and
the nearest place on it to somewhere beside it.
"""
from __future__ import annotations

import math
from typing import NamedTuple

from .plane import Point, difference, size, stepped, unit
from .set_backs import footOnSegment


class Foot(NamedTuple):
    place: Point
    alongMetres: float
    awayMetres: float
    direction: Point


def distancesAlong(curve: list[Point]) -> list[float]:
    distances = [0.0]
    for start, end in zip(curve, curve[1:]):
        distances.append(distances[-1] + size(difference(end, start)))
    return distances


def pointAt(curve: list[Point], distances: list[float], wanted: float) -> Point:
    for index in range(1, len(curve)):
        isWithinThisStep = distances[index] >= wanted
        if not isWithinThisStep:
            continue
        stepLength = distances[index] - distances[index - 1]
        fraction = (wanted - distances[index - 1]) / stepLength if stepLength else 0.0
        return stepped(curve[index - 1], difference(curve[index], curve[index - 1]), fraction)
    return curve[-1]


def footOnStep(place: Point, start: Point, end: Point, startMetres: float) -> Foot:
    foot = footOnSegment(place, start, end)
    return Foot(foot, startMetres + math.dist(start, foot), math.dist(place, foot), unit(difference(end, start)))


def nearestFootAlong(place: Point, curve: list[Point]) -> Foot:
    distances = distancesAlong(curve)
    steps = [step for step in zip(curve, curve[1:], distances) if step[0] != step[1]]
    feet = [footOnStep(place, start, end, startMetres) for start, end, startMetres in steps]
    return min(feet, key=lambda foot: foot.awayMetres)
