namespace UrbanDrive.Models.Interfaces;

/// <summary>
/// Contrato para tudo que sabe gerar o próprio relatório em texto (Sprint 4 - PB14).
/// Quem recebe um <see cref="IImprimivel"/> imprime o relatório sem saber o tipo real do objeto:
/// pode ser um veículo, uma frota ou uma locação.
/// </summary>
public interface IImprimivel
{
    /// <summary>Gera o relatório do objeto, com uma informação por linha.</summary>
    string GerarRelatorio();
}
