# Planejamento da Sprint 2 — UrbanDrive

> **Status: em andamento.** Planejamento aprovado no PR #8 (03/12/2026). As tarefas T01–T03 estão em revisão no PR #11.

## A. Identificação

- **Grupo:** UrbanDrive — Trabalho Prático de POO (PUC Minas)
- **Integrantes:** Gabriel Henrique Duarte Ferraz; João Pedro dos Santos Martins; Victor Bryan Ferreira Lopes
- **Número da sprint:** 2
- **Período:** a definir pelo grupo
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

A preencher ao final da sprint, sem alterar as seções A a F.

## H. Retrospectiva

A preencher ao final da sprint.

## Histórico de alterações deste documento

| Data | Alteração | Motivo |
|------|-----------|--------|
| 01/12/2026 | Versão inicial (proposta de planejamento). | Planejamento da Sprint 2. |
| 03/12/2026 | Status alterado de proposta para em andamento. | Divisão aprovada no PR #8. |
