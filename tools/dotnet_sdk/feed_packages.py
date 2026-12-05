"""The packages Microsoft's feed offers, read from the text of its index."""
from __future__ import annotations

import re
from dataclasses import dataclass

from sdk_unavailable import SdkUnavailable

STANZA_SEPARATOR = "\n\n"
FIELD = re.compile(r"^([A-Za-z0-9-]+): (.*)$", re.MULTILINE)
SHIPPED_BY_MICROSOFT = re.compile(r"^(dotnet|aspnetcore|netstandard)-")
NUMBER = re.compile(r"[0-9]+")


@dataclass(frozen=True)
class FeedPackage:
    name: str
    version: str
    dependsOn: str
    filename: str
    size: int
    sha256: str

    @property
    def order(self) -> list[int]:
        return orderOf(self.version)


Offered = dict[str, list[FeedPackage]]


def orderOf(version: str) -> list[int]:
    return [int(number) for number in NUMBER.findall(version)]


def packagesIn(indexText: str) -> Offered:
    offered: Offered = {}
    for stanza in indexText.split(STANZA_SEPARATOR):
        fields = dict(FIELD.findall(stanza))
        name = fields.get("Package", "")
        if SHIPPED_BY_MICROSOFT.match(name):
            offered.setdefault(name, []).append(packageOf(fields))
    return offered


def packageOf(fields: dict[str, str]) -> FeedPackage:
    try:
        return FeedPackage(
            name=fields["Package"],
            version=fields["Version"],
            dependsOn=fields.get("Depends", ""),
            filename=fields["Filename"],
            size=int(fields["Size"]),
            sha256=fields["SHA256"],
        )
    except (KeyError, ValueError) as failure:
        raise SdkUnavailable(f"The feed's index describes {fields.get('Package')} without a usable {failure}.") from failure
