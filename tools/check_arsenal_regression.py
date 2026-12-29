"""Held-button traversal regression. Drives native UI children, without OS input."""
import hashlib,json,time
from check_playtest import AREA,send,read,player,item
from package_mod import VERSION

checks=[]
def check(ok,name,detail=None):
    row={'ok':bool(ok),'name':name,'detail':detail};checks.append(row)
    (AREA/'arsenal-checks.json').write_text(json.dumps(checks,indent=2),encoding='utf-8')
    print(('PASS ' if ok else 'FAIL ')+name,flush=True)
    if not ok:raise AssertionError(name)

def request(role,**command):
    identifier=send(role,**command);deadline=time.monotonic()+90
    while time.monotonic()<deadline:
        response=read(AREA/role/'result.json')
        if response and response['id']==identifier:
            for result in response['checks']:
                check(result['ok'],role+':'+result['name'],result.get('detail'))
            return response['state']
        time.sleep(.1)
    raise TimeoutError(role+' command '+str(identifier))

def ready(role):
    started=read(AREA/'processes.json')[role]['started'];path=AREA/role/'heartbeat.json'
    deadline=time.monotonic()+240
    while time.monotonic()<deadline:
        state=read(path)
        if state and path.stat().st_mtime>=started and state['players'] and all(p['ready'] for p in state['players']):return
        time.sleep(.5)
    raise TimeoutError(role+' did not enter test world')

def run(role,name,fixture_role):
    def fixture(slot,item_name,stack):
        return request(fixture_role,op='fixture_item',player=name,slot=slot,item=item_name,stack=stack)
    def own(state):return player(state,name)
    def workbench(state):return next(m for m in state['menus'] if m['name']=='Workbench')
    def cell(area,slot,**extra):return request(role,op='cell',area=area,slot=slot,**extra)
    def hold(area,slot):return request(role,op='hold_slot',area=area,slot=slot,frames=45)
    ready(role)
    request(role,op='equip',relic='GilgameshBelt')
    fixture(14,'None',1) # Match the reported 20-slot belt, without its Authority.
    fixture(6,'DirtBlock',2)
    state=request(role,op='ui',relic='GilgameshBelt')
    check(workbench(state)['slots']==75,role+':reported_20_slot_layout')
    state=cell('inventory',6)
    check(state['cursor']['type']==2 and state['cursor']['stack']==2,role+':holds_reported_block_stack')
    revision=own(state)['vaultRevision'];start=state['ticks']
    state=hold('vault',0)
    check(state['ticks']>=start+45 and state['rendered']>0,role+':game_ticks_continue_during_hold')
    check(state['cursor']['type']==2 and state['cursor']['stack']==2 and not state['cursor']['pending'],role+':rejected_block_stays_on_cursor')
    check(not own(state)['vault'] and own(state)['vaultRevision']==revision,role+':invalid_hold_never_changes_arsenal')
    check(workbench(state)['status']=='WeaponsOnly',role+':explains_weapons_only_rule')
    state=cell('inventory',7)
    check(state['cursor']['type']==0 and item(own(state),7)['stack']==2,role+':can_put_rejected_item_back')

    fixture(6,'TerraBlade',1)
    cell('inventory',6)
    state=cell('vault',0,one=1)
    check(state['cursor']['type']==0 and len(own(state)['vault'])==1,role+':accepts_weapon')
    revision=own(state)['vaultRevision'];state=hold('vault',0)
    check(own(state)['vaultRevision']==revision and state['cursor']['type']==0,role+':nonstackable_items_do_not_repeat')
    state=cell('vault',0)
    check(state['cursor']['type']==757 and not own(state)['vault'],role+':can_retrieve_weapon_after_hold')
    state=cell('inventory',6)
    check(state['cursor']['type']==0 and item(own(state),6)['type']==757,role+':weapon_round_trip')

    fixture(6,'Wood',20)
    state=hold('inventory',6)
    held=state['cursor']['stack'] if state['cursor']['type']==9 else 0
    check(1<=held<=7 and item(own(state),6)['stack']+held==20,role+':native_inventory_hold_conserves_stack')
    cell('inventory',8)
    request(role,op='click',text='×')
    state=request(role,op='inventory_button',text='Arsenal')
    check(workbench(state)['visible'],role+':interface_still_closes_and_opens')

    fixture(6,'Wood',20)
    request(role,op='ui',relic='HermesBoots')
    state=cell('inventory',6)
    check(state['cursor']['type']==9 and state['cursor']['stack']==20,role+':shared_storage_cursor_ready')
    revision=state['sharedRevision'];state=hold('vault',0)
    stored=next(i['stack'] for i in state['shared'] if i['slot']==0)
    check(1<=state['sharedRevision']-revision<=7,role+':repeat_delay_survives_rebuilds')
    check(stored+state['cursor']['stack']==20 and not state['cursor']['pending'],role+':shared_hold_conserves_all_items')
    state=cell('vault',0)
    check(state['cursor']['type']==0 and next(i['stack'] for i in state['shared'] if i['slot']==0)==20,role+':merge_after_hold')
    cell('vault',0);state=cell('inventory',6)
    check(state['cursor']['type']==0 and item(own(state),6)['stack']==20 and not state['shared'],role+':shared_stack_round_trip')
    request(role,op='close')

def main():
    run('solo','MythicSolo','solo')
    run('client-a','MythicA','server')
    digest=hashlib.sha256((AREA/'Mods/MythicRelicsTerraria.tmod').read_bytes()).hexdigest()
    for role in ['solo','client-a']:
        check(hashlib.sha256((AREA/role/'Mods/MythicRelicsTerraria.tmod').read_bytes()).hexdigest()==digest,role+':artifact_matches')
    summary={'version':VERSION,'checks':len(checks),'failed':0,'complete':True,'artifact_sha256':digest,
        'coverage':['held right button inside UI child traversal','20-slot Arsenal','invalid block rejection without losing cursor','weapon round trip','native inventory hold','shared stack hold and repeat delay','solo and client/dedicated server']}
    (AREA/'arsenal-summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
    print(json.dumps(summary),flush=True)
if __name__=='__main__':main()
