# Verificação da versão 0.3.1

```powershell
python -m unittest discover -v
python tools/check_catalog.py
python tools/package_mod.py
python tools/headless_check.py
git diff --check
```

A suíte local possui **39 testes**: 33 casos do núcleo C#, três verificações de artes,
compilação do mod, paridade das localizações e o teste original do scaffold. O núcleo testa recargas, barreiras, PvP, preferências,
deduplicação, flags, timers, comandos de interface, fragmentos limitados, revisões e troco.
O catálogo também verifica os 109 registros e preserva os 232 números de efeitos anteriores.

As verificações de artes conferem as 128 associações, integridade dos PNGs, transparência binária,
margens transparentes, ausência da faixa de rótulos, imagens distintas e hash da folha original.
O servidor confere a presença de cada recurso empacotado (PNG ou rawimg, formato usado pelo tML)
e a ligação de cada um dos 109 itens à textura correspondente. A numeração pública permanece
independente dos números internos usados por saves e regras de combate.

O diagnóstico de integração no servidor aprovou **848 verificações de API**. Exercita registro
dos 109 itens e receitas, ItemIO, clones, equipamento, saves antigos, buffs, Ananta, consentimento,
depósito/retirada entre personagens, repetição de pedidos, alteração do item, cobrança atômica,
reforja preservando dados, assimilação, inscrição e absorção parcial/completa sem consumo duplicado.

O servidor usa um mundo separado em .artifacts/headless, escuta em loopback e é encerrado pelo
próprio script. Não carrega personagens ou mundos de produção. O aviso de Console.Clear sobre
identificador inválido em processos sem janela é do console do tModLoader e não é uma falha
das verificações do mod.

O empacotamento teve zero erros e avisos C#. Pacote validado:
MythicRelicsTerraria-0.3.1.tmod, SHA-256
2044dd90263332514222fec760a94a1aa07002252e597f7953342f33f44e649d.

As verificações não são testes completos de combate. Ainda faltam partidas com dois clientes,
latência/desconexão, interação gráfica, resoluções diferentes e modpacks de conteúdo.

O GitHub Actions executa o núcleo e as verificações de catálogo. O build completo precisa da
instalação local do tModLoader; configure TMLPath. No Windows sem runtime .NET 8 global, os
scripts locais usam o dotnet fornecido pelo tModLoader.
