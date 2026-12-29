"""Real single-player smoke checks, native UI handlers and native crafting."""
import json
import re
import time
from check_playtest import AREA, request, result, send, read, check, checks, player, item

def main():
    deadline=time.monotonic()+240
    started=read(AREA/'processes.json')['solo']['started']
    while time.monotonic()<deadline:
        state=read(AREA/'solo/heartbeat.json')
        if state and (AREA/'solo/heartbeat.json').stat().st_mtime>=started and time.time()-(AREA/'solo/heartbeat.json').stat().st_mtime<10 and state['mode']==0 and state['rendered']>0 and state['players']:break
        time.sleep(1)
    else:raise TimeoutError('Single-player client did not enter the disposable world')
    check(state['mode']==0 and state['rendered']>0,'solo:real_graphical_single_player')
    request('solo',op='combat')
    result('solo',send('solo',op='batch'),timeout=300)
    saved=read(AREA/'solo/result.json')
    (AREA/'solo-batch.json').write_text(json.dumps(saved,indent=2),encoding='utf-8')
    check(len(saved['checks'])==384,'solo:all_128_equipment_and_textures')
    check(any(target['hits']>0 for target in saved['state']['targets']),'solo:native_combat_hits',saved['state']['targets'])
    interfaces=['Journal','Effects','HermesBoots','BrokkBracelet','FlamingGoldenEyes','SeshatSeal','TartarusSeed','GilgameshBelt','LokiCrown','DioscuriBond','TsukumogamiArmor','TsukumogamiSword','CreationAuthority']
    for relic in interfaces:
        request('solo',op='close')
        state=request('solo',op='ui',relic=relic,capture='ui-'+relic)
        visible=[menu for menu in state['menus'] if menu['visible']]
        check(len(visible)==1,'solo:menu_'+relic)
        for menu in visible:
            x,y,width,height=[int(n) for n in re.findall(r'-?\d+',menu['panel'])]
            check(x>=0 and y>=0 and x+width<=state['viewport']['width']+1 and y+height<=state['viewport']['height']+1,'solo:ui_bounds_'+relic)
    request('solo',op='close')
    state=request('solo',op='ui',relic='BrokkBracelet')
    before=player(state,'MythicSolo')['vaultRevision']
    captions=[row for menu in state['menus'] if menu['visible'] for group in menu['rows'] for row in group]
    width_text=next(text for text in captions if text.startswith('Largura '))
    state=request('solo',op='click',text=width_text)
    check(player(state,'MythicSolo')['vaultRevision']==before+1,'solo:mining_button_native_handler')
    state=request('solo',op='click',text='×')
    check(not any(menu['visible'] for menu in state['menus']),'solo:close_button_native_handler')
    request('solo',op='ui',relic='CreationAuthority')
    state=request('solo',op='click',text='Bracelete de Brokk')
    check(next(menu for menu in state['menus'] if menu['name']=='Workbench')['visible'] and not next(menu for menu in state['menus'] if menu['name']=='Fusion')['visible'],'solo:fusion_picker_native_handler')
    request('solo',op='close')
    fusions=json.loads((AREA.parents[1]/'Documentation/fusions.json').read_text(encoding='utf-8'))
    for fusion in fusions:request('solo',op='craft',relic=fusion['id'])
    request('solo',op='save')
    summary={'checks':len(checks),'failed':sum(not row['ok'] for row in checks),'complete':True,'mode':'graphical_single_player'}
    (AREA/'solo-summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
    (AREA/'solo-checks.json').write_text(json.dumps(checks,indent=2),encoding='utf-8')
    print(json.dumps(summary),flush=True)
    return int(summary['failed']>0)

if __name__=='__main__':raise SystemExit(main())
