"""Localize the actual authority synergies, inheritance and Divine Spark progression."""
from pathlib import Path
import csv
import json
import re
from locale_data import load_locale

ROOT = Path(__file__).resolve().parents[1]
UI = {
    "Authority": ("Autoridades", "Authorities"), "Progression": ("Progressão", "Progression"),
    "AuthorityMoonLord": ("Após derrotar Moon Lord neste mundo", "After defeating Moon Lord in this world"),
    "SparkCatalyst": ("Centelha Divina no estágio 7 no inventário (não consumida)", "Stage 7 Divine Spark in inventory (not consumed)"),
    "InheritedInterfaces": ("Interfaces herdadas", "Inherited interfaces"),
    "FusionInherited": ("Herda os poderes de: {0}", "Inherits powers from: {0}"),
    "FusionMenuHint": ("Botão direito: configurar os sistemas herdados.", "Right-click: configure inherited systems."),
    "SparkStage": ("Estágio {0}/7 — {1}", "Stage {0}/7 — {1}"),
    "SparkStats": ("+{0} vida, +{1} mana, +{2} defesa e +{3}% de dano", "+{0} life, +{1} mana, +{2} defense and +{3}% damage"),
    "SparkReady": ("Ascendida: catalisador reutilizável das Autoridades Divinas. Coloque no inventário para fundir.", "Ascended: reusable Divine Authority catalyst. Put in inventory to fuse."),
    "SparkNext0": ("Próximo: derrote King Slime ou Eye of Cthulhu.", "Next: defeat King Slime or Eye of Cthulhu."),
    "SparkNext1": ("Próximo: derrote Eater of Worlds, Brain of Cthulhu ou Skeletron.", "Next: defeat Eater of Worlds, Brain of Cthulhu or Skeletron."),
    "SparkNext2": ("Próximo: entre no Hardmode derrotando Wall of Flesh.", "Next: enter Hardmode by defeating Wall of Flesh."),
    "SparkNext3": ("Próximo: derrote os três chefes mecânicos.", "Next: defeat all three mechanical bosses."),
    "SparkNext4": ("Próximo: derrote Plantera.", "Next: defeat Plantera."),
    "SparkNext5": ("Próximo: derrote Golem.", "Next: defeat Golem."),
    "SparkNext6": ("Próximo: derrote Moon Lord.", "Next: defeat Moon Lord."),
    "SparkStage0": ("Dormente", "Dormant"), "SparkStage1": ("Desperta", "Awakened"),
    "SparkStage2": ("Purificada", "Purified"), "SparkStage3": ("Radiante", "Radiant"),
    "SparkStage4": ("Forjada", "Forged"), "SparkStage5": ("Florescente", "Blooming"),
    "SparkStage6": ("Celestial", "Celestial"), "SparkStage7": ("Ascendida", "Ascended"),
}

def main():
    fusions = json.loads((ROOT/"Documentation/fusions.json").read_text(encoding="utf-8"))
    with (ROOT/"Documentation/relic-art-order.tsv").open(encoding="utf-8") as stream:
        names = {row["key"]: row["name_pt"] for row in csv.DictReader(stream,delimiter="\t")}
    for culture, index in [("pt-BR",0),("en-US",1)]:
        path=ROOT/"MythicRelicsTerraria/Localization"/(culture+".hjson")
        data=load_locale(path); mod=data["Mods"]["MythicRelicsTerraria"]
        for key, pair in UI.items(): mod["UI"][key]=pair[index]
        for f in fusions:
            key=f["id"]; name=names[key] if index==0 else re.sub(r"(?<!^)(?=[A-Z])"," ",key)
            description=f["synergy_pt" if index==0 else "synergy_en"]
            inherited=", ".join(mod["Items"][component]["DisplayName"] for component in f["components"])
            tooltip=description+"\n"+UI["FusionInherited"][index].format(inherited)
            if key in {"CreationAuthority","DeathAuthority","CelestialAuthority","IllusionAuthority","ArsenalAuthority"}: tooltip+="\n"+UI["FusionMenuHint"][index]
            mod["Items"][key]={"DisplayName":name,"Tooltip":tooltip}
            mod["Effects"][key+"_AuthoritySynergy"]={"Name":("Sinergia: " if index==0 else "Synergy: ")+name,"Description":description}
        spark=("Centelha Divina","Divine Spark")[index]
        description=("Evolui em oito estágios pelos chefes do mundo, sem perder estágios conquistados. Concede vida, mana, defesa e dano; do estágio 3 em diante lança pulsos de luz e do estágio 4 em diante cura aliados. No estágio 7 catalisa as fusões sem ser consumida.",
            "Evolves through eight world-boss stages, retaining earned stages. Grants life, mana, defense and damage; from stage 3 it fires light pulses and from stage 4 heals allies. At stage 7 it catalyzes fusions without being consumed.")[index]
        mod["Items"]["DivineSpark"]={"DisplayName":spark,"Tooltip":description}
        mod["Effects"]["DivineSpark_SparkEvolution"]={"Name":("Evolução divina","Divine evolution")[index],"Description":description}
        config=mod["Configs"]["RelicConfig"]
        config["AuthoritiesEnabled"]={"Label":("Habilitar Autoridades Divinas","Enable Divine Authorities")[index],"Tooltip":("Permite fusões, seus efeitos herdados e suas sinergias.","Allows fusions, their inherited effects and synergies.")[index]}
        config["DivineSparkEnabled"]={"Label":("Habilitar poderes da Centelha Divina","Enable Divine Spark powers")[index],"Tooltip":("Permite os poderes progressivos da Centelha.","Allows the Spark's progressive powers.")[index]}
        config["CatalogRelicsEnabled"]["Tooltip"]=("Permite os poderes das relíquias adicionais, Autoridades e Centelha.","Allows powers from additional relics, Authorities and the Spark.")[index]
        mod.setdefault("Projectiles",{})["DivineStrike"]={"DisplayName":("Ataque de Autoridade","Authority strike")[index]}
        mod["Projectiles"]["AuthoritySigil"]={"DisplayName":("Manifestação divina","Divine manifestation")[index]}
        path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    print("FUSION_LOCALIZATION_OK 18 authorities and 8 Spark stages; pt-BR/en-US")

if __name__=="__main__": main()
