"""The map drawn by hand off the 1900 sheet, the game's own 1938 ground: each layer traced from the stitched map as
pixels and kept in docs/map/traced, turned here into metres, with every line smoothed round its bends, the old inns
and the named farms placed where they stood, and the rows of houses raised on every building block the sheet draws and
along every village street, each facing its street and set back from the roads and the water.
"""
from __future__ import annotations

import json
from pathlib import Path

from .curves import smoothThrough
from .ground import flatDecimetres
from .layer_files import areaRecord, lineRecord
from .courts import COURT, setBackMetresOf
from .mouths import Joiner, mouthsOn
from .set_backs import SET_BACK_METRES_BY_LAYER, Obstacle, obstacle
from .standing import FARMS, INNS, Standing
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
POINTS_PER_OBSTACLE = 12
SHARED_POINT = 1


def curveOf(feature: dict) -> list[tuple[float, float]]:
    return smoothThrough(metresOf(feature["pixels"]), SPACING_METRES)


def piecesOf(curve: list[tuple[float, float]], setBackMetres: float) -> list[Obstacle]:
    step = POINTS_PER_OBSTACLE - SHARED_POINT
    return [obstacle(curve[start:start + POINTS_PER_OBSTACLE], setBackMetres) for start in range(0, len(curve) - 1, step)]


def obstaclesIn(tracings: dict[str, dict]) -> list[Obstacle]:
    obstacles = []
    for layer in SET_BACK_METRES_BY_LAYER:
        for feature in tracings.get(layer, {}).get(LINES, []):
            obstacles += piecesOf(curveOf(feature), setBackMetresOf(layer, feature["kind"]))
    return obstacles


def streetsIn(tracings: dict[str, dict]) -> tuple[list, list]:
    villages = [(area["name"], metresOf(area["pixels"])) for area in tracings.get(VILLAGES, {}).get(AREAS, [])]
    lines = tracings.get(ROADS, {}).get(LINES, [])
    joiners = {line["name"]: Joiner(curveOf(line), setBackMetresOf(ROADS, line["kind"])) for line in lines}
    fronted = [line["name"] for line in lines if line["kind"] != COURT]
    streets = [Street(name, joiners[name].curve, mouthsOn(joiners[name].curve, list(joiners.values()))) for name in fronted]
    return villages, streets


def tracedLine(feature: dict, curve: list[tuple[float, float]]) -> dict:
    record = lineRecord(feature["kind"], flatDecimetres(curve))
    if WIDTH in feature:
        record[WIDTH] = feature[WIDTH]
    return record


def tracedLines(features: list[dict]) -> list[dict]:
    curves = settledCurves(features, SPACING_METRES)
    return [tracedLine(feature, curve) for feature, curve in zip(features, curves)]


def tracedLayer(tracing: dict, tracings: dict[str, dict], standing: Standing, obstacles: list[Obstacle]) -> tuple[str, list[dict]]:
    if LINES in tracing:
        return LINES, tracedLines(tracing[LINES])
    if INNS in tracing:
        return AREAS, standing.innRecords()
    if FARMS in tracing:
        return FARMS, standing.farmRecords()
    if BLOCKS in tracing:
        rows = standingRows(tracing, streetsIn(tracings), standing.plots, obstacles)
        return AREAS, [areaRecord(flatDecimetres(row), []) for row in rows]
    return AREAS, [areaRecord(flatDecimetres(metresOf(feature["pixels"])), []) for feature in tracing[AREAS]]


def tracedLayers(repositoryRoot: Path) -> dict[str, tuple[str, list[dict]]]:
    paths = sorted((repositoryRoot / TRACED_FOLDER).glob("*.json"))
    tracings = {path.stem: json.loads(path.read_text(encoding="utf-8")) for path in paths}
    obstacles = obstaclesIn(tracings)
    standing = Standing(tracings, obstacles)
    return {layer: tracedLayer(tracing, tracings, standing, obstacles) for layer, tracing in tracings.items()}
