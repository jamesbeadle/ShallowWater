"""The repository's .NET SDK: runs a command with the SDK global.json names, as `python3 tools/dotnet_sdk dotnet test`.

Installed by the project-process kit in every repository that builds with .NET. On Linux the SDK is Microsoft's
own, fetched once into the user's cache from packages.microsoft.com and unpacked there: nothing is installed on
the machine, no root is needed, and no setting on any Claude account or cloud environment. Elsewhere it is the
SDK the machine already has, when that satisfies global.json. Either way the command runs only when the SDK is
the right one, and its exit code is this tool's.

What is trusted is the HTTPS connection to packages.microsoft.com, which serves the feed's index, and the SHA256
the index gives for each package, which every download is checked against; the index's own signature is not
checked. Only released SDKs are fetched. The C library, ICU and OpenSSL are the machine's own.

Exit codes: the command's own; 64 when no command was given; 69 when the SDK cannot be had, and the command was
not run; 127 when the command could not be started.
"""
from __future__ import annotations

import sys
from pathlib import Path

from sdk_command import run

RUN_AS_SCRIPT = "__main__"

if __name__ == RUN_AS_SCRIPT:
    sys.exit(run(sys.argv[1:], Path.cwd()))
