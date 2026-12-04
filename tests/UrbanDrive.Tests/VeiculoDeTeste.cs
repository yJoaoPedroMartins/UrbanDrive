using UrbanDrive.Models.Entities;

namespace UrbanDrive.Tests;

/// <summary>
/// Subclasse mínima de <see cref="Veiculo"/> só para os testes.
/// Como Veiculo é abstrata (Sprint 4), não dá para fazer <c>new Veiculo(...)</c>;
/// esta classe não acrescenta nenhuma regra, então os testes continuam testando a classe base.
/// </summary>
internal sealed class VeiculoDeTeste : Veiculo
{
    public VeiculoDeTeste(int id, string placa, string modelo, decimal valorBaseDiaria)
        : base(id, placa, modelo, valorBaseDiaria)
    {
    }

    public VeiculoDeTeste(int id, string placa, string modelo)
        : base(id, placa, modelo)
    {
    }
}
