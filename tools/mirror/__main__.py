"""Shows that the water mirror's matrices do what the water shader counts on. Run it from the repository root:

    python3 -m tools.mirror

A point above the water lands in the mirror's picture where the helm camera sees its mirror image, a point under the
water is cut away, and the distance kept in the mirror's depth comes back out, whichever way a platform stores depth.
"""
from __future__ import annotations

import sys

import numpy

from .matrices import HALF, levelSeenThrough, obliquely, perspective, reflectionAbout, sightThrough, viewFrom

WATER_LEVEL = 0.0
DRAWN_BELOW_THE_LEVEL = 0.03
EYE = numpy.array([3.0, 2.4, -16.0])
LOOKING_AT = numpy.array([0.0, 1.2, 0.0])
ABOVE_THE_WATER = [numpy.array(point) for point in ([4.0, 0.4, 9.0], [-7.0, 6.0, 30.0], [1.0, 1.1, 2.0], [-40.0, 14.0, 400.0])]
UNDER_THE_WATER = [numpy.array(point) for point in ([4.0, -0.3, 9.0], [0.0, -0.9, 0.0], [-7.0, -0.05, 30.0])]
CLOSE = 1e-6

HELM_VIEW = viewFrom(EYE, LOOKING_AT)
HELM_PROJECTION = perspective(50.0, 16.0 / 9.0, 0.3, 3000.0)
REFLECTION = reflectionAbout(WATER_LEVEL)
MIRROR_VIEW = HELM_VIEW @ REFLECTION
MIRROR_PROJECTION = obliquely(HELM_PROJECTION, levelSeenThrough(MIRROR_VIEW, WATER_LEVEL - DRAWN_BELOW_THE_LEVEL))


def clipPlace(projection: numpy.ndarray, view: numpy.ndarray, point: numpy.ndarray) -> numpy.ndarray:
    clip = projection @ view @ numpy.append(point, 1.0)
    return clip[:3] / clip[3]


def mirrorsAcrossTheWater(point: numpy.ndarray) -> bool:
    mirrored = (REFLECTION @ numpy.append(point, 1.0))[:3]
    return numpy.allclose(mirrored, point * numpy.array([1.0, -1.0, 1.0]), atol=CLOSE)


def landsOnItsMirrorImage(point: numpy.ndarray) -> bool:
    inTheMirror = clipPlace(MIRROR_PROJECTION, MIRROR_VIEW, point)
    mirrored = (REFLECTION @ numpy.append(point, 1.0))[:3]
    throughTheWater = clipPlace(HELM_PROJECTION, HELM_VIEW, mirrored)
    return numpy.allclose(inTheMirror[:2], throughTheWater[:2], atol=CLOSE) and abs(inTheMirror[2]) <= 1.0


def isCutAway(point: numpy.ndarray) -> bool:
    return clipPlace(MIRROR_PROJECTION, MIRROR_VIEW, point)[2] < -1.0


def depthComesBack(point: numpy.ndarray, isNearestDepthStoredAsOne: bool) -> bool:
    inTheMirror = clipPlace(MIRROR_PROJECTION, MIRROR_VIEW, point)
    stored = (1.0 - inTheMirror[2]) * HALF if isNearestDepthStoredAsOne else (inTheMirror[2] + 1.0) * HALF
    pictured = numpy.array([(inTheMirror[0] + 1.0) * HALF, (inTheMirror[1] + 1.0) * HALF, stored, 1.0])
    seen = sightThrough(MIRROR_PROJECTION, isNearestDepthStoredAsOne) @ pictured
    trueDepth = -(MIRROR_VIEW @ numpy.append(point, 1.0))[2]
    return abs(-seen[2] / seen[3] - trueDepth) < trueDepth * CLOSE + CLOSE


def findings() -> dict[str, bool]:
    return {
        "points mirror across the water": all(mirrorsAcrossTheWater(point) for point in ABOVE_THE_WATER),
        "points above the water land on their mirror image": all(landsOnItsMirrorImage(point) for point in ABOVE_THE_WATER),
        "points under the water are cut away": all(isCutAway(point) for point in UNDER_THE_WATER),
        "depth comes back, nearest stored as one": all(depthComesBack(point, True) for point in ABOVE_THE_WATER),
        "depth comes back, nearest stored as nought": all(depthComesBack(point, False) for point in ABOVE_THE_WATER),
    }


def main() -> int:
    found = findings()
    for finding, holds in found.items():
        print(("holds  " if holds else "FAILS  ") + finding)
    return 0 if all(found.values()) else 1


sys.exit(main())
