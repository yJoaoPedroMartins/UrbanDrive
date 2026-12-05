using UrbanDrive.Models.Entities;
using UrbanDrive.Models.Services;
using Xunit;

namespace UrbanDrive.Tests;

// Testes do CadastroService (Sprint 4 - PB16, T10).
public class CadastroServiceTests
{
    // ---- Construtores ----

    [Fact]
    public void Construtor_SemParametros_ComecaComFrotaVazia()
    {
        var servico = new CadastroService();

        Assert.Equal(0, servico.Quantidade);
        Assert.Empty(servico.Listar());
    }

    [Fact]
    public void Construtor_FrotaNula_LancaArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new CadastroService(null!));
    }

    [Fact]
    public void Construtor_ComFrotaExistente_UsaEssaFrota()
    {
        var frota = new Frota("Minha frota");
        frota.Adicionar(new Carro(5, "ABC1D23", "Fiat Mobi", 100m, 4));

        var servico = new CadastroService(frota);

        Assert.Same(frota, servico.Frota);
        Assert.Equal(1, servico.Quantidade);
        Assert.Equal(6, servico.ProximoId);
    }

    // ---- Cadastro ----

    [Fact]
    public void CadastrarCarro_AdicionaNaFrotaERetornaOCarro()
    {
        var servico = new CadastroService();

        Carro carro = servico.CadastrarCarro("abc1d23", "Fiat Mobi", 120m, 4);

        Assert.Equal(1, carro.Id);
        Assert.Equal("ABC1D23", carro.Placa);
        Assert.Equal(4, carro.QuantidadePortas);
        Assert.Equal(1, servico.Quantidade);
        Assert.Same(carro, servico.Listar()[0]);
    }

    [Fact]
    public void CadastrarPatinete_AdicionaNaFrotaERetornaOPatinete()
    {
        var servico = new CadastroService();

        Patinete patinete = servico.CadastrarPatinete("PAT-001", "Xiaomi M365", 30m, 25);

        Assert.Equal(1, patinete.Id);
        Assert.Equal(25, patinete.AutonomiaKm);
        Assert.Equal(1, servico.Quantidade);
        Assert.Same(patinete, servico.Listar()[0]);
    }

    [Fact]
    public void Cadastro_GeraIdsSequenciaisParaOsDoisTipos()
    {
        var servico = new CadastroService();

        var carro = servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 120m, 4);
        var patinete = servico.CadastrarPatinete("PAT-001", "Xiaomi M365", 30m, 25);
        var outroCarro = servico.CadastrarCarro("XYZ9K87", "Chevrolet Onix", 150m, 4);

        Assert.Equal(1, carro.Id);
        Assert.Equal(2, patinete.Id);
        Assert.Equal(3, outroCarro.Id);
        Assert.Equal(3, servico.Quantidade);
    }

    // ---- Cadastro inválido ----

    [Fact]
    public void CadastrarCarro_PlacaRepetida_LancaErroENaoAdiciona()
    {
        var servico = new CadastroService();
        servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 120m, 4);

        Assert.Throws<InvalidOperationException>(() => servico.CadastrarCarro("abc1d23", "Outro modelo", 100m, 4));

        Assert.Equal(1, servico.Quantidade);
    }

    [Fact]
    public void CadastrarCarro_PlacaVazia_LancaErroENaoAdiciona()
    {
        var servico = new CadastroService();

        Assert.ThrowsAny<ArgumentException>(() => servico.CadastrarCarro("", "Fiat Mobi", 120m, 4));

        Assert.Equal(0, servico.Quantidade);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    public void CadastrarCarro_PortasForaDaFaixa_LancaErroENaoAdiciona(int portas)
    {
        var servico = new CadastroService();

        Assert.ThrowsAny<ArgumentOutOfRangeException>(() => servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 120m, portas));

        Assert.Equal(0, servico.Quantidade);
    }

    [Fact]
    public void CadastrarPatinete_AutonomiaZero_LancaErroENaoAdiciona()
    {
        var servico = new CadastroService();

        Assert.ThrowsAny<ArgumentOutOfRangeException>(() => servico.CadastrarPatinete("PAT-001", "Xiaomi M365", 30m, 0));

        Assert.Equal(0, servico.Quantidade);
    }

    [Fact]
    public void CadastrarCarro_DiariaInvalida_LancaErroENaoAdiciona()
    {
        var servico = new CadastroService();

        Assert.ThrowsAny<ArgumentOutOfRangeException>(() => servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 0m, 4));

        Assert.Equal(0, servico.Quantidade);
    }

    [Fact]
    public void AposUmErro_OProximoCadastroUsaOIdLivre()
    {
        var servico = new CadastroService();
        servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 120m, 4);
        Assert.ThrowsAny<ArgumentException>(() => servico.CadastrarCarro("", "Fiat Mobi", 120m, 4));

        var carro = servico.CadastrarCarro("XYZ9K87", "Chevrolet Onix", 150m, 4);

        Assert.Equal(2, carro.Id);
    }

    // ---- Consulta ----

    [Fact]
    public void BuscarPorPlaca_Encontra_IgnorandoMaiusculasEEspacos()
    {
        var servico = new CadastroService();
        var carro = servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 120m, 4);

        Assert.Same(carro, servico.BuscarPorPlaca("  abc1d23 "));
    }

    [Theory]
    [InlineData("ZZZ9Z99")]
    [InlineData("")]
    [InlineData("   ")]
    public void BuscarPorPlaca_NaoEncontra_RetornaNull(string placa)
    {
        var servico = new CadastroService();
        servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 120m, 4);

        Assert.Null(servico.BuscarPorPlaca(placa));
    }

    [Fact]
    public void Listar_RetornaOsVeiculosNaOrdemDeCadastro()
    {
        var servico = new CadastroService();
        var carro = servico.CadastrarCarro("ABC1D23", "Fiat Mobi", 120m, 4);
        var patinete = servico.CadastrarPatinete("PAT-001", "Xiaomi M365", 30m, 25);

        var lista = servico.Listar();

        Assert.Equal(2, lista.Count);
        Assert.Same(carro, lista[0]);
        Assert.Same(patinete, lista[1]);
    }
}
