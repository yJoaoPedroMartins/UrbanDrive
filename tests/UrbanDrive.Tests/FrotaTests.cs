using UrbanDrive.Models.Entities;
using Xunit;

namespace UrbanDrive.Tests;

public class FrotaTests
{
    private static Veiculo CriarVeiculo(int id = 1, string placa = "ABC1D23", decimal diaria = 100m)
    {
        return new VeiculoDeTeste(id, placa, "Fiat Mobi", diaria);
    }

    [Fact]
    public void Construtor_NomeValido_CriaFrotaVazia()
    {
        var f = new Frota("  Frota Centro ");

        Assert.Equal("Frota Centro", f.Nome);
        Assert.Equal(0, f.Quantidade);
        Assert.Empty(f.Veiculos);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_NomeInvalido_LancaArgumentException(string? nome)
    {
        Assert.Throws<ArgumentException>(() => new Frota(nome!));
    }

    [Fact]
    public void SetNome_Vazio_LancaExcecaoEMantemValorAnterior()
    {
        var f = new Frota("Frota Centro");

        Assert.Throws<ArgumentException>(() => f.Nome = "");
        Assert.Equal("Frota Centro", f.Nome);
    }

    [Fact]
    public void Adicionar_VeiculoValido_AumentaQuantidade()
    {
        var f = new Frota("Frota Centro");
        var v = CriarVeiculo();

        f.Adicionar(v);

        Assert.Equal(1, f.Quantidade);
        Assert.Same(v, f.Veiculos[0]);
    }

    [Fact]
    public void Adicionar_Nulo_LancaArgumentNullException()
    {
        var f = new Frota("Frota Centro");

        Assert.Throws<ArgumentNullException>(() => f.Adicionar(null!));
    }

    [Fact]
    public void Adicionar_IdRepetido_LancaInvalidOperationException()
    {
        var f = new Frota("Frota Centro");
        f.Adicionar(CriarVeiculo(id: 1, placa: "ABC1D23"));

        Assert.Throws<InvalidOperationException>(() => f.Adicionar(CriarVeiculo(id: 1, placa: "XYZ9K87")));
        Assert.Equal(1, f.Quantidade);
    }

    [Fact]
    public void Adicionar_PlacaRepetida_LancaInvalidOperationException()
    {
        var f = new Frota("Frota Centro");
        f.Adicionar(CriarVeiculo(id: 1, placa: "ABC1D23"));

        // A placa é normalizada pelo Veiculo, então "abc1d23" é a mesma placa.
        Assert.Throws<InvalidOperationException>(() => f.Adicionar(CriarVeiculo(id: 2, placa: "abc1d23")));
        Assert.Equal(1, f.Quantidade);
    }

    [Fact]
    public void Remover_VeiculoExistente_RetornaTrueEDiminuiQuantidade()
    {
        var f = new Frota("Frota Centro");
        f.Adicionar(CriarVeiculo(id: 1, placa: "ABC1D23"));
        f.Adicionar(CriarVeiculo(id: 2, placa: "XYZ9K87"));

        var removeu = f.Remover(1);

        Assert.True(removeu);
        Assert.Equal(1, f.Quantidade);
        Assert.Null(f.BuscarPorPlaca("ABC1D23"));
    }

    [Fact]
    public void Remover_VeiculoInexistente_RetornaFalse()
    {
        var f = new Frota("Frota Centro");
        f.Adicionar(CriarVeiculo(id: 1));

        Assert.False(f.Remover(99));
        Assert.Equal(1, f.Quantidade);
    }

    [Fact]
    public void Agregacao_VeiculoRemovidoContinuaExistindo()
    {
        var f = new Frota("Frota Centro");
        var v = CriarVeiculo(id: 1, placa: "ABC1D23");
        f.Adicionar(v);

        f.Remover(1);

        // O veículo não foi destruído: continua com os mesmos dados.
        Assert.Equal("ABC1D23", v.Placa);
        Assert.Equal(1, v.Id);
    }

    [Fact]
    public void Agregacao_MesmoVeiculoPodeEstarEmOutraFrota()
    {
        var centro = new Frota("Frota Centro");
        var aeroporto = new Frota("Frota Aeroporto");
        var v = CriarVeiculo();

        centro.Adicionar(v);
        centro.Remover(v.Id);
        aeroporto.Adicionar(v);

        Assert.Equal(0, centro.Quantidade);
        Assert.Equal(1, aeroporto.Quantidade);
        Assert.Same(v, aeroporto.Veiculos[0]);
    }

    [Fact]
    public void Agregacao_VeiculoExisteSemFrota()
    {
        var v = CriarVeiculo();

        Assert.Equal("ABC1D23", v.Placa);
    }

    [Fact]
    public void BuscarPorPlaca_Existente_IgnoraMaiusculasEEspacos()
    {
        var f = new Frota("Frota Centro");
        var v = CriarVeiculo(placa: "ABC1D23");
        f.Adicionar(v);

        Assert.Same(v, f.BuscarPorPlaca("  abc1d23 "));
    }

    [Theory]
    [InlineData("ZZZ9Z99")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void BuscarPorPlaca_NaoEncontrada_RetornaNull(string? placa)
    {
        var f = new Frota("Frota Centro");
        f.Adicionar(CriarVeiculo(placa: "ABC1D23"));

        Assert.Null(f.BuscarPorPlaca(placa!));
    }

    [Fact]
    public void ValorTotalDiarias_SomaAsDiariasBase()
    {
        var f = new Frota("Frota Centro");
        f.Adicionar(CriarVeiculo(id: 1, placa: "ABC1D23", diaria: 100m));
        f.Adicionar(CriarVeiculo(id: 2, placa: "XYZ9K87", diaria: 150.50m));

        Assert.Equal(250.50m, f.ValorTotalDiarias());
    }

    [Fact]
    public void ValorTotalDiarias_FrotaVazia_EhZero()
    {
        var f = new Frota("Frota Centro");

        Assert.Equal(0m, f.ValorTotalDiarias());
    }

    [Fact]
    public void ToString_ContemNomeEQuantidade()
    {
        var f = new Frota("Frota Centro");
        f.Adicionar(CriarVeiculo());

        var texto = f.ToString();

        Assert.Contains("Frota Centro", texto);
        Assert.Contains("1", texto);
    }
}
