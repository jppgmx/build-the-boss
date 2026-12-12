# PROGRESS.md — Build the Boss

> **Painel de execução do projeto** · Atualização documental: **12/12/2026** · Meta informada de entrega: **12/12/2026**  
> Fonte técnica: GDD v0.1 (20/11/2026), histórico de desenvolvimento e última conferência estática registrada neste documento.  
> **Instruções permanentes:** `AGENTS.md`. **Histórico detalhado:** `PROGRESS_HISTORICO_ATE_2026-12-06.md` (arquivar ao lado deste arquivo, se desejar).

## 1. Resumo executivo

**Objetivo do MVP:** navegar do menu principal e instruções até a oficina, construir uma máquina modular no Workshop, pilotá-la contra o herói na Arena e encerrar a partida com vitória/derrota e opção de retornar à oficina. Uma arena, um herói e um confronto completo.

**Estado:** os sistemas centrais estão implementados no código, e o líder relatou/mostrou o uso simultâneo de **canhão, metralhadora e laser** no Unity. **Ainda falta comprovar a build Windows distribuível e o teste integral de regressão**, especialmente após as correções recentes. Não confundir captura de tela, inspeção estática e execução completa da build.

**Decisão de escopo (06/12):** não implementar agora grupos de armas (1–4), remapeamento persistente, arenas adicionais ou outras mecânicas. Priorizar estabilidade, arte/animação, áudio, documentação e entrega.

### Convenções de evidência

- **Código conferido:** implementação identificada na última inspeção estática do repositório; não prova funcionamento em execução.
- **Observado/relatado pelo líder:** comportamento mostrado em imagem ou explicitamente confirmado durante o desenvolvimento; não substitui teste formal de regressão.
- **Pendente de validação:** exige execução no Editor, na build ou conferência do Inspector/Unity.
- **Planejado/adiado:** não faz parte da entrega atual, salvo revisão expressa de escopo.

## 2. Estado dos sistemas

| Área | Situação em 12/12 | Evidência e próximo cuidado |
| --- | --- | --- |
| Projeto e ambiente | Configurado; compilação C# validada, execução pendente | Unity **6000.3.29f1** em `ProjectSettings/ProjectVersion.txt`; `EditorBuildSettings.asset` com `MainMenu`, `Workshop` e `Arena`; `Assembly-CSharp.csproj` compilou via `dotnet build --no-restore` com 0 erros/0 avisos (**código conferido / compilação**, sem abertura do Editor nesta conferência). |
| Oficina e grade | Implementada; validação terminal/direcional e botão de retorno ao menu adicionados | Grade **7 × 5**, orçamento **100**, catálogo, posicionar/remover, rotação, preview, popup de instruções (`?`) e BFS. Em 10/12: adicionadas flags `isTerminalAttachment` (`WheelData`, `ThrusterData`) e `attachOnlyInFacingDirection` (`ThrusterData`) em `VehiclePartDefinition.cs`; `VehicleGrid.TryValidateConnectivity` agora restringe rodas/propulsores a blocos normais (permitindo lado a lado se cada um tiver apoio normal) e valida a direção de encaixe do propulsor com mensagens específicas (`CanPlace` mantido livre). Adicionado `MainMenuButton` (`Menu`) ao lado de `HelpButton` (`?`) chamando `WorkshopController.ReturnToMainMenu()` (**código conferido / compilação**). Validar no Editor. |
| Peças e física | Implementadas; locomoção por rodas suavizada, giro visual e partículas nos propulsores | Oito categorias; um `Rigidbody2D` por máquina (`Interpolate` ativo em `Player`, legado `VehicleMovement` removido da `Arena.unity`); plataformas móveis `Kinematic` com `PlatformEffector2D` (`groundLayers: 192`). Em 10/12: `WheelModule.cs` filtra contatos vindos de baixo (`GetContacts` + `minGroundNormalY: 0.5`) e gira o filho `Wheel/Visual` proporcionalmente à velocidade (com giro livre/desaceleração no ar); `VehicleLocomotion.cs` usa aceleração/frenagem proporcionais (`accelerationResponseTime: 0.2`, `brakeForcePerWheel: 35`, `brakeResponseTime: 0.25`); `WheelGrip.physicsMaterial2D` reduzido para `friction: 0.02` (`Minimum`); `Wheel.prefab` com `CircleCollider2D` raio `0.5` e `driveForce: 25`; `Thruster.prefab` com `ExhaustParticles` acionado via `ThrusterModule.SetThrustVisual` (**código conferido / compilação**). Validar no Play Mode. |
| Workshop → Arena | Implementado; validação integral pendente | `BattleSession`, `ArenaVehicleBuilder` e validações de construção/atributos; `MainMenuController.Play()` e `WorkshopController.ReturnToMainMenu()` limpam `BattleSession` (**código conferido**). Testar troca de cenas e reconstrução de diferentes máquinas. |
| Armas | **Três armas visíveis juntas**; ajuste para plataformas one-way e camadas das torres | `WeaponBase`, `ProjectileWeapon`, `CannonWeapon`, `MachineGunWeapon`, `LaserWeapon`, `BulletProjectile`. `Cannon/TurretBase`, `MachineGun/TurretBase` e `Laser/TurretBase` padronizados em `Order = 1` (`91392aa`, entre base `0` e `Barrel = 2`). `Laser.prefab` com `maxRange: 10` (layer ainda `0`, conferir se deve ir para `Vehicle` 8); laser e projéteis (`BulletProjectile`, `HeroEnergyProjectile`) ignoram `Platform` quando apontam/voam horizontalmente ou para cima (`y >= -0.01f`) (**código conferido**). Testar dano, plataformas, alcance e pausa no Editor. |
| Herói e dano | Implementados; sprite/arma e ordem de camadas ajustados | IA de movimento/ataque/recuperação; `Health` e eventos; `Hero` e filhos na layer `Hero` (9) em `Arena.unity`; sprites do herói/arma integrados via PR #9 (`687f19a`); `Hero/Herogun` ajustado para `Order = 1` e `Hero/AttackIndicator` para `Order = 6` (`91392aa`). Confirmar ataques, projétil em plataformas e dano nas duas direções. |
| Menu, HUD, pausa e resultado | Implementados; retorno `Workshop → MainMenu` e preview ajustados | `MainMenu.unity`, `MainMenuController.cs`, `InstructionsPopup.cs` (em `MainMenu` e `Workshop`), `MainMenuButton` na `Workshop.unity` ao lado do `?` (antes de `InstructionsUI` na hierarquia), `Board/PlacementPreview/Square` ajustado para `Order = 11` (`91392aa`), barras de vida e menu `Esc` na Arena (**código conferido**). Testar fluxo completo e alinhamento visual no Editor. |
| Arte e animação | Sprites das peças, herói, tileset e camadas integrados | `Assets/Art/Components/spritesheet.png` aplicado nos prefabs, modelo do herói (PR #9 `687f19a`), tileset/plataformas na Arena (PR #11 `b5c77a4`), giro visual em `Wheel/Visual`, partículas `ExhaustParticles` (`Order = -1`) e padronização de `Order in Layer` (`91392aa`, com plataformas em `-2` atrás do jato) (**código conferido**). Falta confirmar ao menos uma animação **autoral integrada**. |
| Áudio | Não comprovado na cena | Campos opcionais de sons e feedback de dano existem. Importar, associar, ouvir e creditar os recursos. |
| Build Windows | Perfil configurado; build não comprovada | `Assets/Settings/Build Profiles/BTB-Windows.asset` (`m_OverrideGlobalSceneList: 0`, herda `MainMenu`, `Workshop`, `Arena` de `EditorBuildSettings.asset`); gerar ZIP, executar fora do Editor e testar em outra máquina, se possível. |
| Documentação e colaboração | Em andamento | Professor já foi comunicado, segundo relato do líder, da redução da equipe; atualizar responsabilidades, ficha, créditos e evidências reais de GitHub/Projects. |

## 3. Próximas ações — até a entrega

Ordem por **risco para a entrega**, não por número de aula. Marcar `[x]` somente depois de executar e registrar a evidência.

### P0 — Bloqueadores

- [ ] **Teste integral no Editor:** `MainMenu` (Jogar, Instruções/Esc/Fechar, Sair) → `Workshop` (instruções `?`/Esc/Fechar, botão `Menu`, validação de rodas/propulsores e direção do propulsor, montar máquina válida) → `Arena` → disparos/dano → vitória ou derrota → retorno → segunda batalha. Registrar resultado, data e problemas.
- [ ] **Teste de falha controlada:** prefab ausente e atributos inválidos devem bloquear a partida com erro claro; restaurar referências após o teste.
- [ ] **Teste de combate e física:** locomoção suavizada das rodas em máquinas leves e pesadas, giro visual de `Wheel/Visual`, contato filtrado (sem tração em paredes/teto), partículas de `ExhaustParticles` nos propulsores (e avaliar `Simulation Space` em `World` vs `Local`), canhão, metralhadora e laser juntos; plataformas móveis (`MovingPlatform` + `PlatformEffector2D` + `Kinematic`) e tração das rodas sobre `Platform` (`groundLayers: 192`); layer de `Laser.prefab` (atualmente `0`); disparo/laser atravessando plataforma de baixo/horizontal e bloqueando de cima; alcance máximo (`maxRange: 10`); projéteis não acertam a própria máquina; disparos param na pausa.
- [ ] **Gerar build Windows e executar fora do Editor:** confirmar cenas, Input System, UI, dados, áudio e carregamento; empacotar pasta completa em ZIP.
- [ ] **Revalidar após correções:** A/B e demais ajustes de robustez foram registrados em revisões de scripts; confirmar na branch atual e repetir cenários afetados.

### P1 — Requisitos de apresentação

- [ ] Integrar arte final essencial (ao menos cabine, peças em uso, herói e arena), preservando pivôs, colliders e referências de prefabs.
- [ ] Integrar **ao menos uma animação autoral** funcional e sinalização de ataque do herói.
- [ ] Associar efeitos sonoros essenciais (disparo, impacto, vitória/derrota) e verificar volume e ausência de sobreposição excessiva.
- [ ] Registrar autoria, fontes externas e licenças; preencher ficha de entrega e preparar demonstração curta do ciclo jogável.
- [ ] Disponibilizar build, instruções de execução, repositório e evidências de colaboração conforme orientação do professor.

### P2 — Melhorias adiadas

- [ ] Grupos de armas 1–4 e remapeamento persistente.
- [ ] Mais cenários/arenas (somente se restar tempo após P0/P1; `MainMenu.unity` já implementado).
- [ ] Revisar contato das rodas em quinas, limites laterais, balanceamento terrestre/aéreo e detalhes de apresentação.

## 4. Arquitetura vigente e decisões

| Responsabilidade | Implementação / decisão registrada |
| --- | --- |
| Dados das peças | `VehiclePartDefinition` (`ScriptableObject`), oito `VehiclePartType`, flags `canRotate`, `isTerminalAttachment` (`WheelData`, `ThrusterData`) e `attachOnlyInFacingDirection` (`ThrusterData`), assets e prefabs correspondentes. |
| Grade e validação | `VehicleGrid`: cabine única central, orçamento, ocupação, rotações, vizinhança ortogonal e BFS. Em `TryValidateConnectivity`, apenas blocos normais propagam conexão (rodas/propulsores são peças terminais e podem ficar lado a lado se cada um tiver apoio normal) e propulsores exigem bloco normal conectado na direção para a qual apontam (`CanPlace` permanece livre para rascunho). |
| Oficina visual | `WorkshopController` + `WorkshopGridView`, catálogo, prévia, conversão tela↔célula e botão `Menu` (`ReturnToMainMenu()`) ao lado de `HelpButton` (`?`). |
| Passagem de cena | `BattleSession.Grid` mantém montagem **durante a execução**; persistência entre aberturas do executável não implementada. |
| Construção da máquina | `ArenaVehicleBuilder` instancia prefabs no mesmo corpo físico; `VehicleAssembly` calcula massa e resistência; `Health` controla a vida global. |
| Locomoção | `VehicleLocomotion` com controle proporcional suave de aceleração/frenagem, `WheelModule` (filtro de contato por baixo + giro visual em `Wheel/Visual`, `WheelGrip` com atrito `0.02`/`Minimum`, `CircleCollider2D` raio `0.5`) e `ThrusterModule` (força direcional + `ExhaustParticles` acionado ao usar propulsor). `Rigidbody2D` de `Player` usa `Interpolate`; legado `VehicleMovement` removido de `Arena.unity`. |
| Armas | `VehicleWeaponController` encontra `WeaponBase`; `ProjectileWeapon` atende canhão/metralhadora; `LaserWeapon` utiliza raycast e `LineRenderer`. **Todas disparam pelo botão esquerdo; grupos adiados.** |
| IA | `HeroController` com estados de movimento, ataque e recuperação; projétil de energia separado. |
| Partida/UI | `MainMenuController` gerencia entrada na oficina (`BattleSession.Clear()`) e saída; `WorkshopController.ReturnToMainMenu()` retorna ao `MainMenu` limpando `BattleSession`; `InstructionsPopup` controla abertura/fechamento (`Esc` e botões) do painel de instruções em `MainMenu` e `Workshop`; `ArenaMatchController` controla vida, resultado e retorno; `BattlePauseController` controla `Esc`/pausa. O resultado tem prioridade sobre a pausa. |
| Plataformas e layers | Layers em `TagManager.asset`: `Ground` (6), `Platform` (7), `Vehicle` (8) e `Hero` (9). Na Arena, `Grid/Tilemap` forma a moldura externa em `Order = 0`; `Platform01`–`Platform04` usam `MovingPlatform` + `PlatformEffector2D` (one-way) + `Rigidbody2D` `Kinematic` com sprites filhos em `Order = -2` (atrás de `ExhaustParticles = -1` e peças `0+`); `Player`/`VehicleLocomotion.groundLayers` está em `192` (`Ground` + `Platform`). Conferir apenas layer de `Laser.prefab` (atualmente `0`). |
| Configuração física do laser | `Laser.prefab` usa `maxRange: 10` e `collisionMask` `m_Bits: 192` (`Ground` 6 + `Platform` 7). Em runtime, `LaserWeapon.cs` adiciona `Hero` (9) à máscara e remove `Platform` (7) quando `direction.y >= -0.01f`. |

**Parâmetros de referência verificados nos assets no último snapshot:** cabine = custo 0, massa 2, vida bônus 100; estrutura = custo 5, massa 1, vida bônus 15. Uma cabine + duas estruturas: custo 10, massa 4, vida máxima 130. Outros preços do GDD são provisórios e requerem balanceamento.

**Importante para a integração de arte:** separar aparência (`Visual`, sprites e `Animator`) de física (`Rigidbody2D`, colliders) e das regras; no herói, evitar que mudança de cor por código destrua a aparência final. O laser deve manter o GameObject `Beam` ativo; o script controla somente o estado do `LineRenderer`.

## 5. Repositório e colaboração — última evidência disponível

- **Snapshot documentado:** 12/12/2026, branch `fix/order-in-layer`, HEAD `91392aa` (sobre `main` `b5c77a4`; pendente de push, PR para `main`, regressão integral no Editor e build Windows).
- **Commits e PRs recentes em `main`:** `eaebe50` (PR #5 `feat/metralhadora`), `867ef8f` (PR #6 `feat/laser`), `d1d8538` (PR #7 `feat/sprites`), `e48c9b5` (PR #8 `feat/plataformas-moveis-e-montagem-inicial`), `687f19a` (PR #9 `feat/hero-model`), `6641f91` (PR #10 `feat/ajustes`) e `b5c77a4` (PR #11 `feat/tileset`).
- **Commits na branch ativa (`fix/order-in-layer`):** `91392aa` (padronização de `Order in Layer` em `Cannon.prefab`, `Laser.prefab`, `Arena.unity` e `Workshop.unity`).
- **Correções de scripts:** consolidadas no merge do PR #6 (`867ef8f`); não reaplicar patches antigos sem comparar com o código atual.
- **Equipe:** o líder assumiu a programação restante após saída do segundo programador; o artista permanece como responsável pelos recursos audiovisuais (contribuição inicial de spritesheet em `860089f`). O professor já foi informado da situação, segundo o líder. Registrar na ficha somente contribuições efetivamente realizadas.
- **Prazo:** o GDD v0.1 citava 28/11 e 05/12; o líder informou **12/12/2026** como prazo de entrega atual. Confirmar as condições formais aplicáveis se necessário; não substituir a data histórica do GDD.
- **Issues/PRs e GitHub Projects:** PRs `#5`, `#6` e `#7` verificados no histórico Git; quadro do GitHub Projects não inspecionado diretamente nesta revisão.

## 6. Histórico condensado

| Data | Marco documentado | Evidência / limitação |
| --- | --- | --- |
| 20–22/11 | GDD, ambiente, primeiras cenas, grade 7×5, orçamento, BFS, catálogo e integração inicial Workshop/Arena | Histórico da documentação e commits de grade; build da solução no Visual Studio em 22/11, sem testes automatizados encontrados. |
| 28/11 | Rodas e propulsores, montagem física, vida global, HUD e resultado | Implementações e configurações documentadas; quina de plataforma registrada como questão menor. |
| 29/11 | Canhão, projéteis, Input de disparo, herói com FSM e ataque de energia | Build da solução registrada; validação integral pendente na documentação. |
| 05/12 | Feedback de dano, sinal de ataque, pausa por Esc, perfil Windows | Implementado e discutido nas aulas; áudio e build final ainda sem comprovação no snapshot. |
| 06/12 | Metralhadora, laser com raycast/feixe, refatoração `WeaponBase` e spritesheet inicial | PRs `#5`, `#6` e `#7` integrados em `main` (`d1d8538`); líder mostrou três armas simultâneas. |
| 06/12 | Plataformas móveis one-way, reorganização de layers (`Platform`/`Vehicle`/`Hero`), ajuste de armas/projéteis e montagem inicial | Commitado em `8a5cbfe` na branch `feat/plataformas-moveis-e-montagem-inicial`. |
| 07–08/12 | Correção de `BoxCollider2D`, `SortingOrder`, `groundLayers` (192) e preview do editor (`2e9bd53`, `09fa6ee`); popup de instruções na oficina (`7273eb2`) e substituição de `SampleScene` por `MainMenu` com instruções e `EditorBuildSettings.asset` (`681ba40`) | **Código conferido** (commitado na branch `feat/plataformas-moveis-e-montagem-inicial`); pendente de regressão no Editor, push e PR para `main`. |
| 10/12 | Locomoção suavizada e giro visual das rodas, partículas nos propulsores, validação terminal/direcional de rodas e propulsores na BFS e botão `Menu` na oficina | Integrado em `main` via PR #10 (`6641f91`); compilação C# validada (`0 erros, 0 avisos`). |
| 11–12/12 | Sprites do herói (PR #9 `687f19a`), tileset/plataformas na Arena (PR #11 `b5c77a4`) e padronização de `Order in Layer` em `Arena.unity`, `Workshop.unity`, `Cannon.prefab` e `Laser.prefab` (`91392aa`) | **Código conferido** na branch `fix/order-in-layer`; pendente de PR para `main`, regressão integral e build Windows. |

O histórico integral de checkpoints, incluindo observações antigas de branches e testes, foi preservado à parte. Evitar replicar neste painel informações já superadas.

## 7. Último checkpoint e modelo

### 2026-12-06 — Conferência de plataformas móveis, layers, armas e montagem inicial
- **Responsável:** jppgmx (conferência documental assistida)
- **Branch / commit / PR:** `main` (base `d1d8538`, alterações em staging sem commit)
- **Mudança efetiva:** criação de `MovingPlatform.cs`; 4 plataformas móveis com `PlatformEffector2D` em `Arena.unity`; layers reorganizadas em `TagManager.asset` (`Platform` 7, `Vehicle` 8, `Hero` 9); ajuste one-way em `BulletProjectile.cs`, `HeroEnergyProjectile.cs` e `LaserWeapon.cs`; `Laser.prefab` com `maxRange: 10`; montagem inicial da oficina ampliada em `WorkshopController.cs` e `Workshop.unity` (cabine + estrutura + canhão + 2 rodas).
- **Evidência:** revisão estática de `git status`, `git diff`, scripts, cenas e prefabs (Unity Editor não executado).
- **Resultado do teste:** não executado.
- **Pendência e próxima ação:** verificar no Editor (1) `Rigidbody2D` das plataformas em `Arena.unity` (atualmente `Dynamic` com `GravityScale = 1`), (2) `VehicleLocomotion.groundLayers` (atualmente só `Ground`, sem `Platform`), (3) layer de `Laser.prefab` (atualmente `0` em vez de `Vehicle` 8), e decidir se o commit seguirá em branch dedicada antes de testar o ciclo completo Workshop → Arena.

### 2026-12-08 — Correções da Arena/Oficina, Menu Principal e Popup de Instruções
- **Responsável:** jppgmx (atualização documental e ajustes de UI assistidos)
- **Branch / commit / PR:** `feat/plataformas-moveis-e-montagem-inicial` (`8a5cbfe`, `2e9bd53`, `09fa6ee`, `7273eb2`, `681ba40`)
- **Mudança efetiva:** consolidação na branch dedicada dos ajustes de plataformas móveis `Kinematic`, `BoxCollider2D`, `m_SortingOrder: -1`, `groundLayers: 192` (`Ground` + `Platform`) e preview desativado no editor (`8a5cbfe`, `2e9bd53`, `09fa6ee`); popup de instruções (`InstructionsPopup.cs`, `Workshop.unity`, `WorkshopController.cs`) com bloqueio da grade quando aberto (`7273eb2`); substituição de `SampleScene.unity` por `MainMenu.unity` (`MainMenuController.cs`, `EditorBuildSettings.asset`) e ajuste visual do popup em `1280×720` (`681ba40`).
- **Evidência:** revisão estática de `git log`, `git status`, `git diff`, scripts, cenas e `EditorBuildSettings.asset` (Unity Editor não executado nesta conferência).
- **Resultado do teste:** não executado.
- **Pendência e próxima ação:** validar visual/funcionalmente `MainMenu.unity` e `Workshop.unity` no Unity Editor, conferir a layer de `Laser.prefab` (atualmente `0`), executar o teste integral `MainMenu → Workshop → Arena → resultado → retorno`, publicar a branch e abrir PR para `main`.

### 2026-12-10 — Ajustes de locomoção das rodas, partículas nos propulsores, validação da grade e retorno ao menu
- **Responsável:** jppgmx (implementação assistida)
- **Branch / commit / PR:** `feat/ajustes` (base `8185751`, alterações locais sem commit)
- **Mudança efetiva:**
  - **Rodas e locomoção:** suavização proporcional de aceleração/frenagem em `VehicleLocomotion.cs` (`accelerationResponseTime: 0.2`, `brakeForcePerWheel: 35`, `brakeResponseTime: 0.25`); filtro de contato por baixo (`GetContacts` + `minGroundNormalY: 0.5`) e giro visual em `WheelModule.cs`; separação de `Wheel/Visual`, `CircleCollider2D` raio `0.5` e `driveForce: 25` em `Wheel.prefab`; atrito reduzido em `WheelGrip.physicsMaterial2D` (`friction: 0.02`, `Minimum`); `Rigidbody2D.Interpolate` ativado e legado `VehicleMovement` removido de `Player` em `Arena.unity`.
  - **Propulsores:** `ExhaustParticles` (`ParticleSystem`, `playOnAwake: 0`) criado em `Thruster.prefab` pelo líder e integrado ao disparo via `ThrusterModule.SetThrustVisual(bool)` e `VehicleLocomotion.cs` (`Play()` / `Stop(..., StopEmitting)`).
  - **Validação da grade:** adicionadas flags `isTerminalAttachment` (`WheelData`, `ThrusterData`) e `attachOnlyInFacingDirection` (`ThrusterData`) em `VehiclePartDefinition.cs`; `VehicleGrid.TryValidateConnectivity` restringe rodas/propulsores a blocos normais (permitindo peças lado a lado quando cada uma tem apoio normal) e valida a direção de encaixe do propulsor com mensagens específicas no início da batalha (`CanPlace` mantido livre).
  - **UI da Oficina:** adicionado `MainMenuButton` (`Menu`) em `Workshop.unity` à esquerda de `HelpButton` (`?`) e antes de `InstructionsUI`, vinculado a `WorkshopController.ReturnToMainMenu()`.
- **Evidência:** revisão estática dos arquivos alterados e compilação de `Assembly-CSharp.csproj` via `dotnet build --no-restore` (`0 erros, 0 avisos`); Play Mode do Unity Editor não executado neste ambiente.
- **Resultado do teste:** compilação aprovada; execução no Play Mode não executada.
- **Pendência e próxima ação:** testar no Unity Editor o giro e a suavidade das rodas (máquinas leves/pesadas), partículas dos propulsores (avaliar `Simulation Space = World`), regras de validação na Oficina, botão `Menu` (`Workshop → MainMenu`), fazer commit na branch `feat/ajustes` e seguir para o teste integral + build Windows (P0).

### 2026-12-12 — Padronização de ordem de camadas (`Order in Layer`)
- **Responsável:** jppgmx (auditoria e registro assistidos)
- **Branch / commit / PR:** `fix/order-in-layer` (`91392aa`, sobre `main` `b5c77a4` após PRs `#8`–`#11`)
- **Mudança efetiva:** ajuste de `Cannon/TurretBase` e `Laser/TurretBase` para `Order = 1` (alinhando com `MachineGun/TurretBase = 1`); ajuste dos 12 sprites das plataformas móveis (`Platform01`–`Platform04` → `platform-l/m/r`) em `Arena.unity` para `Order = -2` (evitando conflito com `ExhaustParticles = -1`), `Hero/Herogun` para `Order = 1` e `Hero/AttackIndicator` para `Order = 6`; ajuste em `Workshop.unity` de `Board/PlacementPreview/Square` para `Order = 11` (acima de `PlacementPreview = 10`) e posição local `(0.4, 0, 0)`, mantendo `PlacementPreview` desativado no editor.
- **Evidência:** revisão estática de `git diff --cached` e auditoria completa de renderers nas cenas e prefabs; jogatina prévia sem problemas relatada pelo líder (Play Mode não executado neste ambiente).
- **Resultado do teste:** não executado neste ambiente.
- **Pendência e próxima ação:** publicar `fix/order-in-layer` e abrir PR para `main`, validar visualmente no Play Mode (especialmente jato do propulsor passando por plataformas e preview da oficina), concluir o teste integral P0 e gerar/testar a build Windows em ZIP.

Ao concluir uma etapa, acrescente **somente um registro curto** e atualize a tabela de estado e o checklist aplicável:

```markdown
### AAAA-MM-DD — Entrega / teste
- **Responsável:**
- **Branch / commit / PR:**
- **Mudança efetiva:**
- **Evidência:** Editor, build, captura, log, revisão estática ou relato (distinguir).
- **Resultado do teste:** aprovado / falhou / não executado.
- **Pendência e próxima ação:**
```

**Regra editorial:** o estado atual fica nas seções 1–3. O histórico não reconta aulas nem declara como testado algo apenas implementado. Cada decisão de escopo ou correção deve aparecer uma vez, com evidência verificável.
