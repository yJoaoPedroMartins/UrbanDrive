namespace UrbanDrive.Models.Entities;

/// <summary>
/// Carro de passeio. Sprint 3: especialização de <see cref="Veiculo"/> por herança.
/// Não é <c>sealed</c> porque <c>CarroEletrico</c> (Sprint 4) herda dela.
/// </summary>
public class Carro : Veiculo
{
    /// <summary>Menor quantidade de portas aceita.</summary>
    public const int MinimoPortas = 2;

    /// <summary>Maior quantidade de portas aceita.</summary>
    public const int MaximoPortas = 5;

    /// <summary>Quantidade de portas usada pelo construtor reduzido.</summary>
    public const int PortasPadrao = 4;

    private int _quantidadePortas;

    /// <summary>Quantidade de portas, entre 2 e 5.</summary>
    public int QuantidadePortas
    {
        get => _quantidadePortas;
        set
        {
            if (value < MinimoPortas || value > MaximoPortas)
                throw new ArgumentOutOfRangeException(nameof(QuantidadePortas), value,
                    $"A quantidade de portas deve estar entre {MinimoPortas} e {MaximoPortas}.");
            _quantidadePortas = value;
        }
    }

    /// <summary>Construtor completo. Id, placa, modelo e diária são validados pela classe base.</summary>
    public Carro(int id, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas)
        : base(id, placa, modelo, valorBaseDiaria)
    {
        QuantidadePortas = quantidadePortas;
    }

    /// <summary>Construtor reduzido: diária padrão da classe base e 4 portas.</summary>
    public Carro(int id, string placa, string modelo)
        : this(id, placa, modelo, ValorDiariaPadrao, PortasPadrao)
    {
    }

    /// <summary>A partir desta quantidade de diárias o carro recebe o desconto de longo prazo.</summary>
    public const int DiasParaDescontoLongoPrazo = 7;

    /// <summary>Desconto aplicado em aluguéis de longo prazo (10%).</summary>
    public const decimal DescontoLongoPrazo = 0.10m;

    /// <summary>
    /// Sobrescrita (PB11): usa o cálculo da classe base (diária × dias com a taxa de serviço)
    /// e aplica 10% de desconto a partir de 7 diárias.
    /// </summary>
    public override decimal CalcularAluguel(int dias)
    {
        decimal valor = base.CalcularAluguel(dias);
        return dias >= DiasParaDescontoLongoPrazo
            ? Arredondar(valor * (1 - DescontoLongoPrazo))
            : valor;
    }

    public override string ToString() => $"{base.ToString()} | Carro de {QuantidadePortas} portas";
}
