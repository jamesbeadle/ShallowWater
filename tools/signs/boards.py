"""The two painted boards of an inn: the hanging board with its picture inside a plain border, and the name board over
the door with the inn's name in cream capitals on black between two gold lines. Each is written as patches of one
paint, in metres from the board's bottom left corner, every patch cut into triangles and given the coat it lies in.
"""
from __future__ import annotations

from .lettering import setOut
from .strokes import Point
from .triangles import trianglesOf

HANGING_BOARD_WIDTH_METRES = 0.95
HANGING_BOARD_HEIGHT_METRES = 1.2
BORDER_METRES = 0.05
NAME_BOARD_HEIGHT_METRES = 0.54
CAP_HEIGHT_METRES = 0.3
NAME_MARGIN_METRES = 0.34
GOLD_LINE_INSET_METRES = 0.045
GOLD_LINE_WIDTH_METRES = 0.012
GROUND_COAT = 0
LINING_COAT = 1
LETTERING_COAT = 1
HALF = 0.5
MILLIMETRE_PLACES = 3
BLACK, CREAM, GOLD = "SignBlack", "SignCream", "SignGold"


def patch(paint: str, coat: int, outline: list[Point]) -> dict:
    flat = [round(coordinate, MILLIMETRE_PLACES) for triangle in trianglesOf(outline) for corner in triangle for coordinate in corner]
    return {"paint": paint, "coat": coat, "triangles": flat}


def oblong(left: float, bottom: float, right: float, top: float) -> list[Point]:
    return [(left, bottom), (right, bottom), (right, top), (left, top)]


def board(widthMetres: float, heightMetres: float, patches: list[dict]) -> dict:
    return {"widthMetres": round(widthMetres, MILLIMETRE_PLACES), "heightMetres": heightMetres, "patches": patches}


def hangingBoard(picture: dict) -> dict:
    panelWidth = HANGING_BOARD_WIDTH_METRES - 2 * BORDER_METRES

    def onThePanel(flat: list[float]) -> list[Point]:
        return [(BORDER_METRES + across * panelWidth, BORDER_METRES + up * panelWidth) for across, up in zip(flat[0::2], flat[1::2])]

    panel = oblong(BORDER_METRES, BORDER_METRES, HANGING_BOARD_WIDTH_METRES - BORDER_METRES, HANGING_BOARD_HEIGHT_METRES - BORDER_METRES)
    patches = [patch(picture["ground"], GROUND_COAT, panel)]
    patches += [patch(painted["paint"], painted["layer"], onThePanel(painted["outline"])) for painted in picture["patches"]]
    return board(HANGING_BOARD_WIDTH_METRES, HANGING_BOARD_HEIGHT_METRES, patches)


def goldLine(widthMetres: float, middleHeight: float) -> dict:
    reach = GOLD_LINE_WIDTH_METRES * HALF
    return patch(GOLD, LINING_COAT, oblong(GOLD_LINE_INSET_METRES, middleHeight - reach, widthMetres - GOLD_LINE_INSET_METRES, middleHeight + reach))


def nameBoard(name: str, letters: dict) -> dict:
    quads, lineLength = setOut(name, letters, CAP_HEIGHT_METRES)
    widthMetres = lineLength + 2 * NAME_MARGIN_METRES
    baseline = (NAME_BOARD_HEIGHT_METRES - CAP_HEIGHT_METRES) * HALF
    patches = [patch(BLACK, GROUND_COAT, oblong(0.0, 0.0, widthMetres, NAME_BOARD_HEIGHT_METRES))]
    patches += [goldLine(widthMetres, GOLD_LINE_INSET_METRES), goldLine(widthMetres, NAME_BOARD_HEIGHT_METRES - GOLD_LINE_INSET_METRES)]
    patches += [patch(CREAM, LETTERING_COAT, [(NAME_MARGIN_METRES + across, baseline + up) for across, up in quad]) for quad in quads]
    return board(widthMetres, NAME_BOARD_HEIGHT_METRES, patches)
