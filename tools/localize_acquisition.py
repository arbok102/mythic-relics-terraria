"""Text for exploration, salvage and native cursor storage."""
from pathlib import Path
import json
from locale_data import load_locale
ROOT=Path(__file__).resolve().parents[1]
WORK={
 'ArsenalItems':('somente armas','weapons only'),
 'WeaponsOnly':('O Arsenal aceita apenas armas não consumíveis.','The Arsenal only accepts non-consumable weapons.'),
 'MeleeOnly':('Use uma arma corpo a corpo neste espaço.','Use a melee weapon in this slot.'),
 'Salvage':('Reciclar relíquias','Salvage relics'),
 'SalvagePreview':('Você receberá:','You will receive:'),
 'DivineFragments':('Fragmentos Divinos','Divine Fragments'),
 'ChooseRelic':('Selecione a relíquia que deseja quebrar.','Select the relic to break down.'),
 'SalvageWarning':('A quebra destrói esta relíquia e o treinamento dela.','Salvage destroys this relic and its training.'),
 'ConfirmSalvage':('CONFIRMAR: quebrar relíquia','CONFIRM: break down relic'),
 'NoSpace':('Libere um espaço para receber os fragmentos.','Free a slot for the fragments.'),
 'CursorHelp':('Clique: pegar/colocar · direito: 1 · Shift: transferir','Click: pick/place · right: 1 · Shift: transfer'),
 'Inventory':('Inventário','Inventory'),
 'BladeHelp':('Coloque uma espada do cursor para vinculá-la; clique para pegar.','Place a cursor sword to bind it; click to pick it up.'),
}
TRAIN={
 'WholePreview':(' → {0} · ganho {1}',' → {0} · gain {1}'),
 'MilestonePreview':(' → {0} em {2} pontos · ganho {1}',' → {0} in {2} points · gain {1}'),
 'TrainingNote':('Valores inteiros e percentuais inteiros. O próximo ganho informa os pontos necessários. A = automático; ++ = investir todos.','Whole values and whole percentages. The next gain shows the points required. A = automatic; ++ = invest all.'),
 'Discovery':('Encontrada em: {0}. Inimigos elegíveis: chance de 1 em 60; chefes: uma relíquia aleatória de qualquer ambiente. A progressão do mundo é respeitada.','Found in: {0}. Eligible enemies: 1 in 60 chance; bosses: one random relic from any habitat. World progression is required.'),
 'ChestDiscovery':('Baús de mundos novos podem conter relíquias iniciais. Em mundos existentes, procure os inimigos desses ambientes.','New-world chests may contain early relics. In existing worlds, hunt enemies in these habitats.'),
 'FragmentRecipe':('Também fabricável com {0} Fragmentos Divinos. Quebrar esta relíquia devolve {1}. Use o botão Reciclar relíquias no inventário.','Also craftable with {0} Divine Fragments. Salvaging this relic returns {1}. Use Salvage relics in the inventory.'),
 'LocationsNote':('Receitas e condições abaixo são lidas do jogo.','Recipes and conditions below are read from the game.'),
 'HabitatSurface':('Superfície','Surface'),'HabitatCavern':('Cavernas','Caverns'),
 'HabitatDesert':('Deserto','Desert'),'HabitatSnow':('Neve','Snow'),'HabitatJungle':('Selva','Jungle'),
 'HabitatOcean':('Oceano','Ocean'),'HabitatUnderworld':('Submundo','Underworld'),'HabitatDungeon':('Masmorra','Dungeon'),
 'HabitatHallow':('Sagrado','Hallow'),'HabitatEvil':('Corrupção ou Carmim','Corruption or Crimson'),'HabitatSpace':('Espaço','Space'),
}
def main():
 for culture,index in [('pt-BR',0),('en-US',1)]:
  path=ROOT/'MythicRelicsTerraria/Localization'/f'{culture}.hjson'
  data=load_locale(path);mod=data['Mods']['MythicRelicsTerraria']
  mod['Items']['DivineFragment']={'DisplayName':('Fragmento Divino','Divine Fragment')[index], 'Tooltip':('Obtido ao quebrar relíquias. Fabrica relíquias e a Centelha Divina.','Obtained by salvaging relics. Crafts relics and the Divine Spark.')[index]}
  mod['UI']['Workbench'].update({key:value[index] for key,value in WORK.items()})
  mod['UI']['Training'].update({key:value[index] for key,value in TRAIN.items()})
  path.write_text(json.dumps(data,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':main()
