using UrbanDrive.Models.Configuracao;
using UrbanDrive.Models.Entities;
using Xunit;

namespace UrbanDrive.Tests;

// ConfiguradorSistema usa membros estáticos (compartilhados). Por isso cada teste
// começa e termina com Reiniciar(), e o paralelismo está desativado (AssemblyInfo.cs).
public class ConfiguradorSistemaTests : IDisposable
{
    public ConfiguradorSistemaTests()
    {
        ConfiguradorSistema.Reiniciar();
    }

    public void Dispose()
    {
        ConfiguradorSistema.Reiniciar();
    }

    [Fact]
    public void TaxaServico_Inicial_EhADaPadrao()
    {
        Assert.Equal(0.10m, ConfiguradorSistema.TaxaServicoPadrao);
        Assert.Equal(ConfiguradorSistema.TaxaServicoPadrao, ConfiguradorSistema.TaxaServico);
    }

    [Fact]
    public void TaxaServico_ValorValido_Atualiza()
    {
        ConfiguradorSistema.TaxaServico = 0.25m;

        Assert.Equal(0.25m, ConfiguradorSistema.TaxaServico);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void TaxaServico_LimitesValidos_SaoAceitos(int taxa)
    {
        ConfiguradorSistema.TaxaServico = taxa;

        Assert.Equal((decimal)taxa, ConfiguradorSistema.TaxaServico);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void TaxaServico_ForaDoIntervalo_LancaExcecaoEMantemValorAnterior(int taxa)
    {
        ConfiguradorSistema.TaxaServico = 0.20m;

        Assert.Throws<ArgumentOutOfRangeException>(() => ConfiguradorSistema.TaxaServico = taxa);
        Assert.Equal(0.20m, ConfiguradorSistema.TaxaServico);
    }

    [Fact]
    public void TotalVeiculosCriados_Inicial_EhZero()
    {
        Assert.Equal(0, ConfiguradorSistema.TotalVeiculosCriados);
    }

    [Fact]
    public void TotalVeiculosCriados_AumentaACadaVeiculoCriado()
    {
        _ = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi", 120m);
        _ = new VeiculoDeTeste(2, "XYZ9K87", "Gol", 90m);

        Assert.Equal(2, ConfiguradorSistema.TotalVeiculosCriados);
    }

    [Fact]
    public void TotalVeiculosCriados_ConstrutorReduzido_ContaUmaVez()
    {
        _ = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        Assert.Equal(1, ConfiguradorSistema.TotalVeiculosCriados);
    }

    [Fact]
    public void TotalVeiculosCriados_CriacaoInvalida_NaoEhContada()
    {
        Assert.Throws<ArgumentException>(() => new VeiculoDeTeste(1, "", "Gol", 90m));

        Assert.Equal(0, ConfiguradorSistema.TotalVeiculosCriados);
    }

    [Fact]
    public void Reiniciar_VoltaTaxaAoPadraoEZeraContador()
    {
        ConfiguradorSistema.TaxaServico = 0.50m;
        _ = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi", 120m);

        ConfiguradorSistema.Reiniciar();

        Assert.Equal(ConfiguradorSistema.TaxaServicoPadrao, ConfiguradorSistema.TaxaServico);
        Assert.Equal(0, ConfiguradorSistema.TotalVeiculosCriados);
    }
}
