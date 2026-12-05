"""The surveyed height above sea level at every node of the grid: the mean of the surveyed pixels nearest to it. A
pixel's red, green and blue are its height as the tiles encode it, metres above a floor well below the sea.
"""
from __future__ import annotations

from . import survey_tiles
from .height_grid import Grid
from .png_pixels import BYTES_PER_PIXEL, scanlines

METRES_PER_RED = 256.0
METRES_PER_GREEN = 1.0
METRES_PER_BLUE = 1 / 256
FLOOR_BELOW_THE_SEA_METRES = 32768.0
RED, GREEN, BLUE = 0, 1, 2
NO_PIXELS = 0


def heightsAlong(line: bytes) -> list[float]:
    reds = line[RED::BYTES_PER_PIXEL]
    greens = line[GREEN::BYTES_PER_PIXEL]
    blues = line[BLUE::BYTES_PER_PIXEL]
    return [red * METRES_PER_RED + green * METRES_PER_GREEN + blue * METRES_PER_BLUE - FLOOR_BELOW_THE_SEA_METRES
            for red, green, blue in zip(reds, greens, blues)]


class NodeMeans:
    def __init__(self, grid: Grid):
        self.grid = grid
        self.totals = [0.0] * grid.nodeCount
        self.counts = [NO_PIXELS] * grid.nodeCount
        self.columns = [grid.columnOf(survey_tiles.metresEastOf(pixel)) for pixel in range(survey_tiles.PIXELS_ACROSS)]
        self.rows = [grid.rowOf(survey_tiles.metresNorthOf(pixel)) for pixel in range(survey_tiles.PIXELS_DOWN)]

    def takeLine(self, firstPixelColumn: int, pixelRow: int, line: bytes) -> None:
        columns = self.columns[firstPixelColumn:firstPixelColumn + survey_tiles.TILE_PIXELS]
        for column, height in zip(columns, heightsAlong(line)):
            node = self.grid.nodeAt(column, self.rows[pixelRow])
            if node is None:
                continue
            self.totals[node] += height
            self.counts[node] += 1

    def takeTile(self, acrossTheSheet: int, downTheSheet: int) -> None:
        firstPixelColumn = acrossTheSheet * survey_tiles.TILE_PIXELS
        firstPixelRow = downTheSheet * survey_tiles.TILE_PIXELS
        for lineNumber, line in enumerate(scanlines(survey_tiles.tile(acrossTheSheet, downTheSheet))):
            self.takeLine(firstPixelColumn, firstPixelRow + lineNumber, line)

    def heights(self) -> list[float]:
        return [total / count for total, count in zip(self.totals, self.counts)]


def surveyedHeights(grid: Grid) -> list[float]:
    means = NodeMeans(grid)
    for downTheSheet in range(survey_tiles.TILES_DOWN):
        for acrossTheSheet in range(survey_tiles.TILES_ACROSS):
            means.takeTile(acrossTheSheet, downTheSheet)
    return means.heights()
