"""The grid the heights are kept on: a node every twenty metres across the period map's sheet, counted from its
south-west corner, west to east and then south to north, and the nodes that lie near a point or inside an outline.
"""
from __future__ import annotations

import math
from typing import Iterator, NamedTuple

from .period_map import groundPlacement
from .plane import Point

SPACING_METRES = 20


class Grid(NamedTuple):
    west: float
    south: float
    columns: int
    rows: int

    @property
    def nodeCount(self) -> int:
        return self.columns * self.rows

    def columnOf(self, east: float) -> int:
        return round((east - self.west) / SPACING_METRES)

    def rowOf(self, north: float) -> int:
        return round((north - self.south) / SPACING_METRES)

    def placeOf(self, column: int, row: int) -> Point:
        return self.west + column * SPACING_METRES, self.south + row * SPACING_METRES

    def nodeAt(self, column: int, row: int) -> int | None:
        isOnTheSheet = 0 <= column < self.columns and 0 <= row < self.rows
        return row * self.columns + column if isOnTheSheet else None

    def nodesWithin(self, reachMetres: float, place: Point) -> Iterator[int]:
        east, north = place
        for row in range(self.rowOf(north - reachMetres), self.rowOf(north + reachMetres) + 1):
            for column in range(self.columnOf(east - reachMetres), self.columnOf(east + reachMetres) + 1):
                node = self.nodeAt(column, row)
                isInReach = node is not None and math.dist(place, self.placeOf(column, row)) <= reachMetres
                if isInReach:
                    yield node

    def nodesInside(self, outline: list[Point]) -> Iterator[int]:
        easts = [east for east, _ in outline]
        norths = [north for _, north in outline]
        for row in range(self.rowOf(min(norths)), self.rowOf(max(norths)) + 1):
            for column in range(self.columnOf(min(easts)), self.columnOf(max(easts)) + 1):
                node = self.nodeAt(column, row)
                place = self.placeOf(column, row)
                isWithinTheOutline = node is not None and isInside(outline, place)
                if isWithinTheOutline:
                    yield node


def crossesToTheEast(start: Point, end: Point, place: Point) -> bool:
    isBesideTheSide = (start[1] > place[1]) != (end[1] > place[1])
    if not isBesideTheSide:
        return False
    alongTheSide = (place[1] - start[1]) / (end[1] - start[1])
    return place[0] < start[0] + (end[0] - start[0]) * alongTheSide


def isInside(outline: list[Point], place: Point) -> bool:
    sides = zip(outline, outline[1:] + outline[:1])
    crossings = sum(1 for start, end in sides if crossesToTheEast(start, end, place))
    return crossings % 2 == 1


def firstNodeFrom(edgeMetres: float) -> float:
    return math.ceil(edgeMetres / SPACING_METRES) * SPACING_METRES


def nodesBetween(first: float, edgeMetres: float) -> int:
    return int((edgeMetres - first) // SPACING_METRES) + 1


def sheetGrid() -> Grid:
    sheet = groundPlacement()
    west = firstNodeFrom(sheet["west"])
    south = firstNodeFrom(sheet["south"])
    return Grid(west, south, nodesBetween(west, sheet["east"]), nodesBetween(south, sheet["north"]))
