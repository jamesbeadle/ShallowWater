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

from .ground import groundPoint, toDecimetres
from .plane import Point
from .pound_line import Line, crossingsByRoad
from .traced_curves import curveOf

BRIDGES = "bridges"
UNBRIDGED = "unbridged"
POUND = "pound"
ROADS = "roads"
LINES = "lines"
NO_ROAD = -1
NO_NUMBER = 0
TRACED_METRES_IN_A_FURLONG = 195.0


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


def bridgeRecords(tracing: dict, tracings: dict[str, dict]) -> list[dict]:
    pound = Line(curveOf(tracings[POUND][LINES][0]))
    roads = [(line["name"], curveOf(line)) for line in tracings[ROADS][LINES]]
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
