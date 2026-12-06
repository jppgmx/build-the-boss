# PROGRESS.md — Build the Boss

**Checkpoint inicial:** 21/11/2026\
**Última conferência do repositório:** 06/12/2026\
**Referência:** GDD v0.1 (20/11/2026), guia SSH, guia Git e aulas de implementação 1–5.

Este arquivo é um registro vivo para a equipe e os agentes de IA. As instruções permanentes estão em [AGENTS.md](AGENTS.md).

> Estado conferido estaticamente na branch `feat/laser`, no commit `a046bba`, sincronizada com `origin/feat/laser`. Antes desta atualização documental, a working tree estava limpa; esta edição modifica apenas `Docs/PROGRESS.md`. A inspeção dos arquivos não substitui compilação, execução no Editor ou validação em Play Mode; esses testes não foram realizados nesta conferência.

## 1. Estado atual

| Etapa | Estado | Evidência ou verificação necessária |
| --- | --- | --- |
| Setup do projeto Unity 2D | Configurado, execução pendente | `ProjectSettings/ProjectVersion.txt` registra Unity 6000.3.29f1; falta abrir e compilar no Editor. |
| Branch e working tree | Conferido em 06/12/2026 | Branch `feat/laser`, HEAD `a046bba`, alinhada a `origin/feat/laser`; a única alteração local após a conferência é este registro. Issues e PRs não foram conferidos. |
| Estrutura e assets | Implementados | Cenas Arena, Workshop e ConstructionTest; dados e prefabs das oito peças; verificar referências no Editor. |
| Construção em grade | Implementada no código | Grade, orçamento, ocupação, rotação e validação por conectividade BFS em `VehicleGrid`; smoke test existe, mas não foi executado no Unity nesta conferência. |
| Oficina visual | Implementada no código/cena | Seleção, preview, posicionamento, remoção, rotação, orçamento e interface em `WorkshopController`/`WorkshopGridView`; validação visual e de interação pendente no Editor. |
| Integração Oficina/Arena | Implementada no código | `BattleSession` transfere a grade; `ArenaVehicleBuilder` instancia as peças e informa sucesso/falha; `ArenaMatchController` impede prosseguir se a reconstrução/atributos forem inválidos. Teste integrado pendente. |
| Atributos e vida | Implementados no código | `VehicleAssembly` calcula custo, massa, centro de massa e vida máxima; `Health` mantém vida atual/máxima e eventos. Testar no Play Mode. |
| Locomoção | Implementada no código | Rodas e propulsores são lidos em `FixedUpdate`; estabilidade, limites de velocidade e comportamento de contato ainda precisam de teste. Permanece relato de travamento ocasional em quina. |
| Combate e armamentos | Implementados parcialmente | Canhão, metralhadora e laser usam `WeaponBase`/`ProjectileWeapon` ou `LaserWeapon`; o controlador dispara todas as armas instaladas ao mesmo tempo. Grupos ainda não implementados; mira, colisões e dano aguardam Play Mode. |
| Herói | Implementado parcialmente | `HeroController` possui estados de movimento/ataque/recuperação e projétil de energia; teste de combate e comportamento em arena pendente. |
| HUD, resultado e pausa | Implementados no código/cena | Barras, feedback visual, vitória/derrota/retorno e pausa estão configurados; referências e fluxo completo não foram validados no Play Mode. Áudio permanece sem configuração comprovada. |
| Ordem visual | Ajuste registrado em commit | `a046bba` elevou o preview da oficina para order 100 e o sprite principal do laser para 3; o muzzle da metralhadora foi reposicionado. Conferir resultado visual no Editor. Os sprites continuam na Sorting Layer `Default`; `Ground` é outra Sorting Layer disponível, não aplicada globalmente. |
| Correções de scripts | Conferidas e já sincronizadas | Os 11 itens de `BuildTheBoss_Correcoes_Scripts.md` correspondem ao código da branch atual; não foi necessário substituir scripts nem `.meta`. Testes de compilação/Play Mode continuam pendentes. |
| Build Windows | Perfil configurado, build pendente | Existe `BTB-Windows.asset`; não há evidência de build Windows gerado ou testado. |
| Documentação e colaboração | Parcial | Este registro foi sincronizado com a branch atual; responsáveis, quadro, issues, PRs, acesso de todos e autorização da equipe ainda precisam ser confirmados. |

Legenda: **Relatado** = informado na conversa, sem inspeção atual; **Validado pelo líder** = funcionamento explicitamente confirmado pelo usuário; **Orientado** = passos/código apresentados, requer confirmação; **Produzida** = documento criado; **Planejado/Próximo/Pendente** = trabalho por executar ou confirmar.

## 2. Base técnica de referência das aulas

### Arena e física

Configuração de greybox ensinada para `Assets/Scenes/Arena.unity`:

| Objeto                      | Posição                       | Escala / configuração                      |
| --------------------------- | ----------------------------- | ------------------------------------------ |
| Main Camera                 | (0, 0, -10)                   | Ortográfica, Size 6                        |
| Global Light 2D             | —                             | Preservar iluminação URP 2D                |
| Environment                 | (0, 0, 0)                     | Identidade                                 |
| Ground                      | (0, -4.5, 0)                  | (20, 1, 1), Box Collider 2D                |
| Platforms/Platform01        | (-2, -1.5, 0)                 | (4, 0.4, 1), Box Collider 2D               |
| Platforms/Platform02        | (4, 1, 0)                     | (4, 0.4, 1), Box Collider 2D               |
| Player                      | (-7, 0, 0)                    | Rigidbody2D Dynamic, Gravity Scale 1       |
| Components                  | Local (0, 0, 0)               | Identidade                                 |
| Cabin                       | Local (0, 0, 0)               | (1, 1, 1), SpriteRenderer, Box Collider 2D |
| Structure (duas instâncias) | Locais (-1, 0, 0) e (1, 0, 0) | (1, 1, 1), SpriteRenderer, Box Collider 2D |

Os limites laterais definitivos ainda devem ser configurados. A rotação Z foi recomendada como congelada temporariamente para os primeiros testes de movimento; reavaliar na etapa de rodas/propulsores.

### Scripts, assets e contratos apresentados

Conferir se existem e se os nomes e assinaturas correspondem ao repositório antes de modificar.

| Caminho / elemento                                | Responsabilidade                                                                                                                             |
| ------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------- |
| `Assets/Input/GameControls.inputactions`          | Action Map Gameplay; ação Move (Value, 1D Axis, A=-1, D=+1).                                                                                 |
| `Assets/Scripts/Vehicle/VehicleMovement.cs`       | Referência InputActionReference; lê Move no Update e aplica velocidade horizontal em FixedUpdate; moveSpeed inicial 5.                       |
| `Assets/Scripts/Vehicle/VehiclePartType.cs`       | Enum com os oito tipos de peças.                                                                                                             |
| `Assets/Scripts/Vehicle/VehiclePartDefinition.cs` | ScriptableObject com DisplayName, PartType, Cost, Mass, HealthBonus.                                                                         |
| `Assets/Scripts/Vehicle/VehiclePart.cs`           | MonoBehaviour que expõe Definition e associa a instância aos dados.                                                                          |
| `Assets/Scripts/Vehicle/VehicleAssembly.cs`       | Identifica VehiclePart nos filhos ativos, soma atributos, define massa do Rigidbody e expõe TotalCost, TotalMass, MaxHealth e Recalculate(). |
| `Assets/Data/VehicleParts/CabinData.asset`        | Dados provisórios da cabine.                                                                                                                 |
| `Assets/Data/VehicleParts/StructureData.asset`    | Dados provisórios do bloco estrutural.                                                                                                       |
| `Assets/Prefabs/VehicleParts/Cabin.prefab`        | Cabine reutilizável.                                                                                                                         |
| `Assets/Prefabs/VehicleParts/Structure.prefab`    | Bloco estrutural reutilizável.                                                                                                               |

A implementação atual de `VehicleLocomotion` usa `Rigidbody2D.linearVelocity` (Unity 6), aplica força horizontal somente quando rodas estão em contato com as layers configuradas e aplica força dos propulsores enquanto Thrust está ativo. A cena Arena congela a rotação Z do corpo rígido; locomoção, colisões e estabilidade ainda precisam ser avaliadas no Play Mode.

### Valores experimentais usados nas aulas

| Peça      | Custo | Massa | Vida máxima adicional |
| --------- | ----: | ----: | --------------------: |
| Cabine    |     0 |     2 |                   100 |
| Estrutura |     5 |     1 |                    15 |

Resultado esperado para cabine + dois blocos com esses valores: custo 10, massa 4 e vida máxima 130. A Console deve informar os totais e o Rigidbody2D deve assumir a massa 4.

**Decisão confirmada no asset atual:** a cabine custa 0, com massa 2 e vida bônus 100. O bloco estrutural custa 5, com massa 1 e vida bônus 15. Assim, cabine mais dois blocos resulta em custo 10, massa 4 e vida máxima 130. Essa regra está alinhada ao GDD e deve ser preservada até nova decisão da equipe.

## 3. Checkpoint de construção e locomoção

Objetivo: manter a montagem em grade e a oficina integradas à Arena e validar no Unity o movimento dependente de rodas e propulsores.

- [x] Confirmar as implementações das aulas 3–5, seus prefabs, dados e commits.
- [x] Confirmar o custo da cabine e parâmetros iniciais de grade/orçamento.
- [x] Definir uma classe para representar a montagem e suas coordenadas inteiras.
- [x] Representar células ocupadas com `Dictionary<Vector2Int, VehiclePartDefinition>`.
- [x] Posicionar e remover peças, atualizando custo consumido ou recuperado.
- [x] Validar limites, unicidade da cabine e conexão ortogonal por BFS.
- [x] Adicionar seleção de peças e interação de posicionamento/remoção por interface.
- [x] Adicionar rotação de peças orientáveis em múltiplos de 90 graus e preview visual.
- [ ] Executar o smoke test no Unity e revisar montagem válida e inválida.
- [ ] Testar a transição Oficina → Arena e a reconstrução visual da montagem.
- [x] Implementar leitura de Move/Thrust e forças de rodas/propulsores em `FixedUpdate`.
- [ ] Testar no Play Mode a interação das rodas com o chão, a força dos propulsores, o limite de velocidade e a estabilidade física.
- [x] Publicar e sincronizar a branch de trabalho atual `feat/laser` com `origin/feat/laser` (HEAD `a046bba`, conferido em 06/12/2026).
- [ ] Revisar no Editor/Play Mode a integração da oficina, montagem e locomoção; a publicação da branch não equivale à validação funcional.

## 4. Backlog inicial do MVP

Este quadro é uma proposta de ordem e responsabilidades, não substitui as issues reais do GitHub Projects.

| Frente                         | Responsável proposto | Critério inicial de aceitação                                              |
| ------------------------------ | -------------------- | -------------------------------------------------------------------------- |
| Construção lógica e regras     | Líder                | Grade, ocupação, conexão, custo e validação funcional.                     |
| Oficina e montagem visual      | Líder                | Selecionar, posicionar, retirar e rotacionar peças; indicar saldo e erros. |
| Integração oficina/arena       | Líder                | Instanciar na arena exatamente a montagem válida.                          |
| Física de rodas e propulsores  | Programação          | Movimento depende das peças; sustentação funcional.                        |
| Herói e máquina de estados     | Segundo programador  | Movimento, ataque sinalizado, recuperação e teste isolado.                 |
| Vida e contrato de dano        | Programação          | Vida global da máquina e do herói; dano compartilhado.                     |
| Armas e grupos                 | Programação          | Mira, disparo, ativação/desativação de grupos sobrepostos e dano.          |
| Arte, animação e som           | Artista              | Sprites modulares, animação autoral, feedback sonoro e créditos.           |
| Arena definitiva               | Equipe               | Limites, espaço para manobrar e legibilidade.                              |
| Menu, HUD, pausa e resultado   | Líder / programação  | Fluxo jogável integral com vitória, derrota e nova tentativa.              |
| Balanceamento e build          | Equipe               | Máquinas viáveis, ZIP Windows executado em outro computador.               |
| Documentação e ficha acadêmica | Equipe               | Ficha preenchida, evidências, autoria, créditos e apresentação.            |

O líder pode iniciar a construção; o segundo programador pode desenvolver o herói em `HeroTest.unity` sem editar `Arena.unity`; o artista pode iniciar recursos em `Assets/Art/` e `Assets/Audio/`. Definir responsáveis reais por issue e acordar o contrato de combate para integração.

## 5. Pendências e riscos

- [ ] Verificar autorização para equipe de três integrantes (a especificação exige quatro a seis).
- [x] Confirmar a versão do Unity em `ProjectSettings/ProjectVersion.txt`: 6000.3.29f1.
- [ ] Confirmar acesso SSH e Git LFS de todos os integrantes. Em 21/11/2026, o SSH recebeu `Permission denied (publickey)`.
- [ ] Conferir `.gitignore`, `.gitattributes` e a preservação dos arquivos .meta.
- [x] Conferir branch, commits recentes e working tree: `feat/laser` está sincronizada com `origin/feat/laser` no commit `a046bba`.
- [ ] Confirmar issues/PRs e responsáveis reais no GitHub Projects; não inventar identificadores.
- [ ] Revisar os custos e atributos provisórios com o GDD e a equipe antes de considerá-los balanceados.
- [ ] Implementar e validar limites laterais para a máquina do jogador; o herói possui movimento limitado por código, mas não há limite equivalente confirmado para o veículo.
- [x] Separar vida atual e máxima em `Health` e configurar a vida do jogador a partir da montagem.
- [x] Integrar canhão, metralhadora e projéteis ao contrato de dano compartilhado; implementação presente, integração em Play Mode pendente.
- [x] Implementar laser de alcance limitado, colisão e dano contínuo em `LaserWeapon` (commit `8e3c9a9`).
- [ ] Validar no Play Mode o laser: mira, alcance, colisão, dano contínuo, desligamento do feixe, pausa e fim da partida.
- [ ] Implementar grupos de armas; atualmente o controlador dispara todas as armas encontradas e não há lógica de grupos.
- [x] Adicionar ao herói estados de movimento, ataque e recuperação com disparo de projétil de energia.
- [ ] Testar disparo, colisão, dano, vitória, derrota, HUD e retorno à oficina no Play Mode.
- [x] Implementar pausa/retomada, saída para oficina e prioridade do resultado sobre o overlay de pausa.
- [ ] Testar pausa/retomada e transições da partida no Play Mode.
- [x] Transferir a montagem entre oficina e Arena por `BattleSession` e reconstruí-la com `ArenaVehicleBuilder`; persistência em execução ainda requer teste integrado.
- [ ] Definir/implementar a persistência do remapeamento de controles.
- [x] Ajustar a ordem visual do preview da oficina e do sprite do laser no commit `a046bba`; validar o resultado visual no Editor.
- [ ] Verificar se recursos externos possuem licenças e créditos registrados.
- [ ] **Prioridade baixa — adiado:** investigar o veículo preso na quina quando uma roda perde parcialmente contato, embora outra ainda esteja apoiada; analisar geometria dos colliders e aplicação/distribuição das forças de tração.

### Marcos acadêmicos registrados no GDD

O GDD v0.1 informa apresentações síncronas em 21/11 e 28/11 (6 a 10 minutos, participação de mais de um integrante), entrega sem penalidade em 28/11 e com penalidade em 05/12. Confirmar as datas e condições na especificação oficial antes da submissão. Um integrante submete pelo Teams. O estado de realização desses marcos não foi confirmado.

## 6. Registro de checkpoints

### 21/11/2026 — Base técnica e orientação de colaboração

- Aulas 1–2: cena, chão, plataformas, Rigidbody2D e colliders. O líder confirmou a correção da colisão da cabine.
- Aula 3: orientação de Input System e movimento horizontal.
- Aulas 4–5: orientação de ScriptableObjects, prefabs, componentes e cálculo agregado dos atributos.
- Documentação de colaboração: guia Git e convenções de branches por tarefa.
- Preparado o presente registro e as instruções permanentes de AGENTS.md.
- Próxima ação: confirmar o estado real do projeto e iniciar o sistema de construção em grade.

### 21/11/2026 — Atualização da grade e integração documental

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; PR ainda não criado.
- Mudanças realizadas: atualização da branch a partir da `main` sem conflitos; integração de `AGENTS.md` e `Docs/PROGRESS.md`; implementação local em `VehicleGrid.cs` com grade 7 × 5, orçamento, ocupação, remoção e validação de conectividade por BFS; cenários iniciais em `VehicleGridSmokeTest.cs`.
- Testes realmente executados: somente inspeção estática e simulação Git. Não houve compilação ou execução no Unity neste checkpoint.
- Verificações que ainda faltam: executar o smoke test no Play Mode e revisar a implementação no editor.
- Decisões e divergências resolvidas: versão Unity confirmada em 6000.3.29f1; cabine confirmada como gratuita, com custo 0 no asset atual.
- Commit ou referência da integração (se houver): merge local `12565dd` da `main` em `feat/construcao-modular`; lógica da grade commitada em `87415b7` e validação de conectividade em `957fb36`.
- Próximo passo / bloqueios: revisar e publicar a implementação da oficina visual, separando-a das alterações dos arquivos de settings do Unity.

### 22/11/2026 — Oficina visual e consolidação da grade

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; PR ainda não criado.
- Mudanças realizadas: consolidação da grade 7 × 5 em `Assets/Scripts/Construction/VehicleGrid.cs`, incluindo cabine central, ocupação, orçamento, remoção e validação ortogonal por BFS; elaboração da cena `Assets/Scenes/Workshop.unity`; adição de `WorkshopController.cs`, `WorkshopGridView.cs` e `Assets/Prefabs/Construction/GridCell.prefab`; implementação de entrada por mouse em `Assets/Input/WorkshopControls.inputactions` para posicionar e remover blocos provisórios e atualizar a grade visual.
- Testes realmente executados: o build da solução pelo Visual Studio concluído com sucesso em 22/11/2026. O Test Explorer executou 0 testes e não encontrou testes registrados. Não houve execução registrada no Play Mode da oficina ou do smoke test.
- Verificações que ainda faltam: abrir `Workshop.unity` no Unity e testar posicionamento, remoção, limites, orçamento e referências; executar o smoke test no Play Mode e revisar a implementação por outro integrante.
- Decisões e divergências resolvidas: mantida a cabine gratuita no centro da grade e o orçamento de 100 créditos; rotação por interface ainda não foi implementada.
- Commit ou referência da integração (se houver): commits `87415b7` e `957fb36` registram a implementação e validação da grade; interação da oficina pronta para staging e commit separado das alterações de settings.
- Próximo passo / bloqueios: criar o commit da oficina, executar o Play Mode e publicar a branch após validar as referências da cena e do Input System.

### 22/11/2026 — Catálogo e interface da oficina

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; PR ainda não criado.
- Mudanças realizadas: `WorkshopController.cs` passou a selecionar peças, posicionar/remover módulos pela grade, bloquear interação sobre elementos da interface e informar créditos, seleção e status; `WorkshopGridView.cs` converte posição da tela para célula da grade; `Workshop.unity` recebeu a interface de oficina e referências do catálogo. Foram adicionados dados e prefabs de Blindagem, Canhão, Laser, Metralhadora, Propulsor e Roda, além dos assets existentes de Cabine e Estrutura. Também foi introduzido suporte de TextMesh Pro para os elementos visuais.
- Testes realmente executados: o build da solução pelo Visual Studio foi concluído com sucesso em 22/11/2026. O Test Explorer executou 0 testes e não encontrou testes registrados. Não houve execução registrada no Play Mode da oficina ou do smoke test.
- Verificações que ainda faltam: confirmar no Unity as referências da cena, dos dados e dos prefabs; testar seleção, posicionamento, remoção, limites, orçamento, raycast sobre a UI e renderização do catálogo; validar o smoke test de conectividade no Play Mode.
- Decisões e divergências resolvidas: a oficina oferece seleção, edição básica e rotação em múltiplos de 90 graus para peças marcadas como rotacionáveis. O posicionamento mostra preview verde ou vermelho e mantém a orientação ao instanciar a peça. Os custos e atributos dos novos módulos continuam provisórios e dependem de balanceamento.
- Commit ou referência da integração (se houver): a implementação está preparada para o commit `feat(workshop): implementar catálogo de peças e interface da oficina`.
- Próximo passo / bloqueios: revisar o staging integral, executar o Play Mode da oficina e publicar a branch após validar as referências da cena e do Input System.

### 22/11/2026 — Integração oficina e arena

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; PR ainda não criado.
- Mudanças realizadas: `BattleSession.cs` passou a preservar a grade de montagem entre cenas; `WorkshopController.StartBattle()` valida a conectividade e carrega `Arena`; `ArenaVehicleBuilder.cs` remove a montagem provisória da Arena e instancia os módulos da grade com posição e orientação; `Workshop.unity` recebeu o botão que chama `StartBattle`; `Arena.unity` recebeu o componente `ArenaVehicleBuilder`; `EditorBuildSettings.asset` inclui Oficina e Arena no build.
- Testes realmente executados: o build da solução pelo Visual Studio foi concluído com sucesso em 22/11/2026. Não há testes registrados no Test Explorer e não houve execução no Play Mode deste fluxo.
- Verificações que ainda faltam: executar a Oficina no Play Mode, validar montagem conectada/desconectada, iniciar a Arena pelo botão, confirmar a reconstrução das peças e verificar persistência da posição e da orientação.
- Decisões e divergências resolvidas: o fluxo atual impede a batalha apenas com validação de conectividade por BFS; não foi confirmado emparelhamento do fluxo com combate completo ou retorno à oficina.
- Commit ou referência da integração (se houver): implementação ainda não commitada na working tree.
- Próximo passo / bloqueios: testar a integração no Unity, revisar o diff e registrar o commit quando a equipe validar o fluxo.

### 28/11/2026 — Locomoção por rodas e propulsores

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; sem issue ou PR identificados.
- Mudanças realizadas: adicionados `WheelModule.cs`, `ThrusterModule.cs` e `VehicleLocomotion.cs`; roda aplica força horizontal apenas quando seu collider toca layers configuradas, propulsores aplicam força na direção local enquanto Thrust está pressionado; `GameControls.inputactions` ganhou ação Thrust vinculada à barra de espaço; prefabs de roda/propulsor receberam os módulos e a roda passou a usar `CircleCollider2D`; `Arena.unity` recebeu `VehicleLocomotion`, layer Ground para solo/plataformas e rotação Z congelada no Rigidbody2D; a implementação anterior `VehicleMovement` foi desativada nessa cena.
- Testes realmente executados: build da solução concluído com sucesso no Visual Studio; Test Explorer não encontrou testes. Não houve execução registrada no Play Mode.
- Verificações que ainda faltam: testar no Unity a detecção de contato, movimento terrestre, força/torque dos propulsores, limite de velocidade e compatibilidade da máquina com diferentes montagens; conferir efeitos dos ajustes URP listados no status.
- Observação relatada: quando uma roda perde parcialmente contato com a plataforma, a máquina pode prender-se na quina apesar de outra roda continuar apoiada. Investigar posteriormente a geometria dos colliders e a aplicação das forças de tração; prioridade baixa, adiado.
- Decisões e divergências resolvidas: locomoção depende da presença e contato das rodas; propulsão usa a orientação dos módulos e a entrada Thrust; a Arena mantém a rotação Z congelada nesta etapa. O comportamento de travamento permanece sem investigação ou correção.
- Commit ou referência da integração (se houver): mudanças ainda não commitadas.
- Próximo passo / bloqueios: executar Play Mode para validar a locomoção; manter a investigação do travamento da roda como tarefa futura de baixa prioridade e confirmar se os ajustes de URP fazem parte desta alteração.

### 28/11/2026 — Vida, HUD e resultado da partida

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; sem issue ou PR identificados.
- Mudanças realizadas: adicionados `IDamageable.cs` e `Health.cs` com vida máxima/atual, eventos de atualização e morte e recebimento de dano; `ArenaMatchController.cs` define a vida do jogador a partir de `VehicleAssembly`, atualiza barras, apresenta resultado, pausa o tempo ao terminar e permite retornar à oficina; a cena `Arena.unity` recebeu HUD, painel de resultado, botão de retorno, Health para jogador/herói e referências do controlador.
- Testes realmente executados: build da solução concluído com sucesso no Visual Studio. Não houve execução registrada no Play Mode; os métodos de dano de teste são contextuais de Editor e não substituem teste integrado.
- Verificações que ainda faltam: conferir as referências no Unity; testar atualização das barras, morte de cada combatente, resultado, pausa após encerramento e retorno à oficina; ligar as armas ao contrato `IDamageable` e testar o fluxo com dano de combate real.
- Decisões e divergências resolvidas: vida atual e máxima são separadas; vida do jogador deriva da montagem e vida do herói inicia pelo valor configurado; o contrato de dano é independente de armas concretas. Ainda não há integração observada que aplique dano de armas.
- Commit ou referência da integração (se houver): alterações ainda não commitadas na worktree.
- Próximo passo / bloqueios: executar Play Mode, integrar o dano das armas e revisar a cena e o fluxo de resultado.

### 29/11/2026 — Protótipo de canhão e dano por projétil

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch não reconfirmada neste checkpoint; sem issue ou PR identificados.
- Mudanças realizadas: adicionados `CannonWeapon.cs` para mirar em direção ao mouse e disparar com cadência configurável; `CannonProjectile.cs` aplica velocidade, ignora colliders do proprietário, causa dano a `Health` em colisão e expira após tempo configurado; `VehicleWeaponController.cs` obtém os canhões instanciados pelo construtor da Arena, atualiza a mira e aciona disparo; `GameControls.inputactions` ganhou Aim/Fire vinculados à posição e botão esquerdo do mouse; o prefab de Canhão ganhou pivô, cano, muzzle e configuração do projétil; a Arena recebeu o controlador e collider no herói; foi adicionado `Assets/Prefabs/Combat/CannonProjectile.prefab`.
- Testes realmente executados: build da solução concluído com sucesso no Visual Studio. Não houve execução registrada no Play Mode nem testes automatizados.
- Verificações que ainda faltam: conferir referências do prefab e da cena no Unity; testar mira, cadência, colisões, filtro do proprietário, dano ao herói, morte/resultado e comportamento quando o jogador morre; verificar casos de contato entre projétil e colliders sem `Health`.
- Decisões e divergências resolvidas: o protótipo aplica dano diretamente ao componente `Health`, e o controlador coleta canhões presentes na montagem construída na Arena; somente o canhão está conectado, sem evidência de metralhadora, laser ou grupos de armas.
- Commit ou referência da integração (se houver): alterações ainda na working tree, sem commit confirmado.
- Próximo passo / bloqueios: validar o canhão no Play Mode, completar as demais armas/grupos e revisar o fluxo de combate integrado.

### 29/11/2026 — IA inicial e ataque do herói

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; sem issue ou PR identificados.
- Mudanças realizadas: adicionado `HeroController.cs` com estados de movimento, ataque e recuperação, aproximação/manutenção de distância horizontal, voo com altura configurável, mira no jogador e disparo temporizado; adicionado `HeroEnergyProjectile.cs`, que ignora os colliders do proprietário, move-se sem gravidade e aplica dano a `Health` em colisão; criado o prefab `HeroEnergyProjectile.prefab`; `Arena.unity` recebeu `Rigidbody2D` cinemático, pivô de mira, muzzle e controlador do herói, com vida configurada em 500 e referências serializadas.
- Testes realmente executados: build da solução concluído com sucesso no Visual Studio. Não houve execução registrada no Play Mode nem testes automatizados.
- Verificações que ainda faltam: conferir as referências no Unity; testar movimento e limites do herói, tempos/feedback dos estados, mira, disparo, colisão e dano ao veículo; validar interação com fim de partida, vitória/derrota e retorno à oficina.
- Decisões e divergências resolvidas: o herói usa movimento cinemático e alterna movimento, ataque e recuperação; a vida inicial configurada na cena é 500; o ataque atual é um projétil de energia. A implementação não comprova ainda pausa, nem os demais tipos de ataque previstos.
- Commit ou referência da integração (se houver): mudanças ainda não commitadas na worktree.
- Próximo passo / bloqueios: executar Play Mode com a montagem do jogador e validar o fluxo de combate integrado; corrigir referências ou comportamento conforme os resultados.

### 05/12/2026 — Feedback de dano e sinalização de ataque

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; sem issue ou PR identificados.
- Mudanças realizadas: `Health.cs` publica `Damaged` com o dano efetivamente aplicado; `HealthBarHitFeedback.cs` escuta o evento, aplica um flash visual com fade não afetado pelo `timeScale` e aceita configuração opcional de áudio; `ArenaMatchController.cs` aceita sons opcionais de vitória/derrota; `HeroController.cs` ativa o indicador visual durante o estado de ataque e o desativa ao morrer; `Arena.unity` recebeu os componentes de feedback e o indicador do herói.
- Testes realmente executados: build da solução concluído com sucesso no Visual Studio. Não houve execução registrada no Play Mode nem testes automatizados.
- Verificações que ainda faltam: testar o feedback de dano, o flash durante o resultado pausado e a indicação de ataque no Unity; verificar referências serializadas. Os campos de áudio para impactos e resultados estão sem AudioSource/clips atribuídos na cena, portanto o feedback sonoro ainda não está comprovado.
- Decisões e divergências resolvidas: o feedback visual é dirigido pelo evento de dano e a indicação do herói acompanha o estado Attack; os recursos de áudio são opcionais no código, mas não configurados nesta cena.
- Commit ou referência da integração (se houver): alterações ainda não commitadas na worktree.
- Próximo passo / bloqueios: executar Play Mode para validar a resposta visual e configurar/testar áudio quando os clips apropriados estiverem disponíveis.

### 05/12/2026 — Pausa da partida e perfil Windows

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/construcao-modular`; sem issue ou PR identificados.
- Mudanças realizadas: adicionado `BattlePauseController.cs`, que alterna pausa e retomada, restaura `Time.timeScale` ao sair para a oficina e impede abrir a pausa durante o resultado; `GameControls.inputactions` ganhou ação Pause ligada a Escape; `Arena.unity` recebeu overlay com botões de continuar e sair para a oficina e integração do controlador com o resultado; `ArenaMatchController` fecha o overlay de pausa antes de apresentar o resultado. Também foi criado o perfil de build Windows `Assets/Settings/Build Profiles/BTB-Windows.asset`, e `ProjectSettings.asset` recebeu identificação do produto Build the Boss, janela redimensionável de 1280 × 720 e modo de tela janela sem bordas.
- Testes realmente executados: build da solução concluído com sucesso no Visual Studio. Não houve execução registrada no Play Mode nem build Windows produzido/testado.
- Verificações que ainda faltam: testar Escape, continuar, sair para oficina, interação entre pausa e resultado e restauração de `Time.timeScale`; revisar perfil Windows e gerar/testar o build de entrega.
- Decisões e divergências resolvidas: resultado da partida tem prioridade sobre o overlay de pausa; sair da batalha restaura o tempo antes da troca de cena. O perfil configura Windows, mas a produção e validação do executável ainda não foram confirmadas.
- Commit ou referência da integração (se houver): alterações ainda não commitadas na worktree.
- Próximo passo / bloqueios: validar o fluxo de pausa no Play Mode e testar o perfil/build Windows antes da entrega.

### 06/12/2026 — Metralhadora e sistema compartilhado de projéteis

- Responsável: Líder (jppgmx).
- Issue / branch / PR (se houver): branch `feat/metralhadora`, sincronizada com `origin/feat/metralhadora`; commit `41d8646`.
- Mudanças realizadas: criada a base `ProjectileWeapon` para parâmetros, mira, cadência e disparo; `CannonWeapon` e `MachineGunWeapon` reutilizam essa implementação; o projétil comum foi renomeado de `CannonProjectile` para `BulletProjectile` e continua ignorando o proprietário, movendo-se sem gravidade e aplicando dano a `Health`; adicionado o prefab `MachineGunProjectile` e configurado o prefab da metralhadora para disparar com o controlador compartilhado. A worktree tem ainda uma alteração não commitada em `MachineGunProjectile.prefab`, que separa o visual do objeto com collider e ajusta a orientação/dimensão visual do projétil.
- Testes realmente executados: build da solução concluído com sucesso no Visual Studio. Não houve execução registrada no Play Mode nem testes automatizados.
- Verificações que ainda faltam: testar no Unity a mira e cadência de ambos os armamentos, colisão e dano dos projéteis, configuração visual/collider do prefab local e compatibilidade com pausa e encerramento da partida.
- Decisões e divergências resolvidas: canhão e metralhadora compartilham agora a mesma implementação base de arma e projétil, com configuração própria nos componentes/prefabs. Laser e grupos de armas seguem pendentes.
- Commit ou referência da integração (se houver): código base commitado em `41d8646`; ajuste posterior do prefab da metralhadora permanece local e não commitado.
- Próximo passo / bloqueios: validar o prefab e os dois armamentos no Play Mode; revisar a alteração local de `ProjectSettings/ProjectSettings.asset`, que aparece modificada no status mas não apresenta diff textual.

### 06/12/2026 — Implementação local do laser

- Responsável: não confirmado.
- Issue / branch / PR (se houver): branch `feat/laser`; sem issue ou PR identificados.
- Mudanças realizadas: criado `LaserWeapon.cs`, que mira, executa raio 2D até alcance configurável e aplica dano contínuo ao alvo com `Health`; o `VehicleWeaponController` encontra lasers na montagem, compartilha a mira e encaminha o estado do disparo; criado o material `LaserBeamMaterial.mat` e configurado o prefab `Laser.prefab` com pivô, muzzle, cano, emissor e feixe `LineRenderer`. Também foram ajustadas layers e máscaras de colisão em prefabs e na Arena, adicionadas as layers `Hero` e `PlayerVehicle`, e configurada força no prefab do propulsor.
- Testes realmente executados: nenhum teste nem validação no Play Mode nesta etapa.
- Verificações que ainda faltam: conferir referências serializadas no Unity; validar visual do feixe, mira, alcance, colisão, dano ao herói, pausa e fim da partida; validar que as layers e máscaras de colisão não prejudiquem projéteis ou locomoção.
- Decisões e divergências resolvidas: o feixe usa `Physics2D.Raycast`, `LineRenderer` e dano por segundo configurável. A implementação está local e ainda não foi validada; grupos de armas permanecem pendentes.
- Commit ou referência da integração (se houver): alterações locais ainda não commitadas.
- Próximo passo / bloqueios: revisar o staging e executar a validação integrada no Play Mode antes de considerar o laser concluído.

### 06/12/2026 — Refatoração do contrato comum das armas

- Responsável: não confirmado.
- Issue / branch / PR (se houver): branch `feat/laser`; sem issue ou PR identificados.
- Mudanças realizadas: criada `WeaponBase` com `AimAt` virtual, `TryFire` abstrato, referências comuns de mira e muzzle e propriedade `Owner` que busca `Health` na hierarquia uma única vez; `ProjectileWeapon` e `LaserWeapon` herdam da base; o `VehicleWeaponController` coleta armas via `WeaponBase`, chama `TryFire` e encerra especificamente os lasers com `Stop`.
- Testes realmente executados: o usuário confirmou que a refatoração funcionou e que as armas estão funcionando. Nenhuma execução independente de build ou testes automatizados nesta etapa.
- Verificações que ainda faltam: validar no Unity referências dos prefabs, pausa e fim da partida; grupos de armas seguem pendentes.
- Decisões e divergências resolvidas: a base centraliza mira e proprietário, mas mantém o disparo polimórfico; `Stop` continua específico do laser.
- Commit ou referência da integração (se houver): alterações locais ainda não commitadas.
- Próximo passo / bloqueios: continuar a integração de combate e validar os fluxos pendentes no Play Mode.

### 06/12/2026 — Conferência do estado da branch feat/laser

- Responsável: jppgmx (autor/committer dos commits recentes, conforme o histórico Git).
- Issue / branch / PR (se houver): branch `feat/laser`, sincronizada com `origin/feat/laser`; commits recentes `8e3c9a9`, `3815c3d`, `3433955` e `a046bba`. Issues e PRs não foram conferidos.
- Mudanças realizadas: o laser de alcance limitado e dano contínuo foi implementado; as armas foram consolidadas sob `WeaponBase`; a validação da montagem e do construtor da Arena foi reforçada, assim como verificações de atributos, entrada e fim de partida; o preview da oficina foi elevado para order 100, o sprite principal do laser para 3 e o muzzle da metralhadora foi reposicionado. A lógica de grupos de armas ainda não existe.
- Testes realmente executados: inspeção estática dos arquivos e do histórico Git; a branch estava sincronizada e a working tree limpa antes desta atualização documental, que modifica apenas `Docs/PROGRESS.md`. Não foi executado Unity, Play Mode, build Windows ou teste automatizado nesta conferência.
- Verificações que ainda faltam: validar referências e renderização no Editor; testar oficina, transição e montagem na Arena, locomoção, canhão/metralhadora/laser, dano, vitória/derrota, pausa e retorno à oficina; implementar grupos de armas e remapeamento persistente; confirmar limites da máquina e balanceamento.
- Decisões e divergências resolvidas: a Sorting Layer disponível chamada `Ground` não está aplicada aos sprites; a correção recente usa principalmente `Order in Layer` enquanto os sprites permanecem em `Default`. A presença de código não foi registrada como prova de funcionamento em Play Mode.
- Commit ou referência da integração (se houver): HEAD `a046bba` (`fix: corrige ordem das camadas de sprites`), sincronizado com `origin/feat/laser` em 06/12/2026.
- Próximo passo / bloqueios: abrir o projeto na versão Unity indicada, testar primeiro Oficina → Arena e as referências; depois validar locomoção e combate integrado e atualizar este registro com resultados observados.

### 06/12/2026 — Sincronização do arquivo de correções de scripts

- Referência: `BuildTheBoss_Correcoes_Scripts.md`, recebido em `C:\Users\JP\Downloads`; o próprio documento informa que foi elaborado a partir de um ZIP anterior, sem conter o ZIP nesta conferência.
- Comparação realizada: os 11 itens efetivos já estão refletidos nos scripts atuais: validação de montagem/construção e falha explícita na Arena; proteção do controlador legado de movimento; intervalo mínimo de áudio no feedback de dano; normalização da rotação; remoção de logs por frame; verificações da Input Action de pausa; interrupção do laser em retornos antecipados/ao desabilitar o controlador; e remoção da atribuição duplicada de velocidade do projétil. A inspeção também confirmou a guarda do array de armas e a rotação do projétil alinhada com a trajetória.
- Alterações aplicadas: nenhuma substituição de script ou `.meta` foi necessária; o código existente já corresponde às correções listadas. Atualização feita somente neste registro para documentar a sincronização.
- Testes realmente executados: leitura dos scripts atuais e comparação estática com os itens descritos no arquivo. Não houve compilação ou execução no Unity.
- Verificações que ainda faltam: executar os testes sugeridos pelo documento no Editor/Play Mode; conferir referências da cena e resultado visual. A inspeção estática da máscara do laser (`m_Bits: 192`) e do `TagManager.asset` confirma que o raycast inclui `Ground` (layer 6) e `Hero` (layer 7), sem incluir `PlayerVehicle` (layer 8); validar esse comportamento em execução continua pendente.
- Próximo passo / bloqueios: não copiar cegamente os scripts do ZIP antigo sobre a branch atual; validar no Unity e só corrigir divergências concretas que aparecerem.

### Modelo para novo checkpoint

Copiar e preencher ao terminar uma etapa relevante. Manter registros recentes úteis, sem duplicar toda a issue ou o histórico Git.

```
### AAAA-MM-DD — Título do checkpoint

- Responsável:
- Issue / branch / PR (se houver):
- Mudanças realizadas (arquivos e comportamento):
- Testes realmente executados e resultado:
- Verificações que ainda faltam:
- Decisões e divergências resolvidas:
- Commit ou referência da integração (se houver):
- Próximo passo / bloqueios:
```

Atualizar também a tabela de estado e as pendências correspondentes. Não apagar evidências de falhas ainda relevantes nem marcar tarefa como concluída sem confirmar os critérios de aceitação.
