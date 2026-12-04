namespace UrbanDrive.Models.Configuracao;

/// <summary>
/// Componente com informações COMPARTILHADAS por todo o sistema.
/// Sprint 2: membros estáticos (pertencem à classe, não a um objeto).
/// - TaxaServico: taxa que será usada nos cálculos de locação (Sprint 3).
/// - TotalVeiculosCriados: contador de veículos criados.
/// </summary>
public static class ConfiguradorSistema
{
    /// <summary>Taxa de serviço inicial: 10%.</summary>
    public const decimal TaxaServicoPadrao = 0.10m;

    private static decimal _taxaServico = TaxaServicoPadrao;
    private static int _totalVeiculosCriados;

    /// <summary>Taxa de serviço entre 0 e 1 (0% a 100%).</summary>
    public static decimal TaxaServico
    {
        get => _taxaServico;
        set
        {
            if (value < 0m || value > 1m)
                throw new ArgumentOutOfRangeException(nameof(TaxaServico), value, "A taxa de serviço deve estar entre 0 e 1 (0% a 100%).");
            _taxaServico = value;
        }
    }

    /// <summary>Quantidade de veículos criados desde o início (ou desde o último Reiniciar).</summary>
    public static int TotalVeiculosCriados => _totalVeiculosCriados;

    /// <summary>Chamado pelo construtor de Veiculo para contar cada veículo criado.</summary>
    public static void RegistrarVeiculo()
    {
        _totalVeiculosCriados++;
    }

    /// <summary>Volta a taxa ao valor padrão e zera o contador (usado nos testes e na demonstração).</summary>
    public static void Reiniciar()
    {
        _taxaServico = TaxaServicoPadrao;
        _totalVeiculosCriados = 0;
    }
}
