"""Settles which released SDK a requirement means, by the rules GitHub's setup-dotnet action follows.

A version reads major.minor.patch, and the hundreds of its patch are its feature band: 10.0.404 is in band 4
of 10.0. `rollForward` says how much of the named version a later SDK has to share: latestPatch its band,
latestFeature its minor, latestMinor its major and latestMajor nothing. Every other policy, and none at all,
means the named version itself. The highest SDK offered within that reach is the one, and it is never lower
than the one named.
"""
from __future__ import annotations

import re

from global_json import SdkRequirement
from sdk_unavailable import SdkUnavailable

RELEASED_VERSION = re.compile(r"([0-9]+)\.([0-9]+)\.([0-9]+)")
VERSIONS_IN_A_FEATURE_BAND = 100
PLACES_SHARED_BY_POLICY = {"latestMajor": 0, "latestMinor": 1, "latestFeature": 2, "latestPatch": 3}
EVERY_PLACE = 4


def isReleased(version: str) -> bool:
    return RELEASED_VERSION.fullmatch(version) is not None


def placesOf(version: str) -> tuple[int, int, int, int]:
    released = RELEASED_VERSION.fullmatch(version)
    if released is None:
        raise SdkUnavailable(f"{version} is not a released SDK version (major.minor.patch), and previews are not fetched.")
    major, minor, patch = (int(number) for number in released.groups())
    return (major, minor, patch // VERSIONS_IN_A_FEATURE_BAND, patch)


def namesOneRelease(requirement: SdkRequirement) -> bool:
    allowsNoStandIn = requirement.rollForward not in PLACES_SHARED_BY_POLICY
    return allowsNoStandIn and isReleased(requirement.version)


def versionSettledOn(requirement: SdkRequirement, offered: list[str]) -> str:
    named = placesOf(requirement.version)
    shared = PLACES_SHARED_BY_POLICY.get(requirement.rollForward, EVERY_PLACE)
    withinReach = [version for version in offered if placesOf(version)[:shared] == named[:shared]]
    highest = max(withinReach, key=placesOf, default=None)
    if highest is None or placesOf(highest) < named:
        raise SdkUnavailable(
            f"Microsoft's package feed offers no SDK that {requirement.statedIn} accepts: it asks for {requirement.described}."
        )
    return highest
