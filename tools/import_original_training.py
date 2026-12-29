"""Import reviewed authored progression metadata; no Minecraft classes or saves are copied."""
from pathlib import Path
import argparse,json,re

ROOT=Path(__file__).resolve().parents[1]
ALIASES={
 'SekhmetJewel':'vampiric_gloves','ReinforcedIcarusWings':'icarus_wings','SphinxNemesis':'sphinx_nemes',
 'CerberusWrath':'cerberus_collar','BrokkBracelet':'brokk_bracer','SindriBracelet':'sindri_bracer','ZeusNecklace':'zeus_pendant',
 'PoseidonFragment':'poseidon_shard','SleipnirFootsteps':'sleipnir_boots','FreyaNecklace':'freya_collar','NyxCloak':'nyx_cape',
 'HerculesCuirass':'hercules_breastplate','FlamingGoldenEyes':'flaming_golden_eyes','AmaltheiaCornucopia':'amalthea_cornucopia',
 'Ananta':'ananta_reliquary','HolyGrail':'holy_grail','Gjallarhorn':'gjallarhorn','IcarusWings':'fragile_icarus_wings',
 'DeathScythe':'thanatos_scythe','OsirisAnkh':'osiris_ankh','MorriganCloak':'morrigan_cloak','QuetzalcoatlNecklace':'quetzalcoatl_collar',
 'GaneshaBelt':'ganesha_belt','OdinVision':'odin_vision','GilgameshBelt':'gilgamesh_belt'}
AUTOMATIC_COMBAT={'zeus_pendant','fenrir_fang','poseidon_shard','ra_eye','huitzilopochtli_totem','kanaloa_conch',
    'gjallarhorn','hecate_lantern','osiris_ankh','kitsune_scroll','monkey_king_gourd'}

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--resources',type=Path,required=True)
    original=parser.parse_args().resources
    source=json.loads((original/'META-INF/mythicrelics-native-modules.json').read_text(encoding='utf-8'))
    profiles=json.loads((original/'META-INF/mythicrelics-progression.json').read_text(encoding='utf-8'))
    by_id={r['id']:r for r in source['relics']}; old={r['id']:r for r in profiles['relics']}
    languages={key:json.loads((original/f'assets/mythicrelics/lang/{key}.json').read_text(encoding='utf-8')) for key in ['pt_br','en_us']}
    rows=json.loads((ROOT/'Documentation/catalog-runtime.json').read_text(encoding='utf-8'))
    out=[]
    for row in rows:
        key=row['id'];candidate=ALIASES.get(key,re.sub(r'(?<!^)(?=[A-Z])','_',key).lower()); module=by_id.get(candidate); previous=old.get(candidate)
        nodes=[];stats=[];actions=[]
        if module:
            for node in module['nodes']:
                nodes.append({'id':node['id'],'power':node['power'],'cap':node['cap'],'unlock':node['unlock'],
                    'name_pt':languages['pt_br'].get(node.get('name_key'),node['id']), 'name_en':languages['en_us'].get(node.get('name_key'),node['id'])})
            for stat in module.get('stats',[]):
                stats.append({k:stat[k] for k in ['id','power','initial','maximum','curve','growth','unit','safety_maximum'] if k in stat})
            for power in module['powers']:
                if power.get('action') and candidate not in AUTOMATIC_COMBAT:
                    actions.append({'id':power['id'],'unlock':power['unlock'],'name_pt':languages['pt_br'].get(power['name_key'],power['id']),
                        'name_en':languages['en_us'].get(power['name_key'],power['id'])})
        elif previous:
            for i,(cap,unlock) in enumerate(zip(previous['caps'],previous['unlocks'])):
                name=previous[['main','special','legendary'][min(i,2)]]
                nodes.append({'id':f'branch_{i}','power':f'branch_{i}','cap':cap,'unlock':unlock,'name_pt':name['pt_br'],'name_en':name['en_us']})
        if not nodes and key not in {'Ananta','DivineSpark'}:
            # Terraria-only items use their implemented effects as individual training nodes.
            rules=row['rules']; count=max(1,min(len(rules),8)); available=100
            for i in range(count):
                cap=available//(count-i);available-=cap
                nodes.append({'id':f'effect_{i}','power':rules[i]['kind'] if rules else 'authority','cap':cap,
                    'unlock':1 if i==0 else 1+sum(n['cap'] for n in nodes),'name_pt':rules[i]['kind'] if rules else 'Autoridade',
                    'name_en':rules[i]['kind'] if rules else 'Authority'})
        out.append({'id':key,'source_id':candidate if module or previous else None,'xp_rate':previous.get('xp_rate',1) if previous else 1,
            'nodes':nodes,'stats':stats,'actions':actions,'lore':previous.get('lore',{}) if previous else {},
            'adaptation':'authored-minecraft-metadata' if module or previous else 'terraria-implemented-effect-adapter'})
    (ROOT/'Documentation/training-catalog.json').write_text(json.dumps({'curve':{'total':4970,'base':6,'linear':.65,'quadratic':.005},'relics':out},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print('TRAINING_IMPORT_OK',len(out),'profiles;',sum(bool(r['source_id']) for r in out),'original mappings')
    print('TERRARIA_ADAPTERS',','.join(r['id'] for r in out if r['source_id'] is None))

if __name__=='__main__':main()
