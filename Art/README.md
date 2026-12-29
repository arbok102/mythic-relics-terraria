# Artes das relíquias

O catálogo de 128 imagens foi fornecido pelo usuário. A cópia original está em
`Source/RelicCatalog001-128.png`, preservada sem alterações. A correspondência exata de números,
nomes e identificadores está em `Documentation/relic-art-order.tsv`.

Os sprites do jogo estão em `MythicRelicsTerraria/Assets/Relics`, em PNG RGBA de 48×48.
O importador exclui números, grade e fundo plano da folha; centraliza as silhuetas com margem
transparente e amostra a paleta original pelo vizinho mais próximo. Não desenha novas versões.
Uma prévia dos resultados está em `RelicSpritesPreview.png`.

- 001–109: associados às 109 relíquias originais.
- 110–127: associados às 18 Autoridades Divinas, com poderes e receitas de fusão.
- 128: associado à Centelha Divina, com oito estágios de progressão.

Todos os 128 sprites estão associados a itens ativos na versão 0.4.0.
O número exibido no catálogo é independente dos identificadores de saves, rede, efeitos e progressão.

Para reproduzir a importação no Windows com PowerShell 7 ou superior:

```powershell
./tools/import_relic_sprites.ps1
python tools/build_art_catalog.py
python tools/render_catalog.py
```
