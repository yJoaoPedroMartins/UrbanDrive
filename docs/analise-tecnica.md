# Análise técnica — o que falta para concluir o UrbanDrive

> Elaborada em 01/12/2026 por Gabriel, para apoiar o planejamento das sprints 2 a 4.
> As assinaturas de métodos abaixo são **sugestões de contrato**: servem para que cada um implemente a sua parte sabendo o que a parte do outro vai oferecer. Qualquer mudança deve ser combinada no PR de planejamento da sprint.

## 1. Situação atual

| Item | Situação |
|------|----------|
| Sprint 1 (PB01–PB05, PB09) | Concluída: `Veiculo`, 27 testes, demonstração com 16/16 verificações |
| CI (GitHub Actions) | PR #6 aguardando revisão: build, testes e demonstração a cada push |
| Sprint 2 (PB06–PB08) | Planejamento no PR #8; PB06 (Motorista–CNH) adiantada localmente, com 25 testes |
| Sprints 3 e 4 (PB10–PB17) | Não iniciadas |

**Risco principal: prazo.** A retrospectiva da Sprint 1 registra que o grupo já estava no período da Sprint 4. Ainda faltam 12 itens do backlog. É preciso confirmar com o professor a data final de entrega e, se for o caso, executar as sprints 2 a 4 em ciclos mais curtos (ver seção 6).

## 2. Mapa de dependências

```text
Veiculo (S1) ──┬── Frota (PB07, agregação)
               ├── Carro / Patinete (PB10, herança) ──┬── CalcularAluguel (PB11) ◄── ConfiguradorSistema (PB08)
               │                                     ├── RealizarManutencao (PB12)
               │                                     └── Veiculo abstrata + IImprimivel (PB14) ── IEletrico / CarroEletrico (PB15)
Motorista–CNH (PB06) ──────────────────────────────────── Locacao (PB13) ◄── CalcularAluguel (PB11)
                                                          Menu de console (PB16) ◄── tudo acima
```

**Caminho crítico:** PB10 → PB11 → PB13/PB14 → PB16 → PB17. Atraso na PB10 atrasa todo o resto. Ela deve ser a primeira tarefa da Sprint 3.

## 3. Análise por item

### PB07 — Frota (agregação) · sugestão: Victor

- A `Frota` **recebe** veículos que já existem; removê-los da frota não os destrói. Esse contraste com a PB06 (a CNH nasce dentro do Motorista) é o que o professor vai querer ver.
- Contrato sugerido:
  ```csharp
  public class Frota
  {
      public string Nome { get; }
      public IReadOnlyList<Veiculo> Veiculos { get; }   // expor _veiculos.AsReadOnly()
      public void Adicionar(Veiculo veiculo);           // null → ArgumentNullException; repetido → InvalidOperationException
      public bool Remover(Veiculo veiculo);
      public Veiculo? BuscarPorPlaca(string placa);
  }
  ```
- Armadilhas:
  - expor `List<Veiculo>` diretamente quebra o encapsulamento, porque qualquer um poderia dar `frota.Veiculos.Add(...)`;
  - "repetido" deve ser decidido por `Id` ou `Placa`, não por referência, senão dois objetos iguais passam.
- Teste-chave: criar o veículo, adicionar, remover, e mostrar que o veículo continua válido e utilizável.

### PB08 — ConfiguradorSistema (membros estáticos) · sugestão: João

> **Atualização (03/12/2026):** a PB08 foi implementada no PR #18 com outro contrato, que passa a valer: `TaxaServico` (0 a 1, padrão 10%), `TotalVeiculosCriados` (contado pelo construtor de `Veiculo`), `RegistrarVeiculo()` e `Reiniciar()`. O paralelismo dos testes foi desligado para o projeto inteiro (`tests/UrbanDrive.Tests/AssemblyInfo.cs`), o que resolve a armadilha abaixo. O texto a seguir fica como registro da sugestão original.

- Contrato sugerido:
  ```csharp
  public static class ConfiguradorSistema
  {
      public static decimal TaxaSeguroDiaria { get; set; }   // valida ≥ 0
      public static decimal DescontoLongoPrazo { get; set; } // 0 a 1 (ex.: 0,10 = 10%)
      public static int DiasParaDescontoLongoPrazo { get; set; }
      public static void RestaurarPadroes();                  // essencial para os testes
  }
  ```
- **Armadilha séria: testes em paralelo.** O xUnit roda classes de teste em paralelo. Se um teste muda `TaxaSeguroDiaria` e outro (por exemplo, de `CalcularAluguel`) lê o valor ao mesmo tempo, os testes falham de forma aleatória. Solução: colocar todas as classes de teste que usam o configurador na mesma coleção, com `[Collection("ConfiguradorSistema")]`, e chamar `RestaurarPadroes()` no construtor da classe de teste.
- A PB11 consome esses valores, então os nomes precisam ser fechados antes da Sprint 3.

### PB10 — Carro e Patinete (herança, `sealed`) · sugestão: Gabriel

- **Armadilha: não selar `Carro`.** A PB15 cria `CarroEletrico : Carro`. Se `Carro` for `sealed`, a PB15 não compila. O `sealed` deve ir em `Patinete` e, depois, em `CarroEletrico`.
- Atributos sugeridos: `Carro.QuantidadePortas`, `Carro.CategoriaExigida` (`CategoriaCNH.B`); `Patinete.AutonomiaKm`.
- Os construtores das filhas chamam `: base(id, placa, modelo, valor)` e reaproveitam todas as validações da Sprint 1.

### PB11 — CalcularAluguel(int dias) (sobrescrita) · sugestão: João

- Sprint 3: `public virtual decimal CalcularAluguel(int dias)` em `Veiculo`, com `override` em `Carro` e `Patinete`. Na Sprint 4, vira `abstract`.
- Regras sugeridas (a validar com o grupo):
  - base = `ValorBaseDiaria × dias × (1 + TaxaServico)` (usando a `TaxaServico` que já existe no `ConfiguradorSistema`);
  - `Carro`: aplica um desconto de longo prazo a partir de N dias (se o grupo quiser, o percentual e o N entram no `ConfiguradorSistema` no próprio PR da PB11);
  - `Patinete`: sem seguro e com valor mínimo de uma diária.
- `dias <= 0` → `ArgumentOutOfRangeException`. Usar sempre `decimal`, nunca `double`, para dinheiro.
- Testes: um por tipo de veículo e um no limite do desconto (N − 1, N, N + 1 dias).

### PB12 — RealizarManutencao (sobrecarga) · sugestão: Victor

- `RealizarManutencao()` registra uma manutenção genérica; `RealizarManutencao(string descricao)` registra com descrição. A versão sem parâmetro deve chamar a outra (`=> RealizarManutencao("Revisão geral")`) para não duplicar código.
- Sugestão: guardar um histórico somente leitura (`IReadOnlyList<string> HistoricoManutencoes`) para que os testes consigam verificar o efeito.
- Toca o `Veiculo.cs` ao mesmo tempo que a PB10 e a PB11, então é preciso combinar a ordem dos merges (ver seção 5).

### PB13 — Locacao · sugestão: Gabriel + João

- Contrato sugerido:
  ```csharp
  public class Locacao
  {
      public Locacao(int id, Motorista motorista, Veiculo veiculo, DateOnly inicio, int dias);
      public decimal ValorTotal => Veiculo.CalcularAluguel(Dias);
  }
  ```
- Regras:
  - motorista e veículo não nulos;
  - `dias > 0`;
  - `motorista.PodeDirigir(inicio)` (já existe na PB06);
  - se o veículo for `Carro`, conferir a categoria da CNH (opcional, mas mostra polimorfismo com `is`/`switch`).
- Relacionamento: **associação** (a locação referencia motorista e veículo, mas não os possui). Vale citar no diagrama, ao lado de composição e agregação.

### PB14 — Veiculo abstrata + IImprimivel · sugestão: Victor

- **Armadilha que quebra o projeto:** quando `Veiculo` virar `abstract`, todo `new Veiculo(...)` deixa de compilar. Isso inclui os 27 testes de `VeiculoTests.cs`, o `Program.cs` e os testes da PB07.
- Solução recomendada: criar nos testes uma subclasse mínima, `internal sealed class VeiculoDeTeste : Veiculo`, e trocar `new Veiculo(` por `new VeiculoDeTeste(` em um único commit (`refactor:`). Os testes da Sprint 1 continuam valendo sem reescrita.
- `IImprimivel.GerarRelatorio()` deve ser implementada por `Veiculo` (e herdada) e também por `Frota` e `Locacao`. Assim o menu imprime qualquer coisa pela interface.

### PB15 — IEletrico / CarroEletrico · sugestão: Gabriel

- `public interface IEletrico { int NivelBateria { get; } void Recarregar(); }`
- `public sealed class CarroEletrico : Carro, IEletrico` → demonstra herança **e** interface na mesma classe.
- Opcional com grande efeito no pitch: `Patinete` também implementar `IEletrico`, para mostrar que classes sem relação de herança compartilham um comportamento por interface.
- `NivelBateria` entre 0 e 100; `Recarregar()` leva a 100. `CalcularAluguel` do elétrico pode ter um desconto "verde".

### PB16 — Menu de console · sugestão: João

- **Armadilha: o CI trava.** Hoje o CI executa o `Program.cs`. Um menu interativo fica esperando entrada (`Console.ReadLine`) e o job só termina no tempo limite. Opções:
  1. manter a demonstração automática atrás de um argumento: `dotnet run -- --demo` (o CI usa esse modo e o menu é o padrão);
  2. ou separar o menu num projeto próprio.
- Separar a leitura do console da lógica, por exemplo num `CadastroService` com `CadastrarVeiculo(...)` e `ListarVeiculos()`. Assim a lógica é testável sem console.
- Tratar entrada inválida com `try/catch` em volta das exceções das entidades, mostrando a mensagem e voltando ao menu. É aqui que todas as validações das sprints aparecem para o usuário.

### PB17 — Testes finais, documentação e relatório · todos

- Cobrir cada RF com ao menos um teste e listar no relatório a relação RF → classe → teste.
- Atualizar o README (como executar o menu e a demonstração) e o diagrama final.
- Fazer o PR `validacao` → `main` com o CI verde e gerar as evidências finais.

## 4. Matriz de conceitos de POO

Serve para conferir se todos os conceitos cobrados aparecem e para montar a apresentação final.

| Conceito | Onde aparece | Sprint |
|----------|--------------|--------|
| Encapsulamento | Campos privados e propriedades com validação em todas as entidades | 1 |
| Construtores (incluindo encadeamento `this(...)`) | `Veiculo` | 1 |
| Composição | `Motorista` ◆ `CNH` | 2 |
| Agregação | `Frota` ◇ `Veiculo` | 2 |
| Associação | `Locacao` → `Motorista`, `Veiculo` | 3–4 |
| Membros estáticos | `ConfiguradorSistema`, constantes | 2 |
| Herança | `Carro`, `Patinete`, `CarroEletrico` | 3–4 |
| `sealed` | `Patinete`, `CarroEletrico` | 3–4 |
| Sobrescrita (`virtual`/`override`) | `CalcularAluguel`, `ToString` | 3 |
| Sobrecarga | `RealizarManutencao`, `EstaVencida`, construtores | 2–3 |
| Classe abstrata | `Veiculo` | 4 |
| Interfaces | `IImprimivel`, `IEletrico` | 4 |
| Polimorfismo | Lista de `Veiculo` calculando aluguel e imprimindo relatório sem saber o tipo | 3–4 |

## 5. Arquivos com risco de conflito

| Arquivo | Itens que mexem nele | Como evitar |
|---------|---------------------|-------------|
| `Veiculo.cs` | PB10, PB11, PB12, PB14 | Ordem de merge: PB10 → PB11 → PB12 → PB14; cada um faz `git pull` da `validacao` antes de começar |
| `Program.cs` | Demonstrações das sprints 2–3 e PB16 | Cada sprint acrescenta uma seção nova no fim, sem reescrever as anteriores, até a PB16 |
| `product-backlog.md`, `pendencias.md` | Todos | Atualizar só a própria linha; PRs pequenos |
| `VeiculoTests.cs` | PB14 | Fazer a troca para `VeiculoDeTeste` num PR exclusivo |

## 6. Proposta de cronograma comprimido

Ajustar depois de confirmar o prazo com o professor.

| Ciclo | Itens | Condição para avançar |
|-------|-------|----------------------|
| Sprint 2 (curta) | PB06, PB07, PB08, diagrama | CI verde; nomes do `ConfiguradorSistema` fechados |
| Sprint 3 | PB10 primeiro; depois PB11 e PB12 em paralelo; início da PB13 | Hierarquia estável antes da PB14 |
| Sprint 4 | PB14 (com o `VeiculoDeTeste`), PB15, PB13, PB16 | Menu com modo `--demo` para o CI |
| Fechamento | PB17, relatório, apresentação, PR `validacao` → `main` | Ensaio do pitch com o sistema rodando |

## 7. Checklist de qualidade para todo PR

- [ ] `dotnet build` sem avisos e `dotnet test` sem falhas, localmente e no CI
- [ ] Toda regra nova tem pelo menos um teste (caso válido e caso inválido)
- [ ] Nenhum campo público; coleções expostas como somente leitura
- [ ] `decimal` para valores em dinheiro
- [ ] Mensagens de exceção em português, com o `nameof` da propriedade
- [ ] Diagrama e `pendencias.md` atualizados quando a estrutura muda
- [ ] Revisor diferente do autor; commit no padrão Conventional Commits, sem acento
