"""An outline cut into triangles by clipping its ears, so a painted shape of any outline, hollows and all, reaches the
game as triangles it can lay straight onto a board.
"""
from __future__ import annotations

Point = tuple[float, float]
CORNERS_OF_A_TRIANGLE = 3
NOTHING = 0.0
HALF = 0.5


def turn(start: Point, through: Point, end: Point) -> float:
    return (through[0] - start[0]) * (end[1] - through[1]) - (through[1] - start[1]) * (end[0] - through[0])


def areaOf(outline: list[Point]) -> float:
    return HALF * sum(start[0] * end[1] - end[0] * start[1] for start, end in zip(outline, outline[1:] + outline[:1]))


def antiClockwise(outline: list[Point]) -> list[Point]:
    return outline if areaOf(outline) > NOTHING else outline[::-1]


def isInside(point: Point, triangle: tuple[Point, Point, Point]) -> bool:
    first, second, third = triangle
    return turn(first, second, point) > NOTHING and turn(second, third, point) > NOTHING and turn(third, first, point) > NOTHING


def isEar(outline: list[Point], tip: int) -> bool:
    triangle = (outline[tip - 1], outline[tip], outline[(tip + 1) % len(outline)])
    if turn(*triangle) <= NOTHING:
        return False
    return not any(isInside(point, triangle) for point in outline if point not in triangle)


def trianglesOf(outline: list[Point]) -> list[tuple[Point, Point, Point]]:
    remaining = antiClockwise(outline)
    triangles = []
    while len(remaining) > CORNERS_OF_A_TRIANGLE:
        tip = next((corner for corner in range(len(remaining)) if isEar(remaining, corner)), None)
        if tip is None:
            raise ValueError(f"an outline of {len(outline)} corners crosses itself and cannot be painted")
        triangles.append((remaining[tip - 1], remaining[tip], remaining[(tip + 1) % len(remaining)]))
        remaining = remaining[:tip] + remaining[tip + 1:]
    return triangles + [tuple(remaining)]
