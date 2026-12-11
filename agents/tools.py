"""File tools for the agents, restricted to a workspace directory."""

import os
from pathlib import Path

WORKSPACE = Path(os.getenv("AGENT_WORKSPACE", "workspace")).resolve()


def _safe(path: str) -> Path:
    """Resolve a path inside the workspace; refuse anything that escapes it."""
    resolved = (WORKSPACE / path).resolve()
    if not resolved.is_relative_to(WORKSPACE):
        raise ValueError(f"Path outside workspace: {path}")
    return resolved


def write_file(path: str, content: str) -> str:
    """Create or overwrite a file in the workspace."""
    target = _safe(path)
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(content, encoding="utf-8")
    return f"Wrote {path}"


def read_file(path: str) -> str:
    """Read a file from the workspace."""
    return _safe(path).read_text(encoding="utf-8")


def list_files() -> str:
    """List all files in the workspace, one relative path per line."""
    if not WORKSPACE.exists():
        return ""
    return "\n".join(
        str(f.relative_to(WORKSPACE)) for f in sorted(WORKSPACE.rglob("*")) if f.is_file()
    )
