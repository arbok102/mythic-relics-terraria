# Limitações da versão 0.6.1

Os 128 itens possuem receitas e efeitos. As 18 Autoridades herdam os componentes e suas interfaces,
com sinergias próprias; a Centelha possui oito estágios persistentes. Isto ainda é uma versão de desenvolvimento, com diferenças em relação
ao planejamento completo:

- O arsenal e a espada viva reproduzem projéteis compatíveis e atributos das armas. Armas
  canalizadas, sentries, minions e projéteis que dependem de estados especiais usam um adaptador.
  Não há garantia de reprodução integral de hooks e ataques de qualquer outro mod.
- Legião e metamorfose usam aparência e traços adaptados. Não copiam toda a IA e todas as
  habilidades naturais de cada NPC. A colisão da metamorfose continua sendo a do jogador.
- A armadura viva aplica benefícios de equipamento e o conjunto selecionado pelas APIs nativas.
  Sets de outros mods que dependem de inventário, estados particulares ou ordem de hooks precisam
  de validação individual. Até três peças e três memórias de armas podem ficar ativas.
- Alguns poderes descritos no planejamento usam variantes simplificadas, incluindo papéis de
  companheiros, evolução da raposa, vínculos e interações elementais. Os tooltips descrevem a
  implementação atual. Não há paridade completa com todos os poderes narrativos do documento inicial.
- Reflexão e desaceleração afetam uma whitelist de flechas hostis. Eros guia flechas vanilla elegíveis.
- As artes fornecidas estão aplicadas aos 128 itens; receitas e balanceamento podem mudar.
  Divindades Primordiais, Onipotência e compatibilidades específicas com outros mods continuam planejadas.
- A Centelha acompanha marcos do mundo, não experiência individual. Itens levados a mundos mais
  avançados reconhecem esse progresso; o estágio já salvo nunca diminui. As Autoridades exigem
  Moon Lord derrotado também no mundo onde a fusão é feita.
- Na versão 0.6.0, foram executados clientes gráficos solo e dois clientes em servidor local, com as 128 relíquias,
  interfaces e fabricação das 18 fusões. Essa cobertura não esgota combinações de efeitos,
  troca de loadout, controle, partidas prolongadas, modpacks ou redes com latência/perda.
- Cofres e memórias pertencem ao mundo e à identidade salva do personagem. Não são transferidos
  automaticamente para outro mundo. UUIDs não autenticam clientes modificados.
- Os limites de tamanho dos cofres podem recusar itens com dados excepcionalmente grandes.
  Moedas de bancos e moedas de outros mods não pagam reforja/inscrições.
- Alterações posteriores ao último salvamento podem ser perdidas após um crash, como no jogo base.
- Não há áudio próprio. Efeitos sonoros/musicais descritos nos nomes são ondas visuais e dano/suporte.

- O port usa atributos e adaptadores do Terraria; os metadados Minecraft não implicam execução
  de classes, scripts ou atributos daquele jogo. O [guia do port](Documentation/original-ui-port.md)
  identifica as adaptações de XP, pontos, pesquisa, poderes, espadas e memórias.
- As artes atuais de 48×48 foram preservadas por escolha do usuário nesta atualização.
  Não são anunciadas como originais nativos 32×32.
- Visual Divino/Demoníaco na tela Tsukumogami é uma escolha cosmética; não cria novos itens.

- Relíquias em baús são adicionadas apenas durante a criação de mundos novos; os drops de inimigos funcionam em mundos existentes.
- Ganhos numéricos são agrupados em unidades inteiras ou pontos percentuais inteiros. Nem todo ponto investido produz aumento imediato; a prévia indica o próximo marco.
