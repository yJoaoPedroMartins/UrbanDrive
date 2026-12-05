# Planejamento da Sprint 4 — UrbanDrive

> **Status: concluída.** Planejamento aprovado no PR #14 (04/12/2026). Resultado e retrospectiva nas seções G e H. Falta apenas o ensaio cronometrado da apresentação (T16).

## A. Identificação

- **Grupo:** UrbanDrive — Trabalho Prático de POO (PUC Minas)
- **Integrantes:** Gabriel Henrique Duarte Ferraz; João Pedro dos Santos Martins; Victor Bryan Ferreira Lopes
- **Número da sprint:** 4 (última)
- **Período:** 04/12/2026 a 04/12/2026 (definido no fechamento, a partir do histórico do repositório: do merge do #35, que fechou a Sprint 3, até a demonstração final e as evidências)
- **Responsável pelo acompanhamento:** Victor Bryan Ferreira Lopes (assumido porque o Gabriel esteve indisponível durante a sprint)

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

> Resultado montado em 04/12/2026 a partir do histórico do repositório. As horas seguem a estimativa do planejamento (seção D), porque o tempo real por tarefa não foi medido durante a sprint; cada integrante pode corrigir a própria linha. Os itens B a F acima são o planejamento original e **não foram alterados**; na seção A só foram preenchidos o período e o responsável, que estavam "a definir".

| Item ou tarefa | Responsável | Situação | Evidência | Horas | Observações |
|----------------|-------------|----------|-----------|-------|-------------|
| PB14 / T01 | Victor | Concluído | PR #36; `Veiculo.cs`, `VeiculoDeTeste.cs`, testes e `Program.cs` | 2 h | `Veiculo` passou a ser `abstract`; todos os testes e a demonstração migraram para subclasses mínimas. Entrou sozinho e primeiro, como combinado. Revisado e mergeado pelo João. |
| PB14 / T02 | João (planejada para o Victor) | Concluído | PR #38; `IImprimivel.cs`, `Veiculo.cs`, `Frota.cs`, `Locacao.cs` | 2 h | `GerarRelatorio()` em veículo, frota e locação. Escrita pelo João; o Victor revisou e fez o merge. |
| PB14 / T03 | Victor | Concluído | PR #39; `ImprimivelTests.cs` | 1 h | 11 testes. Revisado e mergeado pelo João. |
| PB15 / T04–T06 | Gabriel | Concluído | PR #26; `IEletrico.cs`, `CarroEletrico.cs`, `Patinete.cs`, `EletricoTests.cs` | 5 h | 20 testes. `CarroEletrico` é `sealed`, herda de `Carro` e implementa `IEletrico`; o `Patinete` também implementa. Usa a regra de aluguel do `Carro`. Revisado e mergeado pelo Victor. |
| PB16 / T07 e T10 | João | Concluído | PR #40; `CadastroService.cs`, `CadastroServiceTests.cs` | 3 h | 18 testes. Id sequencial, placa repetida e dados inválidos rejeitados sem alterar a frota. Revisado e mergeado pelo Victor. |
| PB16 / T09 | João | Concluído | PR #41; `Demonstracao.cs`, `Program.cs`, `ci.yml` | 1 h | A demonstração só roda com `--demo`, e o CI foi ajustado no mesmo PR. Revisado e mergeado pelo Victor. |
| PB16 / T08 | João | Concluído | PR #42; `Menu.cs`, `Program.cs` | 2 h | Cadastro e consulta de carros e patinetes; entrada inválida mostra a mensagem e volta ao menu. Revisado e mergeado pelo Victor. |
| PB09 / T11 | Victor | Concluído | PR #43; `docs/diagramas/classes-sprint4.md` | 1 h | Diagrama final com interfaces, `CarroEletrico`, `CadastroService` e `Menu`. Revisado e mergeado pelo João. |
| PB17 / T12 | Gabriel (rascunho) e Victor (versão final) | Concluído | PR #27; `docs/instalacao.md` | 1 h | Guia final com o passo a passo da apresentação (menu e `--demo`). Mergeado pelo João. |
| PB17 / T13 | Victor (planejada para o Gabriel) | Concluído | PR #44 e PR das evidências; `Demonstracao.cs`, `saida-testes-sprint4.txt`, `saida-demonstracao-sprint4.txt` | 1 h | 209 testes aprovados e demonstração com 122 de 122 verificações. A demonstração ainda era a da Sprint 3 e foi ampliada com as seções 11 a 14. |
| PB17 / T14 | Todos | Concluído | `docs/relatorio-final.md` | 2 h | Relação RF → classe → teste e conceitos de POO aplicados. |
| T15 | Todos | Concluído | Revisões nos PRs | 1 h | Todos os PRs de código da sprint tiveram revisão de outro integrante (autor ≠ revisor). |
| T16 | Todos | Pendente | `docs/apresentacao/roteiro-pitch.md` e o deck da apresentação | 1 h | Roteiro e deck prontos; falta o ensaio cronometrado, de no máximo 7 minutos. |
| T17 | Todos | Concluído | Esta seção e o PR `validacao` → `main` | 1 h | O PR para a `main` só é aberto depois do merge deste fechamento, das evidências e do relatório final. |

**Pontos planejados:** 22. **Pontos entregues:** 22 de 22 (PB14 = 5, PB15 = 5, PB16 = 5, PB17 = 5, PB09 = 2). A PB17 está entregue nos seus critérios de aceitação (guia, evidências e relatório); o ensaio (T16) é a única tarefa em aberto.

**Testes:** 158 ao fim da Sprint 3; **209** ao fim da Sprint 4 (+51: `CadastroServiceTests` 18, `EletricoTests` 20, `ImprimivelTests` 11 e 2 novos em `VeiculoTests`). Demonstração: **122 de 122** verificações. CI verde em todos os PRs.

**Horas:** planejadas 24 h; registradas 24 h (Gabriel 5 h, João 8 h, Victor 6 h e 5 h de todos), pela estimativa do planejamento. Os 2 h da T02 (planejada para o Victor) entram nas horas do João, que a executou; a T13 (planejada para o Gabriel) e a versão final da T12 entram nas horas do Victor.

### Fora do planejamento, mas entregue na sprint

- Atualização do roteiro do pitch (PR #37) e deck da apresentação com as falas divididas entre os três.
- Seção 4 do guia de instalação: passo a passo para apresentar a aplicação funcionando.
- Ampliação da demonstração automática com as seções 11 a 14 (interfaces, `CarroEletrico`, polimorfismo e `CadastroService`).

## H. Retrospectiva

- **O que funcionou bem?** A ordem de merge combinada (T01 sozinho e primeiro, depois as demais) evitou conflitos. Todos os PRs de código tiveram revisão de outro integrante e CI verde antes do merge. O código ficou separado do console: o menu só lê e mostra, e o `CadastroService` concentra as regras, o que permitiu testá-las. A sprint terminou com 209 testes e 122 de 122 verificações na demonstração, e os 22 pontos foram entregues.
- **Quais foram as principais dificuldades?** (1) O Gabriel ficou indisponível durante a sprint; a T02, a T11, a versão final da T12 e a T13 foram refeitas entre o João e o Victor, e a carga ficou diferente da planejada. (2) Um commit de `IImprimivel.cs` foi enviado direto para a `validacao`, repetindo o problema da Sprint 3; desta vez não quebrou o build. (3) A demonstração automática ainda mostrava só a Sprint 3 e só foi percebida na hora de gerar as evidências. (4) O menu cobre veículos; motorista, CNH e locação aparecem só na demonstração automática. (5) As horas reais não foram medidas de novo.
- **O planejamento foi adequado ao esforço necessário?** Sim em escopo: os 22 pontos foram entregues e as 24 h planejadas bateram com as registradas, mas pela estimativa, não por medição. A divisão entre pessoas precisou ser refeita no meio da sprint.
- **O que deverá ser melhorado em projetos futuros?** (1) Nada vai direto para a ramificação de integração; ativar a proteção da `validacao` no GitHub. (2) Medir as horas durante o trabalho, não depois. (3) Conferir a demonstração e as evidências a cada PR, e não só no fim. (4) Combinar logo no início quem cobre as tarefas de quem estiver indisponível.

## Histórico de alterações deste documento

| Data | Alteração | Motivo |
|------|-----------|--------|
| 03/12/2026 | Versão inicial (proposta de planejamento). | Planejamento da Sprint 4. |
| 04/12/2026 | Registrada a dependência da T02 com a `Locacao`. | Revisão do PR #14. |
| 04/12/2026 | Status em concluída; período, responsável, resultado (G) e retrospectiva (H) preenchidos. | Fechamento da Sprint 4. |
