"""The lettering on a working boat's cabin side: her owner in small capitals along the top of the panel and her name
large beneath, cream with a black shade dropped behind it, each line shrunk to fit the panel and set in its middle. A
boat whose name is painted out has fresh green over both lines and the old lettering showing dark through it.
"""
from __future__ import annotations

from .boards import board, oblong, patch
from .lettering import setOut
from .strokes import Point

PANEL_WIDTH_METRES = 2.52
PANEL_HEIGHT_METRES = 0.75
MARGIN_METRES = 0.2
OWNER_CAP_METRES = 0.085
OWNER_BASELINE_METRES = 0.53
NAME_CAP_METRES = 0.2
NAME_BASELINE_METRES = 0.17
SHADE_SHARE_OF_THE_CAP = 0.07
FRESH_PAINT_BEYOND_THE_LETTERS = 0.04
SHADE_COAT = 0
LETTERING_COAT = 1
HALF = 0.5
BLACK, CREAM, GREEN = "SignBlack", "SignCream", "SignGreen"


def fittedLine(text: str, letters: dict, capHeight: float) -> tuple[list[list[Point]], float, float]:
    room = PANEL_WIDTH_METRES - 2 * MARGIN_METRES
    _, fullLength = setOut(text, letters, capHeight)
    cap = capHeight * min(1.0, room / fullLength)
    quads, length = setOut(text, letters, cap)
    return quads, length, cap


def placed(quads: list[list[Point]], left: float, baseline: float) -> list[list[Point]]:
    return [[(left + across, baseline + up) for across, up in quad] for quad in quads]


def brushed(paint: str, coat: int, quads: list[list[Point]]) -> dict:
    strokes = [patch(paint, coat, quad) for quad in quads]
    return {"paint": paint, "coat": coat, "triangles": [coordinate for stroke in strokes for coordinate in stroke["triangles"]]}


def paintedLine(text: str, letters: dict, capHeight: float, baseline: float, isPaintedOut: bool) -> list[dict]:
    quads, length, cap = fittedLine(text, letters, capHeight)
    left = (PANEL_WIDTH_METRES - length) * HALF
    lettering = placed(quads, left, baseline)
    if isPaintedOut:
        beyond = FRESH_PAINT_BEYOND_THE_LETTERS
        freshPaint = oblong(left - beyond, baseline - beyond, left + length + beyond, baseline + cap + beyond)
        return [patch(GREEN, SHADE_COAT, freshPaint), brushed(BLACK, LETTERING_COAT, lettering)]
    drop = cap * SHADE_SHARE_OF_THE_CAP
    shade = placed(quads, left + drop, baseline - drop)
    return [brushed(BLACK, SHADE_COAT, shade), brushed(CREAM, LETTERING_COAT, lettering)]


def cabinLettering(boat: dict, letters: dict) -> dict:
    isPaintedOut = boat["isPaintedOut"]
    patches = paintedLine(boat["owner"], letters, OWNER_CAP_METRES, OWNER_BASELINE_METRES, isPaintedOut)
    patches += paintedLine(boat["name"], letters, NAME_CAP_METRES, NAME_BASELINE_METRES, isPaintedOut)
    return board(PANEL_WIDTH_METRES, PANEL_HEIGHT_METRES, patches)
