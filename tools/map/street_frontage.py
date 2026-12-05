"""The houses along the streets of the villages and towns. The one-inch sheet drops most small buildings and draws none
at all in Tamworth, Kettlebrook and Wilnecote, so the streets it does draw stand open. Every road through a village
outline is lined on both sides with rows of houses, fronting the road at its set back: a town's frontage built up
almost end to end with entries between, a village's broken by gardens, yards and paddocks. Where a side street or a court
leaves the road, the rows on that side stop at its mouth.
"""
from __future__ import annotations

import random
from typing import NamedTuple

from .lengthways import distancesAlong, pointAt
from .mouths import Mouth, clearOfTheMouths
from .plane import Point, difference, opposite, rightAngleClockwise, stepped, unit
from .rows import ROW_DEPTH_METRES, row

FRONT_FROM_THE_ROAD_MIDDLE_METRES = 10.0
HALF = 0.5
SIDES = (1.0, -1.0)


class Street(NamedTuple):
    name: str
    curve: list[Point]
    mouths: list[Mouth]


class Character(NamedTuple):
    shareBuilt: float
    shortestRowMetres: float
    longestRowMetres: float
    narrowestGapMetres: float
    widestGapMetres: float


TOWN = Character(0.9, 18.0, 34.0, 3.0, 7.0)
VILLAGE = Character(0.72, 9.0, 26.0, 4.0, 22.0)
CHARACTER_BY_PLACE = {"Fazeley": TOWN, "Tamworth": TOWN, "Kettlebrook and Glascote": TOWN, "Wilnecote": TOWN}


def characterOf(place: str) -> Character:
    return CHARACTER_BY_PLACE.get(place, VILLAGE)


def isInside(point: Point, outline: list[Point]) -> bool:
    east, north = point
    crossings = 0
    for start, end in zip(outline, outline[1:] + outline[:1]):
        isStraddling = (start[1] > north) != (end[1] > north)
        if not isStraddling:
            continue
        crossingEast = start[0] + (north - start[1]) * (end[0] - start[0]) / (end[1] - start[1])
        crossings += crossingEast > east
    return crossings % 2 == 1


def rowBeside(curve: list[Point], distances: list[float], start: float, length: float, side: float) -> list[Point]:
    first = pointAt(curve, distances, start)
    last = pointAt(curve, distances, start + length)
    along = unit(difference(last, first))
    backwards = rightAngleClockwise(along) if side > 0 else opposite(rightAngleClockwise(along))
    roadMiddle = stepped(first, difference(last, first), HALF)
    middle = stepped(roadMiddle, backwards, FRONT_FROM_THE_ROAD_MIDDLE_METRES + HALF * ROW_DEPTH_METRES)
    return row(middle, along, backwards, length)


def rowsAlongOneSide(street: Street, outline: list[Point], character: Character, side: float, chance: random.Random) -> list[list[Point]]:
    curve = street.curve
    distances = distancesAlong(curve)
    rows = []
    start = chance.uniform(0.0, character.widestGapMetres)
    while start + character.shortestRowMetres < distances[-1]:
        length = min(chance.uniform(character.shortestRowMetres, character.longestRowMetres), distances[-1] - start)
        isBuilt = chance.random() < character.shareBuilt
        spans = clearOfTheMouths(start, length, street.mouths, side) if isBuilt else []
        candidates = [rowBeside(curve, distances, first, kept, side) for first, kept in spans]
        rows += [candidate for candidate in candidates if all(isInside(corner, outline) for corner in candidate)]
        start += length + chance.uniform(character.narrowestGapMetres, character.widestGapMetres)
    return rows


def streetRows(villages: list[tuple[str, list[Point]]], streets: list[Street]) -> list[list[Point]]:
    rows = []
    for place, outline in villages:
        character = characterOf(place)
        for street in streets:
            for side in SIDES:
                chance = random.Random(f"{place}/{street.name}/{side}")
                rows += rowsAlongOneSide(street, outline, character, side, chance)
    return rows
