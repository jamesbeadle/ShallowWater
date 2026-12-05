"""A sheet of every inn's two boards as the game will paint them, for looking over without opening Unity: each hanging
board with its name board beneath it, drawn from the very triangles the game is given.
"""
from __future__ import annotations

from pathlib import Path

PIXELS_PER_METRE = 260
CELL_WIDTH_METRES = 6.4
CELL_HEIGHT_METRES = 2.1
SIGNS_ACROSS = 2
GAP_METRES = 0.1
BACKGROUND = (112, 76, 58)
BOARD_EDGE = (82, 18, 13)
CABIN_FRAME = (107, 31, 23)
CABIN_PANEL = (31, 56, 38)
CABIN_CELL_HEIGHT_METRES = 0.95
PAINTS = {"SignBlack": (24, 22, 22), "SignCream": (228, 220, 196), "SignGold": (196, 150, 50), "SignRed": (150, 32, 26), "SignGreen": (44, 84, 52), "SignBlue": (40, 62, 104)}
CORNERS_OF_A_TRIANGLE = 3
COORDINATES_OF_A_TRIANGLE = 6


def pixels(metres: float) -> int:
    return round(metres * PIXELS_PER_METRE)


def drawBoard(canvas, painted: dict, left: float, top: float) -> None:
    bottom = top + painted["heightMetres"]
    canvas.rectangle([pixels(left), pixels(top), pixels(left + painted["widthMetres"]), pixels(bottom)], fill=BOARD_EDGE)
    drawPatches(canvas, painted, left, bottom)


def drawPatches(canvas, painted: dict, left: float, bottom: float) -> None:
    for patch in sorted(painted["patches"], key=lambda patch: patch["coat"]):
        flat = patch["triangles"]
        for start in range(0, len(flat), COORDINATES_OF_A_TRIANGLE):
            corners = [(pixels(left + flat[start + 2 * corner]), pixels(bottom - flat[start + 2 * corner + 1])) for corner in range(CORNERS_OF_A_TRIANGLE)]
            canvas.polygon(corners, fill=PAINTS[patch["paint"]])


def drawCabinPanel(canvas, painted: dict, left: float, top: float) -> None:
    bottom = top + painted["heightMetres"]
    canvas.rectangle([pixels(left), pixels(top), pixels(left + painted["widthMetres"]), pixels(bottom)], fill=CABIN_PANEL)
    drawPatches(canvas, painted, left, bottom)


def writeCabinPreview(boats: list[dict], path: Path) -> None:
    from PIL import Image, ImageDraw

    rows = -(-len(boats) // SIGNS_ACROSS)
    cellHeight = CABIN_CELL_HEIGHT_METRES
    sheet = Image.new("RGB", (pixels(CELL_WIDTH_METRES * SIGNS_ACROSS), pixels(cellHeight * rows)), CABIN_FRAME)
    canvas = ImageDraw.Draw(sheet)
    for index, boat in enumerate(boats):
        drawCabinPanel(canvas, boat["lettering"], (index % SIGNS_ACROSS) * CELL_WIDTH_METRES + GAP_METRES, (index // SIGNS_ACROSS) * cellHeight + GAP_METRES)
    sheet.save(path)


def writePreview(signs: list[dict], path: Path) -> None:
    from PIL import Image, ImageDraw

    rows = -(-len(signs) // SIGNS_ACROSS)
    sheet = Image.new("RGB", (pixels(CELL_WIDTH_METRES * SIGNS_ACROSS), pixels(CELL_HEIGHT_METRES * rows)), BACKGROUND)
    canvas = ImageDraw.Draw(sheet)
    for index, sign in enumerate(signs):
        left = (index % SIGNS_ACROSS) * CELL_WIDTH_METRES + GAP_METRES
        top = (index // SIGNS_ACROSS) * CELL_HEIGHT_METRES + GAP_METRES
        drawBoard(canvas, sign["board"], left, top)
        drawBoard(canvas, sign["fascia"], left, top + sign["board"]["heightMetres"] + GAP_METRES)
    sheet.save(path)
