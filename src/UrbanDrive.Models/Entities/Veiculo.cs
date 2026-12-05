using UrbanDrive.Models.Configuracao;
using UrbanDrive.Models.Interfaces;

namespace UrbanDrive.Models.Entities;

/// <summary>
/// Representa um veículo gerenciado pelo UrbanDrive.
/// Sprint 1: encapsulamento e validações.
/// Sprint 4: a classe virou abstrata, então não dá mais para fazer <c>new Veiculo(...)</c>;
/// só se criam objetos das classes filhas (<see cref="Carro"/>, <see cref="Patinete"/>...).
/// </summary>
public abstract class Veiculo : IImprimivel
{
    // Atributos privados (encapsulamento)
    private int _id;
    private string _placa = string.Empty;
    private string _modelo = string.Empty;
    private decimal _valorBaseDiaria;

    /// <summary>Identificador único do veículo. Deve ser maior que zero.</summary>
    public int Id
    {
        get => _id;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Id), value, "O identificador deve ser maior que zero.");
            _id = value;
        }
    }

    /// <summary>Placa do veículo. Não pode ser nula, vazia ou só espaços; é armazenada sem espaços nas pontas e em maiúsculas.</summary>
    public string Placa
    {
        get => _placa;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("A placa não pode ser nula ou vazia.", nameof(Placa));
            _placa = value.Trim().ToUpperInvariant();
        }
    }

    /// <summary>Modelo do veículo. Não pode ser nulo, vazio ou só espaços.</summary>
    public string Modelo
    {
        get => _modelo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("O modelo não pode ser nulo ou vazio.", nameof(Modelo));
            _modelo = value.Trim();
        }
    }

    /// <summary>Valor-base da diária, em reais. Deve ser maior que zero.</summary>
    public decimal ValorBaseDiaria
    {
        get => _valorBaseDiaria;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(ValorBaseDiaria), value, "O valor-base da diária deve ser maior que zero.");
            _valorBaseDiaria = value;
        }
    }

    /// <summary>Construtor completo. Todas as atribuições passam pelas validações das propriedades.</summary>
    public Veiculo(int id, string placa, string modelo, decimal valorBaseDiaria)
    {
        Id = id;
        Placa = placa;
        Modelo = modelo;
        ValorBaseDiaria = valorBaseDiaria;

        // Conta o veículo criado (membro estático compartilhado, Sprint 2).
        ConfiguradorSistema.RegistrarVeiculo();
    }

    /// <summary>Construtor reduzido: usa um valor-base de diária padrão.</summary>
    public Veiculo(int id, string placa, string modelo)
        : this(id, placa, modelo, ValorDiariaPadrao)
    {
    }

    /// <summary>Valor-base de diária usado quando nenhum valor é informado.</summary>
    public const decimal ValorDiariaPadrao = 100m;

    public override string ToString() =>
        $"Veículo #{Id} | Placa: {Placa} | Modelo: {Modelo} | Diária-base: {ValorBaseDiaria:C2}";

    // ---- Relatório (Sprint 4 - PB14): implementa IImprimivel ----

    /// <summary>
    /// Gera o relatório do veículo, uma informação por linha.
    /// A linha "Tipo" mostra a classe real do objeto (Carro, Patinete...).
    /// </summary>
    public virtual string GerarRelatorio() => string.Join(Environment.NewLine,
        $"=== Relatório do veículo #{Id} ===",
        $"Tipo: {GetType().Name}",
        $"Placa: {Placa}",
        $"Modelo: {Modelo}",
        $"Diária-base: {ValorBaseDiaria:C2}",
        $"Manutenções realizadas: {HistoricoManutencoes.Count}");

    // ---- Aluguel (Sprint 3 - PB11): CalcularAluguel com sobrescrita ----

    /// <summary>
    /// Calcula o valor do aluguel por <paramref name="dias"/> diárias:
    /// <c>ValorBaseDiaria × dias × (1 + TaxaServico)</c>, arredondado em centavos.
    /// É <c>virtual</c>: <see cref="Carro"/> e <see cref="Patinete"/> sobrescrevem com regras próprias.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Quando <paramref name="dias"/> é menor ou igual a zero.</exception>
    public virtual decimal CalcularAluguel(int dias)
    {
        ValidarDias(dias);
        return Arredondar(ValorBaseDiaria * dias * (1 + ConfiguradorSistema.TaxaServico));
    }

    /// <summary>Garante que a quantidade de diárias é maior que zero.</summary>
    protected static void ValidarDias(int dias)
    {
        if (dias <= 0)
            throw new ArgumentOutOfRangeException(nameof(dias), dias, "A quantidade de dias deve ser maior que zero.");
    }

    /// <summary>Arredonda um valor em reais para duas casas (centavos).</summary>
    protected static decimal Arredondar(decimal valor) =>
        Math.Round(valor, 2, MidpointRounding.AwayFromZero);

    // ---- Manutenção (Sprint 3 - PB12): sobrecarga de RealizarManutencao ----

    /// <summary>Motivo usado quando a manutenção é feita sem informar descrição.</summary>
    public const string MotivoManutencaoPadrao = "Revisão geral";

    private readonly List<string> _historicoManutencoes = new();

    /// <summary>Histórico das manutenções feitas no veículo (somente leitura).</summary>
    public IReadOnlyList<string> HistoricoManutencoes => _historicoManutencoes.AsReadOnly();

    /// <summary>Registra uma manutenção com a descrição informada. A descrição não pode ser nula, vazia ou só espaços.</summary>
    public void RealizarManutencao(string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException("O motivo da manutenção não pode ser nulo ou vazio.", nameof(motivo));

        _historicoManutencoes.Add(motivo.Trim());
    }

    /// <summary>Registra uma manutenção genérica (reaproveita a versão com motivo).</summary>
    public void RealizarManutencao() => RealizarManutencao(MotivoManutencaoPadrao);
}
