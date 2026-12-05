"""Where Microsoft's packages cannot be fetched and unpacked, the SDK is the one the machine already has.

That is macOS, Windows, and a Linux with no dpkg-deb or with a processor the feed has no packages for. `dotnet`
reads global.json itself, so asking it for its version from the folder that holds global.json is asking whether
it has an SDK the repository accepts.
"""
from __future__ import annotations

import shutil
import subprocess

from global_json import SdkRequirement
from sdk_unavailable import SdkUnavailable
from this_machine import DOTNET

ASKS_ITS_VERSION = "--version"
CANNOT_ANSWER = (subprocess.CalledProcessError, OSError)
WHERE_EVERY_SDK_IS = "https://dotnet.microsoft.com/download/dotnet"


def confirmInstalledSdkFor(requirement: SdkRequirement) -> None:
    dotnet = shutil.which(DOTNET)
    if dotnet is None:
        raise SdkUnavailable(f"No {DOTNET} is installed on this machine. {howToInstall(requirement)}")
    try:
        subprocess.run([dotnet, ASKS_ITS_VERSION], cwd=requirement.folder, capture_output=True, check=True)
    except CANNOT_ANSWER as failure:
        raise SdkUnavailable(
            f"The {DOTNET} at {dotnet} has no SDK that {requirement.statedIn} accepts. {howToInstall(requirement)}"
        ) from failure


def howToInstall(requirement: SdkRequirement) -> str:
    return f"Install Microsoft's {requirement.described} from {WHERE_EVERY_SDK_IS}."
