# Verificação da versão 0.4.0

```powershell
python -m unittest discover -v
python tools/check_catalog.py
python tools/package_mod.py
python tools/headless_check.py
git diff --check
```

A suíte local possui **44 testes**: 38 casos do núcleo C#, três verificações de artes,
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

O diagnóstico de integração no servidor aprovou **1311 verificações de API**. Exercita registro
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
MythicRelicsTerraria-0.4.0.tmod, SHA-256
de537701ca2f31da7de8ede0980b7db005b10762ed2cace1ff072970a0adb2a7.

Recibos locais: pacote 7d8aef818515469d9becc978 e servidor a103cd462cb64ed099e4e91c.

As verificações não são testes completos de combate. Ainda faltam partidas com dois clientes,
latência/desconexão, interação gráfica, resoluções diferentes e modpacks de conteúdo.

O GitHub Actions executa o núcleo e as verificações de catálogo. O build completo precisa da
instalação local do tModLoader; configure TMLPath. No Windows sem runtime .NET 8 global, os
scripts locais usam o dotnet fornecido pelo tModLoader.
