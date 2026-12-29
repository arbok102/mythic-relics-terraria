# Mythic Relics — Terraria Edition

Mod de relíquias para tModLoader 2026.10 / .NET 8, em desenvolvimento.
**Versão 0.6.2: painel de melhorias mais limpo e descrição da Centelha ajustada.**

O Arsenal aceita armas não consumíveis. Materiais rejeitados permanecem no cursor; a interface informa o motivo.

As relíquias comuns são encontradas na exploração e também fabricadas com Fragmentos Divinos.
O botão Reciclar relíquias quebra exemplares com confirmação. Veja [obtenção e receitas](RECIPES.md).

O diário mostra XP, níveis, pontos, melhorias individuais, pesquisa, poderes ativos e sinergias.
As melhorias usam valores inteiros e percentuais inteiros, indicando o próximo ganho. O HUD compacto foi removido.
P abre o diário; V usa o poder selecionado. Hermes e Gilgamesh têm grades de dez colunas,
busca, filtros, organização e transferências com empilhamento. Tsukumogami separa prévia e
confirmação da absorção. Os modos e dados anteriores foram preservados.

Os 128 itens usam as artes fornecidas na folha numerada 001–128. A numeração fica nos dados internos. As 18 Autoridades Divinas herdam os poderes e interfaces de seus componentes,
com uma sinergia adicional por Autoridade e sem duplicar efeitos ao equipar o componente junto.
Veja a [prévia e o mapeamento das artes](Art/README.md).

A [Centelha Divina](PROGRESSION.md) evolui por oito estágios conforme os chefes derrotados no
mundo, preservando o progresso no item. No estágio 7, serve como catalisador reutilizável para
as [fusões das Autoridades](FUSION_CATALOG.md): componentes, 10 Barras de Luminita e 20 fragmentos
lunares no Ancient Manipulator, em um mundo pós-Moon Lord.

As relíquias funcionam em slots nativos de acessórios. Abra o inventário e clique em **Relíquias**
para abrir o diário. A aba Detalhes permite configurar efeitos e escolher o poder manual.
Configurações do servidor têm prioridade. As teclas P e V podem ser alteradas nos controles.

Use o botão **Arsenal de Gilgamesh** do inventário para abrir o cinto, sem tecla dedicada.
Clique para pegar e colocar itens, empilhar e trocar; botão direito move uma unidade e Shift transfere pilhas.

Use o **botão direito** nos itens Hermes, Brokk, Olhos Dourados, Seshat, Tártaro, Gilgamesh,
Loki, Dióscuros e nas duas relíquias Tsukumogami para configurar seus sistemas.
O [guia das interfaces](WORKBENCH_GUIDE.md) explica depósitos, retiradas, custos e assimilação.
As Autoridades correspondentes abrem essas mesmas interfaces; Criação oferece um seletor
entre mineração, forja e inscrições. Arsenal amplia o depósito para 40 armas e Morte permite
oito criaturas selecionadas, preservando os dados ao trocar de relíquia.

Esta versão inclui armazenamento compartilhado por mundo, arsenal de armas reais, reforja com
seleção de prefixo, inscrições permanentes, assimilação de equipamentos, legião selecionável,
mineração em área/veios, metamorfose e vínculo com consentimento. Os poderes usam recargas,
limites de projéteis e adaptadores de compatibilidade. Armas canalizadas e criaturas com IA
especial não são reproduzidas integralmente; consulte as [limitações](KNOWN_ISSUES.md).

Para compilar, instale o SDK .NET 8 ou superior, Python 3 e tModLoader 2026.10. Aponte TMLPath
para a instalação do jogo:

```powershell
$env:TMLPath = 'D:\SteamLibrary\steamapps\common\tModLoader'
dotnet build MythicRelicsTerraria/MythicRelicsTerraria.csproj -p:BuildMod=false
python -m unittest discover -v
python tools/package_mod.py
python tools/headless_check.py
```

O empacotador preserva o pacote instalado antes de substituí-lo. O servidor de verificação usa
um mundo separado em .artifacts/headless e escuta somente em loopback. Recarregue os mods ou
reinicie o tModLoader após instalar uma atualização.

O GitHub Actions executa o núcleo C# e verifica o catálogo sem precisar dos arquivos de Terraria.
O build completo e os testes de integração precisam de uma instalação local autorizada do tModLoader.
O relatório em [TESTING.md](TESTING.md) separa os checks de API dos cenários executados nos clientes.

- [Catálogo das relíquias](RELIC_CATALOG.md) e [comportamento dos efeitos](ABILITY_CATALOG.md).
- [Receitas](RECIPES.md), [fusões](FUSION_CATALOG.md) e [progressão da Centelha](PROGRESSION.md).
- [Adaptação das interfaces e XP](Documentation/original-ui-port.md).
- [Testes](TESTING.md), [mudanças](CHANGELOG.md) e [compatibilidade](COMPATIBILITY.md).

Os ícones das relíquias são as artes fornecidas pelo usuário. Outros visuais usam referências
vanilla pela API do tModLoader. As interfaces reutilizam componentes originais do Mythic Relics. Não são distribuídos recursos de mods de terceiros.
