"""Reads the pixels of a PNG image with nothing but the standard library: the scanlines of an eight-bit red, green and
blue image, not interlaced, which is how the terrain tiles are published. Each scanline is stored as the difference
from its neighbours, by one of five filters, and is put back here.
"""
from __future__ import annotations

import struct
import zlib

SIGNATURE_LENGTH = 8
CHUNK_HEADER = ">I4s"
CHUNK_HEADER_LENGTH = 8
CHECKSUM_LENGTH = 4
HEADER_CHUNK = b"IHDR"
DATA_CHUNK = b"IDAT"
HEADER_FIELDS = ">IIBBBBB"
EIGHT_BITS = 8
RED_GREEN_BLUE = 2
NOT_INTERLACED = 0
BYTES_PER_PIXEL = 3
BYTE_VALUES = 256
HALVED = 2


def chunksOf(png: bytes) -> dict[bytes, bytes]:
    chunks: dict[bytes, bytes] = {}
    position = SIGNATURE_LENGTH
    while position < len(png):
        length, kind = struct.unpack_from(CHUNK_HEADER, png, position)
        start = position + CHUNK_HEADER_LENGTH
        chunks[kind] = chunks.get(kind, b"") + png[start:start + length]
        position = start + length + CHECKSUM_LENGTH
    return chunks


def nearestOf(left: int, above: int, aboveLeft: int) -> int:
    estimate = left + above - aboveLeft
    fromLeft, fromAbove, fromAboveLeft = abs(estimate - left), abs(estimate - above), abs(estimate - aboveLeft)
    if fromLeft <= fromAbove and fromLeft <= fromAboveLeft:
        return left
    return above if fromAbove <= fromAboveLeft else aboveLeft


def predictions(line: bytearray, above: bytes, index: int) -> tuple[int, int, int, int, int]:
    isFirstPixel = index < BYTES_PER_PIXEL
    left = 0 if isFirstPixel else line[index - BYTES_PER_PIXEL]
    aboveLeft = 0 if isFirstPixel else above[index - BYTES_PER_PIXEL]
    upward = above[index]
    return 0, left, upward, (left + upward) // HALVED, nearestOf(left, upward, aboveLeft)


def restored(filterKind: int, stored: bytes, above: bytes) -> bytes:
    line = bytearray(stored)
    for index in range(len(line)):
        line[index] = (line[index] + predictions(line, above, index)[filterKind]) % BYTE_VALUES
    return bytes(line)


def scanlines(png: bytes) -> list[bytes]:
    chunks = chunksOf(png)
    width, height, depth, colour, _, _, interlace = struct.unpack(HEADER_FIELDS, chunks[HEADER_CHUNK])
    isAsPublished = (depth, colour, interlace) == (EIGHT_BITS, RED_GREEN_BLUE, NOT_INTERLACED)
    if not isAsPublished:
        raise ValueError("The terrain tile is not an eight-bit red, green and blue image.")
    packed = zlib.decompress(chunks[DATA_CHUNK])
    stride = width * BYTES_PER_PIXEL + 1
    lines: list[bytes] = []
    above = bytes(stride - 1)
    for row in range(height):
        stored = packed[row * stride:(row + 1) * stride]
        above = restored(stored[0], stored[1:], above)
        lines.append(above)
    return lines
