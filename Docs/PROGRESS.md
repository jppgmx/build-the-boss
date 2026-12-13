# PROGRESS.md — Build the Boss

> **Painel de execução do projeto** · Atualização documental: **13/12/2026** · Meta informada de entrega: **12/12/2026**  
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

| Área | Situação em 13/12 | Evidência e próximo cuidado |
| --- | --- | --- |
| Projeto e ambiente | Configurado; compilação C# e analisadores validados, execução pendente | Unity **6000.3.29f1** em `ProjectSettings/ProjectVersion.txt`; `EditorBuildSettings.asset` com `MainMenu`, `Workshop` e `Arena`; em 13/12 (`5e34f2d`), `Assembly-CSharp.csproj` compilou via `dotnet build --no-restore` (`WarningLevel=9999`) com `0 erros, 0 avisos` e alertas objetivos de analisadores (`UNT0008`, `UNT0032`, `UNT0039`, `UNT0044`, `CA2208`) zerados (**código conferido / compilação**). |
| Oficina e grade | Implementada; validação terminal/direcional, retorno ao menu e painel descritivo concluídos | Grade **7 × 5**, orçamento **100**, catálogo, posicionar/remover, rotação, preview, popup de instruções (`?`), botão `MainMenuButton` (`Menu`) e BFS com regras `isTerminalAttachment`/`attachOnlyInFacingDirection`. Em 12/12 (`ab93c93`): adicionado campo `description` em `VehiclePartDefinition.cs` (preenchido nos 8 `.asset`), criado `PartInfoPanel`/`PartInfoText` no canto inferior direito de `Workshop.unity` (mesmo estilo do `CatalogPanel`, exibindo nome, categoria, custo com alerta de orçamento, vida bônus, massa, descrição e regras automáticas de encaixe/rotação) e ajustada a tipografia de `TitleText`/`BudgetText`/`SelectedPartText` (`NoWrap` + `AutoSize`) (**compilação + validado pelo líder no Editor**). |
| Peças e física | Implementadas; locomoção por rodas suavizada, giro visual e partículas nos propulsores | Oito categorias; um `Rigidbody2D` por máquina (`Interpolate` ativo em `Player`, legado `VehicleMovement` removido da `Arena.unity`); plataformas móveis `Kinematic` com `PlatformEffector2D` (`groundLayers: 192`). Em 10/12: `WheelModule.cs` filtra contatos vindos de baixo (`GetContacts` + `minGroundNormalY: 0.5`) e gira o filho `Wheel/Visual` proporcionalmente à velocidade (com giro livre/desaceleração no ar); `VehicleLocomotion.cs` usa aceleração/frenagem proporcionais (`accelerationResponseTime: 0.2`, `brakeForcePerWheel: 35`, `brakeResponseTime: 0.25`); `WheelGrip.physicsMaterial2D` reduzido para `friction: 0.02` (`Minimum`); `Wheel.prefab` com `CircleCollider2D` raio `0.5` e `driveForce: 25`; `Thruster.prefab` com `ExhaustParticles` acionado via `ThrusterModule.SetThrustVisual` (**código conferido / compilação**). Validar no Play Mode. |
| Workshop → Arena | Implementado; validação integral pendente | `BattleSession`, `ArenaVehicleBuilder` e validações de construção/atributos; `MainMenuController.Play()` e `WorkshopController.ReturnToMainMenu()` limpam `BattleSession` (**código conferido**). Testar troca de cenas e reconstrução de diferentes máquinas. |
| Armas | **Três armas visíveis juntas**; partículas no laser, áudio em canhão/metralhadora e camadas ajustadas | `WeaponBase`, `ProjectileWeapon`, `CannonWeapon`, `MachineGunWeapon`, `LaserWeapon`, `BulletProjectile`. `Cannon/TurretBase`, `MachineGun/TurretBase` e `Laser/TurretBase` em `Order = 1` (`ce141a2`). `LaserWeapon.cs` e `Laser.prefab` receberam partículas `EndEffect` (`LaserImpactMaterial.mat`, `Order = 6`) acompanhando a ponta do feixe (`f9d7e65`). `WeaponBase`/`ProjectileWeapon` receberam suporte a áudio (`PR #13` `8637ed8`). `Laser.prefab` com `maxRange: 10` (layer ainda `0`, conferir se deve ir para `Vehicle` 8); laser e projéteis ignoram `Platform` quando apontam/voam horizontalmente ou para cima (`y >= -0.01f`) (**código conferido / compilação**). |
| Herói e dano | Buffado com 3 fases, mira na `Herogun`, rajada/leque/investida e colisor ajustado | `HeroController.cs` reformulado (`d1687ff`): `Herogun` gira 360° mirando no jogador (`flipY` automático) e brilha no aviso `!` (removido tingimento azul/verde de greybox); movimentação ágil (`moveSpeed: 5.5`, `minX/maxX: -12.5..12.5`, altitude dinâmica); **Fase 1** (`>50%`, rajada/leque de 3 tiros), **Fase 2** (`≤50%`, inclui investida `Dash`) e **Fase 3** (`≤15%`, força total com 5 tiros, dash veloz e pulsação vermelha). Em `Arena.unity`: `Hero/Health` em **`1000 HP`** e `BoxCollider2D` ajustado para `0.4 × 1` (**código conferido / compilação**). Validar balanceamento no Play Mode. |
| Menu, HUD, pausa e resultado | Implementados; retorno `Workshop → MainMenu`, preview e moldura das barras de vida ajustados | `MainMenu.unity`, `MainMenuController.cs`, `InstructionsPopup.cs` (em `MainMenu` e `Workshop`), `MainMenuButton` na `Workshop.unity` ao lado do `?` (antes de `InstructionsUI` na hierarquia), `Board/PlacementPreview/Square` em `Order = 11` (`ce141a2`), `Assets/Art/UI/Lifebar.png` configurado em 9-slice (`L=9, B=5, R=5, T=5`) e aplicado como `Frame` (`Sliced`, `PPU Multiplier = 1.05`) em `PlayerHealthBar` e `HeroHealthBar` na `Arena.unity` (`3a32f1b`), além do menu `Esc` (**código conferido**). Testar fluxo completo no Editor. |
| Arte e animação | Sprites das peças, herói, tileset, UI, camadas e partículas integrados | `Assets/Art/Components/spritesheet.png` (PRs #7 `860089f` e #9 `2d3b4ce`), modelo do herói/arma `Hero.png`/`Herogun.png` (PR #9 `2d3b4ce`), tileset/plataformas na Arena `Tileset.png` + `Tileset_0..15` (PR #11 `b8895fc`), `Lifebar.png` (PR #13 `739dbf3` + 9-slice `3a32f1b`), giro visual em `Wheel/Visual`, partículas `ExhaustParticles` (`Order = -1`) e `Laser/EndEffect` (`Order = 6`, `f9d7e65`), padronização de `Order in Layer` (PR #12 `ce141a2`) (**código conferido / arte final integrada**). Não há arquivos `.anim`/`.controller` em `Assets/`; confirmar se os efeitos procedurais/partículas bastam como animação autoral. |
| Áudio | Sons de combate e resultado integrados, estabilizados e calibrados | PRs #13 (`8637ed8`), #15 (`0bd509f`), #17 (`859b2da`) e #18 (`c286a9f`) integraram áudios de canhão, metralhadora, laser, propulsor, dano, disparo do herói, vitória (`VilaoRisada.mp3`) e derrota (`Explosion.mp3`). Em 13/12 (`5e34f2d`, `c0389c0`, `83f9a32`): `LaserWeapon.cs` em loop contínuo (`Laser.prefab` em `0.01`); `Player` em `Arena.unity` com `AudioSource` dedicado para dano (`Volume 0.08`, `Pitch 1.45`, `Priority 64`, `Doppler 0`, `minHitSoundInterval 0.08s`) isolado de `VehicleLocomotion` (`thrusterAudioActive`); `Hero/Health` vinculado explicitamente (`minHitSoundInterval 0.12s`); `ArenaMatchController.cs` com fade-out suave (`0.6s`, via tempo não escalado) nos sons de vitória e derrota (**compilação + som de dano e fade de resultado validados pelo líder**). Falta registrar créditos/licenças dos arquivos de áudio. |
| Build Windows | Perfis Development e Release configurados; build final em ZIP pendente | `Assets/Settings/Build Profiles/BTB-Windows.asset` e `BTB-Windows-Release.asset` (`5a4b038`); gerar ZIP da build Release, executar fora do Editor e testar em outra máquina, se possível. |
| Documentação e colaboração | Em andamento | Professor já foi comunicado, segundo relato do líder, da redução da equipe; atualizar responsabilidades, ficha, créditos e evidências reais de GitHub/Projects. |

## 3. Próximas ações — até a entrega

Ordem por **risco para a entrega**, não por número de aula. Marcar `[x]` somente depois de executar e registrar a evidência.

### P0 — Bloqueadores

- [x] **Teste integral no Editor:** `MainMenu` (Jogar, Instruções/Esc/Fechar, Sair) → `Workshop` (instruções `?`/Esc/Fechar, botão `Menu`, painel descritivo, validação de rodas/propulsores e direção do propulsor, montar máquina válida) → `Arena` → disparos/dano → vitória ou derrota → retorno → segunda batalha (**evidência:** validado e confirmado pelo líder no Editor em 13/12/2026).
- [x] **Teste de falha controlada:** prefab ausente e atributos inválidos bloqueiam a partida com erro claro, com referências restauradas após o teste (**evidência:** confirmado pelo líder em 13/12/2026).
- [x] **Teste de combate e física:** locomoção suavizada das rodas, giro visual de `Wheel/Visual`, contato filtrado, partículas `ExhaustParticles` nos propulsores, canhão/metralhadora/laser juntos, plataformas móveis (`MovingPlatform` + `PlatformEffector2D` + `Kinematic`), disparos/laser com plataformas, alcance máximo (`maxRange: 10`), projéteis sem fogo amigo e pausa interrompendo disparos (**evidência:** validado e confirmado pelo líder no Editor em 13/12/2026).
- [ ] **Gerar build Windows e executar fora do Editor:** perfil `BTB-Windows-Release.asset` (`5a4b038`) já criado; falta gerar a build Release final, validar cenas, Input System, UI, dados e áudio fora do Editor e empacotar pasta completa em ZIP.
- [x] **Revalidar após correções:** correções A/B (PR #6), refatoração de analisadores (`5e34f2d`), separação de `AudioSource` (`c0389c0`), merge da PR #18 (`c520079`) e fade-out (`83f9a32`) compilam com `0 erros, 0 avisos` (**evidência:** revalidado no Editor e confirmado pelo líder em 13/12/2026).

### P1 — Requisitos de apresentação

- [x] **Integrar arte final essencial** (cabine, 8 peças em `spritesheet.png`, herói `Hero.png`/`Herogun.png`, tileset/plataformas `Tileset.png` na Arena e moldura `Lifebar.png` em 9-slice), preservando pivôs, colliders, `Order in Layer` e referências de prefabs (**evidência:** commits `860089f`, `2d3b4ce`, `b8895fc`, `739dbf3`, `ce141a2`, `3a32f1b` — PRs `#7`, `#9`, `#11`, `#12`, `#13`, `#14`).
- [ ] **Integrar ao menos uma animação autoral funcional e sinalização de ataque do herói:** sinalização de ataque (`AttackIndicator` `!`, brilho/rotação 360° da `Herogun`, pulsação da Fase 3), giro visual procedural das rodas e partículas de propulsor/laser já estão integrados; mantido em aberto pois não há `.anim`/`Animator` em `Assets/` (confirmar se animação procedural/partículas atende ao critério da disciplina).
- [x] **Associar efeitos sonoros essenciais (disparo, impacto, vitória/derrota) e verificar volume e ausência de sobreposição excessiva** (**evidência:** PRs `#13` `739dbf3`, `#15` `de400c7`, `#17` `79d4e8a`/`cc9981a`, `#18` `3f12fdc`; estabilização de loop/cooldown em `5e34f2d`, `AudioSource` dedicado/calibrado para dano do veículo em `c0389c0` e fade-out de `0.6s` nos sons de vitória/derrota em `83f9a32`, validados pelo líder no Editor).
- [ ] **Registrar autoria, fontes externas e licenças; preencher ficha de entrega e preparar demonstração curta do ciclo jogável** (contribuições Git de `jppgmx` e `josewendell.sa@gmail.com` consolidadas abaixo; faltam fontes/licenças dos `.mp3`, ficha oficial preenchida e demonstração curta).
- [ ] **Disponibilizar build, instruções de execução, repositório e evidências de colaboração conforme orientação do professor** (histórico Git e PRs `#1`–`#18` documentados; faltam build Release em ZIP e envio final).

### P2 — Melhorias adiadas

- [ ] Grupos de armas 1–4 e remapeamento persistente.
- [ ] Mais cenários/arenas (somente se restar tempo após P0/P1; `MainMenu.unity` já implementado).
- [ ] Revisar contato das rodas em quinas, limites laterais, balanceamento terrestre/aéreo e detalhes de apresentação.

## 4. Arquitetura vigente e decisões

| Responsabilidade | Implementação / decisão registrada |
| --- | --- |
| Dados das peças | `VehiclePartDefinition` (`ScriptableObject`), oito `VehiclePartType`, campo `description`, flags `canRotate`, `isTerminalAttachment` (`WheelData`, `ThrusterData`) e `attachOnlyInFacingDirection` (`ThrusterData`), assets e prefabs correspondentes. |
| Grade e validação | `VehicleGrid`: cabine única central, orçamento, ocupação, rotações, vizinhança ortogonal e BFS. Em `TryValidateConnectivity`, apenas blocos normais propagam conexão (rodas/propulsores são peças terminais e podem ficar lado a lado se cada um tiver apoio normal) e propulsores exigem bloco normal conectado na direção para a qual apontam (`CanPlace` permanece livre para rascunho). |
| Oficina visual | `WorkshopController` + `WorkshopGridView`, catálogo, prévia, conversão tela↔célula, botão `Menu` (`ReturnToMainMenu()`) ao lado de `HelpButton` (`?`) e painel descritivo `PartInfoPanel` no canto inferior direito atualizado em `RefreshUI()`. |
| Passagem de cena | `BattleSession.Grid` mantém montagem **durante a execução**; persistência entre aberturas do executável não implementada. |
| Construção da máquina | `ArenaVehicleBuilder` instancia prefabs no mesmo corpo físico; `VehicleAssembly` calcula massa e resistência; `Health` controla a vida global. |
| Locomoção | `VehicleLocomotion` com controle proporcional suave de aceleração/frenagem, `WheelModule` (filtro de contato por baixo + giro visual em `Wheel/Visual`, `WheelGrip` com atrito `0.02`/`Minimum`, `CircleCollider2D` raio `0.5`) e `ThrusterModule` (força direcional + `ExhaustParticles` acionado ao usar propulsor). `Rigidbody2D` de `Player` usa `Interpolate`; legado `VehicleMovement` removido de `Arena.unity`. |
| Armas | `VehicleWeaponController` encontra `WeaponBase` (agora com `audioSource`/`audioClip` opcionais); `ProjectileWeapon` atende canhão/metralhadora com `PlayOneShot`; `LaserWeapon` utiliza raycast, `LineRenderer` e partículas `EndEffect` na ponta do feixe. **Todas disparam pelo botão esquerdo; grupos adiados.** |
| IA | `HeroController` com FSM (`Movement`, `Telegraph`, `Attacking`, `Recovery`) em 3 fases (`>50%`, `≤50%`, `≤15%`), mira visual em `Herogun`, variação de altitude, rajada, leque e investida (`Dash`); projétil de energia separado. |
| Partida/UI | `MainMenuController` gerencia entrada na oficina (`BattleSession.Clear()`) e saída; `WorkshopController.ReturnToMainMenu()` retorna ao `MainMenu` limpando `BattleSession`; `InstructionsPopup` controla abertura/fechamento (`Esc` e botões) do painel de instruções em `MainMenu` e `Workshop`; `ArenaMatchController` controla vida, resultado e retorno; `BattlePauseController` controla `Esc`/pausa. O resultado tem prioridade sobre a pausa. |
| Plataformas e layers | Layers em `TagManager.asset`: `Ground` (6), `Platform` (7), `Vehicle` (8) e `Hero` (9). Na Arena, `Grid/Tilemap` forma a moldura externa em `Order = 0`; `Platform01`–`Platform04` usam `MovingPlatform` + `PlatformEffector2D` (one-way) + `Rigidbody2D` `Kinematic` com sprites filhos em `Order = -2` (atrás de `ExhaustParticles = -1` e peças `0+`); `Player`/`VehicleLocomotion.groundLayers` está em `192` (`Ground` + `Platform`). Conferir apenas layer de `Laser.prefab` (atualmente `0`). |
| Configuração física do laser | `Laser.prefab` usa `maxRange: 10` e `collisionMask` `m_Bits: 192` (`Ground` 6 + `Platform` 7). Em runtime, `LaserWeapon.cs` adiciona `Hero` (9) à máscara e remove `Platform` (7) quando `direction.y >= -0.01f`. |

**Parâmetros de referência verificados nos assets no último snapshot:** cabine = custo 0, massa 2, vida bônus 100; estrutura = custo 5, massa 1, vida bônus 15. Uma cabine + duas estruturas: custo 10, massa 4, vida máxima 130. Outros preços do GDD são provisórios e requerem balanceamento.

**Importante para a integração de arte:** separar aparência (`Visual`, sprites e `Animator`) de física (`Rigidbody2D`, colliders) e das regras; no herói, evitar que mudança de cor por código destrua a aparência final. O laser deve manter o GameObject `Beam` ativo; o script controla somente o estado do `LineRenderer`.

## 5. Repositório e colaboração — última evidência disponível

- **Snapshot documentado:** 13/12/2026, branch `refactor/otimizacoes`, HEAD `83f9a32` (sincronizada com `main` `c286a9f` via merge `c520079`; pendente de push, PR para `main` e validação final da build Windows Release em ZIP).
- **Commits e PRs recentes em `main`:** `eaebe50` (PR #5 `feat/metralhadora`), `867ef8f` (PR #6 `feat/laser`), `d1d8538` (PR #7 `feat/sprites`), `e48c9b5` (PR #8 `feat/plataformas-moveis-e-montagem-inicial`), `687f19a` (PR #9 `feat/hero-model`), `6641f91` (PR #10 `feat/ajustes`), `b5c77a4` (PR #11 `feat/tileset`), `ce141a2` (PR #12 `fix/order-in-layer`), `8637ed8` (PR #13 `feat/audio`), `921b6e1` (PR #14 `feat/efeitos-e-heroi-buff`), `0bd509f` (PR #15 `feat/audio`), `5584c54` (PR #16 `feat/painel-descritivo`), `859b2da` (PR #17 `feat/audio`) e `c286a9f` (PR #18 `feat/audio` — sons de vitória e derrota).
- **Commits na branch ativa (`refactor/otimizacoes`):** `5e34f2d` (alertas de analisadores e estabilização de áudios), `32178ef` (progresso), `5a4b038` (build profile Windows Release), `c0389c0` (`AudioSource` dedicado e calibrado para dano no veículo), `a08ffa9` (progresso), `c520079` (merge de `origin/main` / PR #18) e `83f9a32` (fade-out suave nos sons de vitória e derrota).
- **Correções de scripts:** consolidadas no merge do PR #6 (`867ef8f`); não reaplicar patches antigos sem comparar com o código atual.
- **Equipe:** o líder (`jppgmx` / João Paulo) assumiu a programação restante e a integração arquitetural após a saída do segundo programador; o artista/integrante audiovisual (`Jose Wendell` / `JoseWendell-SA`, `josewendell.sa@gmail.com`) produziu e integrou sprites das peças, herói/arma, tileset da Arena, moldura `Lifebar.png`, todos os efeitos sonoros do jogo (8 commits em 7 PRs: `#7`, `#9`, `#11`, `#13`, `#15`, `#17`, `#18`) e atuou como revisor/integrador de 9 PRs em `main` (`#2`, `#3`, `#4`, `#6`, `#8`, `#10`, `#12`, `#14`, `#16`). O professor já foi informado da redução da equipe, segundo o líder. Registrar na ficha somente contribuições efetivamente realizadas.
- **Prazo:** o GDD v0.1 citava 28/11 e 05/12; o líder informou **12/12/2026** como prazo de entrega atual. Confirmar as condições formais aplicáveis se necessário; não substituir a data histórica do GDD.
- **Issues/PRs e GitHub Projects:** PRs `#1` a `#18` verificadas no histórico Git (com revisão cruzada entre `jppgmx` e `JoseWendell-SA`); quadro do GitHub Projects não inspecionado diretamente nesta revisão.

### Contribuições consolidadas de Jose Wendell (`josewendell.sa@gmail.com`)

| Data | Commits / PRs | Entregas efetivas registradas no Git |
| --- | --- | --- |
| 05/12/2026 | Merges `3a46c84` (PR #2), `7e72bdb` (PR #3), `4bda789` (PR #4) | Revisão e integração em `main` da construção modular e do menu de pausa. |
| 06/12/2026 | `860089f` (PR #7 `d1d8538`); merge `867ef8f` (PR #6) | Criação do spritesheet inicial das peças (`Assets/Art/Components/spritesheet.png`), configuração `.vscode/` e revisão/merge do sistema de laser. |
| 09/12/2026 | `2d3b4ce` (PR #9 `687f19a`); merge `e48c9b5` (PR #8) | Criação dos sprites do herói e arma (`Hero.png`, `Herogun.png`), atualização de `spritesheet.png`, aplicação visual nos 8 prefabs de `VehicleParts/` e em `Arena.unity`; revisão/merge de plataformas móveis e montagem inicial. |
| 11/12/2026 | `b8895fc` (PR #11 `b5c77a4`); merge `6641f91` (PR #10) | Criação do tileset completo da Arena (`Tileset.png`, `Tileset_0..15.asset`, `New Tile Palette.prefab`) e montagem visual do cenário/plataformas em `Arena.unity`; revisão/merge dos ajustes de física e validação. |
| 12/12/2026 | `739dbf3` (PR #13 `8637ed8`), `de400c7` (PR #15 `0bd509f`); merges `ce141a2` (PR #12), `921b6e1` (PR #14) | Criação da moldura `Assets/Art/UI/Lifebar.png`, inclusão e integração inicial dos áudios de canhão (`Cannon.mp3`), metralhadora (`Metralhadora.mp3`, `WeaponBase.cs`/`ProjectileWeapon.cs`) e propulsor (`Flames.mp3`, `Thruster.prefab`, `VehicleLocomotion.cs`, `Arena.unity`); revisão/merge da padronização de camadas e do buff do herói/partículas. |
| 13/12/2026 | `79d4e8a`, `cc9981a` (PR #17 `859b2da`), `3f12fdc` (PR #18 `c286a9f`); merge `5584c54` (PR #16) | Inclusão e integração dos áudios do laser (`Laser.mp3`, `Laser.prefab`, `LaserWeapon.cs`), dano recebido (`Health.cs` e `Arena.unity`), disparo do herói (`HeroController.cs` e `Arena.unity`) e sons de vitória (`VilaoRisada.mp3`) e derrota (`Explosion.mp3`) no `BattleManager`; revisão/merge do painel descritivo da Oficina. |

## 6. Histórico condensado

| Data | Marco documentado | Evidência / limitação |
| --- | --- | --- |
| 20–22/11 | GDD, ambiente, primeiras cenas, grade 7×5, orçamento, BFS, catálogo e integração inicial Workshop/Arena | Histórico da documentação e commits de grade; build da solução no Visual Studio em 22/11, sem testes automatizados encontrados. |
| 28/11 | Rodas e propulsores, montagem física, vida global, HUD e resultado | Implementações e configurações documentadas; quina de plataforma registrada como questão menor. |
| 29/11 | Canhão, projéteis, Input de disparo, herói com FSM e ataque de energia | Build da solução registrada; validação integral pendente na documentação. |
| 05/12 | Feedback de dano, sinal de ataque, pausa por Esc, perfil Windows e revisão/merge das PRs `#2`–`#4` por Jose Wendell (`3a46c84`, `7e72bdb`, `4bda789`) | Implementado e integrado em `main`; áudio e build final ainda pendentes nesse snapshot. |
| 06/12 | Metralhadora (PR #5), laser com raycast/feixe (PR #6, merge por Jose Wendell) e spritesheet inicial das peças por Jose Wendell (`860089f`, PR #7) | PRs `#5`, `#6` e `#7` integrados em `main` (`d1d8538`); líder mostrou três armas simultâneas. |
| 06/12 | Plataformas móveis one-way, reorganização de layers (`Platform`/`Vehicle`/`Hero`), ajuste de armas/projéteis e montagem inicial | Commitado em `8a5cbfe` na branch `feat/plataformas-moveis-e-montagem-inicial`. |
| 07–09/12 | Correções de `BoxCollider2D`/`SortingOrder`/`groundLayers`, popup de instruções e `MainMenu.unity` (PR #8 `e48c9b5`, merge por Jose Wendell); sprites do herói/arma e aplicação visual nos 8 prefabs de peças por Jose Wendell (`2d3b4ce`, PR #9 `687f19a`) | Integrados em `main`. |
| 10–11/12 | Locomoção suavizada, giro visual das rodas, partículas nos propulsores, validação terminal/direcional e botão `Menu` (PR #10 `6641f91`, merge por Jose Wendell); tileset e montagem visual da Arena por Jose Wendell (`b8895fc`, PR #11 `b5c77a4`) | Integrados em `main`; compilação C# validada (`0 erros, 0 avisos`). |
| 12/12 | Padronização de `Order in Layer` (PR #12 `ce141a2`, merge por Jose Wendell); `Lifebar.png` e áudios de canhão, metralhadora e propulsor por Jose Wendell (`739dbf3` PR #13, `de400c7` PR #15); partículas `EndEffect` no laser, buff em 3 fases do Herói e moldura 9-slice nas barras de vida (PR #14 `921b6e1`, merge por Jose Wendell) | Integrados em `main`; compilação C# validada (`0 erros, 0 avisos`). |
| 12–13/12 | Painel descritivo `PartInfoPanel` na Oficina, campo `description` nas 8 peças e ajuste tipográfico do `CatalogPanel` (`ab93c93`, PR #16 `5584c54`, merge por Jose Wendell) | Integrado em `main`; compilação C# validada e aprovado pelo líder. |
| 13/12 | Áudios de laser, dano e disparo do herói (`79d4e8a`, `cc9981a`, PR #17 `859b2da`) e sons de vitória/derrota (`3f12fdc`, PR #18 `c286a9f`) por Jose Wendell; refatoração de analisadores (`5e34f2d`), perfil Windows Release (`5a4b038`), `AudioSource` dedicado/calibrado para dano do veículo (`c0389c0`), merge limpo com `main` (`c520079`) e fade-out nos sons de resultado (`83f9a32`) | **Compilação C# (`0 erros, 0 avisos`), analisadores reexecutados e áudios de dano/resultado validados pelo líder** em `refactor/otimizacoes`; regressão integral e build Windows Release em ZIP pendentes. |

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

### 2026-12-12 — Partículas no laser, merge de áudio, buff em 3 fases do Herói e moldura nas barras de vida
- **Responsável:** jppgmx (implementação e registro assistidos)
- **Branch / commit / PR:** `feat/efeitos-e-heroi-buff` (`f9d7e65`, `e64c362`, `d1687ff`, `a15cea7`, `3a32f1b`, sincronizado com `main` `8637ed8` após PRs `#12` e `#13`)
- **Mudança efetiva:** partículas `EndEffect` (`LaserImpactMaterial.mat`, `Order = 6`) vinculadas e controladas em `LaserWeapon.cs` acompanhando a ponta do feixe (`f9d7e65`); integração do PR #13 `feat/audio` (`Cannon.mp3`, `Metralhadora.mp3`, `Lifebar.png`, `WeaponBase`/`ProjectileWeapon`) sem conflitos (`e64c362`); reformulação de `HeroController.cs` e `Arena.unity` (`d1687ff`) com `Herogun` como indicador de mira/carga (rotação 360° + `flipY` + brilho no aviso `!`, sem tingimento greybox), movimentação em largura ampliada (`-12.5..12.5`) e altitude dinâmica, 3 fases de combate (`>50%` rajada/leque de 3 tiros, `≤50%` inclui investida `Dash`, `≤15%` força total com 5 tiros, dash veloz e pulsação vermelha), `Hero/Health` elevado para `1000 HP` e `BoxCollider2D` ajustado para `0.4 × 1`; 9-slice configurado em `Assets/Art/UI/Lifebar.png.meta` (`L=9, B=5, R=5, T=5`) e aplicado como `Frame` (`Image Type = Sliced`, `PPU Multiplier = 1.05`, `Raycast Target = false`) em `PlayerHealthBar` e `HeroHealthBar` na `Arena.unity` com ajuste de margens internas (`3a32f1b`).
- **Evidência:** revisão estática de `git diff`, `Assembly-CSharp.csproj` compilado via `dotnet build --no-restore` (`0 erros, 0 avisos`) após o merge e após o buff do Herói; Play Mode não executado neste ambiente.
- **Resultado do teste:** compilação aprovada; validação formal de regressão e build Windows pendentes.
- **Pendência e próxima ação:** testar no Play Mode as barras de vida com moldura, o balanceamento do Herói (`1000 HP` e 3 fases), áudio e partículas do laser; publicar `feat/efeitos-e-heroi-buff`, abrir PR para `main` e executar o teste integral + build Windows em ZIP (P0).

### 2026-12-12 — Painel descritivo das peças na Oficina e varredura de analisadores
- **Responsável:** jppgmx (implementação, análise e registro assistidos)
- **Branch / commit / PR:** `feat/painel-descritivo` (`ab93c93`, sobre `main` `921b6e1` após PR #14)
- **Mudança efetiva:** adicionado `[SerializeField, TextArea] description` em `VehiclePartDefinition.cs` e preenchido nos 8 assets de `Assets/Data/VehicleParts/`; criado `Canvas/PartInfoPanel` + `PartInfoText` no canto inferior direito de `Workshop.unity` (mesma cor/estilo `Sliced` do `CatalogPanel`, antes de `InstructionsUI` na hierarquia) e integrado em `WorkshopController.RefreshUI()` exibindo nome, categoria, custo (destacado em vermelho quando acima do orçamento restante), vida bônus, massa, descrição e regras automáticas de encaixe/rotação; ajustada a tipografia do `CatalogPanel` (`TitleText` negrito, `BudgetText 26`, `SelectedPartText 23` com `NoWrap` + `AutoSize 18–23`, padding `16/14`). Executada varredura completa dos analisadores (`Microsoft.Unity.Analyzers` `UNT0001–UNT0045` e `.NET SDK Analyzers`): 0 erros e 0 avisos na configuração padrão; alertas opcionais (`UNT0008`, `UNT0032`, `CA2208`, `CA1822`) adiados para uma branch dedicada de refatoração.
- **Evidência:** `dotnet build Assembly-CSharp.csproj` (`0 erros, 0 avisos`), varredura de analisadores e validação visual/funcional confirmada pelo líder.
- **Resultado do teste:** aprovado pelo líder para o escopo da branch (`feat/painel-descritivo`).
- **Pendência e próxima ação:** publicar `feat/painel-descritivo` e abrir PR para `main`; criar branch dedicada para avaliar e refatorar notificações dos analisadores; concluir build Windows final (sem `Development Build`) e entrega em ZIP.

### 2026-12-05 a 2026-12-13 — Consolidação das entregas audiovisuais e revisões de PRs (`josewendell.sa@gmail.com`)
- **Responsável:** Jose Wendell (`Jose Wendell` / `JoseWendell-SA`, `josewendell.sa@gmail.com`) — registro documental consolidado retroativamente a partir do histórico Git.
- **Branch / commit / PR:** PRs autorais `#7` (`860089f` → `d1d8538`), `#9` (`2d3b4ce` → `687f19a`), `#11` (`b8895fc` → `b5c77a4`), `#13` (`739dbf3` → `8637ed8`), `#15` (`de400c7` → `0bd509f`), `#17` (`79d4e8a` + `cc9981a` → `859b2da`) e `#18` (`3f12fdc` → `c286a9f`); revisões/merges das PRs `#2` (`3a46c84`), `#3` (`7e72bdb`), `#4` (`4bda789`), `#6` (`867ef8f`), `#8` (`e48c9b5`), `#10` (`6641f91`), `#12` (`ce141a2`), `#14` (`921b6e1`) e `#16` (`5584c54`).
- **Mudança efetiva:**
  - **Arte (06–12/12):** criação e atualização de `spritesheet.png`, criação de `Hero.png`, `Herogun.png`, `Tileset.png` (`Tileset_0..15.asset`, `New Tile Palette.prefab`) e `Lifebar.png`, com aplicação nos 8 prefabs de `VehicleParts/` e na cena `Arena.unity`.
  - **Áudio (12–13/12):** inclusão e integração inicial de `Cannon.mp3`, `Metralhadora.mp3`, `Flames.mp3`, `Laser.mp3`, `Explosion.mp3` e `VilaoRisada.mp3` em `WeaponBase.cs`, `ProjectileWeapon.cs`, `LaserWeapon.cs`, `VehicleLocomotion.cs`, `Health.cs`, `HeroController.cs`, prefabs das peças e `Arena.unity` (`Player`, `Hero`, `BattleManager`).
  - **Colaboração (05–13/12):** revisão e integração em `main` de 9 PRs da equipe.
- **Evidência:** histórico completo de commits e merges em `git log --all --author="josewendell.sa@gmail.com"` e inspeção dos assets/cenas no repositório.
- **Resultado do teste:** integrado em `main` e validado em conjunto na compilação e nos ajustes de áudio de 13/12.
- **Pendência e próxima ação:** levantar e registrar na ficha de entrega as fontes externas e licenças dos arquivos `.mp3` utilizados.

### 2026-12-13 — Refatoração de analisadores e estabilização de áudios de combate
- **Responsável:** jppgmx (refatoração, validação estática e registro assistidos)
- **Branch / commit / PR:** `refactor/otimizacoes` (`5e34f2d`, `32178ef`, `5a4b038`, `c0389c0`, `a08ffa9`, `c520079`, `83f9a32`, sincronizada com `main` `c286a9f` após PRs #15–#18)
- **Mudança efetiva:**
  - **Estabilização de áudios e segurança contra nulos:** `LaserWeapon.cs` trocou `PlayOneShot` por frame por reprodução contínua em loop (`Stop()` ao cessar disparo), acompanhado do ajuste de volume em `Assets/Prefabs/VehicleParts/Laser.prefab` (`0.001 → 0.01`); `Health.cs` preserva `audioSource` serializado (fallback `TryGetComponent`), dispara áudio apenas com `actualDamage > 0` e usa `minHitSoundInterval` (`0.08s` no `Player`, `0.12s` no `Hero`); `HeroController.cs` ganhou guarda nula em `FireSingle()`; `VehicleLocomotion.cs` centralizou áudio dos propulsores fora do loop com parada em `OnDisable()`, `audioSource` serializado e guarda `thrusterAudioActive`.
  - **Correção do som de dano e fade de resultado (`c0389c0`, `c520079`, `83f9a32`):** adicionado `AudioSource` dedicado ao `Health` de `Player` em `Arena.unity` (`Volume 0.08`, `Pitch 1.45`, `Priority 64`, `DopplerLevel 0`, `PlayOnAwake = false`, 2D), eliminando o conflito com `VehicleLocomotion.StopThrusterAudio()`; `Hero/Health` vinculado explicitamente ao seu `AudioSource`; merge limpo da PR #18 (`Explosion.mp3`, `VilaoRisada.mp3` e `BattleManager/AudioSource`); adicionado fade-out suave (`resultSoundFadeOutDuration = 0.6f`, via `WaitForSecondsRealtime`/`Time.unscaledDeltaTime`) em `ArenaMatchController.cs` para os sons de vitória e derrota.
  - **Correções dos analisadores C#/Unity (14 scripts) e perfil Release (`5e34f2d`, `5a4b038`):** zerados `UNT0008` (`28 → 0`), `UNT0039` (`4 → 0`), `UNT0032` (`2 → 0`, `SetLocalPositionAndRotation`), `UNT0044` (`2 → 0`, `TMP_Text.SetText`) e `CA2208` (`1 → 0`, `ArgumentOutOfRangeException`); `CA1822` reduzido de `6 → 2`; adicionado `Assets/Settings/Build Profiles/BTB-Windows-Release.asset`.
- **Evidência:** rebuild de `Assembly-CSharp.csproj` (`dotnet build --no-restore -p:RunAnalyzersDuringBuild=true -p:WarningLevel=9999`: `0 erros, 0 avisos`), nova passagem dos analisadores `Microsoft.Unity.Analyzers` (`UNT0001–UNT0045`) e `.NET SDK Analyzers` (`latest-recommended`), e validação dos áudios de dano e resultado pelo líder no Editor.
- **Resultado do teste:** compilação, análise estática, ajustes de áudio e testes de regressão no Editor aprovados (confirmado pelo líder em 13/12/2026); build Windows Release em ZIP pendente.
- **Pendência e próxima ação:** publicar `refactor/otimizacoes`, abrir PR para `main` e gerar/testar a build Windows Release em ZIP (P0).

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
