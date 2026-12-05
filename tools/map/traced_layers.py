"""The map drawn by hand off the 1900 sheet, the game's own 1938 ground: each layer traced from the stitched map as
pixels and kept in docs/map/traced, turned here into metres, with every line smoothed round its bends, the old inns
placed where they stood, and the rows of houses raised on every building block the sheet draws and along every
village street, each facing its street and set back from the roads and the water.
"""
from __future__ import annotations

import json
from pathlib import Path

from .curves import smoothThrough
from .earthworks import earthworkFields, standingClearOf
from .ground import toDecimetres
from .inns import INNS, Inn, standingInns
from .layer_files import areaRecord, lineRecord
from .courts import COURT, setBackMetresOf
from .mouths import Joiner, mouthsOn
from .set_backs import SET_BACK_METRES_BY_LAYER, Obstacle
from .standing_rows import BLOCKS, metresOf, standingRows
from .street_frontage import Street
from .watercourses import settledCurves

TRACED_FOLDER = Path("docs") / "map" / "traced"
LINES = "lines"
AREAS = "areas"
VILLAGES = "villages"
ROADS = "roads"
SPACING_METRES = 10
WIDTH = "width"


def flatDecimetres(points: list[tuple[float, float]]) -> list[float]:
    return [toDecimetres(coordinate) for point in points for coordinate in point]


def curveOf(feature: dict) -> list[tuple[float, float]]:
    return smoothThrough(metresOf(feature["pixels"]), SPACING_METRES)


def obstaclesIn(tracings: dict[str, dict]) -> list[Obstacle]:
    obstacles = []
    for layer in SET_BACK_METRES_BY_LAYER:
        for feature in tracings.get(layer, {}).get(LINES, []):
            obstacles += standingClearOf(feature, curveOf(feature), setBackMetresOf(layer, feature["kind"]))
    return obstacles


def streetsIn(tracings: dict[str, dict]) -> tuple[list, list]:
    villages = [(area["name"], metresOf(area["pixels"])) for area in tracings.get(VILLAGES, {}).get(AREAS, [])]
    lines = tracings.get(ROADS, {}).get(LINES, [])
    joiners = {line["name"]: Joiner(curveOf(line), setBackMetresOf(ROADS, line["kind"])) for line in lines}
    fronted = [line["name"] for line in lines if line["kind"] != COURT]
    streets = [Street(name, joiners[name].curve, mouthsOn(joiners[name].curve, list(joiners.values()))) for name in fronted]
    return villages, streets


def innRecord(inn: Inn) -> dict:
    record = areaRecord(flatDecimetres(inn.corners), [])
    record["name"] = inn.name
    record["hasYard"] = inn.hasYard
    record.update(inn.look)
    return record


def tracedLine(feature: dict, curve: list[tuple[float, float]]) -> dict:
    record = lineRecord(feature["kind"], flatDecimetres(curve))
    if WIDTH in feature:
        record[WIDTH] = feature[WIDTH]
    record.update(earthworkFields(feature, curve))
    return record


def tracedLines(features: list[dict]) -> list[dict]:
    curves = settledCurves(features, SPACING_METRES)
    return [tracedLine(feature, curve) for feature, curve in zip(features, curves)]


def tracedLayer(tracing: dict, tracings: dict[str, dict], inns: list[Inn], obstacles: list[Obstacle]) -> tuple[str, list[dict]]:
    if LINES in tracing:
        return LINES, tracedLines(tracing[LINES])
    if INNS in tracing:
        return AREAS, [innRecord(inn) for inn in inns]
    if BLOCKS in tracing:
        rows = standingRows(tracing, streetsIn(tracings), [ground for inn in inns for ground in inn.groundTaken()], obstacles)
        return AREAS, [areaRecord(flatDecimetres(row), []) for row in rows]
    return AREAS, [areaRecord(flatDecimetres(metresOf(feature["pixels"])), []) for feature in tracing[AREAS]]


def tracedLayers(repositoryRoot: Path) -> dict[str, tuple[str, list[dict]]]:
    paths = sorted((repositoryRoot / TRACED_FOLDER).glob("*.json"))
    tracings = {path.stem: json.loads(path.read_text(encoding="utf-8")) for path in paths}
    obstacles = obstaclesIn(tracings)
    inns = standingInns(tracings.get(INNS, {}), obstacles)
    return {layer: tracedLayer(tracing, tracings, inns, obstacles) for layer, tracing in tracings.items()}
