# PROGRESS.md — Build the Boss

**Checkpoint inicial:** 21/11/2026\
**Referência:** GDD v0.1 (20/11/2026), guia SSH, guia Git e aulas de implementação 1–5.

Este arquivo é um registro vivo para a equipe e os agentes de IA. As instruções permanentes estão em [AGENTS.md](AGENTS.md).

> Este checkpoint foi consolidado a partir das decisões e orientações da conversa. Não houve inspeção do repositório privado nem execução do projeto no Unity nesta consolidação. Conferir a branch, os arquivos e os testes antes de atualizar os estados.

## 1. Estado atual

| Etapa                                                      | Estado              | Evidência ou verificação necessária                                                               |
| ---------------------------------------------------------- | ------------------- | ------------------------------------------------------------------------------------------------- |
| Setup do projeto Unity 2D                                  | Relatado            | Estrutura criada e cena no git status fornecido pelo líder; confirmar versões e commit.           |
| Repositório privado, Git e LFS                             | Relatado            | Repositório identificado; orientação de SSH e LFS realizada. Confirmar acesso de cada integrante. |
| Estrutura de diretórios                                    | Relatado            | Pastas com .gitkeep e arquivos .meta aparecem no histórico da conversa.                           |
| Cena Arena e chão                                          | Relatado            | Cena Arena.unity e chão criados.                                                                  |
| Plataformas e física da cabine                             | Validado pelo líder | Colisão corrigida ao adicionar Box Collider 2D à cabine; usuário confirmou funcionamento.         |
| Movimento horizontal                                       | Orientado           | Aula 3 apresentou Input System e VehicleMovement; confirmar execução e commit.                    |
| Prefabs e dados das peças                                  | Orientado           | Aula 4 apresentou dados e prefabs de cabine e estrutura; confirmar no repositório.                |
| Composição dos atributos                                   | Orientado           | Aula 5 apresentou VehicleAssembly; confirmar resultados no Play Mode e commit.                    |
| Documentação para a equipe                                 | Produzida           | GDD v0.1, guia SSH, guia Git; confirmar inclusão/compartilhamento dos documentos.                 |
| Desenvolvimento em paralelo                                | Planejado           | Distribuição inicial proposta; validar atribuições e issues reais no quadro.                      |
| Sistema de montagem em grade                               | Próximo             | Aula 6: representação e ocupação de células.                                                      |
| Rodas, propulsores, armamento, herói, HUD e fluxo de telas | Pendente            | Implementação e testes ainda não confirmados.                                                     |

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

`VehicleMovement` foi apresentado com `Rigidbody2D.linearVelocity` (Unity 6), preservando o eixo Y. Se a versão do projeto não for Unity 6, verificar a API compatível. O deslocamento ainda não depende da existência de rodas.

### Valores experimentais usados nas aulas

| Peça      | Custo | Massa | Vida máxima adicional |
| --------- | ----: | ----: | --------------------: |
| Cabine    |    20 |     2 |                   100 |
| Estrutura |     5 |     1 |                    15 |

Resultado esperado para cabine + dois blocos com esses valores: custo 30, massa 4 e vida máxima 130. A Console deve informar os totais e o Rigidbody2D deve assumir a massa 4.

**Divergência a resolver:** o GDD estabelece cabine gratuita (custo 0), mas o exemplo das aulas utiliza custo 20. Com a cabine gratuita e os mesmos blocos, o total de custo passa a 10, sem alterar massa e vida. Confirmar com o líder e alinhar o asset e testes antes de implementar a validação definitiva do orçamento. Não adotar ambas as regras simultaneamente.

## 3. Próximo checkpoint — Construção em grade

Objetivo: criar primeiro o modelo lógico de uma grade e validar ocupação de células, sem depender de interface visual definitiva.

- [ ] Confirmar as implementações das aulas 3–5, seus prefabs, dados e commits.
- [ ] Confirmar o custo da cabine e parâmetros de grade/orçamento.
- [ ] Definir uma classe simples para representar a montagem e suas coordenadas inteiras.
- [ ] Representar células ocupadas (ex.: `Dictionary<Vector2Int, ...>`).
- [ ] Posicionar e remover uma peça sem sobrepor outra; calcular créditos consumidos/recuperados.
- [ ] Validar limites, unicidade da cabine e conexão ortogonal de todos os módulos.
- [ ] Instanciar prefabs com coordenadas locais e orientação em múltiplos de 90 graus.
- [ ] Testar montagem válida e inválida; registrar resultado e commit.

Interface de oficina, seleção com mouse, catálogo e transição para arena devem ser desenvolvidos em checkpoints posteriores.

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
- [ ] Confirmar a versão do Unity em ProjectSettings/ProjectVersion.txt.
- [ ] Confirmar acesso SSH e Git LFS de todos os integrantes.
- [ ] Conferir `.gitignore`, `.gitattributes` e a preservação dos arquivos .meta.
- [ ] Confirmar branches, issues, PRs e commits reais; não inventar identificadores.
- [ ] Alinhar os custos de cabine e os atributos de balanceamento.
- [ ] Implementar limites laterais da arena, evitando que a máquina saia indefinidamente.
- [ ] Separar vida atual de vida máxima e testar transições de combate.
- [ ] Definir a persistência do remapeamento de controles e a transferência da montagem entre cenas.
- [ ] Verificar se recursos externos possuem licenças e créditos registrados.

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
