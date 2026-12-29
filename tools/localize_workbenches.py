"""Update only the implemented workbench/advanced powers text in both locales."""
from pathlib import Path
import json

ROOT = Path(__file__).resolve().parents[1]
MECHANICS = {
"ArsenalEcho": ("Arsenal orbital", "Orbiting arsenal", "Armas armazenadas atacam por portais. Ecos compatíveis usam seus projéteis; outros usam um adaptador. Mana e munição são consumidas. Botão direito configura até 20 armas.", "Stored weapons attack through portals. Compatible echoes use their projectiles; others use an adapter. Mana and ammo are consumed. Right-click configures up to 20 weapons."),
"CapturedLegion": ("Legião selecionada", "Selected legion", "Reanima até cinco criaturas derrotadas e selecionadas pela interface. Aliados usam combate espectral limitado, sem copiar IA arbitrária.", "Reanimates up to five defeated creatures selected in the interface. Allies use bounded spectral combat, without arbitrary AI copying."),
"Morph": ("Metamorfose", "Metamorphosis", "Botão direito seleciona uma criatura derrotada. Adapta aparência, salto, voo, defesa e imunidade à lava; mantém controles e colisão do jogador.", "Right-click selects a defeated creature. Adapts appearance, jump, flight, defense and lava immunity; preserves player controls and collision."),
"SharedStorage": ("Correio dos Deuses", "Divine Mail", "Baú compartilhado de 20 espaços por mundo; botão direito para abrir.", "Shared 20-slot world vault; right-click to open."),
"UnderwaterMining": ("Mineração submersa", "Underwater mining", "Acelera a mineração debaixo d'água.", "Speeds up underwater mining."),
"ResurrectionBlast": ("Explosão da Fênix", "Phoenix blast", "O renascimento dispara fogo contra inimigos a até 28 blocos.", "Rebirth fires flames at enemies within 28 tiles."),
"HeavyGuard": ("Proteção de Baldur", "Baldur's protection", "Reduz golpes que causariam ao menos 25% da vida máxima em {pct}%.", "Reduces hits worth at least 25% of maximum life by {pct}%."),
"DebuffResistance": ("Debuffs breves", "Shorter debuffs", "Reduz a duração inicial de debuffs comuns elegíveis em {pct}%.", "Reduces initial duration of eligible common debuffs by {pct}%."),
"LightningStack": ("Marcas elétricas", "Electric marks", "Cinco acertos no mesmo alvo provocam uma descarga.", "Five hits on the same target release a discharge."),
"FlameTrail": ("Rastro flamejante", "Flame trail", "Correr dispara chamas da posição dos pés a cada {seconds} s.", "Running fires flames from your feet every {seconds} s."),
"Glide": ("Planar", "Glide", "Segure salto para planar enquanto cai.", "Hold jump to glide while falling."),
"VerticalFlight": ("Ascensão reforçada", "Reinforced ascent", "Acelera a subida durante voo ativo.", "Accelerates ascent during active flight."),
"ControlImmunity": ("Firmeza de Ganesha", "Ganesha's resolve", "Imunidade a veneno, escuridão, confusão, silêncio, lentidão, fraqueza e sangramento.", "Immunity to poison, darkness, confusion, silence, slow, weakness and bleeding."),
"PurityWard": ("Pureza protegida", "Protected purity", "Após purificar, protege contra os efeitos removidos por 2 s.", "After cleansing, protects against removed effects for 2 s."),
"AreaMining": ("Escavação de Brokk", "Brokk's excavation", "Botão direito configura área até 9×9 ou veios de até 160 blocos; respeita a picareta e blocos protegidos.", "Right-click configures up to 9×9 area or 160-tile veins; respects pickaxe power and protected tiles."),
"ConsumeEconomy": ("Consumíveis preservados", "Preserved consumables", "{pct}% de chance de preservar poções e alimentos elegíveis; não preserva colocáveis ou invocadores.", "{pct}% chance to preserve eligible potions and food; excludes placeables and summoners."),
"CraftEconomy": ("Fabricação econômica", "Craft economy", "Chance de preservar ingredientes de poções e munições, mantendo ao menos um; essas receitas não podem ser desfeitas no Shimmer.", "Chance to preserve potion and ammo ingredients, keeping at least one; those recipes cannot be shimmer-decrafted."),
"HerbYield": ("Ervas abundantes", "Abundant herbs", "Colher ervas florescentes concede uma erva adicional.", "Harvesting blooming herbs grants one extra herb."),
"HerbGrowth": ("Crescimento divino", "Divine growth", "Uma erva imatura próxima amadurece a cada {seconds} s.", "One nearby immature herb matures every {seconds} s."),
"FishingBonus": ("Pesca abundante", "Abundant fishing", "{pct}% de chance de um exemplar extra da captura; exclui missões e criaturas.", "{pct}% chance for an extra caught item; excludes quests and creatures."),
"ResourceLuck": ("Prosperidade mineral", "Mineral prosperity", "Adiciona {pct}% à chance de minérios e gemas extras.", "Adds {pct}% chance for extra ore and gems."),
"CropProvision": ("Oferenda da colheita", "Harvest offering", "Colheitas fornecem alimento e cura; recarga de {seconds} s.", "Harvesting provides food and healing; {seconds} s cooldown."),
"ControlledReforge": ("Forja controlada", "Controlled forge", "Botão direito abre seleção de prefixos compatíveis, com cobrança em moedas do inventário.", "Right-click selects compatible prefixes, paid with inventory coins."),
"Inscription": ("Inscrições de Seshat", "Seshat inscriptions", "Botão direito aprimora um equipamento até +10, com custos crescentes. Armas: +2% de dano por nível; armaduras: +1 defesa; acessórios: defesa a cada dois níveis.", "Right-click upgrades equipment to +10 at increasing cost. Weapons: +2% damage per level; armor: +1 defense; accessories: defense every two levels."),
"EnemyAnalysis": ("Análise de inimigos", "Enemy analysis", "Exibe vida, defesa e distância do inimigo próximo.", "Displays nearby enemy life, defense and distance."),
"RuneBarrier": ("Barreira rúnica", "Runic barrier", "Três classes de dano distintas criam uma reserva de {pct}% da vida máxima; consome as runas e tem recarga.", "Three different damage classes create a {pct}% maximum-life reserve; consumes runes and has a cooldown."),
"BarrierPool": ("Barreira finita", "Finite barrier", "Fora de combate, cria reserva de {pct}% da vida máxima por até 10 s; recarga de {seconds} s.", "Out of combat, creates a {pct}% maximum-life reserve for up to 10 s; {seconds} s cooldown."),
"ElementResistance": ("Resistência elemental", "Element resistance", "Reduz dano recebido enquanto afetado por queimadura, gelo, veneno ou eletricidade.", "Reduces incoming damage while affected by burning, frost, poison or electricity."),
"AllyWard": ("Aura protetora", "Protective aura", "Aliados da equipe próximos recebem {pct}% de resistência a dano.", "Nearby teammates receive {pct}% damage resistance."),
"EmergencyWard": ("Escaravelho protetor", "Protective scarab", "Evita um golpe que deixaria a vida abaixo de {pct}%; recarga de {seconds} s; exclui PvP e golpes inevitáveis.", "Avoids a hit that would leave life below {pct}%; {seconds} s cooldown; excludes PvP and unavoidable hits."),
"HeavyTarget": ("Força de Maui", "Maui's force", "+{pct}% de dano contra alvos imunes a empurrões.", "+{pct}% damage against knockback-immune targets."),
"ChainLightning": ("Descarga encadeada", "Chain lightning", "Acertos disparam eletricidade contra até três inimigos próximos do alvo.", "Hits fire lightning at up to three enemies near the target."),
"SeasonAura": ("Aura das estações", "Season aura", "A estação ativa alterna cura, fogo, enfraquecimento e gelo.", "The active season alternates healing, fire, weakening and frost."),
"ChainBlast": ("Explosão em cadeia", "Chain blast", "Acertos disparam energia contra até três inimigos próximos.", "Hits fire energy at up to three nearby enemies."),
"CompanionSupport": ("Suporte espiritual", "Spirit support", "Espíritos curam {value} de vida a cada {seconds} s.", "Spirits heal {value} life every {seconds} s."),
"FoxEvolution": ("Evolução da raposa", "Fox evolution", "A raposa cresce com a variedade de criaturas derrotadas.", "The fox grows with the variety of defeated creatures."),
"ResetChance": ("Ciclo de Ouroboros", "Ouroboros cycle", "Pode reduzir pela metade uma recarga ofensiva ativa; nunca reinicia ressurreições ou a si próprio.", "May halve an active offensive cooldown; never resets resurrection or itself."),
"SharedBuffs": ("Graças compartilhadas", "Shared blessings", "Compartilha buffs vanilla temporários elegíveis com o parceiro consentido próximo.", "Shares eligible temporary vanilla buffs with the nearby consenting partner."),
"FortuneProc": ("Fios do destino", "Threads of fate", "Durante combate, concede breves bênçãos aleatórias de sorte ou dano.", "During combat, grants brief random luck or damage blessings."),
"TemporalCharge": ("Carga de Kairos", "Kairos charge", "Combate acumula até cinco segundos de cargas; acelera recargas ofensivas elegíveis e ajuda a regenerar mana.", "Combat builds up to five seconds of charge; speeds up eligible offensive cooldowns and helps mana regeneration."),
"ArmorAssimilation": ("Assimilação de armaduras", "Armor assimilation", "Botão direito consome armaduras com confirmação e registra seus dados. Ative até uma peça por posição; transfere defesa, hooks de equipamento e bônus do conjunto selecionado.", "Right-click consumes armor with confirmation and records its data. Activate one piece per armor position; transfers defense, equip hooks and selected set bonuses."),
"WeaponAssimilation": ("Assimilação de armas", "Weapon assimilation", "Botão direito consome armas com confirmação; selecione até três memórias. Acertos geram ecos de dano reduzido, com custo de mana/munição e limite de projéteis.", "Right-click consumes weapons with confirmation; select up to three memories. Hits create reduced-damage echoes, with mana/ammo costs and a projectile cap."),
"PandoraVariant": ("Destino de Pandora", "Pandora's fate", "Cada caixa criada recebe uma das quatro bênçãos acompanhadas de maldição; variante preservada no item.", "Each crafted box receives one of four blessings with a curse; the variant is preserved on the item."),
}

UI = {
"Hermes": ("Correio dos Deuses", "Divine Mail"), "Arsenal": ("Arsenal de Gilgamesh", "Gilgamesh Arsenal"),
"Forge": ("Forja dos Olhos Dourados", "Golden Eyes Forge"), "Seshat": ("Inscrições de Seshat", "Seshat Inscriptions"),
"Armor": ("Memórias da Armadura Viva", "Living Armor Memories"), "Weapon": ("Memórias da Espada Viva", "Living Sword Memories"),
"Legion": ("Legião do Tártaro", "Tartarus Legion"), "Mining": ("Escavação de Brokk", "Brokk Excavation"),
"Inventory": ("Selecione um espaço do inventário", "Select an inventory slot"), "Empty": ("Vazio", "Empty"),
"Ready": ("Pronto", "Ready"), "Success": ("Operação concluída", "Operation completed"), "Denied": ("Relíquia ausente ou efeito desativado", "Missing relic or disabled effect"),
"Stale": ("Conteúdo alterado; tente novamente", "Contents changed; try again"), "InvalidItem": ("Seleção inválida; confira item e destino", "Invalid selection; check item and destination"),
"TooLarge": ("Dados excedem o limite do cofre", "Data exceeds the vault limit"), "Incompatible": ("Modificador incompatível", "Incompatible prefix"),
"NoMoney": ("Moedas insuficientes no inventário ou sem espaço para troco", "Not enough inventory coins or space for change"), "Maximum": ("Limite atingido", "Limit reached"),
"AlreadyKnown": ("Este equipamento já foi assimilado", "This equipment was already assimilated"), "Retry": ("Sem resposta; abra novamente para sincronizar", "No response; reopen to synchronize"),
"Deposit": ("Depositar", "Deposit"), "Withdraw": ("Retirar", "Withdraw"), "Toggle": ("Ativar/desativar", "Toggle"),
"Mode": ("Comportamento", "Behavior"), "Mode0": ("Automático", "Automatic"), "Mode1": ("Ao atacar", "While attacking"), "Mode2": ("Melee", "Melee"), "Mode3": ("Ranged", "Ranged"), "Mode4": ("Mágico", "Magic"),
"Price": ("Custo:", "Cost:"), "Copper": ("cobre", "copper"), "Reforge": ("Aplicar modificador", "Apply prefix"),
"Upgrade": ("Aprimorar equipamento", "Upgrade equipment"), "UpgradeNote": ("Até +10 · armas: dano · armaduras: defesa", "Up to +10 · weapons: damage · armor: defense"), "Level": ("Nível", "Level"),
"Assimilate": ("Assimilar item selecionado…", "Assimilate selected item…"), "ConfirmDestroy": ("CONFIRMAR: consumir e registrar item", "CONFIRM: consume and record item"),
"AssimilateNote": ("A assimilação consome o item. Memórias são persistentes neste mundo.", "Assimilation consumes the item. Memories persist in this world."),
"LegionSlot": ("Configurar aliado", "Configure ally"), "Width": ("Largura", "Width"), "Height": ("Altura", "Height"), "Area": ("Mineração em área", "Area mining"), "Veins": ("Escavar veios", "Excavate veins"), "Limit": ("Limite de blocos", "Tile limit"),
"MiningNote": ("Clique para alterar. A picareta e a proteção do mundo são respeitadas.", "Click to change. Pickaxe power and world protection are respected."),
}

def main():
    rows = json.loads((ROOT / "Documentation/catalog-runtime.json").read_text(encoding="utf-8"))
    import localize_runtime_catalog as base
    from locale_data import load_locale
    for kind, values in MECHANICS.items(): base.add(kind, *values)
    # Preserve legacy stat descriptions; add only their new mechanics.
    for culture, index in [("pt-BR", 0), ("en-US", 1)]:
        path = ROOT / "MythicRelicsTerraria/Localization" / (culture + ".hjson")
        data = load_locale(path); mod = data["Mods"]["MythicRelicsTerraria"]
        for row in rows:
            if row["number"] >= 110: continue
            descriptions = []
            for rule in row["rules"]:
                title, template = base.TEXT[rule["kind"]][index]; value = rule["value"]
                values = dict(value=f"{value:g}", pct=f"{value*100:g}", seconds=f"{rule['interval']/60:g}", tiles=f"{value/16:g}", flight=f"{value/60:g}", jump=f"{value*5:g}", regen=f"{value/2:g}", seconds_count=str(rule["interval"]))
                desc = template.format(**values)
                mod["Effects"][row["id"]+"_"+rule["kind"]] = dict(Name=title, Description=desc)
                descriptions.append(desc)
            item = mod["Items"][row["id"]]
            if row["id"] in base.__dict__.get("LEGACY_RELICS", ["GiantHeart", "HermesBoots", "NjordRing", "MerlinRobe", "HerculesCuirass", "PhoenixFeather", "BaldurShield"]):
                current = item["Tooltip"]
                for desc in descriptions:
                    if desc not in current: current += "\n" + desc
                item["Tooltip"] = current
            else: item["Tooltip"] = "\n".join(descriptions)
        mod["UI"]["Workbench"] = {key: values[index] for key, values in UI.items()}
        mod["UI"]["InscriptionLevel"] = ("Inscrição de Seshat +{0}", "Seshat inscription +{0}")[index]
        mod["UI"]["EnemyAnalysis"] = ("{0} · Vida {1}/{2} · Defesa {3} · {4} blocos", "{0} · Life {1}/{2} · Defense {3} · {4} tiles")[index]
        path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+"\n",encoding="utf-8")
    from localize_fusions import main as localize_new_fusions
    localize_new_fusions()
    print("WORKBENCH_LOCALIZATION_OK pt-BR/en-US")

if __name__ == "__main__": main()
