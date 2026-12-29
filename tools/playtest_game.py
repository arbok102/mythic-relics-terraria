"""Run real graphical clients against a disposable loopback server. No production saves."""
from pathlib import Path
import json
import os
import shutil
import subprocess
import sys
import time
import hashlib
import re
from package_mod import VERSION

ROOT = Path(__file__).resolve().parents[1]
TML = Path(os.environ.get('TMLPath', r'E:\jogos\steamapps\common\tModLoader'))
RUN_SUFFIX = os.environ.get('MYTHIC_PLAYTEST_RUN','')
assert re.fullmatch(r'[-A-Za-z0-9_]{0,40}', RUN_SUFFIX), 'Invalid test run label'
AREA = ROOT / ('.artifacts/playtest-' + VERSION.replace('.','') + ('-'+RUN_SUFFIX if RUN_SUFFIX else ''))
DOTNET = str(TML / 'dotnet/dotnet.exe')
PORT = 17889

def launch(role, args):
    directory = AREA / role
    directory.mkdir(parents=True, exist_ok=True)
    (directory / 'command.json').write_text('{"id":0,"op":"snapshot"}', encoding='utf-8')
    if role != 'server':
        local_mods = directory / 'Mods'; local_mods.mkdir(exist_ok=True)
        for mod in ['MythicRelicsTerraria', 'PlaytestHarness']:
            source=(AREA/'build/Mods' if role=='solo' and mod=='PlaytestHarness' else AREA/'Mods')/(mod+'.tmod'); destination=local_mods/(mod+'.tmod')
            if not destination.exists() or hashlib.sha256(source.read_bytes()).digest()!=hashlib.sha256(destination.read_bytes()).digest():
                shutil.copy2(source,destination)
        (local_mods / 'enabled.json').write_text('["MythicRelicsTerraria","PlaytestHarness"]')
    config_source = Path.home() / 'Documents/My Games/Terraria/tModLoader/config.json'
    config = json.loads(config_source.read_text(encoding='utf-8')) if config_source.exists() else {}
    width,height=(1600,900) if role=='client-b' else (960,720) if role=='solo' else (1280,720)
    config.update(Fullscreen=False, WindowBorderless=False, WindowMaximized=False, DisplayWidth=width,
        DisplayHeight=height, VolumeMusic=0.0, VolumeSound=0.0, VolumeAmbient=0.0, AutoPause=False,
        GraphicsQuality=0, BackgroundEnabled=False, FrameSkipMode=0)
    (directory / 'config.json').write_text(json.dumps(config), encoding='utf-8')
    player_file = directory / 'Players' / ('MythicA.plr' if role == 'client-a' else 'MythicB.plr')
    if role in {'client-a','client-b'} and player_file.exists():
        args = args + ['-join','127.0.0.1','-port',str(PORT),'-player',str(player_file)]
    command = [DOTNET, 'tModLoader.dll', '-nosteam', '-tmlsavedirectory', str(directory),
        '-modpath', str(directory/'Mods' if role=='solo' else AREA/'Mods'), '-mythicplaytest', role] + args
    with (directory / 'process.log').open('w', encoding='utf-8') as log:
        process = subprocess.Popen(command, cwd=TML, stdin=subprocess.DEVNULL, stdout=log, stderr=subprocess.STDOUT,
            creationflags=subprocess.CREATE_NO_WINDOW if os.name == 'nt' else 0)
    state_path = AREA / 'processes.json'
    state = json.loads(state_path.read_text()) if state_path.exists() else {}
    state[role] = {'pid':process.pid,'command':command,'started':time.time()}
    state_path.write_text(json.dumps(state, indent=2), encoding='utf-8')
    print('STARTED', role, process.pid)

def main():
    mode = sys.argv[1]
    if mode == 'server':
        mods = AREA / 'Mods'; mods.mkdir(parents=True, exist_ok=True)
        shutil.copy2(ROOT / ('.artifacts/MythicRelicsTerraria-' + VERSION + '.tmod'), mods / 'MythicRelicsTerraria.tmod')
        if not (mods / 'PlaytestHarness.tmod').exists():
            shutil.copy2(AREA / 'build/Mods/PlaytestHarness.tmod', mods / 'PlaytestHarness.tmod')
        assert (mods / 'PlaytestHarness.tmod').exists()
        (mods / 'enabled.json').write_text('["MythicRelicsTerraria","PlaytestHarness"]')
        worlds = AREA / 'server/Worlds'; worlds.mkdir(parents=True, exist_ok=True)
        for extension in ['wld','twld']:
            target = worlds / ('Playtest.' + extension)
            if not target.exists(): shutil.copy2(ROOT / ('.artifacts/headless/Worlds/MythicCoreRegression.' + extension), target)
        config = AREA / 'serverconfig.txt'
        config.write_text(f'maxplayers=4\nport={PORT}\nupnp=0\nlanguage=en-US\n', encoding='utf-8')
        launch('server', ['-server','-noupnp','-ip','127.0.0.1','-port',str(PORT),'-maxplayers','4',
            '-config',str(config),'-world',str(worlds / 'Playtest.wld'),'-banlist',str(AREA / 'banlist.txt')])
    elif mode in {'client-a','client-b'}:
        name = 'MythicA' if mode == 'client-a' else 'MythicB'
        launch(mode, ['-width',str(1600 if mode=='client-b' else 1280),'-height',str(900 if mode=='client-b' else 720)])
    elif mode == 'solo':
        for folder in ['Worlds']:
            destination = AREA / 'solo' / folder; destination.mkdir(parents=True, exist_ok=True)
            for path in (AREA / 'server' / folder).iterdir():
                if path.is_file(): shutil.copy2(path, destination / path.name)
        launch('solo', ['-width','960','-height','720'])
    elif mode == 'command':
        role = sys.argv[2]; data = json.loads(sys.argv[3]); directory = AREA / role
        old = directory / 'command.json'
        previous = json.loads(old.read_text())['id'] if old.exists() else 0
        data['id'] = previous + 1; old.write_text(json.dumps(data), encoding='utf-8')
        print('COMMAND', role, data['id'], data['op'])
    elif mode == 'status':
        for role in ['server','solo','client-a','client-b']:
            directory = AREA / role; heartbeat = directory / 'heartbeat.json'
            if heartbeat.exists():
                info = json.loads(heartbeat.read_text()); print(role, 'ticks',info['ticks'],'rendered',info['rendered'],
                    'players',[(p['name'],p['ready'],p['equipped']) for p in info['players']])
            result = directory / 'result.json'
            if result.exists():
                info = json.loads(result.read_text()); print('RESULT',role,info['id'],'checks',len(info['checks']),
                    'failures',[check for check in info['checks'] if not check['ok']])
            progress = directory / 'batch-progress.json'
            if progress.exists(): print('BATCH',role,progress.read_text())
    else: raise ValueError(mode)

if __name__ == '__main__': main()
