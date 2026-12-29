# Apresentação da versão 0.6.2

Verificação focada em cliente gráfico de 960×720, com interface em 100% e 120%:
33 conferências do painel sem o aviso explicativo e dos limites do texto da Centelha nos oito estágios.
As posições e dimensões foram observadas no desenho nativo da janela de informações do item.
O resumo está em [playtest-0.6.2.json](Documentation/playtest-0.6.2.json).
A atualização trata da apresentação dos textos; as verificações de poderes, interfaces e multiplayer
anteriores permanecem documentadas abaixo. Os 51 testes locais também foram executados.

# Regressão da versão 0.6.1

A 0.6.0 foi reproduzida com a mesma exceção de coleção modificada do registro do usuário.
O novo teste mantém o botão direito ativo durante a travessia real dos filhos do painel;
os testes anteriores acionavam os cliques diretamente, fora dessa travessia.

A 0.6.1 passou em 68 verificações focadas, no cliente gráfico solo e em um cliente conectado
a servidor dedicado local. Cobertura: Arsenal de 20 espaços, rejeição de blocos mantendo o
cursor, passagem dos ticks do jogo, ida e volta de arma, repetição de pilhas, intervalo de
repetição preservado, fechamento/reabertura e armazenamento compartilhado sem perda de itens.
Também passaram os 51 testes locais e as 2.081 verificações de API.

O resumo com o hash do pacote está em [playtest-0.6.1.json](Documentation/playtest-0.6.1.json).
Esta atualização usa testes focados de interface; a última varredura gráfica completa das
128 relíquias e 18 fusões é a 0.6.0, documentada abaixo. O modpack completo do usuário não foi
usado na regressão: a falha também ocorreu em perfil isolado, sem outros mods de conteúdo.

# Verificação da versão 0.6.0

A suíte configurada executa 51 testes: núcleo C#, catálogo, artes, localizações e compilação.
O núcleo cobre limites de mensagens, preferências, recargas, herança, XP, inteiros e economia de fragmentos.
O slot nativo do cursor é reservado às operações de cursor; reciclagem e outras operações não podem usá-lo.

```powershell
python -m unittest discover -v
python tools/check_catalog.py
python tools/package_mod.py
python tools/headless_check.py
```

Os testes reais usam perfis temporários, sem alterar mundos e personagens de produção.
O mod de testes é separado e não faz parte do pacote instalado. Seus controles só funcionam
com a opção explícita de execução do harness. Som e música ficam desativados nesses perfis.

| Verificação | Cobertura |
|---|---|
| API do tModLoader | 2.081 verificações: 128 itens, efeitos, receitas, dados, permissões, cursor e reciclagem |
| Dois clientes gráficos e servidor local | 890 verificações: 128 relíquias em cada cliente, interfaces, transações e 18 fusões |
| Cliente gráfico solo | 488 verificações: 128 relíquias, combate, interfaces e 18 fusões |
| XP e interfaces | 26 verificações: pontos, pesquisa, poderes, memórias, espadas orbitais e escalas de interface |
| Cursor, obtenção e inteiros | 52 verificações: botões externos, pegar/colocar, pilhas, botão direito, repetição de pedidos, reciclagem, prévias e fabricação nativa por fragmentos |
| Reconexão | Oito verificações: identidade, item aprimorado, recarga, treino, banco de XP, pesquisa e sincronização |

A validação de obtenção inclui a execução nativa do gancho de recompensa numa criatura de teste
marcada como chefe. Não é uma campanha completa em todos os biomas. A suíte verifica as 109
receitas comuns registradas e fabrica amostras de cinco relíquias com fragmentos reais no inventário.
O teste de consumo mede a quantidade total entre pilhas, incluindo pilhas anteriores ao teste.

As capturas são feitas pelo próprio jogo, sem mover o ponteiro do usuário. As telas de melhorias
do Coração de Gigante e das Asas Reforçadas são verificadas na aba Melhorias; o teste exige os
valores esperados e rejeita decimais. O HUD compacto não é carregado.

O verificador de recibos exige os mesmos arquivos do mod nos perfis testados e no artefato,
as 128 relíquias por cliente, as contagens completas e nenhuma falha. O resumo público e o
SHA-256 estão em [Documentation/playtest-0.6.0.json](Documentation/playtest-0.6.0.json).
Logs, personagens, mundos e capturas ficam locais e não são publicados.

A cobertura não esgota combinações de poderes, partidas prolongadas, modpacks, controle ou
redes externas com latência e perda. As operações de cursor usam confirmação e identificação
do pedido; não há alegação de teste com falhas artificiais de rede ou de prevenção de personagens editados.
