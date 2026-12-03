# Planejamento da Sprint 1 — UrbanDrive

## A. Identificação

- **Grupo:** UrbanDrive — Trabalho Prático de POO (PUC Minas)
- **Integrantes:** Gabriel Henrique Duarte Ferraz; João Pedro dos Santos Martins; Victor Bryan Ferreira Lopes
- **Número da sprint:** 1
- **Período:** 26/10/2026 a 01/11/2026
- **Responsável pelo acompanhamento:** João Pedro dos Santos Martins

## B. Objetivo da sprint

Entregar uma primeira versão **executável** do UrbanDrive em que um veículo é representado por uma classe `Veiculo` bem encapsulada (atributos privados, propriedades públicas, construtores) e **protegida por validações**, com a estrutura do projeto e do repositório prontas para as próximas sprints, e com testes que provem o funcionamento das validações.

## C. Itens selecionados do Product Backlog

| ID | Requisito ou item | Prioridade | Justificativa |
|----|-------------------|-----------|---------------|
| PB01 | Projeto C# e repositório GitHub | Alta | Pré-requisito para todo o trabalho em equipe e para a avaliação de versionamento. |
| PB02 | Representação do veículo (RF01) | Alta | `Veiculo` é a base da hierarquia, da frota e da locação; todas as sprints dependem dela. |
| PB03 | Encapsulamento e construtores | Alta | Conceito mínimo exigido na Sprint 1. |
| PB04 | Validação de dados | Alta | Exigência explícita (placa nula/vazia); evita estados inválidos antes de construir sobre a classe. |
| PB05 | Testes iniciais e demonstração | Alta | Entregável obrigatório; critério de aceitação não é só "compila". |
| PB09 | Diagrama de classes inicial | Média | Base para a atualização das sprints 2–4; baixo esforço agora. |

Total planejado: 15 pontos.

## D. Planejamento das tarefas

Unidade de estimativa: **horas** (mantida em todas as tarefas).

| ID | Tarefa | Item relacionado | Responsável | Estimativa (h) |
|----|--------|------------------|-------------|----------------|
| T01 | Criar repositório pelo GitHub Classroom, definir `main` estável e convenção de branches | PB01 | João Pedro dos Santos Martins | 1 |
| T02 | Criar solução .NET com projetos `Models`, `App` e `Tests`; configurar `.gitignore` | PB01 | João Pedro dos Santos Martins | 1 |
| T03 | Elaborar e versionar o Product Backlog inicial | PB01–PB17 | João Pedro dos Santos Martins e Gabriel Henrique Duarte Ferraz | 2 |
| T04 | Modelar `Veiculo` (diagrama de classes inicial) | PB02, PB09 | Victor Bryan Ferreira Lopes | 1 |
| T05 | Implementar atributos privados e propriedades públicas de `Veiculo` | PB02, PB03 | Gabriel Henrique Duarte Ferraz | 1 |
| T06 | Implementar construtores (completo e reduzido) | PB03 | Gabriel Henrique Duarte Ferraz | 1 |
| T07 | Implementar validações (placa, modelo, id, diária) nos setters | PB04 | Gabriel Henrique Duarte Ferraz e Victor Bryan Ferreira Lopes | 2 |
| T08 | Escrever testes automatizados (xUnit) para criação e validações | PB05 | Victor Bryan Ferreira Lopes | 2 |
| T09 | Implementar demonstração em console (criação de objetos e validações) | PB05 | João Pedro dos Santos Martins | 1 |
| T10 | Executar testes, salvar evidências (saída do console e do `dotnet test`) | PB05 | Victor Bryan Ferreira Lopes | 1 |
| T11 | Revisão cruzada via Pull Request e integração na `main` | todos | Todos (revisão cruzada) | 1 |
| T12 | Preencher resultado e retrospectiva da sprint | todos | Todos | 1 |

Total estimado: 15 h.

## E. Critérios de aceitação

| Item | Critérios objetivos |
|------|---------------------|
| PB01 | A solução compila com `dotnet build`; repositório contém `src/`, `tests/`, `docs/`, `.gitignore` e README; `main` contém só código que compila. |
| PB02/PB03 | `Veiculo` tem campos privados e propriedades públicas para Id, Placa, Modelo e ValorBaseDiaria; existe construtor completo e construtor reduzido; nenhum campo é público. |
| PB04 | Placa `null`, `""` e `"   "` lançam `ArgumentException`; Id ≤ 0 e diária ≤ 0 lançam `ArgumentOutOfRangeException`; modelo vazio lança `ArgumentException`; após uma atribuição inválida, o valor anterior permanece. |
| PB05 | Existe ao menos um teste para cada regra acima; a demonstração em console executa e termina com todas as verificações aprovadas (código de saída 0). |
| PB09 | Diagrama de classes com `Veiculo` e seus membros em `docs/diagramas/`. |

## F. Entregáveis previstos

1. Product Backlog inicial priorizado — `docs/product-backlog.md`.
2. Documento de planejamento — `docs/sprints/sprint-1.md` (este arquivo).
3. Código-fonte — `src/UrbanDrive.Models/Entities/Veiculo.cs`.
4. Demonstração de criação de objetos e validação — `src/UrbanDrive.App/Program.cs`.
5. Evidências de testes — `tests/UrbanDrive.Tests/VeiculoTests.cs` e saídas em `docs/evidencias/`.
6. Registro do resultado da sprint — seções G e H abaixo.

## G. Resultado da sprint

> Os itens B a F acima são o planejamento original e **não foram alterados**. Esta seção registra o que realmente aconteceu, inclusive os atrasos. Os dados abaixo vêm do histórico do repositório e da saída real dos comandos.

| Item ou tarefa | Situação | Evidência | Observações |
|----------------|----------|-----------|-------------|
| PB01 / T01 | Parcialmente concluído | Histórico do repositório no GitHub | Repositório criado em 31/10/2026 no GitHub pessoal de um integrante (não pelo GitHub Classroom). A `main` existe, mas a convenção de branches só passou a ser usada na regularização feita em 27/11/2026 (o trabalho foi feito ao longo da semana, mas só foi versionado no Git nesse dia). |
| PB01 / T02 | Concluído com atraso | `UrbanDrive.sln`, `.gitignore`, pastas `src/` e `tests/` | Solução e projetos foram enviados em 31/10 apenas como arquivo `.zip`. A estrutura de pastas passou a estar versionada em 27/11/2026. |
| PB01 / T03 | Concluído | `docs/product-backlog.md` | 17 itens, com dependências e decisões D1–D3. Versionado em 27/11/2026. |
| PB02–PB04 / T04–T07 | Concluído | `Veiculo.cs`, `docs/diagramas/classes-sprint1.md` | Validação além da placa registrada como decisão D3. Diagrama corrigido para indicar `ValorDiariaPadrao` como constante. |
| PB05 / T08 | Concluído com atraso | `tests/UrbanDrive.Tests/VeiculoTests.cs` | Os testes foram escritos na sprint, mas só foram executados na regularização. Foram acrescentados testes dos setters de `Id`, `Modelo` e `ValorBaseDiaria`, do `Trim` do modelo e do `ToString()`. |
| PB05 / T09 | Concluído | `docs/evidencias/saida-demonstracao-sprint1.txt` | Demonstração executada novamente na regularização: 16 de 16 verificações aprovadas. |
| T10 | Concluído | `docs/evidencias/saida-testes-sprint1.txt` | Saída do `dotnet test`: 27 testes executados, 27 aprovados e 0 falhas (.NET 8). |
| T11 | Não concluído no prazo | Pull Requests no GitHub | Durante o prazo da sprint todo o trabalho foi enviado direto para a `main`. Na regularização foram usadas branches próprias e Pull Requests. O PR #1 (classe `Veiculo`) foi mergeado pelo próprio autor, sem revisão de outro integrante; o PR #2 (testes, diagrama e evidências, de Victor) foi mergeado por João; os PRs do `.gitignore` e da demonstração foram mergeados por Victor. Gabriel não esteve disponível durante a regularização, então as revisões ficaram entre João e Victor, diferente do que o planejamento previa. |
| PB09 | Concluído | `docs/diagramas/classes-sprint1.md` | Diagrama inicial com `Veiculo`, legenda e regras de validação. |

### Pendências herdadas para as próximas sprints

- Commits individuais por integrante só existem a partir da regularização; os commits de 31/10 foram feitos por um único integrante, com a mensagem "Add files via upload".
- O tempo real gasto por tarefa não foi medido durante a sprint.

## H. Retrospectiva

- **O que funcionou bem?** As validações ficaram nos setters e o construtor reaproveita essas mesmas propriedades, o que evitou repetir regras. A demonstração em console também serviu como teste rápido do funcionamento.
- **Quais foram as principais dificuldades?** (1) Os arquivos foram enviados ao GitHub como um `.zip`, então o código e a documentação não ficaram versionados de forma navegável. (2) Os testes foram escritos, mas não executados dentro da sprint, por falta de acesso aos pacotes do xUnit no ambiente em que foram gerados. (3) Só um integrante fez commits, sem branches e com mensagens genéricas, o que não atende ao padrão do enunciado. (4) A sprint só foi regularizada quando o grupo já estava na Sprint 4.
- **O planejamento foi adequado ao esforço necessário?** O planejamento previa 15 h e 15 pontos. O tempo real não foi medido durante a sprint; a estimativa feita depois é de cerca de 10 h. O maior desvio foi o esforço extra de organizar o repositório, que não estava previsto nas tarefas.
- **O que deverá ser melhorado na próxima sprint?** Cada integrante deve commitar a própria parte, em branch própria e com mensagem no padrão Conventional Commits. Toda alteração entra na `main` por Pull Request revisado por outro integrante, depois de rodar `dotnet test`. O grupo também deve registrar as horas reais de cada tarefa durante a sprint, não depois.

## Histórico de alterações deste documento

| Data | Alteração | Motivo |
|------|-----------|--------|
| 31/10/2026 | Versão inicial (seções A a H, com G e H em rascunho). | Planejamento da Sprint 1. |
| 27/11/2026 | Seções G e H preenchidas com a situação real; incluídos esta tabela e as pendências herdadas. Seções A a F mantidas como estavam. | Regularização da Sprint 1: o resultado real precisava ser registrado, sem alterar o plano original. |
| 01/12/2026 | Removida a nota provisória do período (datas confirmadas); esclarecido na seção H que as 10 h são estimativa posterior, não medição. | Correções apontadas na revisão da branch `validacao`. |
