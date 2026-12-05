"""What this machine can do: fetch Microsoft's packages and unpack them, or only run the SDK it already has."""
from __future__ import annotations

import platform
import shutil
import sys

LINUX = "linux"
DOTNET = "dotnet"
PACKAGE_UNPACKER = "dpkg-deb"
DEBIAN_ARCHITECTURES = {"x86_64": "amd64", "aarch64": "arm64"}


def debianArchitecture() -> str | None:
    """The feed's name for this machine's processor, or None where its packages cannot be fetched and unpacked."""
    isLinux = sys.platform.startswith(LINUX)
    canUnpack = shutil.which(PACKAGE_UNPACKER) is not None
    if not (isLinux and canUnpack):
        return None
    return DEBIAN_ARCHITECTURES.get(platform.machine())
