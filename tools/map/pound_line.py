"""The canal's traced line as distances along it, and where a traced road crosses it."""
from __future__ import annotations

import math

from .plane import Point

PARALLEL = 1e-12


class Line:
    def __init__(self, points: list[Point]):
        self.points = points
        self.distances = [0.0]
        for start, end in zip(points, points[1:]):
            self.distances.append(self.distances[-1] + math.dist(start, end))

    def segments(self) -> list[tuple[int, Point, Point]]:
        return [(index, start, end) for index, (start, end) in enumerate(zip(self.points, self.points[1:]))]

    def alongOf(self, segment: int, fraction: float) -> float:
        return self.distances[segment] + fraction * (self.distances[segment + 1] - self.distances[segment])

    def placeAt(self, along: float) -> Point:
        segment = max(index for index, distance in enumerate(self.distances[:-1]) if distance <= along)
        length = self.distances[segment + 1] - self.distances[segment]
        return between(self.points[segment], self.points[segment + 1], (along - self.distances[segment]) / length)

    def alongNearest(self, place: Point) -> float:
        feet = [(footFraction(place, start, end), segment, start, end) for segment, start, end in self.segments()]
        fraction, segment, start, end = min(feet, key=lambda foot: math.dist(place, between(foot[2], foot[3], foot[0])))
        return self.alongOf(segment, fraction)


def between(start: Point, end: Point, fraction: float) -> Point:
    return start[0] + (end[0] - start[0]) * fraction, start[1] + (end[1] - start[1]) * fraction


def footFraction(place: Point, start: Point, end: Point) -> float:
    run = end[0] - start[0], end[1] - start[1]
    lengthSquared = run[0] * run[0] + run[1] * run[1]
    return min(1.0, max(0.0, ((place[0] - start[0]) * run[0] + (place[1] - start[1]) * run[1]) / lengthSquared))


def crossingFraction(start: Point, end: Point, otherStart: Point, otherEnd: Point) -> float | None:
    run = end[0] - start[0], end[1] - start[1]
    otherRun = otherEnd[0] - otherStart[0], otherEnd[1] - otherStart[1]
    spread = run[0] * otherRun[1] - run[1] * otherRun[0]
    if abs(spread) < PARALLEL:
        return None
    gap = otherStart[0] - start[0], otherStart[1] - start[1]
    fraction = (gap[0] * otherRun[1] - gap[1] * otherRun[0]) / spread
    otherFraction = (gap[0] * run[1] - gap[1] * run[0]) / spread
    isOnBoth = 0 <= fraction <= 1 and 0 <= otherFraction <= 1
    return fraction if isOnBoth else None


def crossingsOf(pound: Line, road: list[Point]) -> list[float]:
    alongs = []
    for segment, start, end in pound.segments():
        for roadStart, roadEnd in zip(road, road[1:]):
            fraction = crossingFraction(start, end, roadStart, roadEnd)
            if fraction is not None:
                alongs.append(pound.alongOf(segment, fraction))
    return alongs


def crossingsByRoad(pound: Line, roads: list[tuple[str, list[Point]]]) -> dict[str, list[float]]:
    crossed = {name: crossingsOf(pound, curve) for name, curve in roads}
    return {name: alongs for name, alongs in crossed.items() if alongs}
