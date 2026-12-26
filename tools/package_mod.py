"""Build and package using the installed tML runtime, preserving the previous installed artifact."""
from pathlib import Path
import os
import hashlib
import shutil
import subprocess
import sys
import re

ROOT = Path(__file__).resolve().parents[1]
TML = Path(os.environ.get("TMLPath", r"E:\jogos\steamapps\common\tModLoader"))
MOD = ROOT / "MythicRelicsTerraria"
ARTIFACTS = ROOT / ".artifacts"
INSTALLED = Path.home() / "Documents/My Games/Terraria/tModLoader/Mods/MythicRelicsTerraria.tmod"
VERSION = re.search(r"^version\s*=\s*(\S+)", (MOD / "build.txt").read_text(encoding="utf-8"), re.M).group(1)


def main():
    ARTIFACTS.mkdir(exist_ok=True)
    if INSTALLED.exists():
        digest = hashlib.sha256(INSTALLED.read_bytes()).hexdigest()
        backup = ARTIFACTS / ("MythicRelicsTerraria-before-" + digest[:12] + ".tmod")
        if not backup.exists():
            shutil.copy2(INSTALLED, backup)
        print("Previous artifact preserved:", backup, flush=True)
    commands = [
        (["dotnet", "build", str(MOD / "MythicRelicsTerraria.csproj"), "-p:BuildMod=false", "--nologo"], ROOT),
        ([str(TML / "dotnet/dotnet.exe"), "tModLoader.dll", "-server", "-build", str(MOD),
          "-eac", str(MOD / "bin/Debug/net8.0/MythicRelicsTerraria.dll")], TML),
    ]
    with (ARTIFACTS / "package-core.log").open("w", encoding="utf-8") as log:
        for command, cwd in commands:
            result = subprocess.run(command, cwd=cwd, text=True, encoding="utf-8", errors="replace",
                                    capture_output=True, timeout=180)
            output = result.stdout + result.stderr
            log.write(output); log.flush(); print(output, flush=True)
            if result.returncode:
                return result.returncode
    if not INSTALLED.exists():
        raise RuntimeError("tML did not produce the expected installed artifact")
    destination = ARTIFACTS / f"MythicRelicsTerraria-{VERSION}.tmod"
    shutil.copy2(INSTALLED, destination)
    print("PACKAGED", destination, "SHA256", hashlib.sha256(destination.read_bytes()).hexdigest())
    return 0


if __name__ == "__main__":
    sys.exit(main())
