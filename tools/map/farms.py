"""The farms the 1900 map names in the demo area, each placed by hand where the sheet draws its buildings. Each stands
on a plot the size of a farmstead, facing its nearest road or water and set back from it, and the rows of houses give
way to it. The tracing also says what stood there, as far as the records and the county's farmstead surveys allow:
how the buildings range round the yard, what the threshing barn is walled in, what kind of house the farmhouse is, and
whether the farm had put up a Dutch barn by 1938. The game reads those words as they are written here.
"""
from __future__ import annotations

from .ground import toDecimetres
from .period_map import pixelPoint
from .plane import Point, opposite, rightAngleClockwise, stepped
from .set_backs import Obstacle, setBack
from .street_side import streetward

FARMS = "farms"
FRONTAGE_METRES = 60.0
DEPTH_METRES = 52.0
HALF = 0.5
WHAT_STOOD_THERE = ("yard", "barn", "house", "hasDutchBarn")


class Farm:
    def __init__(self, feature: dict, corners: list[Point]):
        self.feature = feature
        self.corners = corners


def plotFacing(centre: Point, obstacles: list[Obstacle]) -> list[Point]:
    backwards = opposite(streetward(centre, obstacles))
    lengthways = opposite(rightAngleClockwise(backwards))
    frontMiddle = stepped(centre, backwards, -HALF * DEPTH_METRES)
    frontLeft = stepped(frontMiddle, lengthways, -HALF * FRONTAGE_METRES)
    frontRight = stepped(frontMiddle, lengthways, HALF * FRONTAGE_METRES)
    return [frontLeft, frontRight, stepped(frontRight, backwards, DEPTH_METRES), stepped(frontLeft, backwards, DEPTH_METRES)]


def standingFarms(tracing: dict, obstacles: list[Obstacle]) -> list[Farm]:
    farms = []
    for feature in tracing.get(FARMS, []):
        centre = pixelPoint(*feature["pixel"])
        placed = setBack(plotFacing(centre, obstacles), obstacles)
        if placed is None:
            print(f"  {feature['name']} could not stand back from the roads and water there, and is left out")
            continue
        farms.append(Farm(feature, placed))
    return farms


def farmRecord(farm: Farm) -> dict:
    outline = [toDecimetres(coordinate) for corner in farm.corners for coordinate in corner]
    record = {"name": farm.feature["name"], "outline": outline}
    record.update({word: farm.feature[word] for word in WHAT_STOOD_THERE})
    return record
