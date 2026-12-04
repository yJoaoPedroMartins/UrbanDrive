using UrbanDrive.Models.Interfaces;

namespace UrbanDrive.Models.Entities;

/// <summary>
/// Locação de um veículo por um motorista no UrbanDrive.
/// Sprint 3 (PB13, estrutura inicial): liga um <see cref="Motorista"/> a um
/// <see cref="Veiculo"/> por um período. A locação não cria nem possui o
/// motorista nem o veículo (associação): os dois existem antes e depois dela.
/// O <see cref="ValorTotal"/> usa o polimorfismo de <c>Veiculo.CalcularAluguel(dias)</c> (PB11).
/// </summary>
public class Locacao : IImprimivel
{
    private readonly int _id;
    private readonly Motorista _motorista;
    private readonly Veiculo _veiculo;
    private readonly DateOnly _dataInicio;
    private readonly int _dias;

    /// <summary>Identificador único da locação. Maior que zero.</summary>
    public int Id => _id;

    /// <summary>Motorista responsável pela locação.</summary>
    public Motorista Motorista => _motorista;

    /// <summary>Veículo locado.</summary>
    public Veiculo Veiculo => _veiculo;

    /// <summary>Primeiro dia da locação.</summary>
    public DateOnly DataInicio => _dataInicio;

    /// <summary>Quantidade de diárias. Maior que zero.</summary>
    public int Dias => _dias;

    /// <summary>Dia de devolução: data de início mais a quantidade de diárias.</summary>
    public DateOnly DataFim => _dataInicio.AddDays(_dias);

    /// <summary>
    /// Valor total da locação. Delega ao veículo (<c>CalcularAluguel</c> é virtual), então
    /// carro, patinete e veículo comum usam cada um a sua regra, com a taxa de serviço atual.
    /// </summary>
    public decimal ValorTotal => _veiculo.CalcularAluguel(_dias);

    /// <summary>
    /// Cria a locação. Exige motorista e veículo, pelo menos uma diária e
    /// motorista com CNH válida na data de início.
    /// </summary>
    public Locacao(int id, Motorista motorista, Veiculo veiculo, DateOnly dataInicio, int dias)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id), id, "O identificador deve ser maior que zero.");
        ArgumentNullException.ThrowIfNull(motorista);
        ArgumentNullException.ThrowIfNull(veiculo);
        if (dias <= 0)
            throw new ArgumentOutOfRangeException(nameof(dias), dias, "A locação deve ter pelo menos uma diária.");
        if (!motorista.PodeDirigir(dataInicio))
            throw new ArgumentException("A CNH do motorista está vencida na data de início da locação.", nameof(motorista));

        _id = id;
        _motorista = motorista;
        _veiculo = veiculo;
        _dataInicio = dataInicio;
        _dias = dias;
    }

    /// <summary>Indica se a locação está em curso na data informada (de <see cref="DataInicio"/> até o dia anterior a <see cref="DataFim"/>).</summary>
    public bool EstaAtivaEm(DateOnly data) => data >= _dataInicio && data < DataFim;

    /// <summary>Relatório da locação (Sprint 4 - PB14): motorista, veículo, período e valor total.</summary>
    public string GerarRelatorio() => string.Join(Environment.NewLine,
        $"=== Relatório da locação #{Id} ===",
        $"Motorista: {Motorista.Nome}",
        $"Veículo: {Veiculo.Modelo} ({Veiculo.Placa})",
        $"Início: {DataInicio:dd'/'MM'/'yyyy}",
        $"Fim: {DataFim:dd'/'MM'/'yyyy}",
        $"Diárias: {Dias}",
        $"Valor total: {ValorTotal:C2}");

    public override string ToString() =>
        $"Locação #{Id} | {Motorista.Nome} | {Veiculo.Modelo} ({Veiculo.Placa}) | " +
        $"{DataInicio:dd'/'MM'/'yyyy} a {DataFim:dd'/'MM'/'yyyy} ({Dias} {(Dias == 1 ? "diária" : "diárias")}) | Total: {ValorTotal:C2}";
}
