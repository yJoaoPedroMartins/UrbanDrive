# Planejamento da Sprint 3 — UrbanDrive

> **Status: concluída.** Planejamento aprovado no PR #13 (04/12/2026). Resultado e retrospectiva nas seções G e H.

## A. Identificação

- **Grupo:** UrbanDrive — Trabalho Prático de POO (PUC Minas)
- **Integrantes:** Gabriel Henrique Duarte Ferraz; João Pedro dos Santos Martins; Victor Bryan Ferreira Lopes
- **Número da sprint:** 3
- **Período:** 04/12/2026 a 04/12/2026 (definido no fechamento, a partir do histórico do repositório: aprovação do planejamento no #13 até o merge da demonstração no #33)
- **Responsável pelo acompanhamento:** Gabriel Henrique Duarte Ferraz

## B. Objetivo da sprint

Criar a **hierarquia de veículos** do UrbanDrive: `Carro` e `Patinete` herdando de `Veiculo` (com `sealed` onde não pode haver especialização), o cálculo de aluguel com **sobrescrita** (`CalcularAluguel(int dias)`), a manutenção com **sobrecarga** (`RealizarManutencao()` e `RealizarManutencao(string)`) e a estrutura inicial da `Locacao`, que liga um `Motorista` a um `Veiculo`.

## C. Itens selecionados do Product Backlog

| ID | Requisito ou item | Prioridade | Justificativa |
|----|-------------------|-----------|---------------|
| PB10 | Classes Carro e Patinete (herança, `sealed`) (RF02) | Alta | Base de PB11, PB12, PB14 e PB15; precisa ficar estável primeiro. |
| PB11 | CalcularAluguel(int dias) com sobrescrita (RF05) | Alta | Regra de negócio central; usa a `TaxaServico` do `ConfiguradorSistema` (PB08, PR #18). |
| PB12 | Sobrecarga RealizarManutencao() / RealizarManutencao(string) (RF06) | Média | Depende só da hierarquia (PB10). |
| PB13 | Locação — estrutura inicial (Seção 3.1) | Média | Liga `Motorista` (PB06) a `Veiculo`; o valor total usa a PB11. Termina na Sprint 4 se faltar tempo. |
| PB09 | Atualização do diagrama de classes | Média | O diagrama deve mostrar a herança, a sobrescrita e a sobrecarga. |

Total planejado: 20 pontos (PB10 = 5, PB11 = 5, PB12 = 3, PB13 = 5, PB09 = 2).

## D. Planejamento das tarefas

Unidade de estimativa: **horas**. Cada integrante escreve os testes do código que implementou. Ordem sugerida: T01–T03 primeiro (hierarquia), depois as demais em paralelo.

| ID | Tarefa | Item relacionado | Responsável (proposta) | Estimativa (h) |
|----|--------|------------------|------------------------|----------------|
| T01 | Implementar `Carro : Veiculo` (quantidade de portas, validação 2–5) | PB10 | Gabriel Henrique Duarte Ferraz | 2 |
| T02 | Implementar `sealed Patinete : Veiculo` (autonomia em km) | PB10 | Gabriel Henrique Duarte Ferraz | 1 |
| T03 | Testes de `Carro` e `Patinete` (herança, `sealed`, validações) | PB10 | Gabriel Henrique Duarte Ferraz | 2 |
| T04 | `CalcularAluguel(int dias)` `virtual` em `Veiculo` e `override` em `Carro` e `Patinete`, usando a `TaxaServico` do `ConfiguradorSistema` | PB11 | João Pedro dos Santos Martins | 3 |
| T05 | Testes de `CalcularAluguel` (por tipo, com a `TaxaServico`, dias inválidos) | PB11 | João Pedro dos Santos Martins | 2 |
| T06 | `RealizarManutencao()` e `RealizarManutencao(string motivo)` (sobrecarga) | PB12 | Victor Bryan Ferreira Lopes | 2 |
| T07 | Testes da manutenção | PB12 | Victor Bryan Ferreira Lopes | 1 |
| T08 | `Locacao`: Id, `Motorista`, `Veiculo`, data de início, dias e data de fim, com validações (motorista com CNH válida, dias > 0) | PB13 | Gabriel Henrique Duarte Ferraz | 2 |
| T09 | `ValorTotal` da `Locacao` usando `Veiculo.CalcularAluguel(dias)` | PB13 | João Pedro dos Santos Martins | 1 |
| T10 | Atualizar o diagrama de classes (`docs/diagramas/classes-sprint3.md`) | PB09 | Victor Bryan Ferreira Lopes | 1 |
| T11 | Atualizar a demonstração em console com carro, patinete, aluguel e manutenção | PB10–PB13 | Victor Bryan Ferreira Lopes | 1 |
| T12 | Salvar evidências (saída do `dotnet test` e da demonstração) | todos | Gabriel Henrique Duarte Ferraz | 1 |
| T13 | Revisão cruzada via Pull Request para a `validacao`, com CI verde | todos | Todos (revisor ≠ autor) | 1 |
| T14 | Preencher resultado e retrospectiva; PR `validacao` → `main` | todos | Todos | 1 |

Total estimado: 21 h (Gabriel 8 h, João 6 h, Victor 5 h, mais 2 h de todos). Cada integrante registra as **horas reais** de cada tarefa durante a sprint.

> **Observação de transparência:** T01–T03 já foram adiantadas pelo Gabriel na branch `feature/carro-patinete` (19 testes), sem PR aberto. O PR só será aberto depois que este planejamento for aprovado; se o grupo mudar a divisão, a branch é descartada.

## E. Critérios de aceitação

| Item | Critérios objetivos |
|------|---------------------|
| PB10 | `Carro` e `Patinete` herdam de `Veiculo` e reaproveitam o construtor da base (`: base(...)`); `Patinete` é `sealed`; `Carro` **não** é `sealed` (será a base de `CarroEletrico` na Sprint 4); dados inválidos lançam exceção. |
| PB11 | `CalcularAluguel(int dias)` é `virtual` em `Veiculo` e sobrescrito (`override`) em pelo menos uma subclasse com regra diferente; usa `decimal`; dias ≤ 0 lança exceção; os valores vêm do `ConfiguradorSistema`. |
| PB12 | Existem as duas assinaturas de `RealizarManutencao`; a versão sem parâmetro reaproveita a outra (ou vice-versa); motivo vazio lança exceção. |
| PB13 | `Locacao` só é criada com motorista e veículo não nulos, dias > 0 e CNH válida na data de início; a data de fim é calculada; o valor total usa o polimorfismo de `CalcularAluguel`. |
| PB09 | Diagrama em `docs/diagramas/` com a herança (`Veiculo` ← `Carro`, `Patinete`) e a `Locacao`. |
| Geral | `dotnet build` sem erros, `dotnet test` sem falhas e CI verde em todo PR. Testes que alteram o `ConfiguradorSistema` chamam `Reiniciar()`. |

## F. Entregáveis previstos

1. Este documento — `docs/sprints/sprint-3.md`.
2. Código-fonte em `src/UrbanDrive.Models/Entities/` (`Carro.cs`, `Patinete.cs`, `Locacao.cs`) e alterações em `Veiculo.cs`.
3. Testes em `tests/UrbanDrive.Tests/`.
4. Diagrama `docs/diagramas/classes-sprint3.md`.
5. Evidências em `docs/evidencias/` (`saida-testes-sprint3.txt`, `saida-demonstracao-sprint3.txt`).
6. Product Backlog atualizado (status de PB09–PB13).

## G. Resultado da sprint

> Resultado montado em 04/12/2026 a partir do histórico do repositório. As horas seguem a estimativa do planejamento (seção D), porque o tempo real por tarefa não foi medido durante a sprint; cada integrante pode corrigir a própria linha. Os itens B a F acima são o planejamento original e **não foram alterados**; na seção A só foram preenchidos o período e o responsável, que estavam "a definir".

| Item ou tarefa | Responsável | Situação | Evidência | Horas | Observações |
|----------------|-------------|----------|-----------|--------------------------|-------------|
| PB10 / T01–T03 | Gabriel | Concluído | PR #24; `Carro.cs`, `Patinete.cs`, `CarroPatineteTests.cs` | 5 h | 19 testes. `Patinete` é `sealed`; `Carro` não, porque o `CarroEletrico` herda dele. Revisado e mergeado pelo Victor. |
| PB11 / T04–T05 | Gabriel (planejada para o João) | Concluído | PR #29; `Veiculo.cs`, `Carro.cs`, `Patinete.cs`, `CalcularAluguelTests.cs` | 5 h | 18 testes. Base: diária × dias × (1 + `TaxaServico`); `Carro`: 10% de desconto a partir de 7 diárias; `Patinete`: isento da taxa. Feita pelo Gabriel para não travar a sprint; o João revisou, validou a regra e fez o merge. |
| PB12 / T06–T07 | Victor | Concluído | PR #28; `Veiculo.cs`, `ManutencaoTests.cs` | 3 h | 14 testes. Revisado pelo João. O arquivo de testes foi enviado antes direto para a `validacao`, sem o código, e quebrou o build até o merge do #28. |
| PB13 / T08 | Gabriel | Concluído | PR #25; `Locacao.cs`, `LocacaoTests.cs` | 2 h | 16 testes. Associação: a locação não cria nem possui o motorista e o veículo. Exige CNH válida na data de início. Revisado e mergeado pelo Victor. |
| PB13 / T09 | Gabriel (planejada para o João) | Concluído | PR #30; `Locacao.cs`, `LocacaoValorTotalTests.cs` | 1 h | 6 testes. `ValorTotal` delega ao `CalcularAluguel` do veículo (polimorfismo). Revisado e mergeado pelo João. |
| PB09 / T10 | Victor | Concluído | PR #32; `docs/diagramas/classes-sprint3.md` | 1 h | Herança, `sealed`, sobrescrita, sobrecarga e a `Locacao`. Revisado pelo Gabriel. |
| T11 | Victor | Concluído | PR #33; `src/UrbanDrive.App/Program.cs` | 1 h | 99 de 99 verificações. Corrigiu também o aviso CS8602 da Sprint 2: o build ficou sem avisos. Revisado pelo Gabriel. |
| T12 | Gabriel | Concluído | PR #34; `saida-testes-sprint3.txt`, `saida-demonstracao-sprint3.txt` | 1 h | 158 testes, 158 aprovados (85 até a Sprint 2 + 73 novos); demonstração com 99 de 99. |
| T13 | Todos | Concluído | Revisões nos PRs | 1 h | Todos os PRs de código da sprint tiveram revisão de outro integrante: #24 e #25 (Victor); #28, #29 e #30 (João); #32 e #33 (Gabriel). |
| T14 | Todos | Concluído | Esta seção (PR #31) e o PR `validacao` → `main` | 1 h | O PR para a `main` só será aberto depois do merge deste fechamento e das evidências (#34), como combinado na retrospectiva da Sprint 2. |

**Pontos planejados:** 20. **Pontos entregues:** 20 de 20 (PB10 = 5, PB11 = 5, PB12 = 3, PB13 = 5, PB09 = 2), considerando a PB13 só com a estrutura e o `ValorTotal` previstos para esta sprint.

**Horas:** planejadas 21 h; registradas 21 h (Gabriel 14 h, Victor 5 h e 2 h de todos), pela estimativa do planejamento. As tarefas T04, T05 e T09, planejadas para o João, entram nas horas do Gabriel, que as executou.

### Fora do planejamento, mas entregue na sprint

- Tarefas da Sprint 4 adiantadas pelo Gabriel e em revisão: PB15 (`IEletrico` e `CarroEletrico`, PR #26) e o rascunho do guia de instalação (PB17, PR #27).

## H. Retrospectiva

- **O que funcionou bem?** Todas as tarefas de código saíram no mesmo dia da aprovação do planejamento, e todo PR de código teve revisão de outro integrante (#24 e #25 pelo Victor; #28, #29 e #30 pelo João; #32 e #33 pelo Gabriel). A ordem de merge combinada (PB10 → PB11 → `ValorTotal` → demonstração) evitou conflitos. A sprint terminou com 158 testes, 99 de 99 verificações na demonstração e o build sem avisos. Os 20 pontos planejados foram entregues.
- **Quais foram as principais dificuldades?** (1) Um commit só de testes foi enviado direto para a `validacao`, sem o código, e o CI ficou vermelho até o merge do #28. (2) Três tarefas do João (T04, T05 e T09) foram feitas pelo Gabriel para não travar a sprint; o João revisou e validou a regra, mas não implementou. (3) As tarefas eram encadeadas (PB10 → PB11 → T09 → T11), então qualquer atraso parava o resto. (4) As horas reais não foram medidas durante a sprint.
- **O planejamento foi adequado ao esforço necessário?** Sim em escopo: os 20 pontos foram entregues. As horas foram registradas pela estimativa do planejamento (21 h), porque o tempo real não foi medido; a carga ficou desigual: Gabriel 14 h, Victor 5 h, e o João concentrou a participação nas revisões.
- **O que deverá ser melhorado na próxima sprint?** (1) Nada vai direto para a `validacao`. (2) Cada integrante faz as próprias tarefas da Sprint 4; se alguém travar, avisa no grupo antes de a tarefa ser repassada. (3) Medir as horas durante a sprint. (4) Não abrir PRs da sprint seguinte antes de fechar a atual.

## Histórico de alterações deste documento

| Data | Alteração | Motivo |
|------|-----------|--------|
| 03/12/2026 | Versão inicial (proposta de planejamento). | Planejamento da Sprint 3. |
| 04/12/2026 | Referências ao `ConfiguradorSistema` ajustadas ao contrato implementado (`TaxaServico`, `Reiniciar()`). | PR #18 mergeado. |
| 04/12/2026 | Status em fechamento; rascunho do resultado (G) e da retrospectiva (H). | Tarefas da sprint mergeadas. |
| 04/12/2026 | Período, responsável, horas (pela estimativa do planejamento) e retrospectiva preenchidos; status alterado para concluída. | Fechamento da Sprint 3. |
