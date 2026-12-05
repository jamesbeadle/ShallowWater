"""What stands on ground of its own before the rows of houses are raised: the old inns, each with its yard where the
ground behind it is clear, and the named farms. The rows give way to every plot here.
"""
from __future__ import annotations

from .farms import FARMS, farmRecord, standingFarms
from .inns import INNS, Inn, standingInns
from .layer_files import areaRecord
from .set_backs import Obstacle
from .traced_curves import flatDecimetres


def innRecord(inn: Inn) -> dict:
    record = areaRecord(flatDecimetres(inn.corners), [])
    record["name"] = inn.name
    record["hasYard"] = inn.hasYard
    record.update(inn.look)
    return record


class Standing:
    def __init__(self, tracings: dict[str, dict], obstacles: list[Obstacle]):
        self.inns = standingInns(tracings.get(INNS, {}), obstacles)
        self.farms = standingFarms(tracings.get(FARMS, {}), obstacles)
        self.plots = [ground for inn in self.inns for ground in inn.groundTaken()] + [farm.corners for farm in self.farms]

    def innRecords(self) -> list[dict]:
        return [innRecord(inn) for inn in self.inns]

    def farmRecords(self) -> list[dict]:
        return [farmRecord(farm) for farm in self.farms]
