"""Microsoft's own package feed for Debian: the one Microsoft source a Claude cloud session reaches as it comes.

The feed's index names every package it offers with its version, what it depends on, where it is and its
SHA256. A copy of the index is kept in the cache for an hour, so most commands ask the network nothing, and a
copy that cannot be refreshed is still used, with a line saying so.
"""
from __future__ import annotations

import gzip
import time
import urllib.request
import zlib
from http.client import HTTPException
from pathlib import Path

from notices import say
from sdk_unavailable import SdkUnavailable

MICROSOFT_FEED = "https://packages.microsoft.com/debian/12/prod"
INDEX_OF_ARCHITECTURE = "dists/bookworm/main/binary-{architecture}/Packages.gz"
INDEX_KEPT_AS = "packages-offered-{architecture}.txt"
INDEX_FRESH_FOR_SECONDS = 60 * 60
SECONDS_TO_WAIT_FOR_THE_FEED = 60
NOT_YET_WHOLE = ".part"
FAILS_TO_ARRIVE = (OSError, HTTPException)
ARRIVES_BROKEN = (EOFError, zlib.error, UnicodeError)


def addressOf(path: str) -> str:
    return f"{MICROSOFT_FEED}/{path}"


def indexText(architecture: str, cache: Path) -> str:
    kept = cache / INDEX_KEPT_AS.format(architecture=architecture)
    if not isFresh(kept):
        refreshOrKeep(kept, addressOf(INDEX_OF_ARCHITECTURE.format(architecture=architecture)))
    return kept.read_text(encoding="utf-8")


def isFresh(kept: Path) -> bool:
    if not kept.exists():
        return False
    keptAt = kept.stat().st_mtime
    return time.time() - keptAt < INDEX_FRESH_FOR_SECONDS


def refreshOrKeep(kept: Path, address: str) -> None:
    try:
        refresh(kept, address)
    except (*FAILS_TO_ARRIVE, *ARRIVES_BROKEN) as failure:
        if not kept.exists():
            raise SdkUnavailable(f"Microsoft's package feed cannot be read at {address} ({failure}).") from failure
        say(f"{address} cannot be read ({failure}); using the list of packages kept earlier.")


def refresh(kept: Path, address: str) -> None:
    with urllib.request.urlopen(address, timeout=SECONDS_TO_WAIT_FOR_THE_FEED) as response:
        text = gzip.decompress(response.read()).decode("utf-8")
    arriving = kept.with_name(kept.name + NOT_YET_WHOLE)
    arriving.write_text(text, encoding="utf-8")
    arriving.replace(kept)
