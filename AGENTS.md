# AGENTS.md — Build the Boss

## 1. Finalidade e contexto

Este arquivo contém instruções permanentes para agentes de IA que auxiliam no desenvolvimento do **Build the Boss**, projeto acadêmico da Residência em Games, Trilha 2. Aplica-se a todo o repositório, salvo instruções mais específicas em subdiretórios.

- Idioma da comunicação, documentação, issues, PRs e mensagens de commit: português brasileiro.
- Nomes de classes, métodos, variáveis, arquivos de código e objetos técnicos: inglês, mantendo o padrão existente.
- Consulte [PROGRESS.md](PROGRESS.md) para o estado atual, resultados de testes, pendências, bloqueios e próximo passo. Não use este arquivo como diário de desenvolvimento.
- As referências de produto são a especificação oficial da Trilha 2, a ficha de entrega e o GDD aprovado. Se houver divergência entre esses materiais, decisões da equipe ou código, sinalize-a e solicite uma decisão quando necessário. Não invente requisitos.
- Verifique os arquivos reais do projeto e a branch atual antes de assumir que uma implementação descrita na documentação está presente.

## 2. Visão e limites do jogo

O jogador controla um cientista-vilão que constrói uma máquina de combate modular para derrotar um herói de poderes e comportamento fixos. A inspiração em Bad Piggies está na liberdade de montagem, na experimentação e no controle dos dispositivos; os personagens, recursos visuais e identidade do jogo são originais.

O MVP é um jogo de combate 2D em visão lateral, single-player contra CPU, com uma oficina, uma arena e um confronto completo. O ciclo é:

1. Menu e instruções.
2. Oficina: montar ou modificar uma máquina de exemplo.
3. Arena: pilotar, mirar, disparar e enfrentar o herói.
4. Resultado: vitória, derrota, retorno à oficina ou ao menu.

Vitória: reduzir a vida do herói a zero enquanto a máquina permanece operacional. Derrota: vida global da máquina chega a zero. O resultado deve permitir nova tentativa. A regra de empate simultâneo proposta é derrota; confirmar durante a implementação.

Pilares: criatividade na construção, equilíbrio entre custo/resistência/massa/mobilidade/poder de fogo e habilidade na pilotagem.

**Fora do MVP:** PvP, multiplayer, campanha, múltiplos heróis, progressão permanente, economia persistente, construção livre sem grade, destruição individual de peças e física articulada com um corpo rígido por módulo. Não acrescente esses recursos sem autorização.

## 3. Ambiente e organização técnica

- Unity 2D com Universal Render Pipeline (URP 2D), C# e Visual Studio.
- Utilizar a versão exata do Unity indicada em `ProjectSettings/ProjectVersion.txt`. Não atualizar a engine, pacotes ou pipeline sem aprovação.
- Controles pelo pacote Input System. Não introduzir o Input Manager legado para novas funcionalidades.
- Plataforma de entrega: Windows; build jogável completa em ZIP.
- Git, Git LFS, GitHub (repositório privado) e GitHub Projects.

Estrutura esperada (preserve o que já existe; confirme no repositório):

~~~
Assets/
├── Art/
│   ├── Animations/
│   ├── Characters/
│   ├── Components/
│   └── Environment/
├── Audio/
├── Data/
│   └── VehicleParts/
├── Input/
├── Prefabs/
│   └── VehicleParts/
├── Scenes/
├── Scripts/
│   ├── Combat/
│   ├── Construction/
│   ├── Core/
│   ├── Hero/
│   ├── UI/
│   └── Vehicle/
├── Settings/
└── ThirdParty/
Packages/
ProjectSettings/
AGENTS.md
PROGRESS.md
~~~

`Assets/Scenes/Arena.unity` é a cena compartilhada de combate. Cenas independentes de testes, como `HeroTest.unity` e uma futura cena de oficina, evitam conflitos de integração. Nomes ainda não implementados são propostas, não garantia de existência.

## 4. Regras de arquitetura

### Construção e dados

- Representar a montagem como peças com tipo, coordenadas inteiras na grade, orientação e configuração. Preferir uma estrutura de dados simples e independente da interface.
- Grade inicial proposta: **7 × 5** células; orçamento por montagem: **100 créditos**. São parâmetros de balanceamento configuráveis, não valores espalhados pelo código.
- A cabine é única, obrigatória, central e gratuita segundo o GDD. Cada célula contém no máximo uma peça; todas devem ficar dentro dos limites e conectar-se à cabine por adjacência ortogonal (horizontal ou vertical).
- Permitir posicionar, remover e rotacionar módulos orientáveis em múltiplos de 90 graus. A remoção devolve créditos. Impedir o início da batalha se a configuração final for inválida, mostrando o motivo.
- Usar ScriptableObjects para definições reutilizáveis e prefabs para representação física e visual. Não armazenar vida atual, estado de disparo ou outro estado mutável de cada instância em ScriptableObjects compartilhados.
- A interface de construção não deve depender diretamente da física da arena. A descrição da montagem é transferida para a arena, onde as peças são instanciadas.

### Catálogo de peças

Custos iniciais propostos no GDD para balanceamento:

| Tipo técnico | Peça | Custo | Função |
|---|---|---:|---|
| Cabin | Cabine | 0 | Núcleo obrigatório |
| Structure | Bloco estrutural | 5 | Massa e resistência |
| Armor | Blindagem | 10 | Aumenta a resistência global |
| Wheel | Roda motorizada | 10 | Locomoção terrestre |
| Thruster | Propulsor | 20 | Força direcional, sustentação e voo |
| Cannon | Canhão | 25 | Alto dano, cadência baixa |
| MachineGun | Metralhadora | 20 | Cadência alta, dano menor |
| Laser | Laser | 30 | Dano direcional com alcance limitado |

Não trate os valores provisórios de dano, massa, velocidade ou vida como definitivos. Use dados configuráveis e testes para ajustá-los.

### Veículo e física

- A máquina possui um único `Rigidbody2D` na raiz (`Player`). Os módulos filhos têm sprites e `Collider2D` e compartilham esse corpo. Não adicionar um Rigidbody2D individual por peça.
- Usar exclusivamente física 2D; não misturar colliders 3D com colliders 2D. Colliders físicos não devem ser triggers; triggers são úteis para detecção sem resposta física.
- Separar leitura de entrada e manipulação da física; usar `FixedUpdate` para a atualização do corpo rígido. Preservar os eixos de movimento que outro sistema controla.
- Massa total e vida máxima são compostas pelos atributos das peças. Manter `useAutoMass = false` quando o cálculo for definido pelos dados das peças.
- No MVP, rodas podem usar contato com o chão e forças de deslocamento simplificadas, com animação visual. Propulsores aplicam força na orientação configurada. A mobilidade deve depender dos módulos instalados.
- Priorizar a jogabilidade responsiva. Limitar velocidades e ajustar estabilidade. Evitar física articulada, simulação complexa de suspensão e desprendimento de partes.
- Separar composição física, movimento, armamento e vida. Não transformar a classe de montagem em um controlador geral de todos os sistemas.

### Controles e armamentos

O mapeamento pode ser alterado pelo jogador. Manter ações nomeadas no Input System, em vez de vincular a lógica do jogo diretamente a teclas físicas.

| Entrada padrão | Ação |
|---|---|
| A / D | Deslocamento horizontal |
| Espaço | Acionar propulsores |
| Mouse | Orientar a mira |
| Botão esquerdo do mouse | Disparar armas habilitadas |
| 1 a 4 | Alternar grupos de armas |
| Esc | Pausar |

- Cada arma pode pertencer a vários grupos. Regra proposta: se todas as armas de um grupo estiverem ativas, desativar todas; caso contrário, ativar todas. Nunca alterar uma arma que não faça parte do grupo acionado.
- Mouse define a mira; somente armas habilitadas respondem ao disparo. Canhão e metralhadora podem usar projéteis; laser pode aplicar dano em linha com intervalo controlado.
- O veículo possui vida global, sem destruição individual de peças. O herói também tem vida própria. Separar vida máxima de vida atual e garantir que recalcular a montagem não restaure vida durante um confronto.
- Evitar dependência direta entre as classes de herói, veículo e implementações concretas das armas. Estabelecer um contrato de dano compartilhado antes de integrar o combate.

### Herói, arena e interface

- O herói é controlado por CPU com máquina de estados simples: movimentação, ataque sinalizado e recuperação. Ataques iniciais propostos: investida e disparo de energia.
- O adversário deve conseguir ameaçar máquinas terrestres e aéreas, preservando janelas de reação. Sua configuração não muda de acordo com a montagem do jogador.
- Arena lateral com solo contínuo, limites e plataformas elevadas, espaço para manobrar e cenário que não esconda os ataques. O jogador não precisa voar para vencer.
- Interface mínima: menu, instruções, oficina (grade, catálogo, orçamento e grupos), HUD de vida/grupos, pausa e resultado. Priorizar um fluxo jogável completo antes de acabamento.

## 5. Direção visual e áudio

Usar greybox com sprites simples enquanto os recursos definitivos são produzidos. As cores abaixo são identificadores provisórios, não a paleta obrigatória da arte final.

| Elemento | Cor |
|---|---|
| Cabine | `#8B5CF6` |
| Estrutura | `#94A3B8` |
| Blindagem | `#475569` |
| Roda | `#222222` |
| Propulsor | `#F59E0B` |
| Canhão | `#DC2626` |
| Metralhadora | `#16A34A` |
| Laser | `#06B6D4` |
| Herói | `#2563EB` |
| Chão e plataformas | `#64748B` |

- Estética de ficção científica e humor cartoon: cientista maluco, herói original e máquina tecnológica modular.
- Separar visual da lógica e dos dados. Preservar ponto de encaixe, orientação, escala de grade e referência dos prefabs ao substituir placeholders.
- Garantir ao menos um elemento visual autoral animado e integrado ao jogo.
- Prever feedback sonoro de montagem, movimento, propulsão, disparo, impacto e resultado. Música é secundária caso falte tempo.
- Assets externos podem complementar o projeto somente com licença compatível. Registrar título, autor, origem, licença e uso; evitar copiar recursos das franquias de referência. Não incluir conteúdo de terceiros sem verificar sua licença.

## 6. Colaboração e versionamento

Equipe de três integrantes: líder/programador/game designer (jppgmx), segundo programador e artista responsável por animação/áudio. A coordenação da equipe define atribuições por issue. O líder integra os sistemas e orienta o escopo.

### Fluxo de tarefas

1. Registrar a issue no GitHub Projects com responsável, objetivo, escopo e critérios de aceitação verificáveis.
2. Sincronizar `main` com `git pull --ff-only origin main` e criar uma branch específica para a tarefa, com a área de trabalho limpa.
3. Desenvolver e testar na branch. Exemplos: `feat/12-construcao-modular`, `feat/13-ia-heroi`, `fix/15-colisao-cabine`. Os números são ilustrativos; usar o ID real da issue quando disponível.
4. Criar commits pequenos, coerentes e em português; revisar `git status`, `git diff` e `git diff --cached` antes do commit.
5. Publicar a branch, sincronizá-la com `origin/main`, resolver conflitos com o responsável e testar novamente.
6. Abrir Pull Request para `main`, vincular a issue (ex.: `Closes #13`), explicar a solução e os testes. Solicitar revisão de outro integrante.
7. Integrar após revisão e validação; atualizar o quadro e registrar o checkpoint em `PROGRESS.md`.

Estados do quadro: Backlog, A fazer, Em andamento, Em revisão e Concluído. A branch `main` deve permanecer estável; não fazer commits diretos, salvo decisão expressa da equipe.

### Padrão de commits

Usar Conventional Commits: `tipo(escopo): descrição`. Escopo é opcional. Descrever em português, com verbo no infinitivo.

| Tipo | Exemplo |
|---|---|
| feat | `feat: implementar construção em grade` |
| fix | `fix: corrigir colisão da cabine` |
| refactor | `refactor: separar cálculo de atributos` |
| docs | `docs: atualizar registro de progresso` |
| chore | `chore: configurar regras do Git LFS` |
| test | `test: validar orçamento da montagem` |

Não reescrever histórico compartilhado, usar push forçado, apagar trabalho de terceiros, criar commits, pushes, PRs ou merges em nome do usuário sem autorização explícita. Ao realizar uma tarefa local, forneça o comando de commit sugerido quando útil.

### Particularidades do Unity

- Versionar `Assets/` (incluindo seus arquivos `.meta`), `Packages/` (manifest.json, packages-lock.json), `ProjectSettings/`, documentação, `.gitignore` e `.gitattributes`.
- Não versionar `Library/`, `Temp/`, `Obj/`, `Logs/`, `UserSettings/`, `Build/`, `Builds/`, `.vs/`, projetos gerados pelo editor (`.sln`, `.csproj`), caches ou credenciais.
- Preservar GUIDs e metadados. Mover ou renomear assets preferencialmente pelo Unity; quando necessário fora dele, mover também o `.meta`. Nunca regenerar um `.meta` existente para corrigir uma referência.
- Usar Visible Meta Files e Force Text. Preservar a configuração de serialização e o formato de arquivos de cena/prefab. Não reserializar arquivos sem necessidade.
- Seguir as regras de Git LFS já definidas em `.gitattributes`; não colocar código, cenas YAML ou metadados no LFS. Não modificar suas regras ou migrar histórico sem aprovação.
- Evitar edições concorrentes em `Arena.unity`, prefabs compartilhados e configurações globais. Combinar integração de mudanças do artista e dos programadores.
- Salvar cenas/prefabs fora do Play Mode. Conferir erros de compilação, referências ausentes e colisões após mudanças. Não editar manualmente YAML de cena/prefab se o editor for o caminho mais seguro.
- Nunca publicar chaves SSH privadas, tokens ou outros segredos. Usar as credenciais configuradas normalmente para o projeto sem copiá-las.

## 7. Como o agente deve trabalhar

1. Ler este arquivo e `PROGRESS.md`, verificar os requisitos da tarefa, a branch e as alterações locais. Respeitar instruções adicionais dos diretórios afetados.
2. Identificar o código existente antes de propor uma mudança. Priorizar solução pequena, clara e compatível com o MVP. Não criar abstrações, pacotes ou frameworks sem necessidade.
3. Trabalhar em etapas e checkpoints. Explicar o objetivo, os arquivos afetados e o motivo das decisões. Se uma escolha de design ou requisito ainda estiver em aberto, perguntar uma coisa por vez.
4. Quando solicitado a orientar ou explicar, fornecer passos didáticos no editor e no código com caminhos, componentes, valores e resultado esperado. Não implementar automaticamente quando o pedido for só de orientação.
5. Quando autorizado a implementar, preservar alterações existentes, limitar o diff à tarefa, usar APIs compatíveis com a versão do Unity e evitar mudanças em arquivos sem relação com o pedido.
6. Testar o que for possível. Para mudanças de runtime, indicar como reproduzir no editor ou executar os testes disponíveis. Não afirmar que compilou, rodou ou validou o Unity sem evidência. Se não houver engine disponível, declarar a limitação.
7. Ao finalizar, resumir o que mudou, os testes efetivamente realizados, o que falta verificar e o próximo passo. Atualizar `PROGRESS.md` quando houver avanço ou decisão relevante; não marcar como concluído o que foi apenas proposto.

Nas dúvidas técnicas sobre Unity, Git ou dependências, consultar documentação oficial compatível com a versão utilizada. A IA é apoio à pesquisa, implementação, explicação e revisão; a equipe mantém responsabilidade pelas escolhas, testes e contribuições. Não registrar a IA ficticiamente como integrante ou atribuir trabalho a quem não o executou.

## 8. Critérios de entrega e qualidade

- Máquina de exemplo jogável; montagem válida respeita a grade/orçamento, e montagem inválida não inicia combate.
- Locomoção, mira, disparo, colisões, grupos e barras de vida funcionais; vitória e derrota encerram a partida e permitem nova tentativa.
- Testar configurações terrestres e aéreas. Adequar balanceamento e estabilidade antes de criar funcionalidades extras.
- Evidenciar programação/mecânicas, design de níveis, arte/animação autoral, áudio, processo da equipe e apresentação/build.
- Manter o quadro atualizado e evidências das contribuições reais. A ficha oficial precisa incluir informações de execução, controles, autoria, créditos de recursos externos, ferramentas e devlog.
- A entrega inclui build Windows em ZIP, links do repositório/quadro e ficha oficial preenchida. Testar o ZIP em outro computador e usar tags/releases para entregas estáveis, sem versionar o build bruto.
- Validar com a coordenação da Residência a adequação da equipe de três pessoas frente à especificação de quatro a seis. Consultar os prazos e critérios oficiais antes da submissão.

## 9. Manutenção deste arquivo

Alterar `AGENTS.md` apenas quando uma regra duradoura, requisito ou decisão arquitetural for aprovada pela equipe. O estado de tarefas, valores experimentais, datas, evidências de testes e débitos técnicos pertencem a `PROGRESS.md`. Se uma decisão alterar o GDD, atualizar também a documentação correspondente.
