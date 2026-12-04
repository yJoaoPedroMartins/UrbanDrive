# Planejamento da Sprint 2 — UrbanDrive

> **Status: concluída.** Planejamento aprovado no PR #8 (03/12/2026). Resultado e retrospectiva nas seções G e H.

## A. Identificação

- **Grupo:** UrbanDrive — Trabalho Prático de POO (PUC Minas)
- **Integrantes:** Gabriel Henrique Duarte Ferraz; João Pedro dos Santos Martins; Victor Bryan Ferreira Lopes
- **Número da sprint:** 2
- **Período:** 01/12/2026 a 04/12/2026 (definido no fechamento, a partir do histórico do repositório)
- **Responsável pelo acompanhamento:** Gabriel Henrique Duarte Ferraz

## B. Objetivo da sprint

Relacionar as entidades do UrbanDrive: um `Motorista` que **contém** a sua `CNH` (composição), uma `Frota` que **agrega** veículos que existem independentemente dela (agregação) e um `ConfiguradorSistema` com **membros estáticos** compartilhados por todo o sistema. Cada relacionamento deve vir com testes que provem o comportamento esperado.

## C. Itens selecionados do Product Backlog

| ID | Requisito ou item | Prioridade | Justificativa |
|----|-------------------|-----------|---------------|
| PB06 | Composição Motorista–CNH (RF03) | Alta | Motorista é necessário para a locação (PB13); a CNH não existe sem o motorista. |
| PB07 | Agregação Frota–Veiculo (RF04) | Alta | Organiza os veículos já criados na Sprint 1; base para o menu de consulta (PB16). |
| PB08 | ConfiguradorSistema com membros estáticos (RF07) | Média | Taxas compartilhadas usadas pelo cálculo de aluguel (PB11) na Sprint 3. |
| PB09 | Atualização do diagrama de classes | Média | O diagrama deve refletir os novos relacionamentos. |

Total planejado: 13 pontos (PB06 = 5, PB07 = 3, PB08 = 3, PB09 = 2).

## D. Planejamento das tarefas

Unidade de estimativa: **horas**. Cada integrante escreve os testes do código que implementou.

| ID | Tarefa | Item relacionado | Responsável | Estimativa (h) |
|----|--------|------------------|------------------------|----------------|
| T01 | Implementar `CNH` (número, categoria, validade) com validações | PB06 | Gabriel Henrique Duarte Ferraz | 2 |
| T02 | Implementar `Motorista` criando e possuindo a própria `CNH` (composição) | PB06 | Gabriel Henrique Duarte Ferraz | 2 |
| T03 | Testes de `CNH` e `Motorista` | PB06 | Gabriel Henrique Duarte Ferraz | 2 |
| T04 | Implementar `Frota` com adicionar, remover e listar veículos (agregação) | PB07 | Victor Bryan Ferreira Lopes | 2 |
| T05 | Testes de `Frota` | PB07 | Victor Bryan Ferreira Lopes | 1 |
| T06 | Implementar `ConfiguradorSistema` com campos, propriedades e métodos estáticos | PB08 | João Pedro dos Santos Martins | 2 |
| T07 | Testes de `ConfiguradorSistema` | PB08 | João Pedro dos Santos Martins | 1 |
| T08 | Atualizar o diagrama de classes (`docs/diagramas/classes-sprint2.md`) | PB09 | Victor Bryan Ferreira Lopes | 1 |
| T09 | Atualizar a demonstração em console com os novos relacionamentos | PB06–PB08 | João Pedro dos Santos Martins | 1 |
| T10 | Salvar evidências (saída do `dotnet test` e da demonstração) | todos | Gabriel Henrique Duarte Ferraz | 1 |
| T11 | Revisão cruzada via Pull Request para a `validacao`, com CI verde | todos | Todos (revisor ≠ autor) | 1 |
| T12 | Preencher resultado e retrospectiva; PR `validacao` → `main` | todos | Todos | 1 |

Total estimado: 17 h. Cada integrante registra as **horas reais** de cada tarefa durante a sprint (lição da Sprint 1).

## E. Critérios de aceitação

| Item | Critérios objetivos |
|------|---------------------|
| PB06 | `Motorista` cria a `CNH` internamente (a `CNH` não é recebida pronta de fora nem compartilhada entre motoristas); dados inválidos de `CNH` e de `Motorista` lançam exceção; existe pelo menos um teste para cada regra. |
| PB07 | `Frota` recebe veículos já existentes; remover um veículo da frota não o invalida; não é possível adicionar `null` nem o mesmo veículo duas vezes; a lista exposta não permite alteração externa (somente leitura). |
| PB08 | `ConfiguradorSistema` é `static` ou só tem membros estáticos; os valores são compartilhados por todo o sistema; valores inválidos lançam exceção. |
| PB09 | Diagrama em `docs/diagramas/` com `Veiculo`, `Motorista`, `CNH`, `Frota` e `ConfiguradorSistema`, usando a notação de composição (◆) e agregação (◇). |
| Geral | `dotnet build` sem erros, `dotnet test` sem falhas e CI verde em todo PR. |

## F. Entregáveis previstos

1. Este documento — `docs/sprints/sprint-2.md`.
2. Código-fonte em `src/UrbanDrive.Models/Entities/` (`CNH.cs`, `Motorista.cs`, `Frota.cs`) e `ConfiguradorSistema.cs`.
3. Testes em `tests/UrbanDrive.Tests/`.
4. Diagrama `docs/diagramas/classes-sprint2.md`.
5. Evidências em `docs/evidencias/` (`saida-testes-sprint2.txt`, `saida-demonstracao-sprint2.txt`).
6. Product Backlog atualizado (status de PB06–PB09).

## G. Resultado da sprint

> Resultado montado em 04/12/2026 a partir do histórico do repositório e das horas informadas por cada integrante. Os itens B a F acima são o planejamento original e **não foram alterados**.

| Item ou tarefa | Responsável | Situação | Evidência | Horas reais | Observações |
|----------------|-------------|----------|-----------|-------------|-------------|
| PB06 / T01–T03 | Gabriel | Concluído | PR #11; `CNH.cs`, `Motorista.cs`, `CategoriaCNH.cs`, `MotoristaCnhTests.cs` | 6 h | 25 testes. A `CNH` tem construtor `internal` e só é criada pelo `Motorista` (composição). Implementada antes da aprovação do planejamento, numa branch sem PR, e enviada para revisão logo depois da aprovação. Aprovada pelo Victor e mergeada em 04/12. |
| PB07 / T04–T05 | Victor | Concluído | PR #16; `Frota.cs`, `FrotaTests.cs` | 3 h | 22 testes. Revisado por Gabriel e João e mergeado em 03/12. Sugestão da revisão ainda aberta: um teste para a lista somente leitura. |
| PB08 / T06–T07 | João | Concluído | PR #18; `Configuracao/ConfiguradorSistema.cs`, `ConfiguradorSistemaTests.cs`, `AssemblyInfo.cs` | 4 h (T06 = 3 h, T07 = 1 h) | 11 testes. Contrato final: `TaxaServico` (0 a 1), `TotalVeiculosCriados`, `RegistrarVeiculo()` e `Reiniciar()`. O construtor de `Veiculo` passou a registrar cada veículo criado. O paralelismo dos testes foi desligado para evitar interferência entre testes que usam membros estáticos. Mergeado em 03/12 **sem revisão** de outro integrante. |
| PB09 / T08 | Victor | Concluído | PR #17; `docs/diagramas/classes-sprint2.md` | 1 h | Diagrama em Mermaid com composição (◆) e agregação (◇). Ajuste pedido na revisão (detalhar o `ConfiguradorSistema`) feito em 04/12, aprovado pelo Gabriel e mergeado pelo João em 04/12. |
| T09 | Victor (planejada para o João) | Concluído | PR #21; `src/UrbanDrive.App/Program.cs` | 1 h | Demonstração cobre Motorista–CNH, Frota–Veiculo e ConfiguradorSistema, além da Sprint 1: 57 de 57 verificações aprovadas. Revisada pelo Gabriel e pelo João (que aprovou e fez o merge em 04/12). Ficou um aviso de compilação (CS8602, linha 52 do `Program.cs`) apontado na revisão. |
| T10 | Gabriel | Concluído | PR #22; `docs/evidencias/saida-testes-sprint2.txt`, `saida-demonstracao-sprint2.txt` | 1 h | Geradas da `validacao` após o merge do #21 e mergeadas pelo Victor (#22): `dotnet test` com 85 testes, 85 aprovados (27 da Sprint 1 + 22 + 11 + 25); demonstração com 57 de 57 verificações aprovadas. |
| T11 | Todos | Concluído, com uma exceção | Revisões nos PRs | 1 h | Com CI (PR #6) desde 03/12, todos os PRs da sprint rodaram build, testes e demonstração. Revisões cruzadas: #7, #8, #9 e #10 (João); #6, #11, #12, #13, #14, #15 e #20 (Victor); #16 (Gabriel e João); #17 (Gabriel); #21 (Gabriel e João); #22 (Victor). O #18 entrou sem revisão. |
| T12 | Todos | Concluído | Esta seção (PR #23) e o PR `validacao` → `main` (#19) | 1 h | O PR #19 foi aberto em 03/12, antes de as tarefas acima terminarem, e ficou segurado até o fechamento. Quando ele for mergeado, a `validacao` já terá itens da Sprint 3 (PB10 #24, PB13 #25 e PB12 #28), que também vão para a `main`, com CI verde. |

**Pontos planejados:** 13. **Pontos entregues:** 13 de 13 (PB06 = 5, PB07 = 3, PB08 = 3 e PB09 = 2).

**Horas:** planejadas 17 h; reais 18 h (Gabriel 7 h, João 4 h, Victor 5 h e 2 h de todos).

### Fora do planejamento, mas entregue na sprint

- CI no GitHub Actions (PR #6): build, testes e demonstração em todo push e PR.
- Quadro de pendências por integrante (PR #9) e análise técnica das sprints 2 a 4 (PR #10).
- Propostas de planejamento das sprints 3 e 4 (PRs #13 e #14) e roteiro do pitch (PR #15).

## H. Retrospectiva

- **O que funcionou bem?** O CI (PR #6) passou a compilar, testar e rodar a demonstração em todo PR, e só por isso a sprint terminou com 85 testes e 57 de 57 verificações sem regressão. A divisão por PR com revisão cruzada funcionou: os três integrantes têm commits próprios e quase todos os PRs foram revisados por outra pessoa. Os 13 pontos planejados foram entregues.
- **Quais foram as principais dificuldades?** (1) Um integrante não consegue usar o Git no computador e trabalhou pelo editor do GitHub, o que gerou commits com mensagem fora do padrão. (2) O contrato do `ConfiguradorSistema` mudou em relação à sugestão da análise técnica (`TaxaServico` no lugar de taxas de seguro), e os documentos das sprints seguintes tiveram que ser ajustados. (3) O período da sprint não foi definido no planejamento. (4) A T09 trocou de responsável sem combinar antes: estava com o João e foi feita pelo Victor.
- **O planejamento foi adequado ao esforço necessário?** Sim. Foram 18 h reais contra 17 h planejadas. A única diferença foi a PB08: 4 h reais contra 3 h planejadas. As demais tarefas ficaram exatamente no estimado.
- **O que deverá ser melhorado na próxima sprint?** (1) Nenhum PR entra sem a revisão de outro integrante (o #18 entrou sem) e nada vai direto para a `validacao`. (2) O PR para a `main` só é aberto depois de todas as tarefas da sprint. (3) O período é definido no planejamento. (4) Troca de responsável é combinada antes, no PR ou no grupo. (5) As horas são registradas durante a sprint, não no fechamento.

## Histórico de alterações deste documento

| Data | Alteração | Motivo |
|------|-----------|--------|
| 01/12/2026 | Versão inicial (proposta de planejamento). | Planejamento da Sprint 2. |
| 03/12/2026 | Status alterado de proposta para em andamento. | Divisão aprovada no PR #8. |
| 04/12/2026 | Rascunho do resultado (G) e da retrospectiva (H). | Preparação do fechamento da sprint. |
| 04/12/2026 | Resultado atualizado com o merge do #17 e do #21 e com as evidências (PR #22). | Tarefas concluídas. |
| 04/12/2026 | Horas reais de PB08 / T06–T07 (João Pedro) registradas: T06 = 3 h, T07 = 1 h. | Fechamento das horas do João. |
| 04/12/2026 | Período, horas de T11 e T12, total de horas e retrospectiva preenchidos; status alterado para concluída. | Fechamento da Sprint 2. |
