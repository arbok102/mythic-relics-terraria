"""Read actual tML HJSON with the Hjson assembly already supplied by tML."""
from pathlib import Path
import os
import json
import subprocess

ROOT = Path(__file__).resolve().parents[1]
TML = Path(os.environ.get("TMLPath", r"E:\jogos\steamapps\common\tModLoader"))
_built = False


def load_locale(path):
    global _built
    if not _built:
        result = subprocess.run(["dotnet", "build", str(ROOT / "Tests/CoreTests/CoreTests.csproj"), "--nologo"],
                                capture_output=True, text=True, timeout=120)
        if result.returncode:
            raise RuntimeError(result.stdout + result.stderr)
        _built = True
    result = subprocess.run([str(TML / "dotnet/dotnet.exe"), str(ROOT / "Tests/CoreTests/bin/Debug/net8.0/CoreTests.dll"),
                             "--hjson", str(path)], capture_output=True, text=True, encoding="utf-8", timeout=30)
    if result.returncode:
        raise RuntimeError(result.stdout + result.stderr)
    return json.loads(result.stdout)
