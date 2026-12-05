"""The surveyed heights as they are published: Mapzen's open terrain tiles, kept on Amazon's open data. Over this sheet
they are the Environment Agency's two-metre LIDAR terrain model, the bare ground with trees and buildings taken off,
and the coarser European model wherever the LIDAR had not been flown. The tiles asked for are the period map's own
sheet one zoom out, so one surveyed pixel covers two by two of the map's. Each is fetched once and kept in the
machine's temporary folder.
"""
from __future__ import annotations

import tempfile
import urllib.request
from pathlib import Path

from . import period_map

TILE_ADDRESS = "https://s3.amazonaws.com/elevation-tiles-prod/terrarium/{zoom}/{column}/{row}.png"
MAP_PIXELS_PER_SURVEYED_PIXEL = 2
ZOOM = period_map.TILE_ZOOM - 1
FIRST_COLUMN = period_map.FIRST_TILE_COLUMN // MAP_PIXELS_PER_SURVEYED_PIXEL
FIRST_ROW = period_map.FIRST_TILE_ROW // MAP_PIXELS_PER_SURVEYED_PIXEL
TILES_ACROSS = period_map.TILES_ACROSS // MAP_PIXELS_PER_SURVEYED_PIXEL
TILES_DOWN = period_map.TILES_DOWN // MAP_PIXELS_PER_SURVEYED_PIXEL
TILE_PIXELS = period_map.TILE_PIXELS
PIXELS_ACROSS = TILES_ACROSS * TILE_PIXELS
PIXELS_DOWN = TILES_DOWN * TILE_PIXELS
KEPT_IN = "shallow-water-surveyed-heights"
WAIT_FOR_TILE_SECONDS = 60
IDENTITY = "ShallowWater map regeneration (tools/map)"
MIDDLE_OF_A_PIXEL = 0.5


def keptPath(column: int, row: int) -> Path:
    folder = Path(tempfile.gettempdir()) / KEPT_IN
    folder.mkdir(parents=True, exist_ok=True)
    return folder / f"{ZOOM}_{column}_{row}.png"


def fetched(column: int, row: int) -> bytes:
    address = TILE_ADDRESS.format(zoom=ZOOM, column=column, row=row)
    request = urllib.request.Request(address, headers={"User-Agent": IDENTITY})
    with urllib.request.urlopen(request, timeout=WAIT_FOR_TILE_SECONDS) as answer:
        return answer.read()


def tile(acrossTheSheet: int, downTheSheet: int) -> bytes:
    column = FIRST_COLUMN + acrossTheSheet
    row = FIRST_ROW + downTheSheet
    kept = keptPath(column, row)
    if not kept.exists():
        kept.write_bytes(fetched(column, row))
    return kept.read_bytes()


def onTheMap(surveyedPixel: int) -> float:
    return (surveyedPixel + MIDDLE_OF_A_PIXEL) * MAP_PIXELS_PER_SURVEYED_PIXEL


def metresEastOf(pixelColumn: int) -> float:
    east, _ = period_map.pixelPoint(onTheMap(pixelColumn), 0)
    return east


def metresNorthOf(pixelRow: int) -> float:
    _, north = period_map.pixelPoint(0, onTheMap(pixelRow))
    return north
