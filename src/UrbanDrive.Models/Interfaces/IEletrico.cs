namespace UrbanDrive.Models.Interfaces;

/// <summary>
/// Contrato de qualquer veículo movido a bateria (RF09).
/// Classes sem relação de herança entre si, como CarroEletrico e Patinete,
/// compartilham este comportamento pela interface.
/// </summary>
public interface IEletrico
{
    /// <summary>Nível máximo da bateria, em percentual.</summary>
    const int NivelMaximo = 100;

    /// <summary>Carga atual da bateria, de 0 a 100 (%).</summary>
    int NivelBateria { get; }

    /// <summary>Recarrega a bateria até o nível máximo.</summary>
    void Recarregar();
}
