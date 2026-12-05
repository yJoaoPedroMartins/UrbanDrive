using UrbanDrive.Models.Configuracao;
using UrbanDrive.Models.Entities;
using Xunit;

namespace UrbanDrive.Tests;

// CalcularAluguel lê a TaxaServico do ConfiguradorSistema (estático e compartilhado).
// Por isso cada teste começa e termina com Reiniciar() (taxa padrão = 10%).
public class CalcularAluguelTests : IDisposable
{
    public CalcularAluguelTests()
    {
        ConfiguradorSistema.Reiniciar();
    }

    public void Dispose()
    {
        ConfiguradorSistema.Reiniciar();
    }

    private static Veiculo CriarVeiculo(decimal diaria = 100m) => new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi", diaria);
    private static Carro CriarCarro(decimal diaria = 120m) => new(2, "QWE4R56", "Chevrolet Onix", diaria, 4);
    private static Patinete CriarPatinete(decimal diaria = 30m) => new(3, "PAT-001", "Xiaomi M365", diaria, 25);

    // ---- Veiculo (regra base) ----

    [Fact]
    public void Veiculo_AplicaTaxaDeServicoPadrao()
    {
        // 100 × 3 × 1,10
        Assert.Equal(330.00m, CriarVeiculo().CalcularAluguel(3));
    }

    [Fact]
    public void Veiculo_UsaTaxaDeServicoAtualDoConfigurador()
    {
        ConfiguradorSistema.TaxaServico = 0.20m;

        // 100 × 3 × 1,20
        Assert.Equal(360.00m, CriarVeiculo().CalcularAluguel(3));
    }

    [Fact]
    public void Veiculo_TaxaZero_CobraSoAsDiarias()
    {
        ConfiguradorSistema.TaxaServico = 0m;

        Assert.Equal(300.00m, CriarVeiculo().CalcularAluguel(3));
    }

    [Fact]
    public void Veiculo_ArredondaEmCentavos()
    {
        // 33,33 × 1 × 1,10 = 36,663 → 36,66
        Assert.Equal(36.66m, CriarVeiculo(33.33m).CalcularAluguel(1));
    }

    // ---- Carro (sobrescrita com desconto de longo prazo) ----

    [Fact]
    public void Carro_AbaixoDoLongoPrazo_SemDesconto()
    {
        // 120 × 6 × 1,10
        Assert.Equal(792.00m, CriarCarro().CalcularAluguel(Carro.DiasParaDescontoLongoPrazo - 1));
    }

    [Fact]
    public void Carro_NoLimiteDoLongoPrazo_TemDesconto()
    {
        // 120 × 7 × 1,10 = 924 → −10% = 831,60
        Assert.Equal(831.60m, CriarCarro().CalcularAluguel(Carro.DiasParaDescontoLongoPrazo));
    }

    [Fact]
    public void Carro_AcimaDoLongoPrazo_TemDesconto()
    {
        // 120 × 8 × 1,10 = 1056 → −10% = 950,40
        Assert.Equal(950.40m, CriarCarro().CalcularAluguel(Carro.DiasParaDescontoLongoPrazo + 1));
    }

    [Fact]
    public void Carro_TambemUsaTaxaDoConfigurador()
    {
        ConfiguradorSistema.TaxaServico = 0m;

        Assert.Equal(240.00m, CriarCarro().CalcularAluguel(2));
    }

    // ---- Patinete (sobrescrita sem taxa de serviço) ----

    [Fact]
    public void Patinete_IsentoDaTaxaDeServico()
    {
        Assert.Equal(90.00m, CriarPatinete().CalcularAluguel(3));
    }

    [Fact]
    public void Patinete_NaoMudaComATaxaDoConfigurador()
    {
        ConfiguradorSistema.TaxaServico = 0.50m;

        Assert.Equal(90.00m, CriarPatinete().CalcularAluguel(3));
    }

    // ---- Polimorfismo ----

    [Fact]
    public void ReferenciaDoTipoVeiculo_ChamaASobrescritaDoObjetoReal()
    {
        Veiculo carro = CriarCarro();
        Veiculo patinete = CriarPatinete();

        Assert.Equal(831.60m, carro.CalcularAluguel(7));
        Assert.Equal(210.00m, patinete.CalcularAluguel(7));
    }

    [Fact]
    public void MesmosDadosEDias_ValoresDiferentesPorTipo()
    {
        var veiculos = new List<Veiculo>
        {
            CriarVeiculo(100m),
            CriarCarro(100m),
            CriarPatinete(100m),
        };

        var valores = veiculos.Select(v => v.CalcularAluguel(7)).ToList();

        Assert.Equal(new[] { 770.00m, 693.00m, 700.00m }, valores);
    }

    // ---- Dias inválidos ----

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Veiculo_DiasInvalidos_LancaExcecao(int dias)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => CriarVeiculo().CalcularAluguel(dias));
        Assert.Equal("dias", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Carro_DiasInvalidos_LancaExcecao(int dias)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => CriarCarro().CalcularAluguel(dias));
        Assert.Equal("dias", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Patinete_DiasInvalidos_LancaExcecao(int dias)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => CriarPatinete().CalcularAluguel(dias));
        Assert.Equal("dias", ex.ParamName);
    }
}
