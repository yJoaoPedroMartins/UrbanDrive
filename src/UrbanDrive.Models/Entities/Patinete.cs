namespace UrbanDrive.Models.Entities;

/// <summary>
/// Patinete elétrico compartilhado. Sprint 3: especialização de <see cref="Veiculo"/>.
/// É <c>sealed</c>: nenhuma outra classe pode herdar de Patinete.
/// Como patinetes não têm placa, a propriedade <see cref="Veiculo.Placa"/> guarda o
/// código de identificação do patinete (ex.: "PAT-001").
/// </summary>
public sealed class Patinete : Veiculo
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

    /// <summary>Cria o patinete. Id, código, modelo e diária são validados pela classe base.</summary>
    public Patinete(int id, string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm)
        : base(id, codigo, modelo, valorBaseDiaria)
    {
        AutonomiaKm = autonomiaKm;
    }

    /// <summary>
    /// Sobrescrita (PB11): patinete é micromobilidade e fica isento da taxa de serviço,
    /// então o valor é só <c>ValorBaseDiaria × dias</c>.
    /// </summary>
    public override decimal CalcularAluguel(int dias)
    {
        ValidarDias(dias);
        return Arredondar(ValorBaseDiaria * dias);
    }

    public override string ToString() => $"{base.ToString()} | Patinete, autonomia de {AutonomiaKm} km";
}
