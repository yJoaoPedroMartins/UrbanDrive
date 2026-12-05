# Relatório final — UrbanDrive

Trabalho Prático de POO (PUC Minas). Grupo: Gabriel Henrique Duarte Ferraz, João Pedro dos Santos Martins e Victor Bryan Ferreira Lopes.

## 1. O que foi construído

O UrbanDrive é um sistema de gestão de mobilidade urbana em C# (.NET 8, aplicação de console). Ele cadastra carros, carros elétricos e patinetes numa frota, valida motoristas pela CNH, calcula o aluguel de cada tipo de veículo pela regra própria dele e gera relatórios de qualquer item da frota pela mesma interface.

| Projeto | Conteúdo |
|---------|----------|
| `src/UrbanDrive.Models` | Entidades (`Veiculo`, `Carro`, `CarroEletrico`, `Patinete`, `Motorista`, `CNH`, `Frota`, `Locacao`), interfaces (`IImprimivel`, `IEletrico`), `ConfiguradorSistema` e `CadastroService` |
| `src/UrbanDrive.App` | `Menu` de console e `Demonstracao` automática (`--demo`) |
| `tests/UrbanDrive.Tests` | 209 testes xUnit |

Como executar: [instalacao.md](instalacao.md). Diagrama de classes final: [diagramas/classes-sprint4.md](diagramas/classes-sprint4.md).

## 2. Requisitos → classe → teste

| RF | Requisito | Classe ou membro | Testes (arquivo: exemplos) |
|----|-----------|------------------|----------------------------|
| RF01 | Veículo com id, placa, modelo e diária, com encapsulamento e validação | `Veiculo` | `VeiculoTests`: `Construtor_DadosValidos_CriaVeiculo`, `Construtor_PlacaInvalida_LancaArgumentException`, `SetPlaca_Vazia_LancaExcecaoEMantemValorAnterior`, `Placa_EhNormalizada` |
| RF02 | Herança com `Carro` e `Patinete`; `sealed` | `Carro`, `Patinete`, `CarroEletrico` | `CarroPatineteTests`: `Carro_EhUmVeiculo`, `Patinete_EhSelado`, `Carro_NaoEhSelado_PoisCarroEletricoHerdaDele`, `Carro_PortasForaDoIntervalo_LancaArgumentOutOfRangeException` |
| RF03 | Composição `Motorista`–`CNH` | `Motorista`, `CNH` | `MotoristaCnhTests`: `Cnh_NaoTemConstrutorPublico`, `Cnh_NaoPodeSerSubstituidaDeFora`, `MotoristasComMesmosDados_TemCnhsDiferentes`, `Cnh_DiaSeguinteAValidade_EstaVencida` |
| RF04 | Agregação `Frota`–`Veiculo` | `Frota` | `FrotaTests`: `Agregacao_VeiculoRemovidoContinuaExistindo`, `Agregacao_MesmoVeiculoPodeEstarEmOutraFrota`, `Adicionar_PlacaRepetida_LancaInvalidOperationException`, `BuscarPorPlaca_Existente_IgnoraMaiusculasEEspacos` |
| RF05 | `CalcularAluguel(dias)` com sobrescrita | `Veiculo` (virtual), `Carro` e `Patinete` (override) | `CalcularAluguelTests`: `Carro_NoLimiteDoLongoPrazo_TemDesconto`, `Patinete_IsentoDaTaxaDeServico`, `ReferenciaDoTipoVeiculo_ChamaASobrescritaDoObjetoReal`, `MesmosDadosEDias_ValoresDiferentesPorTipo`; `LocacaoValorTotalTests`: `ValorTotal_IgualAoCalcularAluguelDoVeiculo` |
| RF06 | Sobrecarga de `RealizarManutencao` | `Veiculo` | `ManutencaoTests`: `RealizarManutencao_SemParametro_RegistraRevisaoGeral`, `RealizarManutencao_ComMotivo_RegistraOMotivo`, `RealizarManutencao_ComMotivoInvalido_NaoRegistraNada` |
| RF07 | Membros estáticos | `ConfiguradorSistema` | `ConfiguradorSistemaTests`: `TaxaServico_ForaDoIntervalo_LancaExcecaoEMantemValorAnterior`, `TotalVeiculosCriados_AumentaACadaVeiculoCriado`, `Reiniciar_VoltaTaxaAoPadraoEZeraContador` |
| RF08 | `Veiculo` abstrata e interface `IImprimivel` | `Veiculo` (abstract), `IImprimivel`, `GerarRelatorio()` em `Veiculo`, `Frota` e `Locacao` | `VeiculoTests`: `Veiculo_EhClasseAbstrata`; `ImprimivelTests`: `Veiculo_Frota_E_Locacao_ImplementamIImprimivel`, `ListaDeIImprimivel_GeraRelatorioSemSaberOTipo`, `Frota_Relatorio_IncluiORelatorioDeCadaVeiculo` |
| RF09 | Interface `IEletrico` e `CarroEletrico` | `IEletrico`, `CarroEletrico`, `Patinete` | `EletricoTests`: `CarroEletrico_EhCarroEVeiculoEEletrico`, `Patinete_EhEletrico_SemHerdarDeCarro`, `RecarregarPelaInterface_FuncionaParaTiposDiferentes`, `CarroEletrico_NivelInvalido_LancaArgumentOutOfRangeException` |
| RF10 | Menu de console para cadastrar e consultar veículos | `Menu`, `CadastroService` | `CadastroServiceTests`: `CadastrarCarro_AdicionaNaFrotaERetornaOCarro`, `CadastrarPatinete_AdicionaNaFrotaERetornaOPatinete`, `CadastrarCarro_PlacaRepetida_LancaErroENaoAdiciona`, `BuscarPorPlaca_Encontra_IgnorandoMaiusculasEEspacos` |
| — | Locação (seção 3.1 do enunciado) | `Locacao` | `LocacaoTests`: `Construtor_CnhVencidaNoInicio_LancaExcecao`, `Construtor_CnhVenceNoProprioDiaDoInicio_Permite`, `DataFim_EhInicioMaisDias` |

**Sobre o RF10.** A lógica do cadastro foi separada do console de propósito: o `Menu` só lê o que foi digitado e chama o `CadastroService`, e é o serviço que tem testes automatizados. A leitura e a escrita do menu em si foram verificadas manualmente, seguindo o roteiro da seção 4.3 do guia de instalação. Motorista, CNH e locação não estão no menu; aparecem na demonstração automática (`dotnet run --project src/UrbanDrive.App -- --demo`).

## 3. Conceitos de POO aplicados

| Conceito | Onde aparece |
|----------|--------------|
| Encapsulamento | Campos privados e propriedades com validação em todas as entidades; a lista de manutenções e a lista da frota são expostas só para leitura |
| Composição | `Motorista` cria a própria `CNH` (construtor `internal`); a CNH não existe sem o motorista |
| Agregação | `Frota` recebe veículos que já existem; remover um veículo da frota não o destrói |
| Associação | `Locacao` liga `Motorista` e `Veiculo` sem criá-los nem possuí-los |
| Membros estáticos | `ConfiguradorSistema` (taxa de serviço e contador de veículos) e as constantes de `Veiculo` e `Carro` |
| Herança e `sealed` | `Veiculo` → `Carro` → `CarroEletrico`; `Patinete` e `CarroEletrico` são `sealed` |
| Sobrescrita | `CalcularAluguel` e `GerarRelatorio` (`virtual`/`override`) |
| Sobrecarga | `RealizarManutencao()` e `RealizarManutencao(string)`; construtores completos e reduzidos |
| Classe abstrata | `Veiculo` não pode ser instanciada; os testes usam `VeiculoDeTeste` e a demonstração, `VeiculoDeDemonstracao` |
| Interface | `IImprimivel` (veículo, frota e locação) e `IEletrico` (`CarroEletrico` e `Patinete`, duas classes sem herança comum) |
| Polimorfismo | Um laço sobre `Veiculo` calcula preços diferentes por tipo; uma lista de `IImprimivel` gera relatórios de tipos diferentes |

## 4. Qualidade

- **209 testes automatizados (xUnit), 0 falhas.** Evidência: `docs/evidencias/saida-testes-sprint4.txt`.
- **Demonstração com 122 de 122 verificações aprovadas.** Evidência: `docs/evidencias/saida-demonstracao-sprint4.txt`.
- **Integração contínua (GitHub Actions):** a cada push e a cada Pull Request, compila, roda os testes e executa a demonstração com `--demo`.
- **Evolução dos testes:** Sprint 1: 27; Sprint 2: 85; Sprint 3: 158; Sprint 4: 209.

## 5. Processo

| Sprint | Tema | Resultado |
|--------|------|-----------|
| 1 | Modelagem e encapsulamento | [sprint-1.md](sprints/sprint-1.md) |
| 2 | Relacionamentos e membros estáticos | [sprint-2.md](sprints/sprint-2.md) |
| 3 | Herança, polimorfismo e locação | [sprint-3.md](sprints/sprint-3.md) |
| 4 | Abstração, interfaces e menu | [sprint-4.md](sprints/sprint-4.md) |

Fluxo de trabalho: `feature/*` → Pull Request revisado por outro integrante, com CI verde → `validacao` → `main` ao fim de cada sprint. Commits no padrão Conventional Commits. O Product Backlog está em [product-backlog.md](product-backlog.md), com todos os itens concluídos.

## 6. Decisões e limitações

- **`Veiculo` virou abstrata só na Sprint 4** (decisão D2): o enunciado pedia instanciar `Veiculo` e testá-la na Sprint 1.
- **`CarroEletrico` usa a regra de aluguel do `Carro`**; ele se diferencia pelo nível de bateria e por `Recarregar()`, não por preço.
- **O menu cobre veículos.** Motorista, CNH e locação ficam na demonstração automática.
- **Sem persistência:** os dados vivem só em memória, enquanto o programa roda.
- **Horas:** registradas pela estimativa do planejamento; o tempo real não foi medido durante as sprints.
- **Próximos passos possíveis** (fora do escopo da disciplina): persistência em banco de dados, API web e histórico de locações por motorista.
