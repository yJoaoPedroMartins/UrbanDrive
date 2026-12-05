using UrbanDrive.Models.Interfaces;

namespace UrbanDrive.Models.Entities;

/// <summary>
/// Carro elétrico. Sprint 4: herda de <see cref="Carro"/> e implementa <see cref="IEletrico"/>,
/// mostrando herança e interface na mesma classe. É <c>sealed</c> por ser folha da hierarquia.
/// </summary>
public sealed class CarroEletrico : Carro, IEletrico
{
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

    /// <summary>Cria o carro elétrico com o nível de bateria informado (0 a 100).</summary>
    public CarroEletrico(int id, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas, int nivelBateria)
        : base(id, placa, modelo, valorBaseDiaria, quantidadePortas)
    {
        NivelBateria = nivelBateria;
    }

    /// <summary>Cria o carro elétrico com a bateria cheia.</summary>
    public CarroEletrico(int id, string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas)
        : this(id, placa, modelo, valorBaseDiaria, quantidadePortas, IEletrico.NivelMaximo)
    {
    }

    /// <inheritdoc />
    public void Recarregar() => NivelBateria = IEletrico.NivelMaximo;

    public override string ToString() => $"{base.ToString()} | Elétrico, bateria em {NivelBateria}%";
}
