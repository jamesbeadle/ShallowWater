"""A name set out in the signwriter's block capitals of docs/art/signs/lettering.json: each letter's strokes brushed at
the size asked for, the letters spaced along one line, and the whole line measured so a board can be cut to fit it.
"""
from __future__ import annotations

from .strokes import Point, strokeAlong

BRUSH_SHARE_OF_THE_CAP = 0.15
GAP_BETWEEN_LETTERS = 0.26
GAP_BETWEEN_WORDS = 0.8
WORD_BREAK = " "
FIRST_STROKE = 0


def pointsOf(flat: list[float], capHeight: float, startsAt: float) -> list[Point]:
    return [(startsAt + across * capHeight, up * capHeight) for across, up in zip(flat[0::2], flat[1::2])]


def letterStrokes(letter: dict, capHeight: float, startsAt: float) -> list[list[Point]]:
    brush = capHeight * BRUSH_SHARE_OF_THE_CAP
    quads = []
    for index, stroke in enumerate(letter["strokes"]):
        isClosed = letter["closesItsFirstStroke"] and index == FIRST_STROKE
        quads += strokeAlong(pointsOf(stroke["points"], capHeight, startsAt), brush, isClosed)
    return quads


def setOut(text: str, letters: dict, capHeight: float) -> tuple[list[list[Point]], float]:
    quads = []
    along = 0.0
    for character in text.upper():
        if character == WORD_BREAK:
            along += (GAP_BETWEEN_WORDS - GAP_BETWEEN_LETTERS) * capHeight
            continue
        letter = letters[character]
        quads += letterStrokes(letter, capHeight, along)
        along += (letter["width"] + GAP_BETWEEN_LETTERS) * capHeight
    return quads, along - GAP_BETWEEN_LETTERS * capHeight
