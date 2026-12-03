# Pendências por integrante — UrbanDrive

> Atualizado em **03/12/2026**. Cada integrante marca `[x]` no próprio item quando o PR correspondente for mergeado na `validacao`.
> Responsáveis das sprints 3 e 4 são **sugestões**: só valem depois de aprovados no planejamento de cada sprint.

## Fluxo combinado

`feature/*` (commits de quem fez o trabalho) → PR revisado por **outro** integrante → `validacao` (CI verde: build, testes e demonstração) → PR no fim da sprint → `main`.

## Ações imediatas (bloqueiam o resto)

| Ação | Quem | PR | Situação |
|------|------|----|----------|
| Revisar as correções do `sprint-1.md` | João | [#7](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/7) | ✅ aprovado e mergeado (03/12) |
| Aprovar a divisão da Sprint 2 | João e Victor | [#8](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/8) | ✅ aprovado e mergeado (03/12) |
| Mergear a análise técnica (já aprovada) | João | [#10](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/10) | aguardando merge |
| Revisar o CI no GitHub Actions | Victor | [#6](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/6) | aguardando revisão |
| Revisar este quadro de pendências | João ou Victor | [#9](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/9) | aguardando revisão |
| Revisar a PB06 (Motorista–CNH) | João | [#11](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/11) | aguardando revisão |
| Revisar o status da Sprint 2 | João | [#12](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/12) | aguardando revisão |
| Aprovar (ou ajustar) a divisão da Sprint 3 | João e Victor | [#13](https://github.com/yJoaoPedroMartins/UrbanDrive/pull/13) | aguardando revisão |

A Sprint 2 começou com o merge do PR #8 (03/12/2026). O período ainda precisa ser definido pelo grupo.

## Gabriel Henrique Duarte Ferraz

**Já entregue:** correções da Sprint 1 (#7, mergeado), planejamento da Sprint 2 (#8, mergeado), análise técnica (#10, aprovada). **Aguardando revisão:** CI (#6), este quadro (#9), PB06 (#11), status da Sprint 2 (#12), planejamento da Sprint 3 (#13). **Adiantado sem PR** (aguarda a aprovação do #13): `feature/carro-patinete` (PB10), `feature/locacao` (estrutura da PB13) e `feature/carro-eletrico` (PB15, Sprint 4).

Sprint 2 (aprovada no PR #8):
- [ ] T01 — `CNH` (número, categoria, validade) com validações — PB06
- [ ] T02 — `Motorista` criando e possuindo a própria `CNH` (composição) — PB06
- [ ] T03 — Testes de `CNH` e `Motorista` — PB06 _(T01–T03 em revisão no PR #11)_
- [ ] T10 — Salvar evidências da Sprint 2 (`dotnet test` e demonstração)
- [ ] Acompanhamento da Sprint 2 (preencher seções G e H com o grupo)
- [ ] Revisar PRs de João e Victor

Sprints 3 e 4 (sugestão):
- [ ] PB10 — `Carro` e `Patinete` (herança, `sealed`)
- [ ] PB13 — `Locacao` (junto com o João)
- [ ] PB15 — `IEletrico` / `Recarregar()` e `CarroEletrico`

## João Pedro dos Santos Martins

- [x] Revisar o PR #7 e o PR #8

Sprint 2 (aprovada no PR #8):
- [ ] T06 — `ConfiguradorSistema` com membros estáticos — PB08
- [ ] T07 — Testes de `ConfiguradorSistema` — PB08
- [ ] T09 — Atualizar a demonstração em console com os novos relacionamentos
- [ ] Revisar PRs de Gabriel e Victor

Sprints 3 e 4 (sugestão):
- [ ] PB11 — `CalcularAluguel(int dias)` com sobrescrita
- [ ] PB13 — `Locacao` (junto com o Gabriel)
- [ ] PB16 — Menu de console: cadastrar e consultar veículos

## Victor Bryan Ferreira Lopes

- [ ] Revisar o PR #6 _(o #8 já foi aprovado pelo João)_

Sprint 2 (aprovada no PR #8):
- [ ] T04 — `Frota` com adicionar, remover e listar veículos (agregação) — PB07
- [ ] T05 — Testes de `Frota` — PB07
- [ ] T08 — Diagrama de classes da Sprint 2 (`docs/diagramas/classes-sprint2.md`) — PB09
- [ ] Revisar PRs de Gabriel e João

Sprints 3 e 4 (sugestão):
- [ ] PB12 — Sobrecarga `RealizarManutencao()` / `RealizarManutencao(string)`
- [ ] PB14 — `Veiculo` abstrata e interface `IImprimivel` / `GerarRelatorio()`

## Todos

- [ ] Registrar as horas reais de cada tarefa durante a sprint (não depois)
- [ ] Ao fim de cada sprint: preencher resultado e retrospectiva, atualizar o Product Backlog e abrir o PR `validacao` → `main`
- [ ] Planejamento das sprints 3 e 4 (`docs/sprints/sprint-3.md` e `sprint-4.md`), confirmando os responsáveis acima
- [ ] PB09 — Atualizar o diagrama de classes nas sprints 3 e 4
- [ ] PB17 — Testes finais, documentação de instalação/execução e relatório final
