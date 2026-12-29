# Compatibilidade e pesquisa inicial

O mod compila contra os assemblies da instalação indicada em `TMLPath`, com TML_2026_10,
net8.0 e C# 12. O repositório upstream pode estar adiante da instalação.
Os projetos e scripts aceitam o caminho pela variável de ambiente. Não há dependências de mods de conteúdo.

Na versão 0.5.0, são 128 itens e o protocolo de rede é v6: atualize clientes e servidor juntos.
Os IDs das 109 relíquias e dos 279 efeitos anteriores foram preservados. As Autoridades usam os
mesmos efeitos, recargas e configurações dos componentes, sem empilhá-los duas vezes. Bloquear
uma Autoridade no servidor remove seus efeitos herdados, mantendo componentes permitidos que
estejam equipados separadamente.

A Centelha salva e sincroniza o estágio no próprio item. As fusões usam receitas nativas do tML,
com condição de Moon Lord e catalisador ascendido no inventário, sem consumir esse catalisador.
Cofres e memórias herdados permanecem no mesmo armazenamento por personagem e mundo.

0.2.0: os 109 itens e os cinco slots extras usam APIs nativas. Houve teste de carregamento dedicado,
registro, clonagem e serialização dos itens; isso não valida GUI, combate ou multiplayer real.
Eros só ajusta flechas vanilla elegíveis; reflexão e Cronos usam whitelist de flechas hostis comuns.
As relíquias não alteram diretamente atributos de acessórios de terceiros.

## Referências verificadas

- [tModLoader/ExampleMod](https://github.com/tModLoader/tModLoader),
  [licença MIT](https://github.com/tModLoader/tModLoader/blob/1.4.4/LICENSE),
  [ModPlayer](https://docs.tmodloader.net/docs/stable/class_mod_player.html) e
  [Basic Netcode](https://github.com/tModLoader/tModLoader/wiki/Basic-Netcode): hooks de equipamento,
  persistência, clonagem, dano e sincronização. As assinaturas foram conferidas também no XML instalado.
- [Patch oficial Player](https://github.com/tModLoader/tModLoader/blob/1.4.4/patches/tModLoader/Terraria/Player.cs.patch):
  ordem de cálculo, esquiva e confirmação de dano. Motivou preview sem consumo e confirmação em hooks posteriores.
- [Fargo's Souls](https://github.com/Fargo-Team/FargosSoulsMod) e
  [licença MIT](https://github.com/Fargo-Team/FargosSoulsMod/blob/master/LICENSE): referência conceitual de
  registro de efeitos, toggles persistentes e fusões. Implementação própria, sem copiar classes ou sprites.
- [Fargo's Mutant](https://github.com/Fargo-Team/FargosMutantMod) e
  [licença MIT](https://github.com/Fargo-Team/FargosMutantMod/blob/master/LICENSE): repositório atual localizado;
  nenhuma dependência ou integração adicionada.
- [Calamity público](https://github.com/CalamityTeam/CalamityModPublic) e
  [licença atual](https://github.com/CalamityTeam/CalamityModPublic/blob/1.4.4/LICENSE.md): código e assets
  proprietários; não presumir permissão de reutilização por estarem públicos. Usado somente como referência.
- [Magic Storage](https://github.com/blushiemagic/MagicStorage) e
  [licença MIT](https://github.com/blushiemagic/MagicStorage/blob/1.4.4/LICENSE): referência futura de
  armazenamento/UI. Sem reutilização de código; transações internas ainda não foram implementadas.
- [Wiki oficial do Thorium](https://thoriummod.wiki.gg/wiki/Thorium_Mod_Wiki) e
  [histórico oficial](https://thoriummod.wiki.gg/wiki/Version_history): origem identificada. Não foi verificado
  um repositório oficial com licença reutilizável; não copiar código/assets. Compatibilidade com Bard/Healer ainda pendente.
- [Acessórios vanilla](https://terraria.wiki.gg/wiki/Accessories) e
  [asas](https://terraria.wiki.gg/wiki/Wings): referências de design. A leitura direta da wiki foi indisponível
  pela ferramenta nesta sessão; comportamento do núcleo foi conferido no tML instalado.

Essa é a pesquisa necessária ao primeiro núcleo, não uma auditoria completa dos mods de referência.
Calamity Extra Music e suplementos musicais não são usados nesta etapa; nenhum arquivo musical foi buscado.

## Matriz real

| Ambiente | Estado |
|---|---|
| tModLoader instalado, sem mods de conteúdo | Compilação e empacotamento executados |
| Cliente gráfico / UI | Cenários solo e multiplayer aprovados; detalhes em TESTING.md |
| Dois clientes e servidor dedicado | Loopback aprovado; redes externas, latência e perda pendentes |
| Fargo's Souls / Soul of Eternity | Pendente |
| Calamity / Rogue | Pendente |
| Thorium / Bard / Healer | Pendente |
| Magic Storage | Pendente |

Não há modificações globais aos acessórios de outros mods, dependências obrigatórias de Fargo/Calamity/Thorium,
Curios, menus radiais ou teclas de poderes. Integração de APIs, fusões e slots adicionais foi
verificada no servidor isolado e em clientes gráficos reais; limites da cobertura em TESTING.md.
