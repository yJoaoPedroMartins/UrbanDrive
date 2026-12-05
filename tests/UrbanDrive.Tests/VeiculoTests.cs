using UrbanDrive.Models.Entities;
using Xunit;

namespace UrbanDrive.Tests;

public class VeiculoTests
{
    [Fact]
    public void Construtor_DadosValidos_CriaVeiculo()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi", 120m);

        Assert.Equal(1, v.Id);
        Assert.Equal("ABC1D23", v.Placa);
        Assert.Equal("Fiat Mobi", v.Modelo);
        Assert.Equal(120m, v.ValorBaseDiaria);
    }

    [Fact]
    public void Construtor_Reduzido_UsaDiariaPadrao()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");
        Assert.Equal(Veiculo.ValorDiariaPadrao, v.ValorBaseDiaria);
    }

    [Fact]
    public void Placa_EhNormalizada()
    {
        var v = new VeiculoDeTeste(1, "  abc1d23 ", "Fiat Mobi", 120m);
        Assert.Equal("ABC1D23", v.Placa);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_PlacaInvalida_LancaArgumentException(string? placa)
    {
        Assert.Throws<ArgumentException>(() => new VeiculoDeTeste(1, placa!, "Gol", 90m));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Construtor_ModeloInvalido_LancaArgumentException(string? modelo)
    {
        Assert.Throws<ArgumentException>(() => new VeiculoDeTeste(1, "AAA1A11", modelo!, 90m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Construtor_IdInvalido_LancaArgumentOutOfRangeException(int id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new VeiculoDeTeste(id, "AAA1A11", "Gol", 90m));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    public void Construtor_DiariaInvalida_LancaArgumentOutOfRangeException(int diaria)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new VeiculoDeTeste(1, "AAA1A11", "Gol", diaria));
    }

    [Fact]
    public void SetPlaca_Vazia_LancaExcecaoEMantemValorAnterior()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Gol", 90m);

        Assert.Throws<ArgumentException>(() => v.Placa = "");
        Assert.Equal("ABC1D23", v.Placa);
    }

    [Fact]
    public void SetValorBaseDiaria_Valido_Atualiza()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Gol", 90m);
        v.ValorBaseDiaria = 150m;
        Assert.Equal(150m, v.ValorBaseDiaria);
    }

    // ---- Testes adicionados na regularização da Sprint 1 ----

    [Fact]
    public void Modelo_TemEspacosRemovidosNasPontas()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "  Chevrolet Onix  ", 90m);
        Assert.Equal("Chevrolet Onix", v.Modelo);
    }

    [Fact]
    public void ValorDiariaPadrao_Eh100()
    {
        Assert.Equal(100m, Veiculo.ValorDiariaPadrao);
    }

    [Fact]
    public void SetPlaca_Valida_AtualizaENormaliza()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Gol", 90m);

        v.Placa = "  xyz9k87 ";

        Assert.Equal("XYZ9K87", v.Placa);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void SetPlaca_NulaOuSoEspacos_LancaExcecaoEMantemValorAnterior(string? placa)
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Gol", 90m);

        Assert.Throws<ArgumentException>(() => v.Placa = placa!);
        Assert.Equal("ABC1D23", v.Placa);
    }

    [Fact]
    public void SetModelo_Vazio_LancaExcecaoEMantemValorAnterior()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Gol", 90m);

        Assert.Throws<ArgumentException>(() => v.Modelo = "");
        Assert.Equal("Gol", v.Modelo);
    }

    [Fact]
    public void SetModelo_Valido_Atualiza()
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Gol", 90m);

        v.Modelo = " Polo ";

        Assert.Equal("Polo", v.Modelo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void SetId_Invalido_LancaExcecaoEMantemValorAnterior(int id)
    {
        var v = new VeiculoDeTeste(7, "ABC1D23", "Gol", 90m);

        Assert.Throws<ArgumentOutOfRangeException>(() => v.Id = id);
        Assert.Equal(7, v.Id);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void SetValorBaseDiaria_Invalido_LancaExcecaoEMantemValorAnterior(int valor)
    {
        var v = new VeiculoDeTeste(1, "ABC1D23", "Gol", 90m);

        Assert.Throws<ArgumentOutOfRangeException>(() => v.ValorBaseDiaria = valor);
        Assert.Equal(90m, v.ValorBaseDiaria);
    }

    [Fact]
    public void ToString_ContemIdPlacaEModelo()
    {
        var v = new VeiculoDeTeste(5, "ABC1D23", "Fiat Mobi", 120m);

        var texto = v.ToString();

        Assert.Contains("#5", texto);
        Assert.Contains("ABC1D23", texto);
        Assert.Contains("Fiat Mobi", texto);
    }

    [Fact]
    public void Veiculo_EhClasseAbstrata()
    {
        Assert.True(typeof(Veiculo).IsAbstract);
    }

    [Fact]
    public void Carro_E_Patinete_NaoSaoAbstratos()
    {
        Assert.False(typeof(Carro).IsAbstract);
        Assert.False(typeof(Patinete).IsAbstract);
    }
}
