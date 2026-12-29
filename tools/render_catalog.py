"""Render public documentation from the current runtime and localized effect descriptions."""
from pathlib import Path
import csv
import json
import re
from locale_data import load_locale

ROOT = Path(__file__).resolve().parents[1]

def main():
    rows = json.loads((ROOT / "Documentation/relic-catalog.json").read_text(encoding="utf-8"))
    runtime = {row["id"]: row for row in json.loads((ROOT / "Documentation/catalog-runtime.json").read_text(encoding="utf-8"))}
    interfaces = {1, 11, 21, 22, 81, 82, 87, 90, 107, 108}
    source = (ROOT / "MythicRelicsTerraria/Core/EffectCatalog.cs").read_text(encoding="utf-8")
    source += (ROOT / "MythicRelicsTerraria/Core/RelicRuntimeCatalog.g.cs").read_text(encoding="utf-8")
    entries = re.findall(r'new(?: EffectDefinition)?\(EffectId\.(\w+), "(\w+)", RelicId\.(\w+), "(\w+)", "(\w+)"\)', source)
    with (ROOT / "Documentation/relic-art-order.tsv").open(encoding="utf-8") as stream:
        art = {row["key"]: int(row["number"]) for row in csv.DictReader(stream, delimiter="\t")}
    for row in rows:
        row["interface_status"] = "Implementada; validação gráfica pendente" if row["number"] in interfaces else "Menu global"
        row["implementation_status"] = "Efeitos de runtime implementados; adaptações e limites em KNOWN_ISSUES.md"
        row["runtime_effects"] = [key for _, key, relic, _, _ in entries if relic == row["id"]]
    (ROOT / "Documentation/relic-catalog.json").write_text(json.dumps(rows, ensure_ascii=False, indent=2)+"\n", encoding="utf-8")
    lines = ["# Catálogo das 109 relíquias", "", "Itens disponíveis na versão 0.3.1. Efeitos atuais estão no catálogo de habilidades; os poderes narrativos originais não são uma declaração de paridade integral. Consulte KNOWN_ISSUES.md.", "", "| Nº | Relíquia | ID | Efeitos configuráveis | Interface |", "|---|---|---|---|---|"]
    for row in sorted(rows, key=lambda row: art[row["id"]]):
        lines.append(f"| {art[row['id']]:03} | {row['name']} | `{row['id']}` | {len(row['runtime_effects'])} | {row['internal_interface'] or 'Menu global'} |")
    (ROOT / "RELIC_CATALOG.md").write_text("\n".join(lines)+"\n", encoding="utf-8")
    effects = load_locale(ROOT / "MythicRelicsTerraria/Localization/pt-BR.hjson")["Mods"]["MythicRelicsTerraria"]["Effects"]
    assert len(entries) == len(effects) == 279
    lines = ["# Efeitos de runtime", "", "Versão 0.3.1. Cada efeito pode ser desativado individualmente. O servidor pode bloquear IDs em RelicConfig.DisabledEffects. Os limites gerais estão em KNOWN_ISSUES.md.", "", "| ID | Origem | Evento | Comportamento atual |", "|---|---|---|---|"]
    for _, key, relic, _, trigger in entries:
        lines.append(f"| `{key}` | {relic} | {trigger} | {effects[key]['Description']} |")
    (ROOT / "ABILITY_CATALOG.md").write_text("\n".join(lines)+"\n", encoding="utf-8")
    print(f"PUBLIC_CATALOG_OK {len(rows)} relics, {len(entries)} effects, 10 interfaces")

if __name__ == "__main__": main()
