"""Where one road leaves another. A side street or a court that ends on a road's middle line opens a mouth in that side of
the road, and the rows of houses fronting the road stop either side of it: each row is cut back to stand the joining
road's own distance from its middle, and what is left of the row stands if it is still long enough to be a house.
"""
from __future__ import annotations

from typing import NamedTuple

from .lengthways import nearestFootAlong
from .plane import Point, difference, dot, rightAngleClockwise
from .rows import SHORTEST_ROW_METRES
from .set_backs import CLEARANCE_BEYOND_THE_SET_BACK_METRES

ON_THE_MIDDLE_LINE_METRES = 1.5
RIGHT = 1.0
LEFT = -1.0
NOTHING = 0.0

Span = tuple[float, float]


class Joiner(NamedTuple):
    curve: list[Point]
    setBackMetres: float

    def ends(self) -> list[tuple[Point, Point]]:
        return [(self.curve[0], self.curve[1]), (self.curve[-1], self.curve[-2])]


class Mouth(NamedTuple):
    fromMetres: float
    toMetres: float
    side: float


def mouthAt(end: Point, inward: Point, road: list[Point], setBackMetres: float) -> Mouth | None:
    foot = nearestFootAlong(end, road)
    isOnTheRoad = foot.awayMetres <= ON_THE_MIDDLE_LINE_METRES
    if not isOnTheRoad:
        return None
    isOnTheRight = dot(rightAngleClockwise(foot.direction), difference(inward, foot.place)) > NOTHING
    reach = setBackMetres + CLEARANCE_BEYOND_THE_SET_BACK_METRES
    return Mouth(foot.alongMetres - reach, foot.alongMetres + reach, RIGHT if isOnTheRight else LEFT)


def mouthsOn(road: list[Point], joiners: list[Joiner]) -> list[Mouth]:
    others = [joiner for joiner in joiners if joiner.curve is not road]
    found = [mouthAt(end, inward, road, joiner.setBackMetres) for joiner in others for end, inward in joiner.ends()]
    return [mouth for mouth in found if mouth is not None]


def cutBy(span: Span, mouth: Mouth) -> list[Span]:
    start, end = span
    isClear = mouth.toMetres <= start or mouth.fromMetres >= end
    if isClear:
        return [span]
    return [(start, min(end, mouth.fromMetres)), (max(start, mouth.toMetres), end)]


def clearOfTheMouths(start: float, length: float, mouths: list[Mouth], side: float) -> list[Span]:
    spans = [(start, start + length)]
    for mouth in mouths:
        isOnThisSide = mouth.side == side
        spans = [piece for span in spans for piece in cutBy(span, mouth)] if isOnThisSide else spans
    return [(first, last - first) for first, last in spans if last - first >= SHORTEST_ROW_METRES]
