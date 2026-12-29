"""Verify a real owner-client disconnect/reconnect against the running test server."""
import json
import time
from check_playtest import AREA,read,request,check,checks,player,item
from playtest_game import launch

def ready():
    deadline=time.monotonic()+240
    started=read(AREA/'processes.json')['client-a']['started']
    path=AREA/'client-a/heartbeat.json'
    while time.monotonic()<deadline:
        state=read(path)
        if state and path.stat().st_mtime>=started and any(p['name']=='MythicA' and p['ready'] and p.get('trainingReady',False) for p in state['players']):return state
        time.sleep(.5)
    raise TimeoutError('Reconnecting owner did not enter the world')

def main():
    state=ready();original=player(state,'MythicA')
    request('client-a',op='equip',relic='PhoenixFeather')
    request('server',op='fixture_training',player='MythicA')
    request('client-a',op='training',action='Invest',node=0)
    state=request('client-a',op='hurt');before=player(state,'MythicA')
    check(before['phoenix']>0,'reconnect:fatal_hit_starts_phoenix_cooldown',before['phoenix'])
    request('client-a',op='save')
    request('server',op='save')
    request('client-a',op='quit')
    time.sleep(2)
    launch('client-a',['-width','1280','-height','720'])
    state=ready();after=player(state,'MythicA')
    check(after['identity']==before['identity'],'reconnect:character_identity_preserved')
    check(after['phoenix']>0 and after['phoenix']<=before['phoenix']+120,'reconnect:cooldown_preserved',{'before':before['phoenix'],'after':after['phoenix']})
    check(item(after,0)['type']==item(original,0)['type'] and item(after,0)['inscription']==item(original,0)['inscription'],'reconnect:upgraded_item_preserved')
    check(after['ready'],'reconnect:handshake_ready')
    trained=next(row for row in after['training'] if row['id']=='PhoenixFeather')
    prior=next(row for row in before['training'] if row['id']=='PhoenixFeather')
    check(trained['xp']==prior['xp'] and trained['spent']==prior['spent'],'reconnect:training_preserved')
    check(after['pool']>=before['pool']-1,'reconnect:xp_bank_preserved',{'before':before['pool'],'after':after['pool']})
    check(set(before['knowledge']).issubset(after['knowledge']),'reconnect:research_preserved',{'before':before['knowledge'],'after':after['knowledge']})
    summary={'checks':len(checks),'failed':sum(not c['ok'] for c in checks),'complete':True}
    (AREA/'reconnect-summary.json').write_text(json.dumps(summary,indent=2),encoding='utf-8')
    (AREA/'reconnect-checks.json').write_text(json.dumps(checks,indent=2),encoding='utf-8')
    print(json.dumps(summary),flush=True)
    return int(summary['failed']>0)

if __name__=='__main__':raise SystemExit(main())
