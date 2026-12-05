"""A brush stroke along a line: the line widened to the brush on both sides, mitred where it bends so the stroke keeps
its width round a corner, and blunted where the bend is so sharp that the mitre would run to a spike.
"""
from __future__ import annotations

import math

Point = tuple[float, float]
HALF = 0.5
LONGEST_MITRE = 2.0
SHARPEST_BEND = 0.2


def normalOf(start: Point, end: Point) -> Point:
    length = math.dist(start, end)
    return (start[1] - end[1]) / length, (end[0] - start[0]) / length


def mitreAt(before: Point | None, point: Point, after: Point | None) -> Point:
    normals = [normalOf(start, end) for start, end in ((before, point), (point, after)) if start and end]
    if len(normals) == 1:
        return normals[0]
    middle = (normals[0][0] + normals[1][0], normals[0][1] + normals[1][1])
    length = math.hypot(*middle) or 1.0
    across = (middle[0] / length, middle[1] / length)
    reach = min(LONGEST_MITRE, 1.0 / max(SHARPEST_BEND, across[0] * normals[0][0] + across[1] * normals[0][1]))
    return across[0] * reach, across[1] * reach


def edgesOf(line: list[Point], brushWidth: float, isClosed: bool) -> list[tuple[Point, Point]]:
    edges = []
    for index, point in enumerate(line):
        before = line[index - 1] if index > 0 or isClosed else None
        after = line[(index + 1) % len(line)] if index + 1 < len(line) or isClosed else None
        across = mitreAt(before, point, after)
        reach = brushWidth * HALF
        edges.append(((point[0] + across[0] * reach, point[1] + across[1] * reach), (point[0] - across[0] * reach, point[1] - across[1] * reach)))
    return edges


def strokeAlong(line: list[Point], brushWidth: float, isClosed: bool = False) -> list[list[Point]]:
    edges = edgesOf(line, brushWidth, isClosed)
    joins = list(zip(edges, edges[1:])) + ([(edges[-1], edges[0])] if isClosed else [])
    return [[start[0], end[0], end[1], start[1]] for start, end in joins]
