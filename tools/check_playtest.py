"""Drive opt-in test clients and assert observations from the real game processes."""
from pathlib import Path
import json
import time
import re
from playtest_game import AREA

checks = []

def read(path):
    try: return json.loads(path.read_text(encoding='utf-8'))
    except (OSError, json.JSONDecodeError): return None

def check(ok, name, detail=None):
    checks.append({'ok':bool(ok),'name':name,'detail':detail})
    (AREA / 'integration-checks.json').write_text(json.dumps(checks, indent=2), encoding='utf-8')
    if not ok or not any(part in name for part in [':equipped_',':attributes_',':texture_']):
        print(('PASS ' if ok else 'FAIL ') + name, flush=True)

def send(role, **command):
    path = AREA / role / 'command.json'; old = read(path)
    command['id'] = (old['id'] if old else 0) + 1
    pending = path.with_suffix('.pending.json'); pending.write_text(json.dumps(command), encoding='utf-8')
    for attempt in range(20):
        try: pending.replace(path); break
        except PermissionError:
            if attempt == 19: raise
            time.sleep(.05)
    return command['id']

def result(role, identifier, timeout=90):
    deadline = time.monotonic() + timeout
    while time.monotonic() < deadline:
        value = read(AREA / role / 'result.json')
        if value and value['id'] == identifier:
            for item in value['checks']: check(item['ok'], role + ':' + item['name'], item.get('detail'))
            return value['state']
        time.sleep(.2)
    raise TimeoutError(role + ' request ' + str(identifier))

def request(role, **command): return result(role, send(role, **command))
def player(state, name): return next(p for p in state['players'] if p['name'] == name)
def item(p, slot): return next((i for i in p['inventory'] if i['slot'] == slot), {'type':0,'stack':0,'inscription':0})

def main():
    deadline = time.monotonic() + 300
    for role in ['client-a','client-b','server']:
        while time.monotonic() < deadline:
            value = read(AREA / role / 'heartbeat.json')
            if value and len(value['players']) >= 2 and all(p['ready'] for p in value['players']): break
            time.sleep(1)
        else: raise TimeoutError('Game connection not ready: ' + role)
        check(value['mode'] == (2 if role == 'server' else 1), role + ':real_multiplayer_mode')
        if role != 'server': check(value['rendered'] > 0, role + ':rendered_game_frames')
    request('server',op='combat')
    ids = {role:send(role,op='batch') for role in ['client-a','client-b']}
    for role in ['client-a','client-b']:
        saved = read(AREA / (role+'-batch.json'))
        result(role,ids[role],timeout=300)
        saved=read(AREA/role/'result.json')
        (AREA/(role+'-batch.json')).write_text(json.dumps(saved,indent=2),encoding='utf-8')
        check(len(saved['checks']) == 384, role + ':all_128_equipment_and_textures')
        check(any(t['hits']>0 for t in saved['state']['targets']),role+':native_attacks_hit_target',saved['state']['targets'])
    server = request('server', op='snapshot')
    check(all(p['equipped'] == 'DivineSpark' for p in server['players']), 'server:equipment_packets_received')
    interfaces = ['Effects','HermesBoots','BrokkBracelet','FlamingGoldenEyes','SeshatSeal','TartarusSeed',
        'GilgameshBelt','LokiCrown','DioscuriBond','TsukumogamiArmor','TsukumogamiSword','CreationAuthority']
    for relic in interfaces:
        request('client-a', op='close')
        state = request('client-a', op='ui', relic=relic, capture='ui-' + relic)
        visible = [menu for menu in state['menus'] if menu['visible']]
        check(len(visible) == 1, 'ui:one_menu_' + relic, visible)
        for menu in visible:
            dims = [int(n) for n in re.findall(r'-?\d+', menu['panel'])]
            if len(dims) == 4:
                x,y,width,height=dims
                check(x >= 0 and y >= 0 and x+width <= state['viewport']['width']+1 and y+height <= state['viewport']['height']+1, 'ui:bounds_' + relic, dims)
        if relic in {'HermesBoots','GilgameshBelt'}:
            rows=visible[0]['rows'][1]
            numbers=[int(re.search(r'(\d+):',row).group(1)) for row in rows]
            check(numbers==list(range(1,len(numbers)+1)),'ui:numeric_slot_order_'+relic,numbers)
    request('client-a', op='close')
    request('client-a', op='ui', relic='HermesBoots', capture='ui-before-switch')
    switched = request('client-a', op='ui', relic='LokiCrown', capture='ui-switch')
    check(sum(bool(menu['visible']) for menu in switched['menus']) == 1, 'ui:switch_closes_previous_menu', switched['menus'])
    request('client-a', op='close')
    # Real server transactions, using the same request path as the UI.
    request('client-a', op='workbench', kind='Hermes', action='Open')
    state = request('client-a', op='workbench', kind='Hermes', action='Deposit', inventory=2, slot=0)
    check(item(player(state,'MythicA'),2)['type'] == 0 and any(i['slot']==0 and i['stack']==77 for i in state['shared']), 'multiplayer:deposit_consumed_once')
    state = request('client-b', op='workbench', kind='Hermes', action='Open')
    check(any(i['slot']==0 and i['stack']==77 for i in state['shared']), 'multiplayer:second_player_reads_shared_vault')
    destination = next(slot for slot in range(49,18,-1) if item(player(state,'MythicB'),slot)['type']==0)
    state = request('client-b', op='workbench', kind='Hermes', action='Withdraw', inventory=destination, slot=0)
    check(item(player(state,'MythicB'),destination)['stack'] == 77 and not any(i['slot']==0 for i in state['shared']), 'multiplayer:cross_player_withdrawal')
    request('client-a', op='workbench', kind='Hermes', action='Open')
    first = send('client-a',op='workbench',kind='Hermes',action='Deposit',inventory=1,slot=1)
    second = send('client-b',op='workbench',kind='Hermes',action='Deposit',inventory=2,slot=1)
    result('client-a',first); result('client-b',second)
    server = request('server',op='snapshot')
    consumed = int(item(player(server,'MythicA'),1)['type']==0)+int(item(player(server,'MythicB'),2)['type']==0)
    check(consumed==1 and len([i for i in server['shared'] if i['slot']==1])==1, 'multiplayer:contended_slot_has_single_winner')
    request('client-a',op='workbench',kind='Forge',action='Open')
    state=request('client-a',op='workbench',kind='Forge',action='Reforge',inventory=0,option=81)
    check(item(player(state,'MythicA'),0).get('prefix')==81,'multiplayer:reforge_inventory_sync')
    state=request('client-a',op='workbench',kind='Seshat',action='Upgrade',inventory=0)
    check(item(player(state,'MythicA'),0).get('inscription')==1,'multiplayer:inscription_inventory_sync')
    state=request('client-a',op='workbench',kind='Armor',action='Assimilate',inventory=3)
    check(item(player(state,'MythicA'),3)['type']==0,'multiplayer:armor_assimilation_consumed')
    a=request('client-a',op='snapshot'); b=request('client-b',op='snapshot')
    ai=player(a,'MythicA')['index'];bi=player(b,'MythicB')['index']
    request('client-a',op='interaction',action='Offer',target=bi)
    b=request('client-b',op='snapshot')
    check(player(b,'MythicB')['offer']==ai,'multiplayer:bond_offer_received')
    request('client-b',op='interaction',action='Accept',target=ai)
    a=request('client-a',op='snapshot'); b=request('client-b',op='snapshot')
    check(player(a,'MythicA')['bond']==bi and player(b,'MythicB')['bond']==ai,'multiplayer:bond_acceptance_both_clients')
    request('client-a',op='interaction',action='Cancel')
    b=request('client-b',op='snapshot')
    check(player(b,'MythicB')['bond']==-1,'multiplayer:bond_cancel_received')
    request('client-a',op='toggle',effect='GiantLife',enabled=0)
    a=request('client-a',op='snapshot'); b=request('client-b',op='snapshot'); s=request('server',op='snapshot')
    check(player(a,'MythicA')['disabled']==player(b,'MythicA')['disabled']==player(s,'MythicA')['disabled'],'multiplayer:preferences_replicated')
    request('client-a',op='toggle',effect='GiantLife',enabled=1)
    fusions=json.loads((AREA.parents[1]/'Documentation/fusions.json').read_text(encoding='utf-8'))
    for fusion in fusions:
        request('client-a',op='craft',relic=fusion['id'])
    request('client-a',op='save');request('client-b',op='save')
    summary={'checks':len(checks),'failed':sum(not c['ok'] for c in checks),'roles':['server','client-a','client-b'],'complete':True}
    (AREA/'integration-summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
    print(json.dumps(summary),flush=True)
    return 1 if summary['failed'] else 0

if __name__=='__main__':raise SystemExit(main())
