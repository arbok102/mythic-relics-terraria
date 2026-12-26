"""Load the packaged mod in a disposable loopback server and exercise real tML APIs.

Does not start a graphical client or touch production saves/configs. This is not a multiplayer gameplay test.
"""
from pathlib import Path
import os
import queue
import shutil
import subprocess
import sys
import threading
import time
from package_mod import VERSION

ROOT = Path(__file__).resolve().parents[1]
TML = Path(os.environ.get("TMLPath", r"E:\jogos\steamapps\common\tModLoader"))
AREA = ROOT / ".artifacts/headless"


def main():
    mods = AREA / "Mods"
    mods.mkdir(parents=True, exist_ok=True)
    shutil.copy2(ROOT / f".artifacts/MythicRelicsTerraria-{VERSION}.tmod", mods / "MythicRelicsTerraria.tmod")
    (mods / "enabled.json").write_text('["MythicRelicsTerraria"]', encoding="utf-8")
    config = AREA / "serverconfig.txt"
    config.write_text("maxplayers=2\nport=17879\nupnp=0\nlanguage=en-US\n", encoding="utf-8")
    command = [str(TML / "dotnet/dotnet.exe"), "tModLoader.dll", "-server", "-nosteam",
               "-noupnp", "-ip", "127.0.0.1", "-port", "17879", "-maxplayers", "2",
               "-tmlsavedirectory", str(AREA), "-modpath", str(mods), "-config", str(config),
               "-world", str(AREA / "Worlds/MythicCoreRegression.wld"), "-autocreate", "1",
               "-worldname", "MythicCoreRegression", "-seed", "MythicCoreRegression",
               "-banlist", str(AREA / "banlist.txt"), "-lang", "en-US", "-mythicselftest"]
    process = subprocess.Popen(command, cwd=TML, stdin=subprocess.PIPE, stdout=subprocess.PIPE,
                               stderr=subprocess.STDOUT, text=True, encoding="utf-8", errors="replace",
                               creationflags=subprocess.CREATE_NO_WINDOW if os.name == "nt" else 0)
    lines = queue.Queue()
    log_path = AREA / "headless-check.log"

    def capture():
        with log_path.open("w", encoding="utf-8") as log:
            for line in process.stdout:
                log.write(line); log.flush(); lines.put(line)
        lines.put(None)

    threading.Thread(target=capture, daemon=True).start()
    deadline = time.monotonic() + 240
    passed = failed = started = False
    try:
        while time.monotonic() < deadline:
            try:
                line = lines.get(timeout=1)
            except queue.Empty:
                if process.poll() is not None:
                    break
                continue
            if line is None:
                break
            if any(token in line for token in ("Loading", "ModLoader", "Mythic", "Server started", "Listening", "MYTHIC_CHECK", "Error", "Exception")):
                print(line.strip(), flush=True)
            if "MYTHIC_CHECK_OK" in line:
                passed = True
            if "Server started" in line:
                started = True
            if "MYTHIC_CHECK_FAIL" in line:
                failed = True
            if (passed and started) or failed:
                break
        if process.poll() is None:
            process.kill(); process.wait(timeout=10)
        # Stop only this disposable server after the explicit verdict. Windows headless console input is unavailable.
        if not passed or not started or failed:
            print("HEADLESS_FAILED", "passed", passed, "exit", process.returncode, "log", log_path)
            return 1
        print("HEADLESS_OK", log_path, flush=True)
        return 0
    finally:
        if process.poll() is None:
            process.kill(); process.wait(timeout=10)


if __name__ == "__main__":
    sys.exit(main())
