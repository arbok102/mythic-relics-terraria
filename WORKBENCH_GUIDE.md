# Interfaces das relíquias

Abra o inventário e use o botão direito na relíquia. A configuração fica disponível enquanto
o item estiver no inventário ou nos equipamentos. O efeito precisa estar permitido pelo servidor
e pelas preferências do personagem. Configurar não exige consumir a relíquia.

| Relíquia | Interface e uso |
|---|---|
| Hermes | Correio compartilhado com 20 espaços por mundo. Selecione um espaço do inventário e um do cofre, depois **Depositar**. Para retirar, escolha um espaço vazio no inventário. |
| Brokk | Configure largura/altura de 1 a 9, área, veios e limite de até 160 blocos. A picareta e proteções nativas continuam valendo. |
| Olhos Dourados | Selecione equipamento, um prefixo compatível e **Aplicar modificador**. O custo aparece em cobre. |
| Seshat | Selecione equipamento e **Aprimorar**. Até +10; custos crescentes. Dados da inscrição acompanham o item salvo. |
| Tártaro | Escolha uma das cinco posições e uma criatura derrotada. Aliados aparecem automaticamente quando equipado. |
| Gilgamesh | Deposite até 20 armas não consumíveis; ative/desative espaços e alterne o comportamento automático, ao atacar ou por classe. Mana e munição são consumidas. |
| Loki | Escolha uma forma desbloqueada no bestiário. O coelho é a forma inicial; outras dependem de criaturas derrotadas. |
| Dióscuros | Solicite vínculo a outro jogador. O destinatário precisa aceitar e possuir a relíquia. Ambos podem cancelar. |
| Armadura Tsukumogami | Selecione uma armadura, **Assimilar** e confirme o consumo. Clique nas memórias para ativar uma peça por posição. |
| Espada Tsukumogami | Selecione uma arma, **Assimilar** e confirme o consumo. Ative até três memórias para gerar ecos em ataques. |

As Autoridades Divinas herdam as interfaces dos componentes. Use o botão direito na Autoridade:

| Autoridade | Interface herdada |
|---|---|
| Criação | Seletor entre mineração de Brokk, forja dos Olhos Dourados e inscrições de Seshat. |
| Morte | Legião do Tártaro, ampliada para oito posições selecionadas e até 40 almas armazenadas. |
| Celestial | Correio de Hermes, mantendo os mesmos 20 espaços compartilhados no mundo. |
| Ilusões | Metamorfose de Loki, com as criaturas já desbloqueadas. |
| Arsenal | Arsenal de Gilgamesh, ampliado de 20 para 40 armas. |

Cofres, configurações e memórias continuam ligados ao personagem neste mundo. Consumir uma
relíquia em uma fusão não apaga esses dados. Ao voltar ao componente original, o combate usa
novamente os limites de 20 armas e cinco criaturas; espaços extras ocupados permanecem visíveis
para retirar itens ou limpar seleções. As demais Autoridades não precisam de menu próprio.

A assimilação consome o equipamento selecionado e guarda seus dados como memória neste mundo.
Memórias não são itens para retirada. Equipamentos do mesmo tipo não podem ser assimilados duas vezes.

Depósitos, retiradas, compras e assimilação são validados pelo servidor. Uma seleção desatualizada
é recusada e sincronizada novamente. Ao retirar itens, escolha primeiro o espaço vazio do inventário.
Reforja e inscrições usam moedas vanilla no inventário, incluindo os espaços de moedas.
No multiplayer, a confirmação atualiza os espaços alterados do inventário e seus dados de inscrição.
Abrir outro menu fecha o anterior; espaços e efeitos mantêm ordem estável.

Os limites de compatibilidade estão em [KNOWN_ISSUES.md](KNOWN_ISSUES.md).
