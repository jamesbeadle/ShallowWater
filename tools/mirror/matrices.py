"""The water mirror's matrices, ported from Assets/Unity/Picture/MirrorMatrices.cs, beside stand-ins for the three
things Unity works out itself: a camera's view, its perspective, and the oblique near plane it cuts a frustum with.
"""
from __future__ import annotations

import math

import numpy

FLIPPED = -1.0
TWICE = 2.0
HALF = 0.5
UP = numpy.array([0.0, 1.0, 0.0])


def reflectionAbout(levelMetres: float) -> numpy.ndarray:
    reflection = numpy.identity(4)
    reflection[1, 1] = FLIPPED
    reflection[1, 3] = TWICE * levelMetres
    return reflection


def levelSeenThrough(worldToCamera: numpy.ndarray, levelMetres: float) -> numpy.ndarray:
    onTheLevel = (worldToCamera @ numpy.append(UP * levelMetres, 1.0))[:3]
    upward = worldToCamera[:3, :3] @ UP
    facing = upward / numpy.linalg.norm(upward)
    return numpy.append(facing, -numpy.dot(onTheLevel, facing))


def fromPictureToClip(isNearestDepthStoredAsOne: bool) -> numpy.ndarray:
    depthScale = -TWICE if isNearestDepthStoredAsOne else TWICE
    toClip = numpy.identity(4)
    toClip[0, 0] = toClip[1, 1] = TWICE
    toClip[0, 3] = toClip[1, 3] = FLIPPED
    toClip[2, 2] = depthScale
    toClip[2, 3] = -depthScale * HALF
    return toClip


def sightThrough(projection: numpy.ndarray, isNearestDepthStoredAsOne: bool) -> numpy.ndarray:
    return numpy.linalg.inv(projection) @ fromPictureToClip(isNearestDepthStoredAsOne)


def viewFrom(eye: numpy.ndarray, target: numpy.ndarray) -> numpy.ndarray:
    forward = (target - eye) / numpy.linalg.norm(target - eye)
    right = numpy.cross(UP, forward) / numpy.linalg.norm(numpy.cross(UP, forward))
    above = numpy.cross(forward, right)
    view = numpy.identity(4)
    view[:3, :3] = numpy.array([right, above, -forward])
    view[:3, 3] = -view[:3, :3] @ eye
    return view


def perspective(fieldOfViewDegrees: float, aspect: float, nearest: float, farthest: float) -> numpy.ndarray:
    focal = 1.0 / math.tan(math.radians(fieldOfViewDegrees) * HALF)
    depthRange = farthest - nearest
    return numpy.array([
        [focal / aspect, 0.0, 0.0, 0.0],
        [0.0, focal, 0.0, 0.0],
        [0.0, 0.0, -(farthest + nearest) / depthRange, -TWICE * farthest * nearest / depthRange],
        [0.0, 0.0, FLIPPED, 0.0],
    ])


def obliquely(projection: numpy.ndarray, levelInCameraSpace: numpy.ndarray) -> numpy.ndarray:
    farCorner = numpy.array([numpy.sign(levelInCameraSpace[0]), numpy.sign(levelInCameraSpace[1]), 1.0, 1.0])
    oppositeCorner = numpy.linalg.inv(projection) @ farCorner
    scaledLevel = levelInCameraSpace * (TWICE / numpy.dot(levelInCameraSpace, oppositeCorner))
    oblique = projection.copy()
    oblique[2] = scaledLevel - projection[3]
    return oblique
