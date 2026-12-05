"""The courts behind the streets of a town: a yard a few paces wide, entered from the street through the frontage, with a
row of small houses standing at its edge. A court is traced with the roads, as a line of its own kind, and it is the one
line a row stands close to; every other road keeps its rows the full set back away.
"""
from __future__ import annotations

from .set_backs import SET_BACK_METRES_BY_LAYER

COURT = "court"
SET_BACK_METRES_BY_ROAD_KIND = {COURT: 2.0}


def setBackMetresOf(layer: str, kind: str) -> float:
    return SET_BACK_METRES_BY_ROAD_KIND.get(kind, SET_BACK_METRES_BY_LAYER[layer])
