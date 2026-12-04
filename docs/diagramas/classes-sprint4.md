# Diagrama de classes — Sprint 4 (final)

> Diagrama final do UrbanDrive (T11): `Veiculo` abstrata, as interfaces `IImprimivel` e `IEletrico`, o `CarroEletrico`, o `CadastroService`, o `Menu` de console e todas as classes das sprints anteriores.

```mermaid
classDiagram
    class Veiculo {
        <<abstract>>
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
        +GerarRelatorio() string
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
        -int _nivelBateria
        +int AutonomiaKm
        +int NivelBateria
        +Patinete(int id, string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm, int nivelBateria)
        +Patinete(int id, string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm)
        +CalcularAluguel(int dias) decimal
        +Recarregar() void
        +ToString() string
    }

    class CarroEletrico {
        <<sealed>>
        -int _nivelBateria
        +int NivelBateria
        +CarroEletrico(int id, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas, int nivelBateria)
        +CarroEletrico(int id, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas)
        +Recarregar() void
        +ToString() string
    }

    class IImprimivel {
        <<interface>>
        +GerarRelatorio() string
    }

    class IEletrico {
        <<interface>>
        +int NivelMaximo$
        +int NivelBateria
        +Recarregar() void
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
        +GerarRelatorio() string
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
        +GerarRelatorio() string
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

    class CadastroService {
        -Frota _frota
        +Frota Frota
        +int Quantidade
        +int ProximoId
        +CadastroService()
        +CadastroService(Frota frota)
        +CadastrarCarro(string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas) Carro
        +CadastrarPatinete(string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm) Patinete
        +Listar() IReadOnlyList~Veiculo~
        +BuscarPorPlaca(string placa) Veiculo
    }

    class Menu {
        <<internal sealed>>
        -CadastroService _cadastro
        +Menu(CadastroService cadastro)
        +Executar() void
        -MostrarOpcoes()$ void
        -ExecutarOpcao(string opcao) void
        -CadastrarCarro() void
        -CadastrarPatinete() void
        -ListarVeiculos() void
        -BuscarPorPlaca() void
    }

    Veiculo <|-- Carro : herança
    Veiculo <|-- Patinete : herança
    Carro <|-- CarroEletrico : herança
    IImprimivel <|.. Veiculo : realiza
    IImprimivel <|.. Frota : realiza
    IImprimivel <|.. Locacao : realiza
    IEletrico <|.. CarroEletrico : realiza
    IEletrico <|.. Patinete : realiza
    Locacao "0..*" --> "1" Motorista : motorista
    Locacao "0..*" --> "1" Veiculo : veículo, usado no ValorTotal
    Frota "1" o-- "0..*" Veiculo : agrega
    Motorista "1" *-- "1" CNH : composição
    CNH --> CategoriaCNH : usa
    Veiculo ..> ConfiguradorSistema : registra a criação
    CadastroService "1" --> "1" Frota : cadastra na frota
    CadastroService ..> Carro : cria
    CadastroService ..> Patinete : cria
    Menu "1" --> "1" CadastroService : usa
```

## Legenda

- `-` membro privado; `+` membro público; `~` membro `internal`; `$` membro estático.
- **Classe abstrata** `Veiculo` (`<<abstract>>`): não pode ser instanciada; só se criam objetos de `Carro`, `CarroEletrico` e `Patinete`. Nos testes, a subclasse mínima `VeiculoDeTeste` (apenas na assembly de testes, por isso fora do diagrama) permite testar as regras da base.
- **Herança (△)** `Veiculo` ◁— `Carro` e `Patinete`, e `Carro` ◁— `CarroEletrico`: as subclasses reaproveitam o construtor da base (`: base(...)`) e herdam também as manutenções.
- **`sealed`** `Patinete`: nenhuma outra classe pode herdar dela. `CarroEletrico` também é `sealed` (folha da hierarquia). `Carro` **não** é `sealed`, porque o `CarroEletrico` herda dela.
- **Interface e realização (△ tracejado)** `IImprimivel` é realizada por `Veiculo` (e, por herança, `Carro`, `CarroEletrico` e `Patinete`), por `Frota` e por `Locacao`: qualquer um deles gera o próprio relatório em texto por `GerarRelatorio()`. `IEletrico` é realizada por `CarroEletrico` (que também herda de `Carro`) e por `Patinete`, duas classes sem herança comum: ambas têm `NivelBateria` e `Recarregar()`.
- **Sobrescrita (`virtual`/`override`)** `Veiculo.CalcularAluguel(int dias)`: a base calcula `ValorBaseDiaria × dias × (1 + TaxaServico)`, arredondado em centavos. O `Carro` sobrescreve e aplica 10% de desconto a partir de 7 diárias. O `Patinete` sobrescreve e fica isento da taxa de serviço. `#` indica membro `protected` (`ValidarDias` e `Arredondar`, usados pelas subclasses).
- **Polimorfismo** `Locacao.ValorTotal`: chama `CalcularAluguel` do veículo da locação, e cada tipo de veículo usa a sua própria regra.
- **Sobrecarga** `Veiculo.RealizarManutencao`: duas assinaturas com o mesmo nome. A versão sem parâmetro chama a outra com o motivo `"Revisão geral"`.
- **Associação (→)** `Locacao` → `Motorista` e `Locacao` → `Veiculo`: a locação liga os dois, mas não os cria nem os possui; ambos existem antes e depois dela.
- **Composição (◆)** `Motorista` ◆— `CNH` e **agregação (◇)** `Frota` ◇— `Veiculo`: continuam como na Sprint 2.
- **Dependência (tracejada)** `Veiculo` ⇢ `ConfiguradorSistema`: o construtor completo de `Veiculo` chama `RegistrarVeiculo()`.
- **Serviço (`CadastroService`)** concentra as regras de cadastro: gera o próximo `Id` (maior `Id` da frota mais um), cria o `Carro` ou o `Patinete` (cujas validações continuam nas próprias classes) e só então adiciona à `Frota`. Se a validação falhar, nada entra na frota. O construtor sem parâmetro cria uma `Frota` própria; o outro recebe uma frota já existente.
- **Interface de console (`Menu`)** só lê o que a pessoa digitou e chama o `CadastroService`, sem regras de negócio. O `Program` abre o menu por padrão e executa a classe `Demonstracao` (fora do diagrama, por não ser uma entidade do domínio) quando o programa é iniciado com `--demo`, que é o que o CI faz.
- O `Patinete` não tem placa; a propriedade `Placa` guarda o código de identificação (por exemplo, `PAT-001`).

## Regras de validação (Sprints 3 e 4)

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
| `CarroEletrico` e `Patinete` | `NivelBateria` | entre 0 e 100 | `ArgumentOutOfRangeException` |

## Origem do conteúdo

- `Veiculo`, `Frota`, `Motorista`, `CNH`, `CategoriaCNH` e `ConfiguradorSistema`: Sprints 1 e 2 (já na `main`).
- `Carro` e `Patinete`: PR #24 (Gabriel).
- `Locacao`: PR #25 (Gabriel); `ValorTotal`: PR #30.
- `CalcularAluguel` (`Veiculo`, `Carro` e `Patinete`): PR #29.
- `RealizarManutencao` e `HistoricoManutencoes`: PR #28 (Victor).
- `Veiculo` abstrata (PB14) e `VeiculoDeTeste`: PR #36 (Victor).
- `IImprimivel` e o `GerarRelatorio` de `Veiculo`, `Frota` e `Locacao`: PR #38 (João).
- `IEletrico`, `CarroEletrico` e o `Patinete` elétrico (PB15): PR #26 (Gabriel).
- `CadastroService` e seus testes: PR #40 (João).
- Demonstração atrás de `--demo` e ajuste do CI: PR #41 (João).
- `Menu` de console: PR #42 (João).
