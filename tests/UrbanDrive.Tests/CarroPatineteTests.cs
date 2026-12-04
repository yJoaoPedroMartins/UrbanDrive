using UrbanDrive.Models.Entities;

namespace UrbanDrive.Tests;

public class CarroPatineteTests
{
    // ---- Herança ----

    [Fact]
    public void Carro_EhUmVeiculo()
    {
        Veiculo v = new Carro(1, "ABC1D23", "Fiat Mobi", 120m, 4);
        Assert.IsAssignableFrom<Veiculo>(v);
    }

    [Fact]
    public void Patinete_EhUmVeiculo()
    {
        Veiculo v = new Patinete(1, "PAT-001", "Xiaomi M365", 30m, 25);
        Assert.IsAssignableFrom<Veiculo>(v);
    }

    [Fact]
    public void Patinete_EhSelado()
    {
        Assert.True(typeof(Patinete).IsSealed);
    }

    [Fact]
    public void Carro_NaoEhSelado_PoisCarroEletricoHerdaDele()
    {
        Assert.False(typeof(Carro).IsSealed);
    }

    [Fact]
    public void ListaDeVeiculos_AceitaCarroEPatinete()
    {
        var frota = new List<Veiculo>
        {
            new Carro(1, "ABC1D23", "Fiat Mobi", 120m, 4),
            new Patinete(2, "PAT-001", "Xiaomi M365", 30m, 25)
        };

        Assert.Collection(frota,
            v => Assert.IsType<Carro>(v),
            v => Assert.IsType<Patinete>(v));
    }

    // ---- Carro ----

    [Fact]
    public void Carro_DadosValidos_PreencheBaseEPortas()
    {
        var c = new Carro(1, " abc1d23 ", " Fiat Mobi ", 120m, 2);

        Assert.Equal(1, c.Id);
        Assert.Equal("ABC1D23", c.Placa);    // regra herdada da Veiculo
        Assert.Equal("Fiat Mobi", c.Modelo); // regra herdada da Veiculo
        Assert.Equal(120m, c.ValorBaseDiaria);
        Assert.Equal(2, c.QuantidadePortas);
    }

    [Fact]
    public void Carro_ConstrutorReduzido_UsaDiariaEPortasPadrao()
    {
        var c = new Carro(1, "ABC1D23", "Fiat Mobi");

        Assert.Equal(Veiculo.ValorDiariaPadrao, c.ValorBaseDiaria);
        Assert.Equal(Carro.PortasPadrao, c.QuantidadePortas);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    [InlineData(0)]
    public void Carro_PortasForaDoIntervalo_LancaArgumentOutOfRangeException(int portas)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Carro(1, "ABC1D23", "Fiat Mobi", 120m, portas));
    }

    [Fact]
    public void Carro_SetPortasInvalido_MantemValorAnterior()
    {
        var c = new Carro(1, "ABC1D23", "Fiat Mobi", 120m, 4);

        Assert.Throws<ArgumentOutOfRangeException>(() => c.QuantidadePortas = 9);
        Assert.Equal(4, c.QuantidadePortas);
    }

    [Fact]
    public void Carro_PlacaVazia_ValidacaoHerdadaLancaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => new Carro(1, "", "Fiat Mobi", 120m, 4));
    }

    [Fact]
    public void Carro_ToString_IncluiDadosDaBaseEPortas()
    {
        var texto = new Carro(3, "ABC1D23", "Fiat Mobi", 120m, 4).ToString();

        Assert.Contains("#3", texto);
        Assert.Contains("ABC1D23", texto);
        Assert.Contains("4 portas", texto);
    }

    // ---- Patinete ----

    [Fact]
    public void Patinete_DadosValidos_PreencheBaseEAutonomia()
    {
        var p = new Patinete(2, "pat-001", "Xiaomi M365", 30m, 25);

        Assert.Equal("PAT-001", p.Placa);
        Assert.Equal(25, p.AutonomiaKm);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Patinete_AutonomiaInvalida_LancaArgumentOutOfRangeException(int autonomia)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Patinete(2, "PAT-001", "Xiaomi M365", 30m, autonomia));
    }

    [Fact]
    public void Patinete_SetAutonomiaInvalida_MantemValorAnterior()
    {
        var p = new Patinete(2, "PAT-001", "Xiaomi M365", 30m, 25);

        Assert.Throws<ArgumentOutOfRangeException>(() => p.AutonomiaKm = 0);
        Assert.Equal(25, p.AutonomiaKm);
    }

    [Fact]
    public void Patinete_DiariaInvalida_ValidacaoHerdadaLancaExcecao()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Patinete(2, "PAT-001", "Xiaomi M365", 0m, 25));
    }

    [Fact]
    public void Patinete_ToString_IncluiAutonomia()
    {
        var texto = new Patinete(2, "PAT-001", "Xiaomi M365", 30m, 25).ToString();
        Assert.Contains("25 km", texto);
    }
}
