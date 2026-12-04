# Pendências por integrante — UrbanDrive

> Atualizado em **04/12/2026**, depois do merge do #28. Cada integrante marca `[x]` no próprio item quando o PR correspondente for mergeado na `validacao`.
> Os responsáveis seguem os planejamentos aprovados das sprints 3 (#13) e 4 (#14).

## Fluxo combinado

`feature/*` (commits de quem fez o trabalho) → PR revisado por **outro** integrante → `validacao` (CI verde: build, testes e demonstração) → PR no fim da sprint → `main`.

**Nada vai direto para a `validacao`.** Em 04/12 um commit só de testes foi enviado direto para lá, sem o código correspondente. O build quebrou e o CI ficou vermelho até o merge do #28. Se o CI da `validacao` ficar vermelho, a prioridade do grupo é consertar antes de mergear qualquer outro PR.

## Ações imediatas

| Ação | Quem | PR | Situação |
|------|------|----|----------|
| Revisar o resultado da Sprint 2, informar as horas da PB08 | João | [#23](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/23) | aguardando |
| Definir o período da Sprint 2 e preencher a retrospectiva | Todos | [#23](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/23) | aguardando |
| PR `validacao` → `main` (fecha a Sprint 2) | Todos aprovam | [#19](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/19) | depois do #23 |
| Revisar a PB11 (`CalcularAluguel`) e validar a regra de negócio | João | [#29](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/29) | aguardando revisão |
| Revisar o `ValorTotal` da Locação (mergear **depois** do #29) | João ou Victor | [#30](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/30) | aguardando revisão |
| Revisar a PB15 (`IEletrico`, `CarroEletrico`) | João ou Victor | [#26](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/26) | aguardando revisão; Gabriel ajusta o conflito com o #29 quando ele entrar |
| Revisar o guia de instalação | João ou Victor | [#27](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/27) | aguardando revisão |

## Sprint 3

| Tarefa | Responsável | PR | Situação |
|--------|-------------|----|----------|
| T01–T03 — `Carro` e `Patinete` (PB10) | Gabriel | [#24](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/24) | concluída |
| T04–T05 — `CalcularAluguel` e testes (PB11) | João (planejado); feito pelo Gabriel | [#29](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/29) | em revisão |
| T06–T07 — `RealizarManutencao` e testes (PB12) | Victor | [#28](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/28) | concluída |
| T08 — `Locacao` (PB13) | Gabriel | [#25](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/25) | concluída |
| T09 — `ValorTotal` da `Locacao` (PB13) | João (planejado); feito pelo Gabriel | [#30](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/30) | em revisão |
| T10 — Diagrama da Sprint 3 (PB09) | Victor | — | não iniciada |
| T11 — Demonstração com carro, patinete, aluguel e manutenção | Victor | — | depende do #29 e do #30 |
| T12 — Evidências da Sprint 3 | Gabriel | — | depende da T11 |
| T13 — Revisão cruzada | Todos | — | contínua |
| T14 — Resultado, retrospectiva e PR para a `main` | Todos | — | no fim da sprint |

## Sprint 4

| Tarefa | Responsável | PR | Situação |
|--------|-------------|----|----------|
| T01 — `Veiculo` abstrata e `VeiculoDeTeste` (PR único, entra primeiro e sozinho) | Victor | — | não iniciada |
| T02–T03 — `IImprimivel` e testes (PB14) | Victor | — | não iniciada |
| T04–T06 — `IEletrico`, `CarroEletrico` e testes (PB15) | Gabriel | [#26](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/26) | em revisão |
| T07–T10 — `CadastroService`, menu, `--demo` e testes (PB16) | João | — | não iniciada |
| T11 — Diagrama final | Victor | — | não iniciada |
| T12 — Guia de instalação e README final | Gabriel | [#27](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/27) | rascunho em revisão; versão final depois do menu |
| T13 — Evidências finais | Gabriel | — | no fim da sprint |
| T14–T17 — Relatório final, revisões, ensaio do pitch e PR final | Todos | — | no fim da sprint |
| Definir o período da Sprint 4 | Todos | — | pendente |

## Todos

- [ ] Registrar as horas reais de cada tarefa durante a sprint (não depois)
- [ ] Ao fim de cada sprint: preencher resultado e retrospectiva, atualizar o Product Backlog e abrir o PR `validacao` → `main`
