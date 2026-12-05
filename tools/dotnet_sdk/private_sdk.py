"""Microsoft's SDK in a folder of the user's own cache: fetched once, then shared by every repository.

<cache>/<version>-<architecture> is the dotnet root, where <cache> is $XDG_CACHE_HOME/project-process/dotnet-sdk
(~/.cache when the variable is unset). A requirement that names one release, already unpacked, asks the network
nothing. Any other asks the feed's index which SDK is meant, and that SDK is fetched when it is not here yet.
"""
from __future__ import annotations

import os
from pathlib import Path

from feed_index import indexText
from feed_packages import packagesIn
from global_json import SdkRequirement
from sdk_fetch import fetch, oneFetchAtATime
from sdk_packages import packagesMaking, sdksOffered
from sdk_unavailable import SdkUnavailable
from sdk_version import namesOneRelease, versionSettledOn
from this_machine import DOTNET

CACHE_HOME_VARIABLE = "XDG_CACHE_HOME"
CACHE_HOME_WHEN_UNSET = Path(".cache")
FOLDER_IN_THE_CACHE = Path("project-process") / "dotnet-sdk"


def cacheFolder() -> Path:
    stated = Path(os.environ.get(CACHE_HOME_VARIABLE, ""))
    cacheHome = stated if stated.is_absolute() else Path.home() / CACHE_HOME_WHEN_UNSET
    return cacheHome / FOLDER_IN_THE_CACHE


def privateDotnetRoot(requirement: SdkRequirement, architecture: str) -> Path:
    cache = cacheFolder()
    try:
        return rootHolding(requirement, architecture, cache)
    except OSError as failure:
        raise SdkUnavailable(f"The SDK's folder in the cache, {cache}, cannot be written ({failure}).") from failure


def rootHolding(requirement: SdkRequirement, architecture: str, cache: Path) -> Path:
    named = rootOf(requirement.version, architecture, cache)
    if namesOneRelease(requirement) and isUnpacked(named):
        return named
    cache.mkdir(parents=True, exist_ok=True)
    index = indexText(architecture, cache)
    offered = packagesIn(index)
    sdks = sdksOffered(offered)
    version = versionSettledOn(requirement, list(sdks))
    root = rootOf(version, architecture, cache)
    with oneFetchAtATime(cache):
        if not isUnpacked(root):
            fetch(packagesMaking(sdks[version], offered), version, root)
    return root


def rootOf(version: str, architecture: str, cache: Path) -> Path:
    return cache / f"{version}-{architecture}"


def isUnpacked(root: Path) -> bool:
    return (root / DOTNET).is_file()
