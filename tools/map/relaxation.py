"""Ground laid across a gap in the survey: every node in the gap settles to the mean of its four neighbours, sweep
after sweep, until none moves by more than half a centimetre. What comes out is the smoothest ground that meets the
surveyed ground all round the gap's edge: a meadow carries on level under a bank, a hillside carries on down its slope.
"""
from __future__ import annotations

from .height_grid import Grid

OVERSHOOT = 1.9
SETTLED_METRES = 0.005
MOST_SWEEPS = 4000
NEIGHBOURS = ((1, 0), (-1, 0), (0, 1), (0, -1))


def neighboursOf(grid: Grid, node: int) -> list[int]:
    row, column = divmod(node, grid.columns)
    beside = [grid.nodeAt(column + across, row + up) for across, up in NEIGHBOURS]
    return [neighbour for neighbour in beside if neighbour is not None]


def sweep(heights: list[float], neighbours: dict[int, list[int]]) -> float:
    furthestMove = 0.0
    for node, beside in neighbours.items():
        mean = sum(heights[neighbour] for neighbour in beside) / len(beside)
        move = (mean - heights[node]) * OVERSHOOT
        heights[node] += move
        furthestMove = max(furthestMove, abs(move))
    return furthestMove


def laidAcross(grid: Grid, surveyed: list[float], gaps: set[int]) -> list[float]:
    heights = list(surveyed)
    neighbours = {node: neighboursOf(grid, node) for node in sorted(gaps)}
    for _ in range(MOST_SWEEPS):
        isSettled = sweep(heights, neighbours) < SETTLED_METRES
        if isSettled:
            break
    return heights
