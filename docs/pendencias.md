# Pendências por integrante — UrbanDrive

> Atualizado em **04/12/2026**. Cada integrante marca `[x]` no próprio item quando o PR correspondente for mergeado na `validacao`.
> Responsáveis das sprints 3 e 4 são **sugestões**: só valem depois de aprovados no planejamento de cada sprint.

## Fluxo combinado

`feature/*` (commits de quem fez o trabalho) → PR revisado por **outro** integrante → `validacao` (CI verde: build, testes e demonstração) → PR no fim da sprint → `main`.

## Ações imediatas — fechar a Sprint 2

| Ação | Quem | PR | Situação |
|------|------|----|----------|
| Revisar e mergear a PB06 (Motorista–CNH) | João | [#11](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/11) | aguardando revisão (CI verde) |
| T08 — Diagrama da Sprint 2 | Victor | [#17](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/17) | ajuste feito (025e5c8) e aprovado pelo Gabriel; falta o merge |
| T09 — Demonstração com Motorista/CNH, Frota e Configurador | João | — | não iniciada |
| Revisar o status da Sprint 2 | João | [#12](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/12) | aguardando revisão |
| T10 — Evidências da Sprint 2 | Gabriel | — | depende do #11 e da T09 |
| T12 — Resultado e retrospectiva (rascunho na branch `docs/resultado-sprint-2`) | Todos | — | faltam período, horas reais e retrospectiva |
| Definir o período da Sprint 2 e informar as horas reais de cada tarefa | Todos | — | pendente |
| PR `validacao` → `main` | Todos aprovam | [#19](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/19) | **segurar até as ações acima** |

## Outras revisões em aberto

| Ação | Quem | PR | Situação |
|------|------|----|----------|
| Mergear a análise técnica (já aprovada) | João | [#10](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/10) | aguardando merge |
| Aprovar a divisão da Sprint 3 | João | [#13](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/13) | aprovado pelo Victor; falta o João |
| Aprovar a divisão da Sprint 4 | João e Victor | [#14](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/14) | aguardando revisão |
| Revisar o roteiro do pitch | João e Victor | [#15](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/15) | aguardando revisão |

Já concluído: CI [#6](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/6), correções da Sprint 1 [#7](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/7), planejamento da Sprint 2 [#8](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/8), quadro de pendências [#9](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/9), Frota [#16](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/16) e ConfiguradorSistema [#18](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/18).

## Gabriel Henrique Duarte Ferraz

**Já entregue:** CI (#6), correções da Sprint 1 (#7), planejamento da Sprint 2 (#8), este quadro (#9), revisão do #16. **Aguardando revisão:** análise técnica (#10, aprovada), PB06 (#11), status da Sprint 2 (#12), planejamento das sprints 3 e 4 (#13, #14), roteiro do pitch (#15). **Adiantado sem PR:** `feature/carro-patinete` (PB10) e `feature/locacao` (estrutura da PB13), aguardando o #13; `feature/carro-eletrico` (PB15) e `docs/instalacao`, aguardando o #14; `docs/resultado-sprint-2` (rascunho da seção G).

Sprint 2 (aprovada no PR #8):
- [ ] T01 — `CNH` (número, categoria, validade) com validações — PB06
- [ ] T02 — `Motorista` criando e possuindo a própria `CNH` (composição) — PB06
- [ ] T03 — Testes de `CNH` e `Motorista` — PB06 _(T01–T03 em revisão no PR #11)_
- [ ] T10 — Salvar evidências da Sprint 2 (`dotnet test` e demonstração)
- [ ] Acompanhamento da Sprint 2 (preencher seções G e H com o grupo) _(rascunho pronto)_
- [x] Revisar PRs de João e Victor _(#16 aprovado; comentário no #17)_

Sprints 3 e 4 (sugestão):
- [ ] PB10 — `Carro` e `Patinete` (herança, `sealed`)
- [ ] PB13 — `Locacao` (junto com o João)
- [ ] PB15 — `IEletrico` / `Recarregar()` e `CarroEletrico`

## João Pedro dos Santos Martins

- [x] Revisar o PR #7 e o PR #8

Sprint 2 (aprovada no PR #8):
- [x] T06 — `ConfiguradorSistema` com membros estáticos — PB08 _(#18)_
- [x] T07 — Testes de `ConfiguradorSistema` — PB08 _(#18)_
- [ ] T09 — Atualizar a demonstração em console com os novos relacionamentos
- [ ] Revisar PRs de Gabriel e Victor _(#16 aprovado; faltam #11, #12, #13, #14, #15, #17)_

Sprints 3 e 4 (sugestão):
- [ ] PB11 — `CalcularAluguel(int dias)` com sobrescrita
- [ ] PB13 — `Locacao` (junto com o Gabriel)
- [ ] PB16 — Menu de console: cadastrar e consultar veículos

## Victor Bryan Ferreira Lopes

- [x] Revisar o PR #6

Sprint 2 (aprovada no PR #8):
- [x] T04 — `Frota` com adicionar, remover e listar veículos (agregação) — PB07 _(#16)_
- [x] T05 — Testes de `Frota` — PB07 _(#16)_
- [ ] T08 — Diagrama de classes da Sprint 2 (`docs/diagramas/classes-sprint2.md`) — PB09 _(#17, ajustado e aprovado; falta o merge)_
- [ ] Revisar PRs de Gabriel e João _(#13 aprovado; faltam #14, #15)_

Sprints 3 e 4 (sugestão):
- [ ] PB12 — Sobrecarga `RealizarManutencao()` / `RealizarManutencao(string)`
- [ ] PB14 — `Veiculo` abstrata e interface `IImprimivel` / `GerarRelatorio()`

## Todos

- [ ] Registrar as horas reais de cada tarefa durante a sprint (não depois)
- [ ] Ao fim de cada sprint: preencher resultado e retrospectiva, atualizar o Product Backlog e abrir o PR `validacao` → `main`
- [ ] Planejamento das sprints 3 e 4 (`docs/sprints/sprint-3.md` e `sprint-4.md`), confirmando os responsáveis acima _(propostas nos PRs #13 e #14)_
- [ ] PB09 — Atualizar o diagrama de classes nas sprints 3 e 4
- [ ] PB17 — Testes finais, documentação de instalação/execução e relatório final
