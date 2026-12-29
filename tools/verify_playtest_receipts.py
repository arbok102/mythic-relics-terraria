"""Verify saved real-game observations and publish only a compact technical report."""
from pathlib import Path
import hashlib
import json
from playtest_game import ROOT,AREA
from package_mod import VERSION

def read(path):return json.loads(path.read_text(encoding='utf-8'))

def main():
    artifact=ROOT/f'.artifacts/MythicRelicsTerraria-{VERSION}.tmod'
    digest=hashlib.sha256(artifact.read_bytes()).hexdigest()
    catalog=read(ROOT/'Documentation/catalog-runtime.json')
    identifiers={row['id'] for row in catalog}
    for role in ['client-a','client-b','solo']:
        source=AREA/role/'Mods/MythicRelicsTerraria.tmod'
        assert hashlib.sha256(source.read_bytes()).hexdigest()==digest, role+' artifact mismatch'
        batch=read(AREA/(role+'-batch.json'))
        assert len(batch['checks'])==384 and all(check['ok'] for check in batch['checks']), role+' batch failed'
        assert {check['name'][9:] for check in batch['checks'] if check['name'].startswith('equipped_')}==identifiers
        assert batch['state']['rendered']>0 and batch['state']['mode']==(0 if role=='solo' else 1)
        assert any(target['hits']>0 for target in batch['state']['targets']), role+' combat did not hit'
    scenarios={}
    for name,summary_name,checks_name,expected in [
        ('multiplayer','integration-summary.json','multiplayer-checks.json',890),
        ('single_player','solo-summary.json','solo-checks.json',488),
        ('reconnect','reconnect-summary.json','reconnect-checks.json',8)]:
        summary=read(AREA/summary_name);checks=read(AREA/checks_name)
        assert summary['complete'] and summary['failed']==0 and summary['checks']==expected
        assert len(checks)==expected and all(check['ok'] for check in checks), name+' receipt mismatch'
        scenarios[name]={'assertions':expected,'failed':0}
    summary=read(AREA/'training-summary.json');checks=read(AREA/'training-checks.json')
    assert summary['complete'] and summary['failed']==0 and summary['checks']==26 and len(checks)==26 and all(row['ok'] for row in checks)
    scenarios['training_and_ui']={'assertions':26,'failed':0}
    summary=read(AREA/'cursor-summary.json');checks=read(AREA/'cursor-checks.json')
    # One optional setup click stores the item left on the cursor by native crafting.
    assert summary['complete'] and summary['failed']==0 and summary['checks']==len(checks) and len(checks) in (51,52) and all(row['ok'] for row in checks)
    names={row['name'] for row in checks}
    assert {'cursor_replay_does_not_duplicate','round_trip_conserves_all_items','compact_hud_is_removed','server:native_exploration_loot_hook'}<=names
    for relic in ['GiantHeart','MerlinRobe','BaldurShield','ReinforcedIcarusWings','DivineSpark']:
        assert 'client-a:fragment_cost_consumed_'+relic in names
    scenarios['cursor_acquisition_and_whole_values']={'assertions':len(checks),'failed':0}
    assert 'MYTHIC_CHECK_OK 2081' in (ROOT/'.artifacts/headless/headless-check.log').read_text(encoding='utf-8')
    report={'version':VERSION,'artifact_sha256':digest,'relics_per_client':128,'fusions_per_mode':18,
        'network':'two graphical clients and dedicated server on loopback',
        'scenarios':scenarios,'api_assertions':2081,
        'viewports':{'client_a':[1280,720],'client_b':[1600,900],'single_player':[960,720]},
        'coverage':['equipment and inherited effects','attributes and textures','native combat hits','interface rendering and button handlers',
            'native fusion crafting and reusable catalyst','shared storage and contention','reforge, inscription and assimilation sync',
            'consensual bonds and preferences','owner reconnect, identity, upgraded item and cooldown','training, research, XP bank and replay protection','live donor preview and confirmed absorption','orbiting swords and 120/140 percent UI scale',
            'native cursor pickup and placement','single-item right click, merging and shared transfers','cursor request replay','external Arsenal and salvage buttons','confirmed relic salvage','whole-number training previews','native fragment crafting'],
        'limits':['automated scenarios, not all power combinations','no external-network latency or packet-loss coverage','no content modpacks or long-duration campaign'],
        'raw_evidence':'kept locally; profiles, saves, screenshots and logs are excluded from publication'}
    path=ROOT/'Documentation'/f'playtest-{VERSION}.json'
    path.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print('PLAYTEST_RECEIPTS_OK',json.dumps(scenarios),digest)

if __name__=='__main__':main()
