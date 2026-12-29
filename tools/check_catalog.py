"""Source-only catalog checks, usable in CI without a Terraria installation."""
from pathlib import Path
import json
import re

ROOT = Path(__file__).resolve().parents[1]

def main():
    rows = json.loads((ROOT / "Documentation/catalog-runtime.json").read_text(encoding="utf-8"))
    assert len(rows) == 128 and sorted(r["number"] for r in rows) == list(range(1, 129))
    assert len({r["id"] for r in rows}) == 128
    assert all(r["rules"] or r["id"] == "GiantHeart" for r in rows)
    source = (ROOT / "MythicRelicsTerraria/Core/EffectCatalog.cs").read_text(encoding="utf-8")
    enum = re.search(r"public enum EffectId\s*\{(.*?)\}", source, re.S).group(1)
    ids = [v.strip() for v in enum.split(",") if v.strip()]
    stable = json.loads((ROOT / "Documentation/effect-order.json").read_text(encoding="utf-8"))
    assert ids[:len(stable)] == stable, "Existing effect numbers must remain stable"
    relic_enum = re.search(r"public enum RelicId\s*\{(.*?)\}", source, re.S).group(1)
    relic_ids = [v.strip() for v in relic_enum.split(",") if v.strip()]
    old_relic_ids = json.loads((ROOT / "Documentation/relic-id-order.json").read_text(encoding="utf-8"))
    assert relic_ids[:len(old_relic_ids)] == old_relic_ids, "Existing relic IDs must remain stable"
    fusions = json.loads((ROOT / "Documentation/fusions.json").read_text(encoding="utf-8"))
    assert len(fusions) == 18 and len({f["id"] for f in fusions}) == 18
    assert all(set(f["components"]) <= set(old_relic_ids) and f["id"] not in f["components"] for f in fusions)
    keys = [r["id"] + "_" + rule["kind"] for r in rows for rule in r["rules"]]
    assert len(keys) == len(set(keys)) and all(key in ids for key in keys)
    assert len(ids) == 21 + len(keys)
    code = "\n".join(p.read_text(encoding="utf-8-sig") for p in (ROOT / "MythicRelicsTerraria").rglob("*.cs") if not p.name.endswith(".g.cs"))
    special = {"NativeSlots", "ResurrectionBlast", "SharedStorage", "ControlledReforge", "Inscription"}
    missing = {rule["kind"] for row in rows for rule in row["rules"] if "PassiveKind." + rule["kind"] not in code} - special
    assert not missing, "Mechanics missing consumers: " + str(missing)
    print(f"CATALOG_SOURCE_OK {len(rows)} relics, {len(ids)} stable effects")

if __name__ == "__main__": main()
