# Adaptação das interfaces e da progressão original

As molduras, painéis, botões, abas, ícones, ornamentos e barras usam 22 componentes originais do Mythic Relics, preservados sem alterações. As molduras são desenhadas em nove partes; não existe uma captura de tela usada como interface. Proveniência e hashes: `ui-original-assets.json`.

O diário reúne as relíquias do inventário e dos acessórios. Mostra nível, XP, pontos, melhorias, valores atuais e do próximo ponto, diferença, investimento automático, redistribuição gratuita, poderes manuais, sinergias e receitas registradas no jogo. P abre o diário; V ativa o poder escolhido em Detalhes. As duas teclas são configuráveis. O menu anterior de preferências continua acessível no diário.

Cada item guarda sua própria identidade e progressão. A curva cumulativa original vai do nível 1 ao 100 e totaliza 4.970 XP. Há um ponto por nível. Os ramos recuperados do projeto original mantêm os limites e desbloqueios declarados; relíquias exclusivas do Terraria usam ramos ligados aos efeitos implementados. `training-catalog.json` identifica cada origem e adaptação. Não se presume que todas as árvores possuam três ramos.

Os efeitos são avaliados em unidades do Terraria. Os aumentos de treino possuem adaptadores específicos para velocidade, dano, resistência, probabilidades e quantidades inteiras; não são uma conversão literal dos atributos do Minecraft. A mesma função calcula a prévia e o valor aplicado. Funções binárias mantêm seu comportamento; seus pontos aumentam o ganho de XP de prática e reduzem a recarga manual. Os atributos originais importados são metadados de referência, não atributos adicionais aplicados em duplicidade.

Movimento, mineração, derrotas e uso de poderes concedem XP; o orçamento de recompensa por item é limitado a 250 XP a cada cinco segundos. O banco de prática permite comprar o próximo nível. Pesquisa segue a regra original de cinco práticas e dez XP e registra o conhecimento do personagem. Não consome relíquias.

Poderes originalmente automáticos, incluindo os ataques de Zeus, Fenrir, Poseidon, Rá, Kanaloa e os aliados invocados, continuam automáticos. A tecla universal atende às interfaces e aos poderes manuais de movimento, retorno, invisibilidade e marcação. A escolha da origem numa Autoridade permite configurar seus poderes herdados.

As fusões preservam os estados de treino dos componentes e a maior inscrição existente. Efeitos repetidos continuam deduplicados. A Centelha mantém os oito estágios por chefes, e Ananta mantém a progressão existente de até cinco espaços extras; estes espaços são acessórios nativos, não uma segunda grade de equipamento criada pelo diário.

Hermes mantém os 20 espaços compartilhados por mundo. O Arsenal mantém 20 espaços, ou 40 com sua Autoridade, e os modos anteriores de combate. A grade tem dez colunas e usa o inventário real; Shift transfere a pilha, botão direito transfere uma unidade, e o clique mantém o item no cursor para colocá-lo em outro espaço. O empilhamento usa os hooks do tModLoader. Busca e filtros não alteram os itens armazenados. A ordenação mantém os vínculos das armas.

Os cinco espaços laterais do Arsenal recuperam o conceito original das espadas orbitais, desbloqueadas no nível 100 do Cinto de Gilgamesh. Vinculam espadas existentes no armazenamento, sem criar cópias transferíveis. Os modos Execução Real, Chuva e Formação Clássica controlam suas trajetórias e alvos. Terraria não possui a durabilidade de armas do Minecraft.

Tsukumogami mantém o banco existente por personagem e mundo, com até 128 memórias e três características simultâneas (armaduras respeitam a posição do equipamento). A prévia não envia uma operação destrutiva. A confirmação confere novamente o doador; o servidor valida posse, revisão, item completo e compatibilidade antes de consumir. O slot do item vivo permite alternar exemplares possuídos. A confirmação identifica esse item no servidor e concede a ele o XP da absorção. A forma exibida acompanha o nível do item vivo. Os visuais Divino e Demoníaco compartilham os controles e diferem apenas nos detalhes dos olhos; o seletor é cosmético.

## Limitações artísticas e de compatibilidade

As artes aprovadas e as correções dos arcos foram preservadas. Os sprites atuais continuam com 48×48 pixels, extraídos anteriormente do catálogo fornecido. O catálogo ampliado não equivale a um conjunto de originais nativos 32×32. Os arquivos antigos do Minecraft não coincidem com todas as artes aprovadas, portanto não foram usados para substituir silenciosamente as relíquias novas. O usuário optou por preservar as artes atuais nesta atualização. Uma futura troca por nativos 32×32 depende dos arquivos correspondentes às artes aprovadas; uma redução automática não é apresentada como arte nativa.

A absorção respeita os efeitos nativos que o Terraria permite recuperar de equipamentos. Não executa IA arbitrária de NPCs ou scripts de equipamentos Minecraft. Os adaptadores e limites existentes continuam aplicados a projéteis, efeitos binários e custos de mana/munição.

O servidor valida as operações novas, guarda os estados aceitos e rejeita origens que não pertencem à fusão e requisições repetidas de treinamento. O protocolo é 7; todos os jogadores precisam da mesma versão. As garantias se referem às operações do mod, não à prevenção de inventários editados fora do jogo em um protocolo Terraria que aceita personagens locais.

As verificações de execução e a inspeção das capturas devem ser concluídas antes da publicação da versão.
