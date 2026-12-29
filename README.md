# Mythic Relics — Terraria Edition

Mod de acessórios passivos para tModLoader 2026.10 / .NET 8, em desenvolvimento.
**Versão 0.3.1: 109 relíquias, 279 efeitos configuráveis e 10 interfaces exclusivas.**

Os 109 itens usam as artes fornecidas na folha numerada 001–128. Os números aparecem no menu
e nos tooltips; as imagens 110–128 ficam reservadas para conteúdo planejado.
Veja a [prévia e o mapeamento das artes](Art/README.md).

As relíquias funcionam em slots nativos de acessórios. Abra o inventário e clique em **Relíquias**
para pesquisar efeitos e ativá-los individualmente. Configurações do servidor têm prioridade.
Não existem teclas para ativar poderes.

Use o **botão direito** nos itens Hermes, Brokk, Olhos Dourados, Seshat, Tártaro, Gilgamesh,
Loki, Dióscuros e nas duas relíquias Tsukumogami para configurar seus sistemas.
O [guia das interfaces](WORKBENCH_GUIDE.md) explica depósitos, retiradas, custos e assimilação.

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
As verificações de API não substituem testes gráficos e partidas com dois clientes.

- [Catálogo das relíquias](RELIC_CATALOG.md) e [comportamento dos efeitos](ABILITY_CATALOG.md).
- [Receitas](RECIPES.md), [testes](TESTING.md), [mudanças](CHANGELOG.md) e [compatibilidade](COMPATIBILITY.md).

Os ícones das relíquias são as artes fornecidas pelo usuário. Outros visuais usam referências
vanilla pela API do tModLoader. Nenhum asset de outro mod é distribuído.
