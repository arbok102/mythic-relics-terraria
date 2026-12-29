"""Compile the separate harness completely before packaging its assembly."""
from pathlib import Path
import shutil
import subprocess
import sys
from playtest_game import ROOT, TML, AREA, DOTNET

def main():
    harness=ROOT/'Tests/PlaytestHarness'
    subprocess.run(['dotnet','build',str(harness/'PlaytestHarness.csproj'),'-p:BuildMod=false','--nologo'],cwd=ROOT,check=True)
    subprocess.run([DOTNET,'tModLoader.dll','-server','-nosteam','-tmlsavedirectory',str(AREA/'build'),
        '-build',str(harness),'-eac',str(harness/'bin/Debug/net8.0/PlaytestHarness.dll')],cwd=TML,check=True)
    (AREA/'Mods').mkdir(parents=True,exist_ok=True)
    if '--stage-only' not in sys.argv:shutil.copy2(AREA/'build/Mods/PlaytestHarness.tmod',AREA/'Mods/PlaytestHarness.tmod')
    print('PLAYTEST_HARNESS_PACKAGED',flush=True)

if __name__=='__main__':main()
