"""Verify the held-button regression receipts, keeping user logs and saves local."""
from pathlib import Path
import hashlib,json
from playtest_game import ROOT,AREA
from package_mod import VERSION

def read(path):return json.loads(path.read_text(encoding='utf-8'))
def main():
    artifact=ROOT/f'.artifacts/MythicRelicsTerraria-{VERSION}.tmod'
    digest=hashlib.sha256(artifact.read_bytes()).hexdigest()
    summary=read(AREA/'arsenal-summary.json');checks=read(AREA/'arsenal-checks.json')
    assert summary['version']==VERSION and summary['complete'] and summary['failed']==0
    assert summary['checks']==len(checks)==68 and all(row['ok'] for row in checks)
    assert summary['artifact_sha256']==digest
    for role,mode in [('solo',0),('client-a',1)]:
        assert hashlib.sha256((AREA/role/'Mods/MythicRelicsTerraria.tmod').read_bytes()).hexdigest()==digest
        state=read(AREA/role/'result.json')['state'];assert state['mode']==mode and state['rendered']>0
        names={row['name'] for row in checks}
        assert {role+':'+name for name in ['game_ticks_continue_during_hold','rejected_block_stays_on_cursor',
            'explains_weapons_only_rule','weapon_round_trip','repeat_delay_survives_rebuilds','shared_stack_round_trip']}<=names
    assert hashlib.sha256((AREA/'Mods/MythicRelicsTerraria.tmod').read_bytes()).hexdigest()==digest
    assert hashlib.sha256((ROOT/'.artifacts/headless/Mods/MythicRelicsTerraria.tmod').read_bytes()).hexdigest()==digest
    assert 'MYTHIC_CHECK_OK 2081' in (ROOT/'.artifacts/headless/headless-check.log').read_text(encoding='utf-8')
    baseline=read(ROOT/'.artifacts/playtest-060-arsenal-repro/baseline-freeze.json')
    assert baseline['version']=='0.6.0' and baseline['reproduced']
    assert any(not row['ok'] and 'Collection was modified' in row.get('detail','') for row in baseline['raw']['checks'])
    report={'version':VERSION,'artifact_sha256':digest,'api_assertions':2081,'regression_assertions':len(checks),
        'failed':0,'baseline':{'version':'0.6.0','artifact_sha256':baseline['artifact_sha256'],
            'reproduced_exception':'InvalidOperationException: Collection was modified during UIElement.Update'},
        'fix':'Defer panel rebuilding and view changes until UI child traversal finishes; preserve repeat delay across rebuilds and physical mouse button state.',
        'scenarios':summary['coverage'],'previous_full_playtest':'playtest-0.6.0.json',
        'limits':['focused UI regression, not a new full equipment/fusion sweep','isolated profiles without the full user modpack','multiplayer client and dedicated server on loopback'],
        'raw_evidence':'kept locally; no user logs, screenshots, characters or worlds published'}
    (ROOT/f'Documentation/playtest-{VERSION}.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print('ARSENAL_REGRESSION_RECEIPTS_OK',len(checks),digest)
if __name__=='__main__':main()
