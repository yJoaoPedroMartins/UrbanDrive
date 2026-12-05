# Pendências — UrbanDrive

> Atualizado em **04/12/2026**, depois do fechamento do código da Sprint 4. Todas as tarefas de código e de documentação das sprints 1 a 4 estão mergeadas na `validacao`.

## Fluxo combinado

`feature/*` (commits de quem fez o trabalho) → PR revisado por **outro** integrante → `validacao` (CI verde: build, testes e demonstração) → PR no fim da sprint → `main`.

**Nada vai direto para a `validacao`.** Isso já falhou duas vezes (um commit só de testes na Sprint 3, que quebrou o build, e um commit de `IImprimivel.cs` na Sprint 4, que não quebrou). Se o CI da `validacao` ficar vermelho, a prioridade do grupo é consertar antes de mergear qualquer outro PR.

## O que falta

| Ação | Quem | Situação |
|------|------|----------|
| Ensaio cronometrado da apresentação (no máximo 7 minutos) e prints de reserva da demonstração | Todos | pendente |
| Preencher os campos `[__]` do deck e do roteiro com os números reais | Victor | pendente |
| Cada um conferir a própria linha de horas nos documentos das sprints | Todos | pendente |
| PR final `validacao` → `main` (leva a Sprint 4 para a `main`) | Todos aprovam | depois do merge deste PR |

## Quem fez o quê na Sprint 4

| Tarefa | Responsável | PR | Situação |
|--------|-------------|----|----------|
| T01 — `Veiculo` abstrata e `VeiculoDeTeste` | Victor | [#36](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/36) | concluída |
| T02 — `IImprimivel` | João (planejada para o Victor) | [#38](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/38) | concluída |
| T03 — Testes de `IImprimivel` | Victor | [#39](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/39) | concluída |
| T04–T06 — `IEletrico`, `CarroEletrico` e testes | Gabriel | [#26](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/26) | concluída |
| T07 e T10 — `CadastroService` e testes | João | [#40](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/40) | concluída |
| T09 — Demonstração atrás de `--demo` e CI | João | [#41](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/41) | concluída |
| T08 — Menu de console | João | [#42](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/42) | concluída |
| T11 — Diagrama final | Victor | [#43](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/43) | concluída |
| T12 — Guia de instalação e README final | Gabriel (rascunho) e Victor (versão final) | [#27](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/27) | concluída |
| T13 — Evidências finais e demonstração da Sprint 4 | Victor (planejada para o Gabriel) | [#44](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/44) e PR das evidências | concluída |
| T14 — Relatório final | Todos | este PR | concluída |
| T15 — Revisão cruzada | Todos | — | concluída |
| T16 — Ensaio da apresentação | Todos | — | pendente |
| T17 — Resultado, retrospectiva e PR final | Todos | este PR e o PR `validacao` → `main` | resultado pronto; PR final depois deste |

As sprints 1 a 3 estão concluídas e na `main`; o detalhe de cada uma está em `docs/sprints/`.
