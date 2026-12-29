from pathlib import Path
import json
from locale_data import load_locale

ROOT=Path(__file__).resolve().parents[1]
TRAINING={
 'Level':('Nível {0}/100 · Pontos: {1}','Level {0}/100 · Points: {1}'),
 'AnantaProgress':('Ananta: {0}/5 espaços pela progressão','Ananta: {0}/5 progression slots'),'BossProgress':('Progressão pelos chefes do mundo','World boss progression'),
 'Experience':('XP {0} / {1}','XP {0} / {1}'),
 'NoRelics':('Leve uma relíquia no inventário para começar.','Carry a relic in your inventory to begin.'),
 'SparkSlots':('Centelha {0}/7 · Ananta {1}/5','Spark {0}/7 · Ananta {1}/5'),
 'SparkHelp':('A Centelha evolui pelos chefes do mundo e catalisa fusões no estágio 7. Os cinco espaços extras pertencem a Ananta e seguem a progressão existente.','The Spark evolves through world bosses and catalyzes fusions at stage 7. Ananta provides the five extra slots through the existing progression.'),
 'Upgrades':('Melhorias','Upgrades'),'Details':('Detalhes','Details'),'Synergies':('Sinergias','Synergies'),'Locations':('Localizações','Locations'),
 'Inherited':('Poder herdado: {0}','Inherited power: {0}'),'Source':('Treinar: {0} · trocar','Train: {0} · switch'),
 'TrainingNote':('Pontos melhoram os efeitos adaptados ao Terraria. A = distribuição automática; ++ = investir todos os pontos disponíveis. Valores abaixo usam as unidades do efeito (frações para percentuais).','Points improve the Terraria effect adapters. A = automatic allocation; ++ = invest all available points. Values below use effect units (fractions for percentages).'),
 'Node':('{0}/{1} pontos · requer nível {2}','{0}/{1} points · requires level {2}'),
 'Preview':(': {0} → {1} · diferença {2}',': {0} → {1} · difference {2}'),
 'Efficiency':('XP de prática: ×{0} → ×{1}','Practice XP: ×{0} → ×{1}'),
 'UtilityNode':('Mantém a função utilitária; o treinamento aumenta o ganho de XP e reduz a recarga dos poderes manuais.','Preserves the utility function; training improves XP gain and reduces manual power cooldowns.'),
 'Unlock':('Nível {0}','Level {0}'),'CooldownTime':('Recarga: {0}s','Cooldown: {0}s'),'Cooldown':('Aguarde a recarga.','Wait for the cooldown.'),
 'Activate':('Ativar poder','Activate power'),'BindUniversal':('Selecionar para a tecla universal','Select for universal key'),
 'SynergyNote':('Autoridades herdam os poderes e a progressão dos componentes. Efeitos repetidos usam a melhor fonte equipada.','Authorities inherit component powers and progression. Repeated effects use the strongest equipped source.'),
 'FusionCost':('+ {0} Barras de Luminita + {1} {2}. Manipulador Antigo; Centelha no estágio 7 (reutilizável).','+ {0} Luminite Bars + {1} {2}. Ancient Manipulator; stage 7 Spark (reusable).'),
 'NoRecipe':('Esta relíquia não possui receita registrada.','This relic has no registered recipe.'),
 'LocationsNote':('Lista calculada das receitas do jogo. Consulte o Guia para grupos de ingredientes e as condições completas.','Read from the game recipes. Consult the Guide for ingredient groups and full conditions.'),
 'Research':('Pesquisa','Research'),'ResearchGoal':('Compreensão: {0}/5 práticas · {1}/10 XP de prática.','Understanding: {0}/5 practices · {1}/10 practice XP.'),
 'Researched':('Compreensão concluída. Práticas: {0} · XP: {1}','Understanding completed. Practices: {0} · XP: {1}'),
 'ResearchResult':('Conhecimento registrado para este personagem. A pesquisa não consome a relíquia.','Knowledge recorded for this character. Research does not consume the relic.'),
 'HelpText':('P abre este diário. V usa o poder manual selecionado; ambas as teclas podem ser alteradas nos controles. Equipe a relíquia para ativar seus poderes.\nCombate, mineração, movimento e uso de poderes concedem XP. O servidor valida a progressão no multiplayer.\nCada nível concede um ponto. Requisitos de nível liberam o treinamento de cada ramo. Redistribuir preserva nível e XP; A controla investimentos automáticos.\nEvoluir usa o seu banco de XP de prática. A Centelha mantém seus estágios por chefes. Ananta mantém até cinco espaços extras.\nPesquisa registra a compreensão após cinco práticas e dez XP. Detalhes permite ativar poderes e configurar efeitos.\nFusões preservam o treinamento dos componentes. O botão Treinar alterna o componente da Autoridade.','P opens this journal. V uses the selected manual power; both keys can be changed in controls. Equip the relic to activate powers.\nCombat, mining, movement and power use grant XP. The server validates multiplayer progression.\nEach level grants one point. Level requirements unlock branch training. Redistribution preserves level and XP; A controls automatic investment.\nEvolve spends your practice XP bank. The Spark retains its boss stages. Ananta retains up to five extra slots.\nResearch records understanding after five practices and ten XP. Details provides active powers and effect configuration.\nFusions preserve component training. The Train button switches the Authority component.'),
 'Reset':('Redistribuir grátis','Reset for free'),'Evolve':('+1 nível ({0} XP)','+1 level ({0} XP)'),
 'Pool':('Banco de XP: {0}','XP bank: {0}'),
 'Ready':('Pronto','Ready'),'Success':('Concluído','Done'),'Unavailable':('Indisponível','Unavailable'),
 'EquipRequired':('Equipe a relíquia e habilite o poder.','Equip the relic and enable its power.'),'LevelRequired':('Nível insuficiente.','Level requirement not met.'),
 'PracticeRequired':('Complete as práticas de pesquisa.','Complete the research practices.'),'AirRequired':('Use durante um salto ou voo.','Use while jumping or flying.'),
 'WaterRequired':('Use dentro da água.','Use in water.'),'Unsafe':('Destino bloqueado ou inseguro.','Blocked or unsafe destination.'),
 'OutOfCombatRequired':('Requer estar fora de combate.','Requires being out of combat.'),'NoTargets':('Nenhum alvo.','No target.'),
}
WORKBENCH={
 'DivineSkin':('Visual: Divino','Skin: Divine'),'DemonicSkin':('Visual: Demoníaco','Skin: Demonic'),
 'SlotsAvailable':('espaços livres','slots free'),'Sort':('Ordenar','Sort'),
 'Filter0':('Tudo','All'),'Filter1':('Armas','Weapons'),'Filter2':('Armaduras','Armor'),'Filter3':('Materiais','Materials'),'Filter4':('Consumíveis','Consumables'),
 'QuickTransfer':('Shift / botão direito','Shift / right-click'),'TransferHelp':('Selecione e transfira; Shift transfere a pilha, botão direito transfere uma unidade.','Select then transfer; Shift transfers a stack, right-click transfers one item.'),
 'BladeMode0':('Execução Real','Royal Execution'),'BladeMode1':('Chuva de Espadas','Sword Rain'),'BladeMode2':('Formação Clássica','Classic Formation'),
 'BladeHelp':('Clique para vincular a espada selecionada no armazenamento. Botão direito remove o vínculo.','Click to bind the selected stored sword. Right-click removes the binding.'),
 'BladeLocked':('As cinco espadas orbitais desbloqueiam no nível 100 do Cinto de Gilgamesh.','Five orbiting swords unlock at Gilgamesh Belt level 100.'),
 'Preview':('Prévia','Preview'),'PreviewStats':('Doador previsto:','Donor preview:'),'Defense':('Defesa','Defense'),'Damage':('Dano','Damage'),'Critical':('Crítico','Critical'),
 'NoTraits':('Selecione um doador no inventário, visualize a prévia e confirme. A prévia não consome equipamentos.','Select an inventory donor, preview, then confirm. Preview does not consume equipment.'),
 'Active':('Ativas','Active'),'Form':('Forma','Form'),'Form0':('Desperta','Awakened'),'Form1':('Crescente','Growing'),'Form2':('Exaltada','Exalted'),'Form3':('Suprema','Supreme'),
 'LevelRequired':('Nível insuficiente.','Level requirement not met.'),
}

def main():
    TRAINING['Evolve']=('+1 nível ({0} XP)','+1 level ({0} XP)')
    for culture,index in [('pt-BR',0),('en-US',1)]:
        path=ROOT/'MythicRelicsTerraria/Localization'/(culture+'.hjson');data=load_locale(path);mod=data['Mods']['MythicRelicsTerraria']
        mod['UI']['Training']={key:pair[index] for key,pair in TRAINING.items()}
        mod['UI']['Workbench'].update({key:pair[index] for key,pair in WORKBENCH.items()})
        mod['Keybinds']={'UniversalRelicPower':{'DisplayName':('Poder universal da relíquia','Universal relic power')[index]},'RelicJournal':{'DisplayName':('Diário das relíquias','Relic journal')[index]}}
        mod.setdefault('Projectiles',{})['ArsenalBlade']={'DisplayName':('Espada de Gilgamesh','Gilgamesh blade')[index]}
        for entry in mod['Items'].values():
            entry['Tooltip']=entry.get('Tooltip','').replace('Correio dos Deuses ainda em desenvolvimento\n','').replace('Divine Mail still in development\n','')
        path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print('TRAINING_LOCALIZATION_OK pt-BR/en-US')

if __name__=='__main__':main()
