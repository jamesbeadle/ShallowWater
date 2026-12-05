"""Paints the inn signs the game hangs into Assets/StreamingAssets/map/inn-signs.json, from the pictures and the
lettering drawn in docs/art/signs and the inns named in docs/map/traced/inns.json, and letters the cabin sides of the
boats named in docs/art/signs/boats.json into Assets/StreamingAssets/map/boat-lettering.json. Nobody edits those files
by hand; run this from the repository root instead.

    python3 -m tools.signs             paint every inn's two boards and letter every boat's cabin side
    python3 -m tools.signs --preview   and draw them on docs/art/inn-signs.png and docs/art/boat-lettering.png
"""
from __future__ import annotations

import argparse
import json
from pathlib import Path

from .boards import hangingBoard, nameBoard
from .cabins import cabinLettering
from .preview import writeCabinPreview, writePreview

REPOSITORY_ROOT = Path(__file__).resolve().parents[2]
ART_FOLDER = REPOSITORY_ROOT / "docs" / "art" / "signs"
TRACED_INNS = REPOSITORY_ROOT / "docs" / "map" / "traced" / "inns.json"
SIGNS_FILE = REPOSITORY_ROOT / "Assets" / "StreamingAssets" / "map" / "inn-signs.json"
PREVIEW_FILE = REPOSITORY_ROOT / "docs" / "art" / "inn-signs.png"
LETTERING_FILE = REPOSITORY_ROOT / "Assets" / "StreamingAssets" / "map" / "boat-lettering.json"
LETTERING_PREVIEW_FILE = REPOSITORY_ROOT / "docs" / "art" / "boat-lettering.png"
COMPACT_SEPARATORS = (",", ":")


def drawn(fileName: str) -> dict:
    return json.loads((ART_FOLDER / fileName).read_text(encoding="utf-8"))


def paintedSigns() -> list[dict]:
    letters = drawn("lettering.json")["letters"]
    pictures = {picture["name"]: picture for picture in drawn("pictures.json")["pictures"]}
    inns = json.loads(TRACED_INNS.read_text(encoding="utf-8"))["inns"]
    missing = [inn["name"] for inn in inns if inn["name"] not in pictures]
    if missing:
        raise SystemExit(f"No picture is drawn in docs/art/signs/pictures.json for: {', '.join(missing)}")
    return [{"name": inn["name"], "board": hangingBoard(pictures[inn["name"]]), "fascia": nameBoard(inn["name"], letters)} for inn in inns]


def letteredBoats() -> list[dict]:
    letters = drawn("lettering.json")["letters"]
    return [{"name": boat["name"], "lettering": cabinLettering(boat, letters)} for boat in drawn("boats.json")["boats"]]


def written(path: Path, listName: str, entries: list[dict]) -> None:
    body = ",\n".join(json.dumps(entry, separators=COMPACT_SEPARATORS) for entry in entries)
    path.write_text(f'{{"{listName}":[\n{body}\n]}}\n', encoding="utf-8")


def main() -> None:
    parser = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    parser.add_argument("--preview", action="store_true", help="also draw every board on docs/art/inn-signs.png")
    arguments = parser.parse_args()
    signs = paintedSigns()
    boats = letteredBoats()
    written(SIGNS_FILE, "signs", signs)
    written(LETTERING_FILE, "boats", boats)
    print(f"inn-signs: {len(signs)} signs painted")
    print(f"boat-lettering: {len(boats)} cabin sides lettered")
    if arguments.preview:
        writePreview(signs, PREVIEW_FILE)
        writeCabinPreview(boats, LETTERING_PREVIEW_FILE)
        print(f"  drawn on {PREVIEW_FILE.relative_to(REPOSITORY_ROOT)} and {LETTERING_PREVIEW_FILE.relative_to(REPOSITORY_ROOT)}")


main()
