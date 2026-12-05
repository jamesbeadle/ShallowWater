"""The nodes whose surveyed height is not the natural ground of 1938. The survey is of today, and of the works on the
ground as much as the ground: the canal's and the railway's own banks and cuttings, which the game builds for itself
along its own lines; everything built since 1938, drawn by hand in docs/map/survey/since-1938.json; and the seams
round the areas of coarse survey in docs/map/survey/coarse-survey.json, where two surveys meet at a step.
"""
from __future__ import annotations

import json
import math
from pathlib import Path

from .height_grid import Grid
from .layer_files import layerPath, pointsOf
from .plane import Point
from .standing_rows import metresOf

SURVEY_FOLDER = Path("docs") / "map" / "survey"
SINCE_1938 = "since-1938.json"
COARSE_SURVEY = "coarse-survey.json"
REACH_METRES_BY_LAYER = {"pound": 55, "canal": 55, "railway": 45}
SEAM_REACH_METRES = 100
STEP_METRES = 10
COORDINATES_PER_POINT = 2


def stepsAlong(start: Point, end: Point) -> list[Point]:
    steps = max(1, math.ceil(math.dist(start, end) / STEP_METRES))
    return [(start[0] + (end[0] - start[0]) * step / steps, start[1] + (end[1] - start[1]) * step / steps)
            for step in range(steps)]


def walked(corners: list[Point]) -> list[Point]:
    return [place for start, end in zip(corners, corners[1:]) for place in stepsAlong(start, end)] + corners[-1:]


def nodesAlong(grid: Grid, places: list[Point], reachMetres: float) -> set[int]:
    return {node for place in places for node in grid.nodesWithin(reachMetres, place)}


def placesOf(line: dict) -> list[Point]:
    flat = pointsOf(line)
    return list(zip(flat[0::COORDINATES_PER_POINT], flat[1::COORDINATES_PER_POINT]))


def builtBeforeAndRebuiltByTheGame(grid: Grid, mapFolder: Path) -> set[int]:
    nodes: set[int] = set()
    for layer, reachMetres in REACH_METRES_BY_LAYER.items():
        lines = json.loads(layerPath(mapFolder, layer).read_text(encoding="utf-8"))["lines"]
        for line in lines:
            nodes |= nodesAlong(grid, walked(placesOf(line)), reachMetres)
    return nodes


def builtSince1938(grid: Grid, repositoryRoot: Path) -> set[int]:
    drawn = json.loads((repositoryRoot / SURVEY_FOLDER / SINCE_1938).read_text(encoding="utf-8"))
    nodes: set[int] = set()
    for line in drawn["lines"]:
        nodes |= nodesAlong(grid, walked(metresOf(line["pixels"])), line["halfWidthMetres"])
    for area in drawn["areas"]:
        nodes |= set(grid.nodesInside(metresOf(area["pixels"])))
    return nodes


def seamsOfCoarseSurvey(grid: Grid, repositoryRoot: Path) -> set[int]:
    drawn = json.loads((repositoryRoot / SURVEY_FOLDER / COARSE_SURVEY).read_text(encoding="utf-8"))
    nodes: set[int] = set()
    for area in drawn["areas"]:
        outline = metresOf(area["pixels"])
        nodes |= nodesAlong(grid, walked(outline + outline[:1]), SEAM_REACH_METRES)
    return nodes


def notThe1938Ground(grid: Grid, repositoryRoot: Path, mapFolder: Path) -> set[int]:
    return (builtBeforeAndRebuiltByTheGame(grid, mapFolder)
            | builtSince1938(grid, repositoryRoot)
            | seamsOfCoarseSurvey(grid, repositoryRoot))
