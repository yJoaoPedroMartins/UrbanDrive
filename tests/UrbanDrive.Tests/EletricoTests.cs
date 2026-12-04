using UrbanDrive.Models.Entities;
using UrbanDrive.Models.Interfaces;

namespace UrbanDrive.Tests;

public class EletricoTests
{
    private static CarroEletrico CriarCarroEletrico(int nivel = 40) =>
        new(1, "ELE1T23", "BYD Dolphin", 180m, 4, nivel);

    private static Patinete CriarPatinete(int nivel = 15) =>
        new(2, "PAT-001", "Xiaomi M365", 30m, 25, nivel);

    // ---- Hierarquia e interface ----

    [Fact]
    public void CarroEletrico_EhCarroEVeiculoEEletrico()
    {
        var c = CriarCarroEletrico();

        Assert.IsAssignableFrom<Carro>(c);
        Assert.IsAssignableFrom<Veiculo>(c);
        Assert.IsAssignableFrom<IEletrico>(c);
    }

    [Fact]
    public void CarroEletrico_EhSelado()
    {
        Assert.True(typeof(CarroEletrico).IsSealed);
    }

    [Fact]
    public void Patinete_EhEletrico_SemHerdarDeCarro()
    {
        var p = CriarPatinete();

        Assert.IsAssignableFrom<IEletrico>(p);
        Assert.False(typeof(Carro).IsAssignableFrom(p.GetType()));
    }

    [Fact]
    public void CarroComum_NaoEhEletrico()
    {
        Veiculo c = new Carro(3, "ABC1D23", "Fiat Mobi", 120m, 4);
        Assert.False(c is IEletrico);
    }

    [Fact]
    public void RecarregarPelaInterface_FuncionaParaTiposDiferentes()
    {
        var eletricos = new List<IEletrico> { CriarCarroEletrico(10), CriarPatinete(5) };

        foreach (var e in eletricos)
            e.Recarregar();

        Assert.All(eletricos, e => Assert.Equal(IEletrico.NivelMaximo, e.NivelBateria));
    }

    [Fact]
    public void FiltrarEletricosNaFrota_UsandoAInterface()
    {
        var frota = new List<Veiculo>
        {
            new Carro(1, "ABC1D23", "Fiat Mobi", 120m, 4),
            CriarCarroEletrico(),
            CriarPatinete()
        };

        var eletricos = frota.OfType<IEletrico>().ToList();

        Assert.Equal(2, eletricos.Count);
    }

    // ---- CarroEletrico ----

    [Fact]
    public void CarroEletrico_DadosValidos_PreencheTudo()
    {
        var c = CriarCarroEletrico(40);

        Assert.Equal("ELE1T23", c.Placa);
        Assert.Equal(4, c.QuantidadePortas);
        Assert.Equal(40, c.NivelBateria);
    }

    [Fact]
    public void CarroEletrico_SemNivelInformado_ComecaComBateriaCheia()
    {
        var c = new CarroEletrico(1, "ELE1T23", "BYD Dolphin", 180m, 4);
        Assert.Equal(IEletrico.NivelMaximo, c.NivelBateria);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void CarroEletrico_NivelInvalido_LancaArgumentOutOfRangeException(int nivel)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CriarCarroEletrico(nivel));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void CarroEletrico_NivelNosLimites_EhAceito(int nivel)
    {
        Assert.Equal(nivel, CriarCarroEletrico(nivel).NivelBateria);
    }

    [Fact]
    public void CarroEletrico_PortasInvalidas_ValidacaoHerdadaDeCarro()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new CarroEletrico(1, "ELE1T23", "BYD Dolphin", 180m, 7, 50));
    }

    [Fact]
    public void CarroEletrico_Recarregar_LevaA100()
    {
        var c = CriarCarroEletrico(40);
        c.Recarregar();
        Assert.Equal(100, c.NivelBateria);
    }

    [Fact]
    public void CarroEletrico_NivelBateria_NaoPodeSerAlteradoDeFora()
    {
        var setter = typeof(CarroEletrico).GetProperty(nameof(CarroEletrico.NivelBateria))!.SetMethod;
        Assert.True(setter is null || !setter.IsPublic);
    }

    [Fact]
    public void CarroEletrico_ToString_IncluiPortasEBateria()
    {
        var texto = CriarCarroEletrico(40).ToString();

        Assert.Contains("4 portas", texto);
        Assert.Contains("40%", texto);
    }

    // ---- Patinete elétrico ----

    [Fact]
    public void Patinete_SemNivelInformado_ComecaComBateriaCheia()
    {
        var p = new Patinete(2, "PAT-001", "Xiaomi M365", 30m, 25);
        Assert.Equal(IEletrico.NivelMaximo, p.NivelBateria);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void Patinete_NivelInvalido_LancaArgumentOutOfRangeException(int nivel)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CriarPatinete(nivel));
    }

    [Fact]
    public void Patinete_Recarregar_LevaA100()
    {
        var p = CriarPatinete(15);
        p.Recarregar();
        Assert.Equal(100, p.NivelBateria);
    }
}
