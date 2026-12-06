# PROGRESS.md — Build the Boss

> **Painel de execução do projeto** · Atualização documental: **06/12/2026** · Meta informada de entrega: **12/12/2026**  
> Fonte técnica: GDD v0.1 (20/11/2026), histórico de desenvolvimento e última conferência estática registrada neste documento.  
> **Instruções permanentes:** `AGENTS.md`. **Histórico detalhado:** `PROGRESS_HISTORICO_ATE_2026-12-06.md` (arquivar ao lado deste arquivo, se desejar).

## 1. Resumo executivo

**Objetivo do MVP:** construir uma máquina modular no Workshop, pilotá-la contra o herói na Arena e encerrar a partida com vitória/derrota e opção de retornar à oficina. Uma arena, um herói e um confronto completo.

**Estado:** os sistemas centrais estão implementados no código, e o líder relatou/mostrou o uso simultâneo de **canhão, metralhadora e laser** no Unity. **Ainda falta comprovar a build Windows distribuível e o teste integral de regressão**, especialmente após as correções recentes. Não confundir captura de tela, inspeção estática e execução completa da build.

**Decisão de escopo (06/12):** não implementar agora grupos de armas (1–4), remapeamento persistente, arenas adicionais ou outras mecânicas. Priorizar estabilidade, arte/animação, áudio, documentação e entrega.

### Convenções de evidência

- **Código conferido:** implementação identificada na última inspeção estática do repositório; não prova funcionamento em execução.
- **Observado/relatado pelo líder:** comportamento mostrado em imagem ou explicitamente confirmado durante o desenvolvimento; não substitui teste formal de regressão.
- **Pendente de validação:** exige execução no Editor, na build ou conferência do Inspector/Unity.
- **Planejado/adiado:** não faz parte da entrega atual, salvo revisão expressa de escopo.

## 2. Estado dos sistemas

| Área | Situação em 06/12 | Evidência e próximo cuidado |
| --- | --- | --- |
| Projeto e ambiente | Configurado; validação de execução pendente | Unity **6000.3.29f1** em `ProjectSettings/ProjectVersion.txt`; conferido no repositório, sem abertura do Editor nesta última inspeção. |
| Oficina e grade | Implementada; uso relatado pelo líder | Grade **7 × 5**, orçamento **100**, catálogo, posicionar/remover, rotação, preview e BFS. Executar teste formal de limites, conectividade e custos. |
| Peças e física | Implementadas; movimento usado no desenvolvimento | Oito categorias; um `Rigidbody2D` por máquina; rodas, propulsores, massa, centro de massa e vida agregada. Quina de plataforma ainda é limitação conhecida. |
| Workshop → Arena | Implementado; validação integral pendente | `BattleSession`, `ArenaVehicleBuilder` e validações de construção/atributos; testar troca de cena e reconstrução de diferentes máquinas. |
| Armas | **Três armas visíveis juntas**, conforme captura do líder | `WeaponBase`, `ProjectileWeapon`, `CannonWeapon`, `MachineGunWeapon`, `LaserWeapon`, `BulletProjectile`. Testar dano, obstáculos, alcance e pausa após últimas correções. |
| Herói e dano | Implementados; regressão pendente | IA de movimento/ataque/recuperação; `Health` e eventos; confirmar ataques e dano nas duas direções. |
| HUD, resultado e pausa | Implementados; uso parcial confirmado | Barras de vida visualmente verificadas e menu de Esc relatado como concluído; testar vitória, derrota, pausa, saída e segunda batalha. |
| Arte e animação | Integração final não comprovada | Guia original do artista e apêndice v0.2 preparados. Confirmar ao menos uma animação **autoral integrada**. |
| Áudio | Não comprovado na cena | Campos opcionais de sons e feedback de dano existem. Importar, associar, ouvir e creditar os recursos. |
| Build Windows | Perfil configurado; build não comprovada | `Assets/Settings/Build Profiles/BTB-Windows.asset`; gerar ZIP, executar fora do Editor e testar em outra máquina, se possível. |
| Documentação e colaboração | Em andamento | Professor já foi comunicado, segundo relato do líder, da redução da equipe; atualizar responsabilidades, ficha, créditos e evidências reais de GitHub/Projects. |

## 3. Próximas ações — até a entrega

Ordem por **risco para a entrega**, não por número de aula. Marcar `[x]` somente depois de executar e registrar a evidência.

### P0 — Bloqueadores

- [ ] **Teste integral no Editor:** Workshop → montar máquina válida → Arena → disparos/dano → vitória ou derrota → retorno → segunda batalha. Registrar resultado, data e problemas.
- [ ] **Teste de falha controlada:** prefab ausente e atributos inválidos devem bloquear a partida com erro claro; restaurar referências após o teste.
- [ ] **Teste de combate e física:** canhão, metralhadora e laser juntos; plataforma bloqueia laser; alcance máximo; projéteis não acertam a própria máquina; disparos param na pausa.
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
- [ ] Menu principal e mais cenários (somente se restar tempo após P0/P1).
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
| Partida/UI | `ArenaMatchController` controla vida, resultado e retorno; `BattlePauseController` controla Esc/pausa. O resultado tem prioridade sobre a pausa. |
| Configuração física do laser | Máscara registrada como `m_Bits: 192`: `Ground` (layer 6) + `Hero` (layer 7), excluindo `PlayerVehicle` (layer 8). Conferir na cena. |

**Parâmetros de referência verificados nos assets no último snapshot:** cabine = custo 0, massa 2, vida bônus 100; estrutura = custo 5, massa 1, vida bônus 15. Uma cabine + duas estruturas: custo 10, massa 4, vida máxima 130. Outros preços do GDD são provisórios e requerem balanceamento.

**Importante para a integração de arte:** separar aparência (`Visual`, sprites e `Animator`) de física (`Rigidbody2D`, colliders) e das regras; no herói, evitar que mudança de cor por código destrua a aparência final. O laser deve manter o GameObject `Beam` ativo; o script controla somente o estado do `LineRenderer`.

## 5. Repositório e colaboração — última evidência disponível

- **Snapshot documentado:** 06/12/2026, branch `feat/laser`, HEAD `a046bba`, descrita como sincronizada com `origin/feat/laser` durante aquela conferência estática. **Não afirmar que esse ainda é o HEAD ou a worktree atual** sem novo `git status`.
- **Commits registrados:** `87415b7` (lógica de grade), `957fb36` (BFS), `41d8646` (metralhadora), `8e3c9a9` (laser) e `a046bba` (ordem visual). Outros commits históricos permanecem no histórico arquivado.
- **Correções de scripts:** a conferência do documento de correções apontou os ajustes presentes na branch inspecionada; o líder informou ter tratado especificamente os pontos A e B. Comparar o código atual, não reaplicar um ZIP antigo automaticamente.
- **Integração de branches:** `feature/construcao-modular` foi considerada pronta para merge pelo líder; **não há evidência aqui do merge efetivo em `main`**. Consultar `git log --graph`/PR antes de atualizar esse status.
- **Equipe:** o líder assumiu a programação restante após saída do segundo programador; o artista permanece como responsável planejado pelos recursos audiovisuais. O professor já foi informado da situação, segundo o líder. Registrar na ficha somente contribuições efetivamente realizadas.
- **Prazo:** o GDD v0.1 citava 28/11 e 05/12; o líder informou **12/12/2026** como prazo de entrega atual. Confirmar as condições formais aplicáveis se necessário; não substituir a data histórica do GDD.
- **Issues/PRs e GitHub Projects:** não verificados nesta revisão documental; usar identificadores reais antes de registrar conclusão de tarefas.

## 6. Histórico condensado

| Data | Marco documentado | Evidência / limitação |
| --- | --- | --- |
| 20–22/11 | GDD, ambiente, primeiras cenas, grade 7×5, orçamento, BFS, catálogo e integração inicial Workshop/Arena | Histórico da documentação e commits de grade; build da solução no Visual Studio em 22/11, sem testes automatizados encontrados. |
| 28/11 | Rodas e propulsores, montagem física, vida global, HUD e resultado | Implementações e configurações documentadas; quina de plataforma registrada como questão menor. |
| 29/11 | Canhão, projéteis, Input de disparo, herói com FSM e ataque de energia | Build da solução registrada; validação integral pendente na documentação. |
| 05/12 | Feedback de dano, sinal de ataque, pausa por Esc, perfil Windows | Implementado e discutido nas aulas; áudio e build final ainda sem comprovação no snapshot. |
| 06/12 | Metralhadora, bala retangular orientada no prefab, laser com raycast e feixe; refatoração `WeaponBase` | Líder mostrou três armas simultâneas. Commit de laser e ajustes visuais registrados. |
| 06/12 | Varredura de scripts e validações de montagem, controles e áudio | Conferência estática e correções registradas; **não equivale a testes executados**. |

O histórico integral de checkpoints, incluindo observações antigas de branches e testes, foi preservado à parte. Evitar replicar neste painel informações já superadas.

## 7. Modelo de próximo checkpoint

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
