"""Fetches the packages that make an SDK and puts the dotnet root they hold in its place in the cache.

Nothing is installed on the machine and no root user is needed: each package is downloaded, checked against the
index's SHA256 and unpacked with dpkg-deb beside the place the SDK will have. The packages lay the dotnet root
out as share/dotnet, and that folder alone is moved into place, whole, so a fetch that was cut short leaves
nothing behind to be mistaken for an SDK. One fetch runs at a time.
"""
from __future__ import annotations

import shutil
import subprocess
from contextlib import contextmanager
from pathlib import Path

from feed_packages import FeedPackage
from notices import say
from package_download import downloaded
from sdk_unavailable import SdkUnavailable
from this_machine import PACKAGE_UNPACKER

ONE_FETCH_AT_A_TIME = "fetching.lock"
BEING_FETCHED = ".fetching"
ARCHIVES = "packages"
UNPACKED = "unpacked"
DOTNET_ROOT_IN_THE_PACKAGES = "*/share/dotnet"
EXTRACTS_INTO = "--extract"
BYTES_IN_A_MEGABYTE = 1024 * 1024


@contextmanager
def oneFetchAtATime(cache: Path):
    """Holds the cache's lock while a fetch runs. fcntl is imported here because only a machine that fetches has it."""
    import fcntl

    with (cache / ONE_FETCH_AT_A_TIME).open("w") as lock:
        fcntl.flock(lock, fcntl.LOCK_EX)
        yield


def fetch(parts: list[FeedPackage], version: str, root: Path) -> None:
    megabytes = sum(part.size for part in parts) // BYTES_IN_A_MEGABYTE
    say(f"fetching Microsoft's .NET SDK {version} into {root}, once ({len(parts)} packages, {megabytes} MB).")
    building = root.with_name(root.name + BEING_FETCHED)
    shutil.rmtree(building, ignore_errors=True)
    try:
        (building / ARCHIVES).mkdir(parents=True)
        (building / UNPACKED).mkdir()
        for part in parts:
            unpack(downloaded(part, building / ARCHIVES), building / UNPACKED)
        putInPlace(rootUnpackedIn(building / UNPACKED), root)
    finally:
        shutil.rmtree(building, ignore_errors=True)


def unpack(archive: Path, folder: Path) -> None:
    try:
        subprocess.run([PACKAGE_UNPACKER, EXTRACTS_INTO, str(archive), str(folder)], capture_output=True, text=True, check=True)
    except subprocess.CalledProcessError as failure:
        raise SdkUnavailable(f"{PACKAGE_UNPACKER} could not unpack {archive.name}: {failure.stderr.strip()}") from failure
    finally:
        archive.unlink()


def rootUnpackedIn(unpacked: Path) -> Path:
    root = next(unpacked.glob(DOTNET_ROOT_IN_THE_PACKAGES), None)
    if root is None:
        raise SdkUnavailable(f"The packages unpacked without a dotnet root ({DOTNET_ROOT_IN_THE_PACKAGES}).")
    return root


def putInPlace(unpackedRoot: Path, root: Path) -> None:
    """Whatever stands at the root has no dotnet in it, or nothing would have been fetched, so it gives way."""
    shutil.rmtree(root, ignore_errors=True)
    unpackedRoot.rename(root)
