"""Add accurate current-effect localizations; planned powers are never presented as implemented."""
from pathlib import Path
import json
import re
from locale_data import load_locale

ROOT = Path(__file__).resolve().parents[1]
TEXT = {}


def add(kind, pt_name, en_name, pt, en):
    TEXT[kind] = ((pt_name, pt), (en_name, en))


for kind, pt, en, target_pt, target_en in [
    ("MoveSpeed", "Movimento", "Movement", "velocidade de movimento", "movement speed"),
    ("MeleeDamage", "Poder corpo a corpo", "Melee power", "dano corpo a corpo", "melee damage"),
    ("MeleeSpeed", "Rapidez corpo a corpo", "Melee speed", "velocidade de ataque corpo a corpo", "melee attack speed"),
    ("RangedDamage", "Poder à distância", "Ranged power", "dano à distância", "ranged damage"),
    ("SummonDamage", "Poder de invocação", "Summon power", "dano de invocação", "summon damage"),
]:
    add(kind, pt, en, "+{pct}% de " + target_pt + ".", "+{pct}% " + target_en + ".")

add("ExtraJumps", "Saltos extras", "Extra jumps", "Concede {value} saltos adicionais nativos.", "Grants {value} additional native jumps.")
add("AirSpeed", "Velocidade aérea", "Air speed", "+{pct}% de velocidade horizontal no ar.", "+{pct}% horizontal air speed.")
add("JumpBoost", "Salto elevado", "Jump boost", "Aumenta a velocidade inicial do salto em {jump} unidades.", "Adds {jump} units to initial jump speed.")
add("WallSlide", "Deslize de parede", "Wall slide", "Permite aderir e deslizar pelas paredes.", "Allows wall clinging and sliding.")
add("FallImmunity", "Queda segura", "Safe falling", "Imunidade a dano de queda.", "Fall damage immunity.")
add("Wings", "Voo de Ícaro", "Icarus flight", "Concede voo nativo por até {flight} s; preserva asas mais duradouras.", "Grants native flight for up to {flight} s; preserves longer flight from other wings.")
add("InfiniteWings", "Voo infinito", "Infinite flight", "Reabastece automaticamente o tempo de voo enquanto equipado.", "Automatically replenishes flight time while equipped.")
add("KnockbackImmunity", "Firmeza", "Resolve", "Imunidade a repulsão.", "Knockback immunity.")
add("FireImmunity", "Proteção térmica", "Heat protection", "Imunidade a Em Chamas e Queimadura.", "Immunity to On Fire and Burning.")
add("LavaImmunity", "Sangue vulcânico", "Volcanic blood", "Imunidade à lava e proteção de blocos quentes.", "Lava immunity and protection from hot blocks.")
add("MeleeSize", "Alcance mítico", "Mythic reach", "+{pct}% de tamanho para armas corpo a corpo compatíveis.", "+{pct}% size for compatible melee weapons.")
add("MiningSpeed", "Mineração divina", "Divine mining", "Reduz o intervalo de mineração em {pct}%.", "Reduces mining interval by {pct}%.")
add("Reach", "Alcance de construção", "Building reach", "+{value} blocos de alcance.", "+{value} blocks of reach.")
add("TreasureSight", "Visão de tesouros", "Treasure sight", "Destaca tesouros e habilita informações de minérios.", "Highlights treasures and enables ore information.")
add("TrapSight", "Visão de armadilhas", "Trap sight", "Destaca armadilhas com o sistema nativo.", "Highlights traps with the native system.")
add("CreatureSight", "Visão de criaturas", "Creature sight", "Destaca criaturas e habilita o analisador de formas de vida.", "Highlights creatures and enables the lifeform analyzer.")
add("Information", "Conhecimento", "Knowledge", "Habilita as informações dos acessórios informativos nativos.", "Enables native informational accessory readings.")
add("NightVision", "Visão noturna", "Night vision", "Melhora a visão em ambientes escuros.", "Improves visibility in dark environments.")
add("Light", "Luz divina", "Divine light", "Ilumina a área ao redor do portador.", "Illuminates the area around the wearer.")
add("OreBonus", "Prosperidade mineral", "Mineral prosperity", "{pct}% de chance de um minério ou gema adicional em blocos vanilla elegíveis.", "{pct}% chance for an extra ore or gem from eligible vanilla tiles.")
add("ReforgeDiscount", "Economia da forja", "Forge economy", "Reduz custos de reforja em {pct}%; descontos combinados têm teto de 50%.", "Reduces reforge costs by {pct}%; combined reductions are capped at 50%.")
add("AmmoEconomy", "Economia de munição", "Ammo conservation", "{pct}% de chance de economizar munição; Ártemis afeta somente flechas.", "{pct}% ammo conservation chance; Artemis affects arrows only.")
add("PickupRange", "Magnetismo", "Magnetism", "Atrai itens, moedas, corações e mana em até {tiles} blocos.", "Attracts items, coins, hearts and mana within {tiles} tiles.")
add("Collector", "Raposa coletora", "Collector fox", "Raposa espiritual permanente e atração de recursos em {tiles} blocos.", "Permanent spirit fox and resource attraction within {tiles} tiles.")
add("CoinValue", "Riqueza de Midas", "Midas wealth", "+{pct}% de valor monetário para inimigos abatidos pelo portador; exclui estátuas.", "+{pct}% enemy coin value for the wearer's kills; excludes statue spawns.")
add("HerbHarvest", "Colheita divina", "Divine harvest", "Colhe uma erva madura próxima a cada {seconds} s; replanta se houver semente no inventário.", "Harvests one nearby mature herb every {seconds} s; replants using inventory seeds.")
add("CropHealing", "Vitalidade da colheita", "Harvest vitality", "Colher uma erva madura recupera {value} de vida.", "Harvesting a mature herb restores {value} life.")
add("Discount", "Favor dos comerciantes", "Merchant favor", "Habilita o desconto nativo nas lojas.", "Enables the native shop discount.")
add("FishingPower", "Favor das águas", "Waters' favor", "+{value} de poder de pesca.", "+{value} fishing power.")
add("Luck", "Sorte divina", "Divine luck", "+{value} de sorte.", "+{value} luck.")
add("BuffDuration", "Escrituras duradouras", "Lasting scriptures", "Prolonga novos buffs positivos elegíveis em {pct}%, até 10 minutos.", "Extends newly applied eligible positive buffs by {pct}%, up to 10 minutes.")
add("PrefixPower", "Inscrição mítica", "Mythic inscription", "+{pct}% de dano da classe da arma empunhada quando ela tem um modificador.", "+{pct}% held-weapon class damage when the weapon has a prefix.")
add("HealBoost", "Cura ampliada", "Enhanced healing", "+{pct}% de cura de itens de recuperação de vida.", "+{pct}% healing from life-recovery items.")
add("LifeRegen", "Regeneração", "Regeneration", "+{regen} de vida por segundo, sujeito às regras de regeneração do Terraria.", "+{regen} life per second, subject to Terraria's regeneration rules.")
add("ManaRegen", "Regeneração arcana", "Arcane regeneration", "+{value} de bônus de regeneração de mana.", "+{value} mana regeneration bonus.")
add("Minions", "Legião ampliada", "Expanded legion", "+{value} slot de lacaio nativo.", "+{value} native minion slot.")
add("Sentries", "Sentinela ampliada", "Expanded sentries", "+{value} slot de sentinela nativa.", "+{value} native sentry slot.")
add("Crit", "Precisão divina", "Divine precision", "+{value} pontos percentuais de chance crítica.", "+{value} percentage points of critical chance.")
add("ArmorPenetration", "Golpes perfurantes", "Piercing strikes", "+{value} de penetração de armadura.", "+{value} armor penetration.")
add("WaterMove", "Movimento aquático", "Aquatic movement", "Remove a lentidão e concede +{pct}% de velocidade horizontal na água.", "Removes water slowdown and grants +{pct}% horizontal speed in water.")
add("DamageResistance", "Proteção divina", "Divine protection", "Reduz o dano final recebido em {pct}%.", "Reduces final incoming damage by {pct}%.")
add("RestWard", "Proteção restaurada", "Restored protection", "Reduz o dano em {pct}% após 5 s fora de combate.", "Reduces damage by {pct}% after 5 seconds out of combat.")
add("RestRegeneration", "Repouso restaurador", "Restorative rest", "+{regen} de vida por segundo após 5 s fora de combate.", "+{regen} life per second after 5 seconds out of combat.")
add("DiversityWard", "Runas da diversidade", "Diversity runes", "Acertar com 3 classes diferentes concede {pct}% de redução de dano até morrer.", "Hitting with 3 different classes grants {pct}% damage reduction until death.")
add("SoulGuard", "Almas protetoras", "Protective souls", "Guarda até 20 almas de abates; consome uma para reduzir um golpe em 20% e recuperar vida.", "Stores up to 20 souls from kills; consumes one to reduce a hit by 20% and restore life.")
add("Block", "Bloqueio automático", "Automatic block", "{pct}% de chance de bloquear um golpe esquivável; recarga de {seconds} s.", "{pct}% chance to block a dodgeable hit; {seconds} s cooldown.")
add("Dodge", "Esquiva automática", "Automatic dodge", "{pct}% de chance de esquivar de um golpe elegível; recarga de {seconds} s.", "{pct}% chance to dodge an eligible hit; {seconds} s cooldown.")
add("CounterPower", "Contra-ataque", "Counterattack", "Bloquear fortalece o próximo ataque em {pct}% por até 3 s.", "Blocking empowers the next attack by {pct}% for up to 3 s.")
add("Reflect", "Reflexão elegível", "Eligible reflection", "Reflete flechas hostis vanilla comuns próximas; recarga de {seconds} s. Não reescreve ataques especiais de chefes.", "Reflects nearby common vanilla hostile arrows; {seconds} s cooldown. Does not rewrite special boss attacks.")
add("SlowProjectiles", "Campo temporal", "Temporal field", "Desacelera flechas hostis vanilla comuns próximas; preserva ataques especiais de chefes.", "Slows nearby common vanilla hostile arrows; preserves special boss attacks.")
add("Purify", "Purificação", "Purification", "Remove periodicamente debuffs comuns elegíveis; intervalo de {seconds} s. Não remove doenças de poções.", "Periodically removes eligible common debuffs every {seconds} s. Does not remove potion sickness.")
add("TemporalRate", "Ritmo temporal", "Temporal pace", "+{pct}% de ritmo para recargas ofensivas elegíveis; teto combinado de 60%. Não acelera ressurreições.", "+{pct}% eligible offensive cooldown rate; combined cap 60%. Does not accelerate revivals.")
add("SafeReturn", "Retorno de Ariadne", "Ariadne's return", "Registra chão seguro e retorna em dano fatal, com 20% da vida; recarga de 180 s. Desativado durante chefes e PvP.", "Records safe ground and returns on fatal damage with 20% life; 180 s cooldown. Disabled during bosses and PvP.")
add("StillStealth", "Manto da noite", "Night mantle", "Invisibilidade após 5 s fora de combate, menos aggro e primeiro ataque 20% mais forte.", "Invisibility after 5 s out of combat, reduced aggro and a 20% stronger opening hit.")
add("LowLifeFrenzy", "Frenesi", "Frenzy", "Vida perdida concede até +{pct}% de dano corpo a corpo e metade desse bônus em velocidade de ataque.", "Missing life grants up to +{pct}% melee damage and half that bonus in attack speed.")
add("CrowdPower", "Guerra crescente", "Growing war", "+{pct}% de dano corpo a corpo por inimigo próximo, até 8 inimigos.", "+{pct}% melee damage per nearby enemy, up to 8 enemies.")
add("KillPower", "Ímpeto após abates", "Kill momentum", "Abates concedem +{pct}% de dano por {seconds} s.", "Kills grant +{pct}% damage for {seconds} s.")
add("HealingPower", "Poder restaurado", "Restored power", "Receber cura concede +{pct}% de dano mágico por 3 s.", "Receiving healing grants +{pct}% magic damage for 3 s.")
add("ComboPower", "Combo crescente", "Growing combo", "Até 10 acertos acumulam +{pct}% de dano corpo a corpo; receber dano quebra o combo.", "Up to 10 hits accumulate +{pct}% melee damage; taking damage breaks the combo.")
add("NightPower", "Favor lunar", "Lunar favor", "+{pct}% de dano durante a noite.", "+{pct}% damage at night.")
add("RainPower", "Favor da chuva", "Rain favor", "+{pct}% de dano mágico durante a chuva.", "+{pct}% magic damage during rain.")
add("PandoraPower", "Bênção e maldição", "Blessing and curse", "Variante inicial: +{pct}% de dano e -10 de defesa enquanto equipado.", "Initial variant: +{pct}% damage and -10 defense while equipped.")
add("CombatFlame", "Chama de combate", "Combat flame", "+{pct}% de dano durante combate e por 5 s após o último acerto.", "+{pct}% damage during combat and for 5 s after the last hit.")
add("Seasons", "Quatro estações", "Four seasons", "Alterna a cada 15 s: regeneração, dano, penetração e defesa.", "Cycles every 15 s: regeneration, damage, penetration and defense.")
add("SeasonSpirits", "Ciclo dos espíritos", "Spirit cycle", "Alterna a cada 10 s entre regeneração e bônus mágico.", "Alternates every 10 s between regeneration and magic power.")
add("Amplification", "Amplificação de Atum", "Atum amplification", "+{pct}% de dano, velocidade de ataque, movimento e vida/mana básicas; sem retroalimentação recursiva.", "+{pct}% damage, attack speed, movement and base life/mana; no recursive feedback.")
add("ArmorEcho", "Eco da armadura", "Armor echo", "Concede {pct}% da defesa das peças de armadura vestidas como defesa adicional.", "Grants {pct}% of worn armor pieces' defense as additional defense.")
add("WeaponEcho", "Eco da arma", "Weapon echo", "+{pct}% de dano da classe da arma empunhada.", "+{pct}% held-weapon class damage.")
add("NativeSlots", "Expansão de Ananta", "Ananta expansion", "Até 5 slots nativos extras por progressão; exige Ananta em um slot nativo comum. Não permite Ananta dentro dos slots extras.", "Up to 5 extra native slots through progression; requires Ananta in a normal native slot. Ananta cannot occupy its own extra slots.")
add("Morph", "Metamorfose inicial", "Initial metamorphosis", "Forma visual automática e traço de coelho, slime ou morcego. Configure com botão direito; colisão mantém o tamanho do jogador.", "Automatic appearance and a bunny, slime or bat trait. Configure with right-click; collision retains player dimensions.")
add("ConsentBond", "Vínculo consentido", "Consensual bond", "Botão direito permite oferecer, aceitar ou cancelar vínculo. Portadores vinculados próximos recuperam 3 de vida a cada 3 s.", "Right-click to offer, accept or cancel a bond. Nearby bonded wearers restore 3 life every 3 s.")
add("OverhealReserve", "Reserva do Graal", "Grail reserve", "Guarda metade da cura excedente de poções, até metade da vida máxima; libera até 25 de vida a cada 2 s abaixo de 50% de vida.", "Stores half of excess potion healing, up to half maximum life; releases up to 25 life every 2 s below 50% life.")
add("HealAura", "Aura restauradora", "Restorative aura", "Cura {value} de vida do portador e aliados da mesma equipe próximos a cada {seconds} s.", "Restores {value} life to the wearer and nearby same-team allies every {seconds} s.")
add("ManaAura", "Aura arcana", "Arcane aura", "Recupera {value} de mana do portador e aliados da mesma equipe a cada {seconds} s.", "Restores {value} mana to the wearer and nearby same-team allies every {seconds} s.")
add("Provision", "Provisão divina", "Divine provision", "Gera alimento e, quando necessário, coração/mana a cada {seconds} s; limita acúmulo no chão.", "Generates food and needed hearts/mana every {seconds} s; limits nearby ground pickups.")
add("Companions", "Companheiros espirituais", "Spirit companions", "Mantém {value} companheiro(s) automático(s) enquanto equipado; desaparecem ao desequipar.", "Maintains {value} automatic companion(s) while equipped; they disappear when unequipped.")
add("CapturedLegion", "Legião espectral inicial", "Initial spectral legion", "Abates registram criaturas e permitem até {value} aliados espectrais. IA e seleção completas permanecem em desenvolvimento.", "Kills record creatures and allow up to {value} spectral allies. Full AI and selection remain in development.")
add("ArsenalEcho", "Portais dourados iniciais", "Initial golden portals", "Projéteis automáticos usam {pct}% do dano base da arma empunhada; intervalo de {seconds} s.", "Automatic projectiles use {pct}% of the held weapon's base damage; {seconds} s interval.")
add("ExposeMark", "Marca de fraqueza", "Weakness mark", "Acertos marcam inimigos para receber 10% mais dano durante 4 s.", "Hits mark enemies to take 10% more damage for 4 s.")
add("HomingMark", "Marca de Eros", "Eros mark", "Acertos marcam o alvo; flechas elegíveis do portador ajustam sua trajetória em direção a ele.", "Hits mark a target; the wearer's eligible arrows steer toward it.")
add("DebuffHit", "Marca elemental", "Elemental mark", "Acertos normais aplicam a marca elemental desta relíquia por 3 s.", "Normal hits apply this relic's elemental debuff for 3 s.")
add("BindHit", "Correntes enfraquecedoras", "Weakening chains", "Acertos aplicam Icor e freiam inimigos comuns elegíveis; chefes preservam sua movimentação.", "Hits apply Ichor and slow eligible common enemies; bosses retain their movement.")
add("Pull", "Tração de Maui", "Maui's pull", "Acertos puxam inimigos comuns elegíveis em direção ao portador.", "Hits pull eligible common enemies toward the wearer.")
add("LifeSteal", "Sangue restaurador", "Restorative blood", "Acertos normais recuperam até {value} de vida a cada {seconds} s, respeitando a reserva de roubo de vida nativa.", "Normal hits restore up to {value} life every {seconds} s, respecting the native life-steal reserve.")
add("HealOnKill", "Cura de abates", "Kill healing", "Abates elegíveis recuperam {value} de vida; recarga de {seconds} s.", "Eligible kills restore {value} life; {seconds} s cooldown.")
add("Execute", "Colheita de Tânatos", "Thanatos harvest", "Executa inimigos comuns isolados abaixo de 10% de vida; +15% de dano contra chefes abaixo de 25%. Nunca executa chefes.", "Executes isolated common enemies below 10% life; +15% damage against bosses below 25%. Never executes bosses.")
add("ChargeAttack", "Carga elétrica", "Electric charge", "A cada {seconds_count} acertos normais, libera uma descarga de {value} de dano base; recarga mínima de 2 s.", "Every {seconds_count} normal hits releases a {value} base-damage discharge; minimum 2 s cooldown.")

for kind, pt_name, en_name, pt_trigger, en_trigger in [
    ("HitShot", "Ataque adicional", "Additional attack", "Acertar", "Hitting"),
    ("CritShot", "Impacto crítico", "Critical impact", "Um crítico", "A critical hit"),
    ("KillShot", "Espírito de abate", "Kill spirit", "Um abate elegível", "An eligible kill"),
    ("ReactiveShot", "Retaliação", "Retaliation", "Receber dano", "Taking damage"),
    ("RunShot", "Rastro ofensivo", "Offensive trail", "Correr", "Running"),
    ("FlyShot", "Ataque aéreo", "Aerial attack", "Voar", "Flying"),
    ("LandingShot", "Impacto de aterrissagem", "Landing impact", "Aterrissar após queda rápida", "Landing after a fast fall"),
    ("ManaRecoveryShot", "Eco de mana", "Mana echo", "Recuperar mana", "Recovering mana"),
    ("ArrowShot", "Flecha divina", "Divine arrow", "Disparar flechas", "Firing arrows"),
]:
    add(kind, pt_name, en_name, pt_trigger + " gera projétil automático de {value} de dano base; recarga de {seconds} s.",
        en_trigger + " generates an automatic {value} base-damage projectile; {seconds} s cooldown.")
add("PeriodicShot", "Ataque periódico", "Periodic attack", "Ataca inimigos próximos automaticamente com {value} de dano base a cada {seconds} s.", "Automatically attacks nearby enemies for {value} base damage every {seconds} s.")
add("DelayedBlast", "Explosão retardada", "Delayed blast", "Acertos criam explosão de {value} de dano base após 0,5 s; recarga de {seconds} s.", "Hits create a {value} base-damage explosion after 0.5 s; {seconds} s cooldown.")

NOTES = {
    11: ("Mineração em área/veios e interface ainda pendentes.", "Area/vein mining and interface remain pending."),
    21: ("Seleção controlada de modificadores e interface ainda pendentes.", "Controlled prefix selection and interface remain pending."),
    22: ("Aprimoramentos permanentes e interface ainda pendentes.", "Permanent upgrades and interface remain pending."),
    82: ("Arsenal interno com armas reais e seleção ainda pendentes.", "Internal real-weapon storage and selection remain pending."),
    107: ("Assimilação permanente, inventário e bônus de conjunto ainda pendentes.", "Permanent assimilation, internal inventory and set bonuses remain pending."),
    108: ("Assimilação permanente de poderes e inventário ainda pendentes.", "Permanent power assimilation and internal inventory remain pending."),
}


def main():
    rows = [row for row in json.loads((ROOT / "Documentation/catalog-runtime.json").read_text(encoding="utf-8")) if row["number"] < 110]
    original = json.loads((ROOT / "Documentation/relic-catalog.json").read_text(encoding="utf-8"))
    names = {record["number"]: record["name"] for record in original}
    missing = {rule["kind"] for row in rows for rule in row["rules"]} - TEXT.keys()
    assert not missing, sorted(missing)
    for culture, index in [("pt-BR", 0), ("en-US", 1)]:
        path = ROOT / "MythicRelicsTerraria/Localization" / (culture + ".hjson")
        data = load_locale(path)
        mod = data["Mods"]["MythicRelicsTerraria"]
        for row in rows:
            descriptions = []
            for rule in row["rules"]:
                title, template = TEXT[rule["kind"]][index]
                value = rule["value"]
                values = dict(value=f"{value:g}", pct=f"{value * 100:g}", seconds=f"{rule['interval'] / 60:g}",
                              tiles=f"{value / 16:g}", flight=f"{value / 60:g}", jump=f"{value * 5:g}",
                              regen=f"{value / 2:g}", seconds_count=str(rule["interval"]))
                description = template.format(**values)
                key = row["id"] + "_" + rule["kind"]
                mod["Effects"][key] = {"Name": title, "Description": description}
                descriptions.append(description)
            note = NOTES.get(row["number"], ("Implementação inicial; poderes avançados e arte definitiva em desenvolvimento.",
                                            "Initial implementation; advanced powers and final art remain in development."))[index]
            name = names[row["number"]] if index == 0 else re.sub(r"(?<!^)(?=[A-Z])", " ", row["id"])
            mod["Items"][row["id"]] = {"DisplayName": name, "Tooltip": "\n".join(descriptions + [note])}
        ui = mod["UI"]
        for key, pt, en in [
            ("Combat", "Combate", "Combat"), ("Summoning", "Invocação", "Summoning"), ("Special", "Especiais", "Special"),
            ("Tier1", "Após Olho de Cthulhu", "After Eye of Cthulhu"), ("Tier2", "Após Esqueletron", "After Skeletron"),
            ("Tier3", "Hardmode", "Hardmode"), ("Tier4", "Após os três chefes mecânicos", "After all three mechanical bosses"),
            ("Tier5", "Após Plantera", "After Plantera"), ("Tier6", "Após Moon Lord", "After Moon Lord"),
            ("EvilBars", "Barras de Demonita ou Carmim", "Demonite or Crimtane Bars"),
            ("MythrilBars", "Barras de Mithril ou Oricalco", "Mythril or Orichalcum Bars"),
            ("MorphTitle", "Bestiário da Metamorfose", "Metamorphosis Bestiary"),
            ("MorphNote", "A forma é aplicada automaticamente ao equipar a Coroa de Loki.", "The form applies automatically when Loki's Crown is equipped."),
            ("LockedMorph", "Derrote esta criatura para desbloquear", "Defeat this creature to unlock"),
            ("BondTitle", "Vínculo Divino", "Divine Bond"), ("NoBond", "Nenhum vínculo", "No bond"),
            ("BondCurrent", "Vinculado a:", "Bonded to:"), ("AcceptBond", "Aceitar vínculo de", "Accept bond from"),
            ("OfferBond", "Solicitar vínculo com", "Request bond with"), ("CancelBond", "Cancelar vínculo/solicitação", "Cancel bond/request"),
            ("AnantaSlot", "Ananta — slot adicional {0}", "Ananta — additional slot {0}"),
        ]:
            ui[key] = (pt, en)[index]
        config = mod["Configs"]["RelicConfig"]
        config["CatalogRelicsEnabled"] = {"Label": ("Habilitar as novas relíquias", "Enable new relics")[index],
                                          "Tooltip": ("Permite os efeitos das 102 relíquias adicionais.", "Allows effects from the 102 additional relics.")[index]}
        config["DisabledRelics"] = {"Label": ("Relíquias desativadas", "Disabled relics")[index],
                                    "Tooltip": ("Nomes internos das relíquias bloqueadas pelo servidor.", "Internal names of relics blocked by the server.")[index]}
        mod.setdefault("Buffs", {})["DivineExposure"] = {"DisplayName": ("Exposição divina", "Divine exposure")[index], "Description": ("Recebe 10% mais dano.", "Takes 10% more damage.")[index]}
        mod["Buffs"]["RelicBleeding"] = {"DisplayName": ("Sangramento mítico", "Mythic bleeding")[index], "Description": ("Perde vida continuamente.", "Loses life over time.")[index]}
        mod.setdefault("Projectiles", {})["RelicBolt"] = {"DisplayName": ("Poder de relíquia", "Relic power")[index]}
        mod["Projectiles"]["RelicCompanion"] = {"DisplayName": ("Companheiro mítico", "Mythic companion")[index]}
        path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    from localize_fusions import main as localize_new_fusions
    localize_new_fusions()
    print(f"LOCALIZATION_OK 109 item names, {len(TEXT)} mechanics, pt-BR/en-US")


if __name__ == "__main__":
    main()
