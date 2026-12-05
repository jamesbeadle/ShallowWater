"""Reads the SDK a repository names in its global.json: the version, and how far a later one may stand in for it."""
from __future__ import annotations

import json
from dataclasses import dataclass
from pathlib import Path

from sdk_unavailable import SdkUnavailable

GLOBAL_JSON = "global.json"
ENCODING_WITH_OPTIONAL_MARK = "utf-8-sig"
ROLL_FORWARD_NOT_STATED = "not stated"


@dataclass(frozen=True)
class SdkRequirement:
    version: str
    rollForward: str
    statedIn: Path

    @property
    def folder(self) -> Path:
        return self.statedIn.parent

    @property
    def described(self) -> str:
        return f".NET SDK {self.version} (rollForward: {self.rollForward})"


def globalJsonAbove(folder: Path) -> Path | None:
    for candidate in [folder, *folder.parents]:
        statement = candidate / GLOBAL_JSON
        if statement.is_file():
            return statement
    return None


def requirementAbove(folder: Path) -> SdkRequirement:
    statement = globalJsonAbove(folder.resolve())
    if statement is None:
        raise SdkUnavailable(
            f"There is no {GLOBAL_JSON} in {folder} or above it, so nothing says which .NET SDK this repository builds with."
        )
    sdk = sdkNamedIn(statement)
    version = sdk.get("version")
    if not isinstance(version, str):
        raise SdkUnavailable(f"{statement} names no SDK version (sdk.version).")
    return SdkRequirement(version, str(sdk.get("rollForward", ROLL_FORWARD_NOT_STATED)), statement)


def sdkNamedIn(statement: Path) -> dict:
    try:
        document = json.loads(statement.read_text(encoding=ENCODING_WITH_OPTIONAL_MARK))
    except (OSError, ValueError) as failure:
        raise SdkUnavailable(
            f"{statement} cannot be read as plain JSON, without comments or trailing commas ({failure})."
        ) from failure
    sdk = document.get("sdk") if isinstance(document, dict) else None
    return sdk if isinstance(sdk, dict) else {}
