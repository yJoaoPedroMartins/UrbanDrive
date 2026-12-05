using UrbanDrive.Models.Configuracao;
using UrbanDrive.Models.Entities;
using Xunit;

namespace UrbanDrive.Tests;

// O ValorTotal usa CalcularAluguel, que lê a TaxaServico do ConfiguradorSistema (estático).
// Por isso cada teste começa e termina com Reiniciar() (taxa padrão = 10%).
public class LocacaoValorTotalTests : IDisposable
{
    private static readonly DateOnly Inicio = new(2026, 12, 10);

    public LocacaoValorTotalTests()
    {
        ConfiguradorSistema.Reiniciar();
    }

    public void Dispose()
    {
        ConfiguradorSistema.Reiniciar();
    }

    private static Motorista CriarMotorista() =>
        new(1, "Ana Souza", "12345678901", CategoriaCNH.B, new DateOnly(2030, 6, 30));

    private static Locacao CriarLocacao(Veiculo veiculo, int dias) =>
        new(1, CriarMotorista(), veiculo, Inicio, dias);

    [Fact]
    public void ValorTotal_VeiculoComum_UsaRegraBase()
    {
        var locacao = CriarLocacao(new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi", 100m), 3);

        // 100 × 3 × 1,10
        Assert.Equal(330.00m, locacao.ValorTotal);
    }

    [Fact]
    public void ValorTotal_Carro_LongoPrazo_TemDesconto()
    {
        var locacao = CriarLocacao(new Carro(2, "QWE4R56", "Onix", 120m, 4), 7);

        // 120 × 7 × 1,10 = 924 → −10% = 831,60
        Assert.Equal(831.60m, locacao.ValorTotal);
    }

    [Fact]
    public void ValorTotal_Patinete_SemTaxaDeServico()
    {
        var locacao = CriarLocacao(new Patinete(3, "PAT-001", "Xiaomi M365", 30m, 25), 3);

        Assert.Equal(90.00m, locacao.ValorTotal);
    }

    [Fact]
    public void ValorTotal_IgualAoCalcularAluguelDoVeiculo()
    {
        Veiculo veiculo = new Carro(2, "QWE4R56", "Onix", 120m, 4);
        var locacao = CriarLocacao(veiculo, 5);

        Assert.Equal(veiculo.CalcularAluguel(5), locacao.ValorTotal);
    }

    [Fact]
    public void ValorTotal_AcompanhaATaxaDeServicoAtual()
    {
        var locacao = CriarLocacao(new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi", 100m), 3);

        ConfiguradorSistema.TaxaServico = 0.20m;

        // 100 × 3 × 1,20
        Assert.Equal(360.00m, locacao.ValorTotal);
    }

    [Fact]
    public void ToString_MostraOValorTotal()
    {
        var texto = CriarLocacao(new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi", 100m), 3).ToString();

        Assert.Contains("Total:", texto);
    }
}
