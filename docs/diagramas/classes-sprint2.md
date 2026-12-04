# Diagrama de classes — Sprint 2

```mermaid
classDiagram
    class Veiculo {
        -int _id
        -string _placa
        -string _modelo
        -decimal _valorBaseDiaria
        +int Id
        +string Placa
        +string Modelo
        +decimal ValorBaseDiaria
        +decimal ValorDiariaPadrao$
        +Veiculo(int id, string placa, string modelo, decimal valorBaseDiaria)
        +Veiculo(int id, string placa, string modelo)
        +ToString() string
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

    Frota "1" o-- "0..*" Veiculo : agrega
    Motorista "1" *-- "1" CNH : composição
    CNH --> CategoriaCNH : usa
    Veiculo ..> ConfiguradorSistema : registra a criação
```

## Legenda

- `-` membro privado; `+` membro público; `~` membro `internal`; `$` membro estático.
- **Composição (◆)** `Motorista` ◆— `CNH`: a CNH é criada pelo próprio `Motorista`, e o construtor dela é `internal`. Ela não existe sem o motorista nem é compartilhada entre motoristas.
- **Agregação (◇)** `Frota` ◇— `Veiculo`: o veículo é criado fora da frota, pode sair dela, entrar em outra e continua existindo.
- **Dependência (tracejada)** `Veiculo` ⇢ `ConfiguradorSistema`: o construtor completo de `Veiculo` chama `RegistrarVeiculo()` para atualizar o contador estático.
- `ConfiguradorSistema` é uma classe estática (PB08): não é instanciada e guarda a taxa de serviço e o contador de veículos compartilhados por todo o sistema. `TaxaServicoPadrao` é uma constante (0,10).

## Regras de validação (novas)

| Classe | Campo | Regra | Exceção lançada |
|--------|-------|-------|-----------------|
| `CNH` | `Numero` | exatamente 11 dígitos (espaços nas pontas são removidos) | `ArgumentException` |
| `CNH` | `Categoria` | valor definido em `CategoriaCNH` | `ArgumentOutOfRangeException` |
| `Motorista` | `Id` | maior que zero | `ArgumentOutOfRangeException` |
| `Motorista` | `Nome` | não nulo, não vazio e não só espaços | `ArgumentException` |
| `Frota` | `Nome` | não nulo, não vazio e não só espaços | `ArgumentException` |
| `Frota` | `Adicionar` | veículo não nulo | `ArgumentNullException` |
| `Frota` | `Adicionar` | id e placa ainda não presentes na frota | `InvalidOperationException` |
| `ConfiguradorSistema` | `TaxaServico` | entre 0 e 1 | `ArgumentOutOfRangeException` |

## Origem do conteúdo

- `Veiculo`: Sprint 1 (já na `validacao`).
- `Frota`: PR #16.
- `ConfiguradorSistema`: PR #18 (João).
- `CNH`, `CategoriaCNH` e `Motorista`: PR #11 (Gabriel). Se o código mudar antes do merge, este diagrama deve ser ajustado.
