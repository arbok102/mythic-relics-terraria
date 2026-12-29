"""Publish the implemented authority recipes and Spark stages from their reviewed data."""
from pathlib import Path
import json

ROOT = Path(__file__).resolve().parents[1]
MILESTONES = ["Criação da Centelha", "King Slime ou Eye of Cthulhu", "Eater of Worlds, Brain of Cthulhu ou Skeletron",
    "Wall of Flesh / Hardmode", "Os três chefes mecânicos", "Plantera", "Golem", "Moon Lord"]
STAGES = ["Dormente", "Desperta", "Purificada", "Radiante", "Forjada", "Florescente", "Celestial", "Ascendida"]
FRAGMENTS = {"FragmentSolar":"Fragmentos Solares","FragmentVortex":"Fragmentos do Vórtice","FragmentNebula":"Fragmentos da Nebulosa","FragmentStardust":"Fragmentos de Poeira Estelar"}

def main():
    fusions=json.loads((ROOT/"Documentation/fusions.json").read_text(encoding="utf-8"))
    path=ROOT/"Documentation/relic-catalog.json";records=json.loads(path.read_text(encoding="utf-8"));by_id={r["id"]:r for r in records}
    lines=["# Autoridades Divinas — versão 0.4.0", "", "As 18 Autoridades 110–127 estão implementadas. Cada uma herda os poderes dos componentes e possui uma sinergia própria, configurável separadamente.", "",
        "Todas as receitas usam **uma unidade de cada componente**, **10 Barras de Luminita**, **20 fragmentos indicados** e **uma Centelha Divina no estágio 7 no inventário**. A estação é o Ancient Manipulator. Moon Lord precisa ter sido derrotado neste mundo. A Centelha é um catalisador e **não é consumida**.", "",
        "As relíquias componentes são consumidas. A inscrição de Seshat mais alta entre os componentes passa ao resultado, sem somar níveis e sem copiar a inscrição do catalisador. Não há desmontagem pelo Shimmer, evitando gerar um catalisador que não foi gasto.", ""]
    for fusion in fusions:
        record=by_id[fusion["id"]];components=[by_id[key]["name"] for key in fusion["components"]]
        record["recipe"]=" + ".join(components)+" + 10 Barras de Luminita + 20 "+FRAGMENTS[fusion["fragment"]]+" + Centelha estágio 7 (não consumida); Ancient Manipulator"
        record["progression"]="Pós-Moon Lord; Centelha Ascendida"
        lines += [f"## {fusion['number']} — {record['name']}", "", "Componentes: "+", ".join(components)+".", "", "Fragmentos: 20 "+FRAGMENTS[fusion["fragment"]]+".", "", "Sinergia: "+fusion["synergy_pt"], ""]
    spark=by_id["DivineSpark"];spark["recipe"]="5 Fallen Stars + 5 Gold Bars + Life Crystal + Mana Crystal; Anvil; também drop de King Slime e Eye of Cthulhu"
    spark["progression"]="Oito estágios pelo progresso dos chefes do mundo, preservados no item"
    lines += ["## Interfaces e dados herdados", "", "Criação abre o seletor de mineração, forja e inscrições; Morte abre a legião; Celestial abre Hermes; Ilusões abre Loki; Arsenal abre o armazenamento de armas. Cofres, configurações e criaturas continuam ligados ao personagem neste mundo, mesmo quando o componente é consumido. Trocar a relíquia não copia inventários nem apaga seus itens.", "",
        "Arsenal possui 40 espaços com a Autoridade; Morte permite oito criaturas selecionadas. Ao usar novamente o componente original, itens e seleções extras continuam salvos; os espaços ocupados permanecem acessíveis para retirada/limpeza, enquanto os limites de combate voltam a 20 armas e cinco criaturas.", "",
        "Efeitos herdados não se duplicam ao equipar componente e fusão juntos. Preferências, recargas e limites de projéteis continuam valendo. O servidor pode bloquear a fusão inteira ou poderes específicos.", "",
        "## Próximas fusões", "", "Divindades Primordiais e Essência da Onipotência continuam planejadas e não fazem parte dos itens 110–128 desta versão."]
    (ROOT/"FUSION_CATALOG.md").write_text("\n".join(lines)+"\n",encoding="utf-8")
    lines=["# Progressão da Centelha Divina — 128", "", "A Centelha é um acessório evolutivo e catalisador. Pode ser fabricada em uma Anvil com 5 Fallen Stars, 5 Gold Bars, 1 Life Crystal e 1 Mana Crystal. King Slime e Eye of Cthulhu também deixam uma Centelha.", "",
        "Enquanto está no inventário ou equipada, reconhece os chefes já derrotados no mundo. O estágio só aumenta e é salvo no próprio item; entrar em um mundo anterior não reduz o estágio. Uma Centelha criada em um mundo avançado acompanha esse progresso.", "",
        "| Estágio | Nome | Marco do mundo | Vida | Mana | Defesa | Dano |", "|---|---|---|---|---|---|---|"]
    for stage in range(8):lines.append(f"| {stage} | {STAGES[stage]} | {MILESTONES[stage]} | +{10+stage*5} | +{10+stage*5} | +{stage} | +{stage}% |")
    lines += ["", "No estágio 3, lança pulsos de luz automáticos contra alvos próximos. No estágio 4, passa a curar aliados da equipe próximos a cada três segundos; a cura e o dano aumentam nos estágios seguintes. A luz, as partículas e os poderes respeitam as preferências do jogador e a configuração do servidor.", "",
        "No estágio 7, a Centelha **Ascendida** catalisa as Autoridades. Coloque-a no inventário, reúna os componentes e vá ao Ancient Manipulator em um mundo pós-Moon Lord. A receita preserva o catalisador. Apenas possuir uma Centelha de estágio menor não libera as fusões.", "",
        "A evolução usa marcos do mundo, não experiência pessoal. Os atributos só são aplicados quando a Centelha está equipada; usá-la como catalisador não concede seus atributos. Duas Centelhas equipadas não duplicam os poderes.", "",
        "A progressão e as receitas anteriores das 109 relíquias foram preservadas. Consulte [receitas](RECIPES.md), [fusões](FUSION_CATALOG.md) e [limites](KNOWN_ISSUES.md)."]
    (ROOT/"PROGRESSION.md").write_text("\n".join(lines)+"\n",encoding="utf-8")
    path.write_text(json.dumps(records,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    lines=["# Receitas — versão 0.4.0", "", "128 itens registrados. As 109 receitas anteriores foram preservadas; as Autoridades usam as fusões detalhadas em FUSION_CATALOG.md e a Centelha usa a progressão descrita em PROGRESSION.md.", "", "| Nº | Equipamento | Receita | Progressão |", "|---|---|---|---|"]
    for row in sorted(records,key=lambda r:r["catalog_number"]):lines.append(f"| {row['catalog_number']:03} | {row['name']} | {row['recipe']} | {row['progression']} |")
    (ROOT/"RECIPES.md").write_text("\n".join(lines)+"\n",encoding="utf-8")
    print("FUSION_DOCS_OK 18 fusion recipes and 8 persistent Spark stages")

if __name__=="__main__": main()
