# Changelog

## 0.6.2 — limpeza dos textos

- Removido o aviso explicativo fixo acima das melhorias.
- Descrição da Centelha Divina dividida em linhas curtas nas duas línguas.
- Informação do catalisador ascendido também separada em linhas.

## 0.6.1 — correção do travamento no Arsenal

- Corrigida a exceção de coleção modificada ao segurar o botão direito durante a atualização dos espaços.
- Reconstruções do painel e mudanças de interface aguardam o fim da atualização dos elementos.
- A repetição mantém seu intervalo após reconstruções e não repete ações de itens não empilháveis.
- Cliques no inventário preservam o estado físico dos botões do mouse.
- O Arsenal informa que recebe apenas armas não consumíveis e mantém materiais rejeitados no cursor.
- Regressão reproduzida na 0.6.0 e verificada no solo e em cliente/servidor local na 0.6.1.

## 0.6.0 — exploração e interação com itens

- Relíquias comuns encontradas em inimigos e baús de mundos novos, além das receitas por Fragmentos Divinos.
- Reciclagem com prévia, confirmação e validação de espaço; Autoridades mantêm as fusões.
- Botão externo para o Arsenal; pegar, colocar, trocar e empilhar itens no cursor, incluindo multiplayer.
- Melhorias em valores inteiros e percentuais inteiros com indicação do próximo ganho.
- Removidos HUD compacto, dica repetida e numeração do catálogo nos nomes e tooltips.
- Protocolo 7, com confirmações e repetição idempotente das trocas de cursor.

## 0.5.0 — identidade original e progressão por item

- Reutilizados 22 componentes originais de interface, com molduras escaláveis, botões, ícones, seleções e barras violetas. Artes aprovadas e arcos preservados.
- Diário com XP, nível 1–100, pontos por ramo, prévia real, redistribuição, investimento automático, pesquisa e evolução com XP de prática.
- Metadados originais de 86 perfis, mais adaptadores dos efeitos exclusivos do Terraria. Limites de ramo e desbloqueios específicos.
- Teclas configuráveis P/V; seleção dos poderes herdados e preservação dos ataques automáticos.
- Treinamento por item salvo, clonado e transmitido; servidor guarda estados aceitos, bloqueia repetições e preserva progressão e recargas nas fusões.
- Grades de dez colunas, busca/filtros, organização, empilhamento e transferência de uma unidade ou pilha. Cinco vínculos de espadas orbitais no nível 100 e modos Real/Chuva/Clássico.
- Tsukumogami com prévia sem consumo, confirmação validada, memórias reais, nível, forma e visuais cosméticos Divino/Demoníaco.
- XP e pesquisa sincronizados já na entrada/reconexão, após identificar o personagem; bloqueado o envio de estado anterior ao handshake.
- Protocolo v6; atualizar clientes e servidor juntos.

## 0.4.1 — correções verificadas em clientes gráficos

- Corrigido o inventário do próprio jogador após depósito, retirada, reforja, inscrição e assimilação no multiplayer. A resposta aplica os espaços alterados e seus dados antes de liberar a interface.
- Listas preservam a ordem de inclusão de espaços, criaturas e grupos de efeitos.
- Abrir uma interface fecha as anteriores, incluindo seletor das fusões e menu de efeitos.
- Ajustada a altura do menu de efeitos e de sua barra de rolagem; seleções vazias são descartadas nas interfaces de aprimoramento.
- Protocolo v5: clientes e servidor devem atualizar juntos.
- Mod de diagnóstico separado e roteiros para testes gráficos, fabricação nativa e reconexão em perfis temporários.
- Aprovadas 888 verificações multiplayer e 486 solo, além de 44 testes locais e 1.311 checks de API.

## 0.4.0 — Autoridades Divinas e Centelha Divina

- Adicionados os itens 110–128 com suas artes: 18 Autoridades e a Centelha, totalizando 128 relíquias e 298 efeitos configuráveis.
- Cada Autoridade herda os poderes dos componentes e recebe uma sinergia própria; componentes equipados junto não duplicam efeitos.
- Implementadas 18 receitas no Ancient Manipulator: componentes, 10 Barras de Luminita, 20 fragmentos e Centelha no estágio 7, em mundo pós-Moon Lord.
- A Centelha não é consumida. A fusão preserva a maior inscrição dos componentes e não permite desmontagem pelo Shimmer.
- Centelha com oito estágios salvos no item, atributos crescentes, pulsos de luz e aura de cura; receita inicial e drops de King Slime/Eye of Cthulhu.
- Interfaces herdadas, seletor da Criação, Arsenal com 40 armas e Morte com oito criaturas; dados anteriores e espaços extras preservados.
- Sinergias incluem tempestades, vórtices, feixes solares, luas, arcanos elementais, combos, ecos, santuários e proteções com recargas compartilhadas por golpe.
- Preservados os 109 IDs de relíquias e 279 IDs de efeitos anteriores. Protocolo de rede v4; clientes e servidor devem atualizar juntos.
- Ampliados os testes de progressão, receitas nativas, catalisador, herança, toggles, proteções, armazenamento e projéteis.

## 0.3.1 — artes do catálogo 001–128

- Aplicados os 109 sprites fornecidos aos itens correspondentes, com PNGs transparentes de 48×48.
- Artes 110–127 reservadas para Autoridades Divinas; arte 128 reservada para Centelha Divina.
- Números públicos e nomes PT-BR seguem a lista fornecida. Menu ordenado por esses números.
- Identificadores internos, saves, efeitos, receitas e classificação de dano foram preservados.
- Adicionados mapeamento reproduzível, prévia e verificações de PNG, transparência e associação.

## 0.3.0 — interfaces e poderes ampliados

- Adicionadas as oito interfaces ausentes; agora dez relíquias têm configuração por botão direito.
- Hermes recebeu cofre compartilhado de 20 espaços; Gilgamesh armazena até 20 armas reais.
- Olhos Dourados selecionam prefixos compatíveis; Seshat grava inscrições até +10 nos equipamentos.
- Tsukumogami assimila equipamentos com confirmação de consumo e seleção de memórias persistentes.
- Brokk configura área/veios com limites; Tártaro seleciona até cinco aliados; Loki usa o bestiário ampliado.
- Registro ampliado para 279 efeitos, preservando os 232 números anteriores. Protocolo de rede v3.
- Novos poderes de Merlin, Hércules, Fênix, Baldur, agricultura, economia, correntes elementais,
  barreiras finitas, variantes de Pandora e cargas temporais. Companheiros têm ciclos próprios.
- Servidor valida revisão, identidade do item e moedas antes das transações; preserva dados com ItemIO.
- Criaturas e escolhas da legião usam nomes estáveis para sobreviver a mudanças na ordem dos mods.
- Documentados adaptadores e limites; partida gráfica e multiplayer com dois clientes seguem pendentes.

## 0.2.0 — catálogo disponível no jogo

- Adicionadas as 102 relíquias ausentes: agora 109 itens registrados, com receitas, nomes PT-BR/EN-US
  e descrições dos efeitos realmente implementados. Nomes das sete classes anteriores preservados.
- Registro ampliado para 232 efeitos; flags e proveniência migradas para BigInteger limitado e protocolo v2.
- Adicionados módulos de movimento/voo, detecção, coleta, agricultura, combate, projéteis, marcas e companheiros.
- Projéteis gerados não disparam outros ataques de relíquias; criação no dono e limites por jogador.
- Timers adicionais salvos por ID estável, replicados e protegidos por piso do servidor em reconexões.
- Ananta usa até cinco ModAccessorySlot nativos por progresso e não pode ocupar os próprios slots extras.
- Loki recebeu seleção inicial de formas; Dióscuros recebeu vínculo com aceite explícito e cancelamento.
- Receitas novas aceitam barras equivalentes e condições de chefes; custos/texturas continuam provisórios.
- Acrescentados testes de registro de todos os itens/receitas, clonagem, ItemIO, flags altas, timers,
  buffs longos, slots e consentimento. Combate e sessão com dois clientes permanecem pendentes.

Todos os itens estão disponíveis. Isso não declara concluídos os poderes avançados, oito interfaces
restantes, inventários/assimilação, fusões ou compatibilidades. Consulte KNOWN_ISSUES.md.

## 0.1.1 — núcleo e configuração

- Preservado o protótipo com sete itens; criado backup e checkpoint Git antes das alterações.
- Corrigida a ausência de ativação do Gigante através do registro de efeitos equipado.
- Substituída a redução temporária pela reserva de barreira de 20% da vida máxima, com consumo e recarga.
- Persistidas recargas da Fênix e do Gigante; remoção do item, morte e toggles não as zeram.
- Adicionados ledger do servidor, protocolo versionado, validação de remetente e sequências de eventos.
- Separados registro/proveniência, preferências, estatísticas, sobrevivência, persistência, rede e UI.
- Integradas Fênix e Baldur à configuração do servidor; controle individual dos 21 efeitos atuais.
- Adicionado menu global de inventário com busca, categorias, grupos e preferências persistentes.
- Adicionadas localizações pt-BR e en-US para conteúdo e configuração atuais.
- Acrescentados aceleração de Hermes, regeneração de Njord e resistência de contato de Hércules.
- Adicionados testes C# reais, build no check configurado, diagnóstico tML e scripts reproduzíveis.
- Registrados catálogo de 109 equipamentos, 18 Autoridades e requisitos completos do usuário.

As sete relíquias permanecem parciais. Receitas e texturas são provisórias. Não há declaração de
validação visual, combate ou multiplayer. Consulte PROJECT_STATUS.md e KNOWN_ISSUES.md.

## 0.1.0 — protótipo preservado

Sete acessórios com estatísticas iniciais, configuração parcial e renascimento em memória;
compilação e empacotamento anteriores preservados nos logs originais da raiz.
