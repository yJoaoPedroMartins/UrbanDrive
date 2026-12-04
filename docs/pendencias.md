# Pendências por integrante — UrbanDrive

> Atualizado em **04/12/2026**, depois do merge do #33. Cada integrante marca `[x]` no próprio item quando o PR correspondente for mergeado na `validacao`.
> Os responsáveis seguem os planejamentos aprovados das sprints 3 (#13) e 4 (#14).

## Fluxo combinado

`feature/*` (commits de quem fez o trabalho) → PR revisado por **outro** integrante → `validacao` (CI verde: build, testes e demonstração) → PR no fim da sprint → `main`.

**Nada vai direto para a `validacao`.** Em 04/12 um commit só de testes foi enviado direto para lá, sem o código correspondente. O build quebrou e o CI ficou vermelho até o merge do #28. Se o CI da `validacao` ficar vermelho, a prioridade do grupo é consertar antes de mergear qualquer outro PR.

## Ações imediatas — fechar a Sprint 3

| Ação | Quem | PR | Situação |
|------|------|----|----------|
| Revisar as evidências da Sprint 3 (T12) | João ou Victor | [#34](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/34) | concluída (mergeado em 04/12) |
| Revisar este quadro e o resultado da Sprint 3 | João ou Victor | [#31](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/31) | aguardando revisão |
| Conferir as horas da Sprint 3 (registradas pela estimativa do planejamento) | Todos | #31 | cada um corrige a própria linha, se precisar |
| Ler e aprovar a retrospectiva da Sprint 3 | Todos | #31 | preenchida, falta o grupo confirmar |
| PR `validacao` → `main` (fecha a Sprint 3) | Todos aprovam | — | depois dos itens acima |

## Sprint 3

| Tarefa | Responsável | PR | Situação |
|--------|-------------|----|----------|
| T01–T03 — `Carro` e `Patinete` (PB10) | Gabriel | [#24](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/24) | concluída |
| T04–T05 — `CalcularAluguel` e testes (PB11) | João (planejado); feito pelo Gabriel | [#29](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/29) | concluída |
| T06–T07 — `RealizarManutencao` e testes (PB12) | Victor | [#28](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/28) | concluída |
| T08 — `Locacao` (PB13) | Gabriel | [#25](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/25) | concluída |
| T09 — `ValorTotal` da `Locacao` (PB13) | João (planejado); feito pelo Gabriel | [#30](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/30) | concluída |
| T10 — Diagrama da Sprint 3 (PB09) | Victor | [#32](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/32) | concluída |
| T11 — Demonstração da Sprint 3 | Victor | [#33](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/33) | concluída |
| T12 — Evidências da Sprint 3 | Gabriel | [#34](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/34) | concluída |
| T13 — Revisão cruzada | Todos | — | concluída |
| T14 — Resultado, retrospectiva e PR para a `main` | Todos | [#31](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/31) | resultado pronto; PR para a `main` depois do #31 |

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
