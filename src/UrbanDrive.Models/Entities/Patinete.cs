using UrbanDrive.Models.Interfaces;

namespace UrbanDrive.Models.Entities;

/// <summary>
/// Patinete elétrico compartilhado. Sprint 3: especialização de <see cref="Veiculo"/>.
/// É <c>sealed</c>: nenhuma outra classe pode herdar de Patinete.
/// Sprint 4: implementa <see cref="IEletrico"/> sem ter relação de herança com CarroEletrico.
/// Como patinetes não têm placa, a propriedade <see cref="Veiculo.Placa"/> guarda o
/// código de identificação do patinete (ex.: "PAT-001").
/// </summary>
public sealed class Patinete : Veiculo, IEletrico
{
    private int _autonomiaKm;

    /// <summary>Autonomia com a bateria cheia, em quilômetros. Deve ser maior que zero.</summary>
    public int AutonomiaKm
    {
        get => _autonomiaKm;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(AutonomiaKm), value, "A autonomia deve ser maior que zero.");
            _autonomiaKm = value;
        }
    }

    private int _nivelBateria;

    /// <inheritdoc />
    public int NivelBateria
    {
        get => _nivelBateria;
        private set
        {
            if (value < 0 || value > IEletrico.NivelMaximo)
                throw new ArgumentOutOfRangeException(nameof(NivelBateria), value,
                    $"O nível da bateria deve estar entre 0 e {IEletrico.NivelMaximo}.");
            _nivelBateria = value;
        }
    }

    /// <summary>Cria o patinete com o nível de bateria informado (0 a 100).</summary>
    public Patinete(int id, string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm, int nivelBateria)
        : base(id, codigo, modelo, valorBaseDiaria)
    {
        AutonomiaKm = autonomiaKm;
        NivelBateria = nivelBateria;
    }

    /// <summary>Cria o patinete com a bateria cheia. Id, código, modelo e diária são validados pela classe base.</summary>
    public Patinete(int id, string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm)
        : this(id, codigo, modelo, valorBaseDiaria, autonomiaKm, IEletrico.NivelMaximo)
    {
    }

    /// <inheritdoc />
    public void Recarregar() => NivelBateria = IEletrico.NivelMaximo;

    /// <summary>
    /// Sobrescrita (PB11): patinete é micromobilidade e fica isento da taxa de serviço,
    /// então o valor é só <c>ValorBaseDiaria × dias</c>.
    /// </summary>
    public override decimal CalcularAluguel(int dias)
    {
        ValidarDias(dias);
        return Arredondar(ValorBaseDiaria * dias);
    }

    public override string ToString() =>
        $"{base.ToString()} | Patinete, autonomia de {AutonomiaKm} km, bateria em {NivelBateria}%";
}
