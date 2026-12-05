"""Runs a command with the SDK the repository names: Microsoft's own where it can be fetched, the machine's elsewhere.

The command's environment is the caller's. Where the SDK is the private one, DOTNET_ROOT names it and it leads
the PATH; every DOTNET_ROOT the caller had is dropped, because one written for a single processor would outrank
ours; and NuGet keeps its packages in the cache beside the SDK, so nothing another SDK restored earlier can
reach a restore or a lock file. The command is run only when the SDK is the right one.
"""
from __future__ import annotations

import os
import subprocess
from pathlib import Path

from global_json import requirementAbove
from installed_sdk import confirmInstalledSdkFor
from notices import say
from private_sdk import cacheFolder, privateDotnetRoot
from sdk_unavailable import SdkUnavailable
from this_machine import debianArchitecture

USAGE = "usage: python3 tools/dotnet_sdk <command> [arguments], for example: python3 tools/dotnet_sdk dotnet test"
USAGE_EXIT = 64
SDK_UNAVAILABLE_EXIT = 69
COMMAND_NOT_STARTED_EXIT = 127
DOTNET_ROOT = "DOTNET_ROOT"
PATH = "PATH"
NUGET_PACKAGES = "NUGET_PACKAGES"
NUGET_PACKAGES_IN_THE_CACHE = "nuget-packages"
SET_UNLESS_THE_CALLER_SET_THEM = {"DOTNET_NOLOGO": "1", "DOTNET_CLI_TELEMETRY_OPTOUT": "1"}


def run(command: list[str], folder: Path) -> int:
    if not command:
        say(USAGE)
        return USAGE_EXIT
    try:
        environment = environmentFor(folder)
    except SdkUnavailable as refusal:
        say(f"{refusal} The command was not run.")
        return SDK_UNAVAILABLE_EXIT
    return exitCodeOf(command, folder, environment)


def environmentFor(folder: Path) -> dict[str, str]:
    requirement = requirementAbove(folder)
    environment = {**SET_UNLESS_THE_CALLER_SET_THEM, **os.environ}
    architecture = debianArchitecture()
    if architecture is None:
        confirmInstalledSdkFor(requirement)
        return environment
    return withPrivateSdk(environment, privateDotnetRoot(requirement, architecture))


def withPrivateSdk(environment: dict[str, str], dotnetRoot: Path) -> dict[str, str]:
    callersPath = environment.get(PATH, os.defpath)
    kept = {name: value for name, value in environment.items() if not name.startswith(DOTNET_ROOT)}
    kept[DOTNET_ROOT] = str(dotnetRoot)
    kept[PATH] = os.pathsep.join([str(dotnetRoot), callersPath])
    kept.setdefault(NUGET_PACKAGES, str(cacheFolder() / NUGET_PACKAGES_IN_THE_CACHE))
    return kept


def exitCodeOf(command: list[str], folder: Path, environment: dict[str, str]) -> int:
    try:
        finished = subprocess.run(command, cwd=folder, env=environment, check=False)
    except OSError as failure:
        say(f"{command[0]} could not be started ({failure}).")
        return COMMAND_NOT_STARTED_EXIT
    return finished.returncode
