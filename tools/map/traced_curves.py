"""A line traced off the sheet as pixels, turned into metres and smoothed round its bends."""
from __future__ import annotations

from .curves import smoothThrough
from .ground import toDecimetres
from .standing_rows import metresOf

SPACING_METRES = 10


def flatDecimetres(points: list[tuple[float, float]]) -> list[float]:
    return [toDecimetres(coordinate) for point in points for coordinate in point]


def curveOf(feature: dict) -> list[tuple[float, float]]:
    return smoothThrough(metresOf(feature["pixels"]), SPACING_METRES)
