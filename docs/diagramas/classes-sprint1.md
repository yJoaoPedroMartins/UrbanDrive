# Diagrama de classes — Sprint 1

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
```

## Legenda

- `-` membro privado; `+` membro público.
- `$` indica membro estático. `ValorDiariaPadrao` é uma **constante** (`const decimal`, valor 100) pública, usada pelo construtor reduzido.
- `Id`, `Placa`, `Modelo` e `ValorBaseDiaria` são **propriedades** públicas que guardam o valor nos campos privados correspondentes.

## Regras de validação

| Propriedade | Regra | Exceção lançada |
|-------------|-------|-----------------|
| `Id` | maior que zero | `ArgumentOutOfRangeException` |
| `Placa` | não nula, não vazia e não só espaços (guardada sem espaços nas pontas e em maiúsculas) | `ArgumentException` |
| `Modelo` | não nulo, não vazio e não só espaços (guardado sem espaços nas pontas) | `ArgumentException` |
| `ValorBaseDiaria` | maior que zero | `ArgumentOutOfRangeException` |

Quando uma atribuição é inválida, o valor anterior da propriedade permanece.
