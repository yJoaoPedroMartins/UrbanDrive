# Planejamento da Sprint 4 — UrbanDrive

> **Status: proposta.** A divisão de responsáveis (seção D) precisa ser aprovada pelo grupo no Pull Request deste documento antes de as tarefas começarem. Os responsáveis seguem as sugestões do quadro de pendências (`docs/pendencias.md`).

## A. Identificação

- **Grupo:** UrbanDrive — Trabalho Prático de POO (PUC Minas)
- **Integrantes:** Gabriel Henrique Duarte Ferraz; João Pedro dos Santos Martins; Victor Bryan Ferreira Lopes
- **Número da sprint:** 4 (última)
- **Período:** a definir pelo grupo (começa depois do fechamento da Sprint 3; termina antes da entrega final)
- **Responsável pelo acompanhamento:** a definir pelo grupo

## B. Objetivo da sprint

Consolidar o UrbanDrive: tornar `Veiculo` **abstrata**, criar as **interfaces** `IImprimivel` (relatórios) e `IEletrico` (recarga), entregar o **menu de console** para cadastrar e consultar veículos e fechar o projeto com testes finais, documentação de instalação e execução, relatório e apresentação.

## C. Itens selecionados do Product Backlog

| ID | Requisito ou item | Prioridade | Justificativa |
|----|-------------------|-----------|---------------|
| PB14 | Veiculo abstrata + interface IImprimivel / GerarRelatorio() (RF08) | Alta | Exigência do enunciado para a Sprint 4 (decisão D2); base do menu. |
| PB15 | Interface IEletrico / Recarregar(); CarroEletrico (RF09) | Alta | Mostra herança e interface na mesma classe e interface entre classes sem herança comum. |
| PB16 | Menu de console: cadastrar e consultar veículos (RF10) | Alta | Entrega visível do sistema; reúne todas as validações das sprints. |
| PB13 | Locação — conclusão (se não terminar na Sprint 3) | Média | Locação no menu e no relatório. |
| PB17 | Testes finais, documentação de instalação/execução, relatório final | Alta | Fechamento do trabalho. |
| PB09 | Diagrama de classes final | Média | Diagrama completo para o relatório e a apresentação. |

Total planejado: 22 pontos (PB14 = 5, PB15 = 5, PB16 = 5, PB17 = 5, PB09 = 2; PB13 só se sobrar da Sprint 3).

## D. Planejamento das tarefas

Unidade de estimativa: **horas**. Cada integrante escreve os testes do código que implementou.

**Ordem de merge obrigatória:** T01 (troca para `VeiculoDeTeste`) entra **sozinha e primeiro**, porque transforma `Veiculo` em `abstract` e mexe em todos os testes. Os demais PRs fazem `git pull` da `validacao` depois dela. A T02 depende da `Locacao` (PB13, Sprint 3) estar na `validacao`, porque `Locacao` também implementa `IImprimivel`.

| ID | Tarefa | Item relacionado | Responsável (proposta) | Estimativa (h) |
|----|--------|------------------|------------------------|----------------|
| T01 | Tornar `Veiculo` `abstract` e trocar `new Veiculo(...)` por `new VeiculoDeTeste(...)` nos testes e no `Program.cs` (um único PR) | PB14 | Victor Bryan Ferreira Lopes | 2 |
| T02 | Interface `IImprimivel` com `GerarRelatorio()`, implementada por `Veiculo`, `Frota` e `Locacao` | PB14 | Victor Bryan Ferreira Lopes | 2 |
| T03 | Testes de `IImprimivel` e da abstração | PB14 | Victor Bryan Ferreira Lopes | 1 |
| T04 | Interface `IEletrico` (`NivelBateria`, `Recarregar()`) | PB15 | Gabriel Henrique Duarte Ferraz | 1 |
| T05 | `sealed CarroEletrico : Carro, IEletrico` e `Patinete` implementando `IEletrico` | PB15 | Gabriel Henrique Duarte Ferraz | 2 |
| T06 | Testes de `IEletrico`, `CarroEletrico` e do `Patinete` elétrico | PB15 | Gabriel Henrique Duarte Ferraz | 2 |
| T07 | Lógica do cadastro separada do console (ex.: `CadastroService` com cadastrar, listar e buscar por placa) | PB16 | João Pedro dos Santos Martins | 2 |
| T08 | Menu de console com tratamento de entrada inválida (`try/catch` mostrando a mensagem da exceção) | PB16 | João Pedro dos Santos Martins | 2 |
| T09 | Manter a demonstração automática atrás de `dotnet run -- --demo` e ajustar o CI para usar esse modo | PB16 | João Pedro dos Santos Martins | 1 |
| T10 | Testes do `CadastroService` | PB16 | João Pedro dos Santos Martins | 1 |
| T11 | Diagrama de classes final (`docs/diagramas/classes-sprint4.md`) | PB09 | Victor Bryan Ferreira Lopes | 1 |
| T12 | Documentação de instalação e execução (`docs/instalacao.md`) e README final | PB17 | Gabriel Henrique Duarte Ferraz | 1 |
| T13 | Salvar evidências finais (testes, demonstração e menu) | PB17 | Gabriel Henrique Duarte Ferraz | 1 |
| T14 | Relatório final: relação RF → classe → teste e conceitos de POO aplicados | PB17 | Todos | 2 |
| T15 | Revisão cruzada via Pull Request para a `validacao`, com CI verde | todos | Todos (revisor ≠ autor) | 1 |
| T16 | Ensaio da apresentação (roteiro em `docs/apresentacao/`) | PB17 | Todos | 1 |
| T17 | Resultado e retrospectiva; PR final `validacao` → `main` | todos | Todos | 1 |

Total estimado: 24 h (Gabriel 7 h, João 6 h, Victor 6 h, mais 5 h de todos). Cada integrante registra as **horas reais** de cada tarefa durante a sprint.

> **Observação de transparência:** T04–T06 já foram adiantadas pelo Gabriel na branch `feature/carro-eletrico` (20 testes), e um rascunho da T12 na branch `docs/instalacao`, ambos sem PR aberto. Os PRs só serão abertos depois que este planejamento for aprovado e que a PB10 (Sprint 3) estiver na `validacao`; se o grupo mudar a divisão, as branches são descartadas.

## E. Critérios de aceitação

| Item | Critérios objetivos |
|------|---------------------|
| PB14 | `Veiculo` é `abstract` e não pode ser instanciada; os testes da Sprint 1 continuam passando com `VeiculoDeTeste`; `IImprimivel.GerarRelatorio()` funciona para veículo, frota e locação através da interface. |
| PB15 | `IEletrico` é implementada por `CarroEletrico` (que também herda de `Carro`) e por `Patinete`; bateria entre 0 e 100; `Recarregar()` leva a 100; valores fora da faixa lançam exceção. |
| PB16 | O menu cadastra e lista veículos de pelo menos dois tipos; entrada inválida mostra a mensagem e volta ao menu, sem encerrar o programa; o CI roda `--demo` e não fica esperando entrada. |
| PB17 | Cada RF (RF01–RF10) tem pelo menos um teste citado no relatório; `docs/instalacao.md` permite rodar o projeto do zero; evidências finais salvas. |
| PB09 | Diagrama final com todas as classes, interfaces e relacionamentos (herança, composição, agregação, associação e realização). |
| Geral | `dotnet build` sem erros, `dotnet test` sem falhas e CI verde em todo PR; PR final `validacao` → `main` aprovado pelos três. |

## F. Entregáveis previstos

1. Este documento — `docs/sprints/sprint-4.md`.
2. Código-fonte: `Veiculo.cs` abstrata; `src/UrbanDrive.Models/Interfaces/` (`IImprimivel.cs`, `IEletrico.cs`); `CarroEletrico.cs`; serviço e menu em `src/UrbanDrive.App/`.
3. Testes em `tests/UrbanDrive.Tests/`.
4. Diagrama `docs/diagramas/classes-sprint4.md`.
5. `docs/instalacao.md`, README final e relatório final.
6. Evidências em `docs/evidencias/` (`saida-testes-sprint4.txt`, `saida-demonstracao-sprint4.txt`).
7. Product Backlog com todos os itens concluídos.

## G. Resultado da sprint

A preencher ao final da sprint, sem alterar as seções A a F.

## H. Retrospectiva

A preencher ao final da sprint.

## Histórico de alterações deste documento

| Data | Alteração | Motivo |
|------|-----------|--------|
| 03/12/2026 | Versão inicial (proposta de planejamento). | Planejamento da Sprint 4. |
| 04/12/2026 | Registrada a dependência da T02 com a `Locacao`. | Revisão do PR #14. |
