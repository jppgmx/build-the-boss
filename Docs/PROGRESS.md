# PROGRESS.md — Build the Boss

> **Painel de execução do projeto** · Atualização documental: **08/12/2026** · Meta informada de entrega: **12/12/2026**  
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

| Área | Situação em 08/12 | Evidência e próximo cuidado |
| --- | --- | --- |
| Projeto e ambiente | Configurado; validação de execução pendente | Unity **6000.3.29f1** em `ProjectSettings/ProjectVersion.txt`; `SampleScene.unity` removida e `EditorBuildSettings.asset` atualizado para `MainMenu`, `Workshop` e `Arena` (**código conferido**, sem abertura do Editor nesta conferência). |
| Oficina e grade | Implementada; montagem inicial ampliada e popup de instruções integrado | Grade **7 × 5**, orçamento **100**, catálogo, posicionar/remover, rotação, preview (desativado no editor em `2e9bd53`) e BFS. Montagem inicial: cabine + estrutura + canhão + 2 rodas (`8a5cbfe`). Adicionados `HelpButton` (`?`), `InstructionsUI`/`InstructionsOverlay` com instruções do MVP, `InstructionsPopup` e bloqueio de entrada/preview em `WorkshopController.cs` quando o popup está aberto (**código conferido**). Executar teste formal de limites, conectividade, custos e popup. |
| Peças e física | Implementadas; plataformas móveis e colisões corrigidas no código | Oito categorias; um `Rigidbody2D` por máquina; rodas, propulsores, massa, centro de massa e vida agregada. Na `Arena.unity`, as 4 plataformas com `MovingPlatform` + `PlatformEffector2D` na layer `Platform` (7) já estão com `Rigidbody2D` `Kinematic` (`m_BodyType: 1`), `BoxCollider2D` corrigido (`2e9bd53`), `m_SortingOrder: -1` e `Player`/`VehicleLocomotion.groundLayers: 192` (`Ground` + `Platform`, `09fa6ee`) (**código conferido**). Validar estabilidade e tração no Editor. |
| Workshop → Arena | Implementado; validação integral pendente | `BattleSession`, `ArenaVehicleBuilder` e validações de construção/atributos; `MainMenuController.Play()` limpa `BattleSession` ao iniciar nova tentativa (**código conferido**). Testar troca de cenas e reconstrução de diferentes máquinas. |
| Armas | **Três armas visíveis juntas**; ajuste para plataformas one-way | `WeaponBase`, `ProjectileWeapon`, `CannonWeapon`, `MachineGunWeapon`, `LaserWeapon`, `BulletProjectile`. `Laser.prefab` com `maxRange: 10` (layer ainda `0`, conferir se deve ir para `Vehicle` 8); laser e projéteis (`BulletProjectile`, `HeroEnergyProjectile`) ignoram `Platform` quando apontam/voam horizontalmente ou para cima (`y >= -0.01f`) (**código conferido**). Testar dano, plataformas, alcance e pausa no Editor. |
| Herói e dano | Implementados; regressão pendente | IA de movimento/ataque/recuperação; `Health` e eventos; `Hero` e filhos na layer `Hero` (9) em `Arena.unity`. Confirmar ataques, projétil em plataformas e dano nas duas direções. |
| Menu, HUD, pausa e resultado | Implementados; validação visual e de fluxo pendente | Criados `MainMenu.unity`, `MainMenuController.cs` e `InstructionsPopup.cs` (botões Jogar, Instruções e Sair; popup com `Esc` e botão `Fechar`, dimensões e escala corrigidas para Canvas `1280×720` em `MainMenu.unity` e `1920×1080` em `Workshop.unity`) (**código conferido**). Barras de vida e menu `Esc` na Arena anteriormente relatados; testar fluxo completo no Editor. |
| Arte e animação | Spritesheet inicial integrado; integração final pendente | `Assets/Art/Components/spritesheet.png` adicionado via PR #7 (`860089f`). Falta aplicar sprites nos prefabs/cenas e confirmar ao menos uma animação **autoral integrada**. |
| Áudio | Não comprovado na cena | Campos opcionais de sons e feedback de dano existem. Importar, associar, ouvir e creditar os recursos. |
| Build Windows | Perfil configurado; build não comprovada | `Assets/Settings/Build Profiles/BTB-Windows.asset` (`m_OverrideGlobalSceneList: 0`, herda `MainMenu`, `Workshop`, `Arena` de `EditorBuildSettings.asset`); gerar ZIP, executar fora do Editor e testar em outra máquina, se possível. |
| Documentação e colaboração | Em andamento | Professor já foi comunicado, segundo relato do líder, da redução da equipe; atualizar responsabilidades, ficha, créditos e evidências reais de GitHub/Projects. |

## 3. Próximas ações — até a entrega

Ordem por **risco para a entrega**, não por número de aula. Marcar `[x]` somente depois de executar e registrar a evidência.

### P0 — Bloqueadores

- [ ] **Teste integral no Editor:** `MainMenu` (Jogar, Instruções/Esc/Fechar, Sair) → `Workshop` (instruções `?`/Esc/Fechar, montar máquina válida) → `Arena` → disparos/dano → vitória ou derrota → retorno → segunda batalha. Registrar resultado, data e problemas.
- [ ] **Teste de falha controlada:** prefab ausente e atributos inválidos devem bloquear a partida com erro claro; restaurar referências após o teste.
- [ ] **Teste de combate e física:** canhão, metralhadora e laser juntos; plataformas móveis (`MovingPlatform` + `PlatformEffector2D` + `Kinematic`) e tração das rodas sobre `Platform` (`groundLayers: 192`); layer de `Laser.prefab` (atualmente `0`); disparo/laser atravessando plataforma de baixo/horizontal e bloqueando de cima; alcance máximo (`maxRange: 10`); projéteis não acertam a própria máquina; disparos param na pausa.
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
| Dados das peças | `VehiclePartDefinition` (`ScriptableObject`), oito `VehiclePartType`, assets e prefabs correspondentes. |
| Grade e validação | `VehicleGrid`: cabine única central, orçamento, ocupação, rotações, vizinhança ortogonal e BFS. |
| Oficina visual | `WorkshopController` + `WorkshopGridView`, catálogo, prévia e conversão tela↔célula. |
| Passagem de cena | `BattleSession.Grid` mantém montagem **durante a execução**; persistência entre aberturas do executável não implementada. |
| Construção da máquina | `ArenaVehicleBuilder` instancia prefabs no mesmo corpo físico; `VehicleAssembly` calcula massa e resistência; `Health` controla a vida global. |
| Locomoção | `VehicleLocomotion` com `WheelModule` e `ThrusterModule`; `VehicleMovement` é legado e deve permanecer desativado na Arena. |
| Armas | `VehicleWeaponController` encontra `WeaponBase`; `ProjectileWeapon` atende canhão/metralhadora; `LaserWeapon` utiliza raycast e `LineRenderer`. **Todas disparam pelo botão esquerdo; grupos adiados.** |
| IA | `HeroController` com estados de movimento, ataque e recuperação; projétil de energia separado. |
| Partida/UI | `MainMenuController` gerencia entrada na oficina (`BattleSession.Clear()`) e saída; `InstructionsPopup` controla abertura/fechamento (`Esc` e botões) do painel de instruções em `MainMenu` e `Workshop`; `ArenaMatchController` controla vida, resultado e retorno; `BattlePauseController` controla `Esc`/pausa. O resultado tem prioridade sobre a pausa. |
| Plataformas e layers | Layers em `TagManager.asset`: `Ground` (6), `Platform` (7), `Vehicle` (8) e `Hero` (9). Na Arena, `Platform01`–`Platform04` usam `MovingPlatform` + `PlatformEffector2D` (one-way) + `Rigidbody2D` `Kinematic` + `m_SortingOrder: -1`, e `Player`/`VehicleLocomotion.groundLayers` está em `192` (`Ground` + `Platform`). Conferir apenas layer de `Laser.prefab` (atualmente `0`). |
| Configuração física do laser | `Laser.prefab` usa `maxRange: 10` e `collisionMask` `m_Bits: 192` (`Ground` 6 + `Platform` 7). Em runtime, `LaserWeapon.cs` adiciona `Hero` (9) à máscara e remove `Platform` (7) quando `direction.y >= -0.01f`. |

**Parâmetros de referência verificados nos assets no último snapshot:** cabine = custo 0, massa 2, vida bônus 100; estrutura = custo 5, massa 1, vida bônus 15. Uma cabine + duas estruturas: custo 10, massa 4, vida máxima 130. Outros preços do GDD são provisórios e requerem balanceamento.

**Importante para a integração de arte:** separar aparência (`Visual`, sprites e `Animator`) de física (`Rigidbody2D`, colliders) e das regras; no herói, evitar que mudança de cor por código destrua a aparência final. O laser deve manter o GameObject `Beam` ativo; o script controla somente o estado do `LineRenderer`.

## 5. Repositório e colaboração — última evidência disponível

- **Snapshot documentado:** 08/12/2026, branch `feat/plataformas-moveis-e-montagem-inicial`, HEAD `681ba40` (5 commits sobre `main`/`d1d8538`: `8a5cbfe`, `2e9bd53`, `09fa6ee`, `7273eb2` e `681ba40`; últimos commits locais pendentes de push, PR para `main` e validação integral no Editor).
- **Commits e PRs recentes em `main`:** `eaebe50` (PR #5 `feat/metralhadora`), `867ef8f` (PR #6 `feat/laser` com `8e3c9a9`, `3815c3d`, `3433955`, `a046bba`, `241c6a0`) e `d1d8538` (PR #7 `feat/sprites` com `860089f`, adicionando `Assets/Art/Components/spritesheet.png`).
- **Commits na branch ativa (`feat/plataformas-moveis-e-montagem-inicial`):** `8a5cbfe` (plataformas móveis, layers, one-way e montagem inicial), `2e9bd53` (`BoxCollider2D` na Arena e desativação do preview no editor), `09fa6ee` (`SortingOrder` das plataformas e `groundLayers = 192` para as rodas), `7273eb2` (popup de instruções e bloqueio de interação na oficina) e `681ba40` (`SampleScene` substituída por `MainMenu` com tela de instruções e `EditorBuildSettings.asset`).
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
