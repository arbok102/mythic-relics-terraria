# Estado do projeto — 0.4.1

128 relíquias registradas, 298 efeitos configuráveis e dez interfaces por botão direito,
também disponíveis pelas Autoridades correspondentes. Todas usam as artes fornecidas pelo
usuário e a numeração pública 001–128.

As 18 Autoridades 110–127 herdam os poderes dos componentes e possuem sinergias próprias,
com receitas de fusão pós-Moon Lord. A Centelha 128 evolui por oito estágios persistentes,
ganha atributos, pulsos e aura de cura e serve de catalisador reutilizável no estágio 7.
Criação oferece um seletor de interfaces; Arsenal permite 40 armas e Morte oito criaturas.
Os dados anteriores e espaços extras são preservados ao trocar de relíquia.

Implementados cofre compartilhado, arsenal de armas reais, seleção de prefixos, inscrições,
assimilação com confirmação de consumo, memórias selecionáveis, mineração em área/veios,
barreiras finitas, novos poderes das sete relíquias iniciais e mecânicas de economia/combate.
Os limites dos adaptadores e poderes ainda simplificados estão em KNOWN_ISSUES.md.

Validação:
- Suíte configurada: 44 testes aprovados.
- Empacotamento: zero erros e avisos C#.
- Servidor isolado: 1311 verificações de API aprovadas e servidor iniciado.
- Catálogo: 128 itens, 298 efeitos; 109 IDs de relíquias e 279 IDs de efeitos anteriores preservados.
- Dois clientes gráficos em servidor local: 888 verificações aprovadas.
- Cliente gráfico solo: 486 verificações aprovadas.
- Reconexão real: cinco verificações aprovadas, preservando personagem, inscrição e recarga da Fênix.
- Cobertos equipamento das 128 relíquias, artes, ataques, menus, transações e fabricação das 18 fusões.
- Combinações completas, longa duração, controle, modpacks e redes com latência/perda seguem pendentes.

Corrigidos inventário do dono desatualizado nas transações multiplayer, sobreposição de menus e
ordenação instável das listas. Protocolo v5; clientes e servidor devem atualizar juntos.

Recibos Arbok: pacote ec29186eaa0b4467819c44eb e servidor f663f16f55ec4805b02ac0f6.
Os testes são evidência limitada, não prova de paridade
com todos os poderes planejados.

Pacote: .artifacts/MythicRelicsTerraria-0.4.1.tmod.
SHA-256: 79c6058e3b49accc95896c0c28302483e45d58564e56c1e04ddbbb10960359a5.

Repositório público: https://github.com/arbok102/mythic-relics-terraria.
A publicação usa uma cópia de fontes revisada, sem histórico local, logs, saves ou credenciais.
