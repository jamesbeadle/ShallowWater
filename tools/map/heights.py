"""The heights layer: the natural ground of 1938 at every node of the grid, in decimetres above the water of the
pound, from the open LIDAR survey with the canal's and railway's own earthworks and everything built since 1938 taken
back out. The game's water is level nought, so a meadow below the cut is negative and a hillside above it positive.
"""
from __future__ import annotations

from pathlib import Path

from .height_grid import SPACING_METRES, Grid, sheetGrid
from .layer_files import COMPACT_SEPARATORS, layerPath
from .not_the_1938_ground import notThe1938Ground
from .relaxation import laidAcross
from .surveyed_heights import surveyedHeights

LAYER = "heights"
POUND_WATER_METRES_ABOVE_THE_SEA = 63.8
DECIMETRES_IN_A_METRE = 10
METRES_IN_A_KILOMETRE = 1000


def aboveTheWater(metresAboveTheSea: float) -> int:
    return round((metresAboveTheSea - POUND_WATER_METRES_ABOVE_THE_SEA) * DECIMETRES_IN_A_METRE)


def rowsOf(grid: Grid, heights: list[float]) -> list[str]:
    rows = [heights[start:start + grid.columns] for start in range(0, grid.nodeCount, grid.columns)]
    return [COMPACT_SEPARATORS[0].join(str(aboveTheWater(height)) for height in row) for row in rows]


def written(grid: Grid, heights: list[float]) -> str:
    opening = (f'{{"west":{grid.west},"south":{grid.south},"spacing":{SPACING_METRES},'
               f'"columns":{grid.columns},"rows":{grid.rows},"decimetres":[\n')
    return opening + ",\n".join(rowsOf(grid, heights)) + "\n]}\n"


def report(grid: Grid, heights: list[float], gaps: set[int]) -> None:
    squareKilometres = len(gaps) * SPACING_METRES ** 2 / METRES_IN_A_KILOMETRE ** 2
    deepest = POUND_WATER_METRES_ABOVE_THE_SEA - min(heights)
    highest = max(heights) - POUND_WATER_METRES_ABOVE_THE_SEA
    print(f"{LAYER}: {grid.columns} by {grid.rows} nodes, {SPACING_METRES} m apart")
    print(f"  {squareKilometres:.1f} square km laid across: earthworks, work since 1938 and seams in the survey")
    print(f"  the ground runs from {deepest:.1f} m below the pound's water to {highest:.1f} m above it")


def writeHeights(repositoryRoot: Path, mapFolder: Path) -> None:
    grid = sheetGrid()
    gaps = notThe1938Ground(grid, repositoryRoot, mapFolder)
    heights = laidAcross(grid, surveyedHeights(grid), gaps)
    layerPath(mapFolder, LAYER).write_text(written(grid, heights), encoding="utf-8")
    report(grid, heights, gaps)
