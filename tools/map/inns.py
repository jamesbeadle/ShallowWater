"""The old inns of the demo area as they stood in 1938, each placed by hand off the period map where the sheet and the
licensing records put it: the Plough at Huddlesford, the Swan, the Dog and the Bell at Whittington, the Red Lion and
the Chequers at Hopwas bridge, the Three Tuns, the Plough and Harrow and the Three Horseshoes at Fazeley, the Park Inn
and the Lamb at Kettlebrook and the Anchor and the Dolphin at Glascote. Each stands on a plot wider than a house, fronting its nearest road or water at the set back,
and the rows of houses give way to it. Behind it goes a yard with a stable range across the far side, wherever the
ground behind is clear of the roads, the water and the other inns.
"""
from __future__ import annotations

from .overlaps import overlaps
from .period_map import pixelPoint
from .plane import Point, difference, opposite, rightAngleClockwise, stepped, unit
from .rows import ROW_DEPTH_METRES, row
from .set_backs import Obstacle, setBack
from .street_side import streetward

INNS = "inns"
INN_FRONTAGE_METRES = 16.0
YARD_DEPTH_METRES = 12.5
LOOK_FIELDS = ("walls", "roof", "frontage", "eaves")


class Inn:
    def __init__(self, name: str, corners: list[Point], look: dict):
        self.name = name
        self.corners = corners
        self.look = look
        self.hasYard = False

    def yardCorners(self) -> list[Point]:
        frontLeft, frontRight, backRight, backLeft = self.corners
        backwards = unit(difference(backRight, frontRight))
        return [backLeft, backRight, stepped(backRight, backwards, YARD_DEPTH_METRES), stepped(backLeft, backwards, YARD_DEPTH_METRES)]

    def groundTaken(self) -> list[list[Point]]:
        return [self.corners, self.yardCorners()] if self.hasYard else [self.corners]


def plotFacing(anchor: Point, obstacles: list[Obstacle]) -> list[Point]:
    backwards = opposite(streetward(anchor, obstacles))
    along = opposite(rightAngleClockwise(backwards))
    return row(anchor, along, backwards, INN_FRONTAGE_METRES)


def isYardClear(inn: Inn, others: list[Inn], obstacles: list[Obstacle]) -> bool:
    yard = inn.yardCorners()
    standsBack = setBack(yard, obstacles) == yard
    taken = [ground for other in others if other is not inn for ground in other.groundTaken()]
    return standsBack and not any(overlaps(yard, ground) for ground in taken)


def standingInns(tracing: dict, obstacles: list[Obstacle]) -> list[Inn]:
    inns = []
    for feature in tracing.get(INNS, []):
        anchor = pixelPoint(*feature["pixel"])
        placed = setBack(plotFacing(anchor, obstacles), obstacles)
        if placed is None:
            print(f"  {feature['name']} could not stand back from the roads and water there, and is left out")
            continue
        inns.append(Inn(feature["name"], placed, {field: feature[field] for field in LOOK_FIELDS}))
    for inn in inns:
        inn.hasYard = isYardClear(inn, inns, obstacles)
    return inns
