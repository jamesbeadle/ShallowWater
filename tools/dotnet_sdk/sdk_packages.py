"""Which SDKs the feed offers, and the packages that together make one of them.

An SDK package depends on the runtime, the targeting packs and the host it was built with, each at a minimum
version. The lowest version that meets the minimum is the one taken, because that is the runtime Microsoft
bundles with that SDK everywhere else, GitHub's runners included. Packages Microsoft does not ship (the C
library, ICU, OpenSSL) are the machine's own and are left alone.
"""
from __future__ import annotations

import re

from feed_packages import FeedPackage, Offered, orderOf
from sdk_unavailable import SdkUnavailable
from sdk_version import isReleased

SDK_PACKAGE = re.compile(r"^dotnet-sdk-[0-9]+\.[0-9]+$")
DEPENDENCY = re.compile(r"^\s*([a-z0-9.+-]+)\s*(?:\(\s*([<>=]+)\s*([^)\s]+)\s*\))?")
DEBIAN_REVISION_SEPARATOR = "-"
CLAUSE_SEPARATOR = ","
ALTERNATIVE_SEPARATOR = "|"
NOT_A_DEPENDENCY = (None, None, None)
ANY_VERSION = None
AT_LEAST = ">="
RELATIONS_SETTLED_HERE = (ANY_VERSION, AT_LEAST)


def sdksOffered(offered: Offered) -> dict[str, FeedPackage]:
    sdkPackages = [package for name in offered if SDK_PACKAGE.match(name) for package in offered[name]]
    sdks: dict[str, FeedPackage] = {}
    for package in sorted(sdkPackages, key=lambda package: package.order):
        release = package.version.split(DEBIAN_REVISION_SEPARATOR)[0]
        if isReleased(release):
            sdks[release] = package
    return sdks


def packagesMaking(sdk: FeedPackage, offered: Offered) -> list[FeedPackage]:
    chosen = {sdk.name: sdk}
    pending = [sdk]
    while pending:
        for needed in microsoftDependenciesOf(pending.pop(), offered):
            current = chosen.get(needed.name)
            if current is None or needed.order > current.order:
                chosen[needed.name] = needed
                pending.append(needed)
    return list(chosen.values())


def microsoftDependenciesOf(package: FeedPackage, offered: Offered) -> list[FeedPackage]:
    needed = []
    for clause in package.dependsOn.split(CLAUSE_SEPARATOR):
        firstAlternative = clause.split(ALTERNATIVE_SEPARATOR)[0]
        stated = DEPENDENCY.match(firstAlternative)
        name, relation, minimum = stated.groups() if stated else NOT_A_DEPENDENCY
        if name not in offered:
            continue
        if relation not in RELATIONS_SETTLED_HERE:
            raise SdkUnavailable(f"{package.name} {package.version} depends on {clause.strip()}, which this tool cannot settle.")
        needed.append(lowestMeeting(offered[name], minimum, package))
    return needed


def lowestMeeting(candidates: list[FeedPackage], minimum: str | None, neededBy: FeedPackage) -> FeedPackage:
    ascending = sorted(candidates, key=lambda candidate: candidate.order)
    if minimum is None:
        return ascending[-1]
    floor = orderOf(minimum)
    meeting = [candidate for candidate in ascending if candidate.order[: len(floor)] >= floor]
    if not meeting:
        raise SdkUnavailable(
            f"The feed offers no {ascending[-1].name} at {minimum} or later, which {neededBy.name} {neededBy.version} needs."
        )
    return meeting[0]
