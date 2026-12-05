"""Downloads one package from the feed, and keeps it only when it is the package the index describes."""
from __future__ import annotations

import hashlib
import urllib.request
from pathlib import Path

from feed_index import FAILS_TO_ARRIVE, SECONDS_TO_WAIT_FOR_THE_FEED, addressOf
from feed_packages import FeedPackage
from sdk_unavailable import SdkUnavailable

BYTES_READ_AT_A_TIME = 1024 * 1024
NOTHING_MORE = b""


def downloaded(package: FeedPackage, folder: Path) -> Path:
    address = addressOf(package.filename)
    archive = folder / Path(package.filename).name
    try:
        digest = savedWithDigest(address, archive)
    except FAILS_TO_ARRIVE as failure:
        raise SdkUnavailable(f"{address} could not be downloaded ({failure}).") from failure
    if digest != package.sha256:
        received = archive.stat().st_size
        archive.unlink()
        raise SdkUnavailable(
            f"{address} arrived as {received} bytes with SHA256 {digest}, and the feed's index says "
            f"{package.size} bytes with SHA256 {package.sha256}. It was not unpacked."
        )
    return archive


def savedWithDigest(address: str, archive: Path) -> str:
    digest = hashlib.sha256()
    with urllib.request.urlopen(address, timeout=SECONDS_TO_WAIT_FOR_THE_FEED) as response, archive.open("wb") as file:
        for chunk in iter(lambda: response.read(BYTES_READ_AT_A_TIME), NOTHING_MORE):
            digest.update(chunk)
            file.write(chunk)
    return digest.hexdigest()
