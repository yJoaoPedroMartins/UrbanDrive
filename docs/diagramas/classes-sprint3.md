# Diagrama de classes — Sprint 3

> Diagrama final da Sprint 3 (T10): herança (`Carro` e `Patinete`), sobrescrita do `CalcularAluguel`, sobrecarga da manutenção e a `Locacao` com `ValorTotal`.

```mermaid
classDiagram
    class Veiculo {
        -int _id
        -string _placa
        -string _modelo
        -decimal _valorBaseDiaria
        -List~string~ _historicoManutencoes
        +int Id
        +string Placa
        +string Modelo
        +decimal ValorBaseDiaria
        +IReadOnlyList~string~ HistoricoManutencoes
        +decimal ValorDiariaPadrao$
        +string MotivoManutencaoPadrao$
        +Veiculo(int id, string placa, string modelo, decimal valorBaseDiaria)
        +Veiculo(int id, string placa, string modelo)
        +CalcularAluguel(int dias) decimal
        #ValidarDias(int dias)$ void
        #Arredondar(decimal valor)$ decimal
        +RealizarManutencao(string motivo) void
        +RealizarManutencao() void
        +ToString() string
    }

    class Carro {
        +int MinimoPortas$
        +int MaximoPortas$
        +int PortasPadrao$
        +int DiasParaDescontoLongoPrazo$
        +decimal DescontoLongoPrazo$
        -int _quantidadePortas
        +int QuantidadePortas
        +Carro(int id, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas)
        +Carro(int id, string placa, string modelo)
        +CalcularAluguel(int dias) decimal
        +ToString() string
    }

    class Patinete {
        <<sealed>>
        -int _autonomiaKm
        +int AutonomiaKm
        +Patinete(int id, string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm)
        +CalcularAluguel(int dias) decimal
        +ToString() string
    }

    class Locacao {
        -int _id
        -Motorista _motorista
        -Veiculo _veiculo
        -DateOnly _dataInicio
        -int _dias
        +int Id
        +Motorista Motorista
        +Veiculo Veiculo
        +DateOnly DataInicio
        +int Dias
        +DateOnly DataFim
        +decimal ValorTotal
        +Locacao(int id, Motorista motorista, Veiculo veiculo, DateOnly dataInicio, int dias)
        +EstaAtivaEm(DateOnly data) bool
        +ToString() string
    }

    class Motorista {
        -int _id
        -string _nome
        -CNH _cnh
        +int Id
        +string Nome
        +CNH Cnh
        +Motorista(int id, string nome, string numeroCnh, CategoriaCNH categoriaCnh, DateOnly validadeCnh)
        +PodeDirigir(DateOnly dataReferencia) bool
        +ToString() string
    }

    class CNH {
        +int QuantidadeDigitosNumero$
        -string _numero
        -CategoriaCNH _categoria
        -DateOnly _validade
        +string Numero
        +CategoriaCNH Categoria
        +DateOnly Validade
        ~CNH(string numero, CategoriaCNH categoria, DateOnly validade)
        +EstaVencida(DateOnly dataReferencia) bool
        +EstaVencida() bool
        +ToString() string
    }

    class CategoriaCNH {
        <<enumeration>>
        A
        B
        AB
        C
        D
        E
    }

    class Frota {
        -string _nome
        -List~Veiculo~ _veiculos
        +string Nome
        +IReadOnlyList~Veiculo~ Veiculos
        +int Quantidade
        +Frota(string nome)
        +Adicionar(Veiculo veiculo) void
        +Remover(int id) bool
        +BuscarPorPlaca(string placa) Veiculo
        +ValorTotalDiarias() decimal
        +ToString() string
    }

    class ConfiguradorSistema {
        <<static>>
        +decimal TaxaServicoPadrao$
        -decimal _taxaServico$
        -int _totalVeiculosCriados$
        +decimal TaxaServico$
        +int TotalVeiculosCriados$
        +RegistrarVeiculo()$ void
        +Reiniciar()$ void
    }

    Veiculo <|-- Carro : herança
    Veiculo <|-- Patinete : herança
    Locacao "0..*" --> "1" Motorista : motorista
    Locacao "0..*" --> "1" Veiculo : veículo, usado no ValorTotal
    Frota "1" o-- "0..*" Veiculo : agrega
    Motorista "1" *-- "1" CNH : composição
    CNH --> CategoriaCNH : usa
    Veiculo ..> ConfiguradorSistema : registra a criação
```

## Legenda

- `-` membro privado; `+` membro público; `~` membro `internal`; `$` membro estático.
- **Herança (△)** `Veiculo` ◁— `Carro` e `Patinete`: as duas subclasses reaproveitam o construtor da base (`: base(...)`) e herdam também as manutenções.
- **`sealed`** `Patinete`: nenhuma outra classe pode herdar dela. `Carro` **não** é `sealed`, porque o `CarroEletrico` (Sprint 4) vai herdar dela.
- **Sobrescrita (`virtual`/`override`)** `Veiculo.CalcularAluguel(int dias)`: a base calcula `ValorBaseDiaria × dias × (1 + TaxaServico)`, arredondado em centavos. O `Carro` sobrescreve e aplica 10% de desconto a partir de 7 diárias. O `Patinete` sobrescreve e fica isento da taxa de serviço. `#` indica membro `protected` (`ValidarDias` e `Arredondar`, usados pelas subclasses).
- **Polimorfismo** `Locacao.ValorTotal`: chama `CalcularAluguel` do veículo da locação, e cada tipo de veículo usa a sua própria regra.
- **Sobrecarga** `Veiculo.RealizarManutencao`: duas assinaturas com o mesmo nome. A versão sem parâmetro chama a outra com o motivo `"Revisão geral"`.
- **Associação (→)** `Locacao` → `Motorista` e `Locacao` → `Veiculo`: a locação liga os dois, mas não os cria nem os possui; ambos existem antes e depois dela.
- **Composição (◆)** `Motorista` ◆— `CNH` e **agregação (◇)** `Frota` ◇— `Veiculo`: continuam como na Sprint 2.
- **Dependência (tracejada)** `Veiculo` ⇢ `ConfiguradorSistema`: o construtor completo de `Veiculo` chama `RegistrarVeiculo()`.
- O `Patinete` não tem placa; a propriedade `Placa` guarda o código de identificação (por exemplo, `PAT-001`).

## Regras de validação (novas na Sprint 3)

| Classe | Campo | Regra | Exceção lançada |
|--------|-------|-------|-----------------|
| `Carro` | `QuantidadePortas` | entre 2 e 5 | `ArgumentOutOfRangeException` |
| `Patinete` | `AutonomiaKm` | maior que zero | `ArgumentOutOfRangeException` |
| `Veiculo`, `Carro` e `Patinete` | `CalcularAluguel(dias)` | maior que zero | `ArgumentOutOfRangeException` |
| `Veiculo` | `RealizarManutencao(motivo)` | não nulo, não vazio e não só espaços | `ArgumentException` |
| `Locacao` | `id` | maior que zero | `ArgumentOutOfRangeException` |
| `Locacao` | `motorista` e `veiculo` | não nulos | `ArgumentNullException` |
| `Locacao` | `dias` | maior que zero | `ArgumentOutOfRangeException` |
| `Locacao` | `motorista` | CNH não vencida na data de início | `ArgumentException` |

## Origem do conteúdo

- `Veiculo`, `Frota`, `Motorista`, `CNH`, `CategoriaCNH` e `ConfiguradorSistema`: Sprints 1 e 2 (já na `main`).
- `Carro` e `Patinete`: PR #24 (Gabriel).
- `Locacao`: PR #25 (Gabriel); `ValorTotal`: PR #30.
- `CalcularAluguel` (`Veiculo`, `Carro` e `Patinete`): PR #29.
- `RealizarManutencao` e `HistoricoManutencoes`: PR #28 (Victor).
