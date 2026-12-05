"""The bridges of the pound as they stood in 1938, each placed on the canal's own line. The register is
docs/map/traced/bridges.json: every bridge by the name on its plate and its number where the Coventry Canal gave it
one, from Bowmans Bridge below Huddlesford Junction to Kettlebrook Bridge in Tamworth. The length from Whittington
Brook to Fazeley was cut by the Birmingham and Fazeley company about 1787, whose bridges carry names and no numbers.

A bridge that carries a traced road stands where that road crosses the traced canal. A bridge that carries only a farm
track or a path has no road on the sheet to place it by, so it is placed by its surveyed longitude and latitude, or by
its distance in furlongs along the canal from a neighbour, counted towards Glascote. Every crossing of the canal by a
traced road must be claimed by a bridge or named as unbridged with the reason, so a road is never left under water.
"""
from __future__ import annotations

import math

from .ground import groundPoint, toDecimetres
from .plane import Point

BRIDGES = "bridges"
UNBRIDGED = "unbridged"
NO_ROAD = -1
NO_NUMBER = 0
TRACED_METRES_IN_A_FURLONG = 195.0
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


def titleOf(entry: dict) -> str:
    number = entry.get("number", NO_NUMBER)
    return f"{entry['name']} No {number}" if number else entry["name"]


def alongOnItsRoad(entry: dict, crossed: dict[str, list[float]]) -> float:
    alongs = crossed.get(entry["road"], [])
    if len(alongs) != 1:
        raise SystemExit(f"{titleOf(entry)} carries '{entry['road']}', which crosses the canal {len(alongs)} times, not once.")
    return alongs[0]


def alongOf(entry: dict, pound: Line, crossed: dict[str, list[float]], placed: dict[str, float]) -> float:
    if "road" in entry:
        return alongOnItsRoad(entry, crossed)
    if "from" in entry:
        return placed[entry["from"]] + entry["furlongs"] * TRACED_METRES_IN_A_FURLONG
    return pound.alongNearest(groundPoint(entry["longitude"], entry["latitude"]))


def unclaimed(tracing: dict, crossed: dict[str, list[float]]) -> list[str]:
    claimed = {entry["road"] for entry in tracing[BRIDGES] if "road" in entry}
    excused = {entry["road"] for entry in tracing.get(UNBRIDGED, [])}
    return sorted(set(crossed) - claimed - excused)


def bridgeRecord(entry: dict, along: float, pound: Line, roadNames: list[str]) -> dict:
    east, north = pound.placeAt(along)
    return {
        "name": entry["name"],
        "number": entry.get("number", NO_NUMBER),
        "road": roadNames.index(entry["road"]) if "road" in entry else NO_ROAD,
        "east": toDecimetres(east),
        "north": toDecimetres(north),
        "isLimewashed": entry.get("limewashed", False),
    }


def bridgeRecords(tracing: dict, poundCurve: list[Point], roads: list[tuple[str, list[Point]]]) -> list[dict]:
    pound = Line(poundCurve)
    crossed = crossingsByRoad(pound, roads)
    left = unclaimed(tracing, crossed)
    if left:
        raise SystemExit(f"These roads cross the canal with no bridge in the register and no reason given: {', '.join(left)}.")
    roadNames = [name for name, _ in roads]
    placed: dict[str, float] = {}
    for entry in sorted(tracing[BRIDGES], key=lambda entry: "from" in entry):
        placed[titleOf(entry)] = alongOf(entry, pound, crossed, placed)
    records = [bridgeRecord(entry, placed[titleOf(entry)], pound, roadNames) for entry in tracing[BRIDGES]]
    return sorted(records, key=lambda record: pound.alongNearest((record["east"], record["north"])))
