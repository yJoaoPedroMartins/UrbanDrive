# Planejamento da Sprint 3 — UrbanDrive

> **Status: em fechamento.** Planejamento aprovado no PR #13 (04/12/2026). Todas as tarefas de código, o diagrama e a demonstração foram mergeados; faltam as evidências (#34), as horas reais, a retrospectiva e o PR para a `main`.

## A. Identificação

- **Grupo:** UrbanDrive — Trabalho Prático de POO (PUC Minas)
- **Integrantes:** Gabriel Henrique Duarte Ferraz; João Pedro dos Santos Martins; Victor Bryan Ferreira Lopes
- **Número da sprint:** 3
- **Período:** 04/12/2026 a [__] (início na aprovação do planejamento, PR #13)
- **Responsável pelo acompanhamento:** [__]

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

> **Rascunho preparado em 04/12/2026 a partir do histórico do repositório.** Os campos `[__]` dependem do grupo (horas reais, período). Os itens A a F acima são o planejamento original e **não foram alterados**, exceto o período e o responsável, que estavam "a definir".

| Item ou tarefa | Responsável | Situação | Evidência | Horas reais (planejadas) | Observações |
|----------------|-------------|----------|-----------|--------------------------|-------------|
| PB10 / T01–T03 | Gabriel | Concluído | PR #24; `Carro.cs`, `Patinete.cs`, `CarroPatineteTests.cs` | [__] (5 h) | 19 testes. `Patinete` é `sealed`; `Carro` não, porque o `CarroEletrico` herda dele. Revisado e mergeado pelo Victor. |
| PB11 / T04–T05 | Gabriel (planejada para o João) | Concluído | PR #29; `Veiculo.cs`, `Carro.cs`, `Patinete.cs`, `CalcularAluguelTests.cs` | [__] (5 h) | 18 testes. Base: diária × dias × (1 + `TaxaServico`); `Carro`: 10% de desconto a partir de 7 diárias; `Patinete`: isento da taxa. Feita pelo Gabriel para não travar a sprint; o João revisou, validou a regra e fez o merge. |
| PB12 / T06–T07 | Victor | Concluído | PR #28; `Veiculo.cs`, `ManutencaoTests.cs` | [__] (3 h) | 14 testes. Revisado pelo João. O arquivo de testes foi enviado antes direto para a `validacao`, sem o código, e quebrou o build até o merge do #28. |
| PB13 / T08 | Gabriel | Concluído | PR #25; `Locacao.cs`, `LocacaoTests.cs` | [__] (2 h) | 16 testes. Associação: a locação não cria nem possui o motorista e o veículo. Exige CNH válida na data de início. Revisado e mergeado pelo Victor. |
| PB13 / T09 | Gabriel (planejada para o João) | Concluído | PR #30; `Locacao.cs`, `LocacaoValorTotalTests.cs` | [__] (1 h) | 6 testes. `ValorTotal` delega ao `CalcularAluguel` do veículo (polimorfismo). Revisado e mergeado pelo João. |
| PB09 / T10 | Victor | Concluído | PR #32; `docs/diagramas/classes-sprint3.md` | [__] (1 h) | Herança, `sealed`, sobrescrita, sobrecarga e a `Locacao`. Revisado pelo Gabriel. |
| T11 | Victor | Concluído | PR #33; `src/UrbanDrive.App/Program.cs` | [__] (1 h) | 99 de 99 verificações. Corrigiu também o aviso CS8602 da Sprint 2: o build ficou sem avisos. Revisado pelo Gabriel. |
| T12 | Gabriel | Em revisão | PR #34; `saida-testes-sprint3.txt`, `saida-demonstracao-sprint3.txt` | [__] (1 h) | 158 testes, 158 aprovados (85 até a Sprint 2 + 73 novos); demonstração com 99 de 99. |
| T13 | Todos | Concluído | Revisões nos PRs | [__] (1 h) | Todos os PRs de código da sprint tiveram revisão de outro integrante: #24 e #25 (Victor); #28, #29 e #30 (João); #32 e #33 (Gabriel). |
| T14 | Todos | Em andamento | Esta seção e o PR `validacao` → `main` | [__] (1 h) | — |

**Pontos planejados:** 20. **Pontos entregues:** 20 de 20 (PB10 = 5, PB11 = 5, PB12 = 3, PB13 = 5, PB09 = 2), considerando a PB13 só com a estrutura e o `ValorTotal` previstos para esta sprint.

**Horas:** planejadas 21 h; reais [__].

### Fora do planejamento, mas entregue na sprint

- Tarefas da Sprint 4 adiantadas pelo Gabriel e em revisão: PB15 (`IEletrico` e `CarroEletrico`, PR #26) e o rascunho do guia de instalação (PB17, PR #27).

## H. Retrospectiva

> **A preencher pelo grupo.** Abaixo estão fatos da sprint que podem servir de ponto de partida; não são conclusões.

- **O que funcionou bem?** [__]
  - _Fatos para discutir:_ todas as tarefas de código saíram no mesmo dia da aprovação do planejamento; todo PR de código teve revisão de outro integrante; o build terminou sem avisos.
- **Quais foram as principais dificuldades?** [__]
  - _Fatos para discutir:_ um commit só de testes foi direto para a `validacao` e deixou o CI vermelho até o #28; três tarefas do João (T04, T05 e T09) foram feitas pelo Gabriel; várias tarefas dependiam umas das outras (PB10 → PB11 → T09 → T11), o que obrigou a seguir uma ordem de merge.
- **O planejamento foi adequado ao esforço necessário?** [__] (comparar 21 h planejadas com as horas reais)
- **O que deverá ser melhorado na próxima sprint?** [__]
  - _Fatos para discutir:_ cada integrante fazer as próprias tarefas da Sprint 4; nada direto na `validacao`; não abrir PRs da sprint seguinte antes de fechar a atual.

## Histórico de alterações deste documento

| Data | Alteração | Motivo |
|------|-----------|--------|
| 03/12/2026 | Versão inicial (proposta de planejamento). | Planejamento da Sprint 3. |
| 04/12/2026 | Referências ao `ConfiguradorSistema` ajustadas ao contrato implementado (`TaxaServico`, `Reiniciar()`). | PR #18 mergeado. |
| 04/12/2026 | Status em fechamento; rascunho do resultado (G) e da retrospectiva (H). | Tarefas da sprint mergeadas. |
