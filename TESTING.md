# Verificação da versão 0.5.0

```powershell
python -m unittest discover -v
python tools/check_catalog.py
python tools/package_mod.py
python tools/headless_check.py
git diff --check
```

A suíte local possui **48 testes**: 42 casos do núcleo C#, três verificações de artes,
compilação do mod, paridade das localizações e o teste original do scaffold. O núcleo testa recargas, barreiras, PvP, preferências,
deduplicação, flags, timers, comandos de interface, fragmentos limitados, revisões e troco.
O catálogo também verifica os 128 registros e preserva os 109 IDs de relíquias e 279 IDs de efeitos anteriores.
Os novos casos exercitam herança e deduplicação das fusões, permissões das interfaces, marcos
monotônicos da Centelha e limites de seus atributos.

As verificações de artes conferem as 128 associações, integridade dos PNGs, transparência binária,
margens transparentes, ausência da faixa de rótulos, imagens distintas e hash da folha original.
O servidor confere a presença de cada recurso empacotado (PNG ou rawimg, formato usado pelo tML)
e a ligação de cada um dos 128 itens à textura correspondente. A numeração pública permanece
independente dos números internos usados por saves e regras de combate.

O diagnóstico de integração no servidor aprovou **1851 verificações de API**. Exercita registro
dos 128 itens e receitas, ItemIO, clones, equipamento, saves antigos, buffs, Ananta, consentimento,
depósito/retirada entre personagens, repetição de pedidos, alteração do item, cobrança atômica,
reforja preservando dados, assimilação, inscrição e absorção parcial/completa sem consumo duplicado.
Inclui as 18 sinergias, projéteis gerados, interfaces herdadas, limites de 40 armas/oito criaturas,
recargas e proteções coordenadas. As receitas nativas são bloqueadas sem Moon Lord ou com
Centelha de estágio 6, e liberadas com estágio 7 no mundo correto. Seus callbacks preservam o
catalisador, consomem os componentes e mantêm a maior inscrição apenas dos componentes.
Save, clone e sincronização da Centelha preservam o estágio; entradas inválidas são limitadas.

O servidor usa um mundo separado em .artifacts/headless, escuta em loopback e é encerrado pelo
próprio script. Não carrega personagens ou mundos de produção. O aviso de Console.Clear sobre
identificador inválido em processos sem janela é do console do tModLoader e não é uma falha
das verificações do mod.

O empacotamento teve zero erros e avisos C#. Pacote validado:
MythicRelicsTerraria-0.5.0.tmod, SHA-256
7485b19df607f0fab94d88ec2c5830e73d15631a5d7493fd6db28d55a81663c7.

Recibos locais: suíte d749e6d2514c41ae81530111 e servidor da5489a4988042bbb296c1fc.

Clientes gráficos reais aprovaram **890 verificações multiplayer e 488 solo**. Cada cliente
equipou as 128 relíquias por 24 atualizações, conferindo efeitos herdados, atributos e texturas.
Ataques reais atingiram um NPC de teste. As 18 fusões foram fabricadas por Main.CraftItem em
solo e multiplayer, verificando resultado, consumo dos componentes e preservação da Centelha.

Dez interfaces, menu de efeitos e seletor da Criação foram renderizados, com limites de painéis,
ordem dos espaços e exclusividade dos menus. Eventos nativos dos botões de mineração, fechamento
e seletor de fusões foram exercitados no solo. Transações multiplayer atravessaram sockets reais:
depósito, retirada por outro jogador, disputa por um espaço, reforja, inscrição, assimilação,
vínculos com consentimento e preferências. O teste reproduziu a falha de inventário do dono;
a rodada corrigida passou sem falhas.

Cliente A: 1280×720; cliente B: 1600×900; solo: 960×720. Os menus foram inspecionados no A e
no solo, com as escalas efetivas do jogo. Recibos brutos e capturas ficam em .artifacts/playtest-050-ship2,
fora da publicação. O mod PlaytestHarness é separado do mod distribuído e recusa execução fora
de um perfil temporário em .artifacts. Não deve ser habilitado no perfil normal do jogador.

Depois do empacotamento e do teste headless, reproduza o multiplayer com:

```powershell
$env:MYTHIC_PLAYTEST_RUN = 'ship2'
python tools/package_playtest.py
python tools/playtest_game.py server
python tools/playtest_game.py client-a
python tools/playtest_game.py client-b
python tools/check_playtest.py
```

O solo usa tools/playtest_game.py solo e tools/check_solo_playtest.py. O teste de reconexão
usa tools/check_reconnect_playtest.py com o servidor e cliente A em execução.
Uma rodada adicional deve usar outro rótulo em MYTHIC_PLAYTEST_RUN para criar perfis novos,
por exemplo `$env:MYTHIC_PLAYTEST_RUN = 'rodada2'`, antes de empacotar o harness e iniciar processos.
A reconexão verifica identidade, item inscrito, recarga da Fênix, handshake, treinamento, banco de XP e pesquisa.
O resumo técnico sem dados dos personagens está em Documentation/playtest-0.5.0.json.
Esses cenários não esgotam combinações de poderes, progressão inteira em uma partida normal,
longa duração, controle, modpacks, redes externas, latência e perda de pacotes.

O GitHub Actions executa o núcleo e as verificações de catálogo. O build completo precisa da
instalação local do tModLoader; configure TMLPath. No Windows sem runtime .NET 8 global, os
scripts locais usam o dotnet fornecido pelo tModLoader.

A verificação de treinamento usa `python tools/check_training_playtest.py` após o cenário
multiplayer. Confere concessão de XP pelo servidor, investimento, redistribuição, pesquisa,
recarga de poder manual, abas, empilhamento, prévia sem consumo, confirmação de absorção,
espadas orbitais e escala de interface. O check de API também rejeita dono falso, item não
possuído, repetição de requisição e sincronização antiga do inventário que tentaria regredir XP.

O harness solo mantém a simulação ativa quando sua janela está em segundo plano. Esse hook
existe apenas no mod de diagnóstico, verifica o perfil temporário e não integra o mod distribuído.
Os testes não acionam o ponteiro ou o teclado do sistema. Logs, saves e identidades dos testes
permanecem locais. O cliente solo usa sua própria pasta de mods, permitindo preparar o harness
com `python tools/package_playtest.py --stage-only` quando outros clientes já estiverem abertos.
