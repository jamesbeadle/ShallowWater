"""The one way this tool says no: the SDK the repository names cannot be had here."""
from __future__ import annotations


class SdkUnavailable(Exception):
    """Carries the sentence the person reads. When it is raised, the command was not run."""
