"""What the tool itself has to say goes to standard error under its own name, so a command's output stays the command's."""
from __future__ import annotations

import sys

SAID_BY = "dotnet_sdk"


def say(sentence: str) -> None:
    sys.stderr.write(f"{SAID_BY}: {sentence}\n")
