using UrbanDrive.Models.Entities;

namespace UrbanDrive.Tests;

public class ManutencaoTests
{
    // ---- Histórico ----

    [Fact]
    public void Historico_ComecaVazio()
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        Assert.Empty(veiculo.HistoricoManutencoes);
    }

    [Fact]
    public void Historico_EhSomenteLeitura()
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        Assert.Throws<NotSupportedException>(() =>
            ((ICollection<string>)veiculo.HistoricoManutencoes).Add("Troca de óleo"));
        Assert.Empty(veiculo.HistoricoManutencoes);
    }

    // ---- RealizarManutencao() sem parâmetro ----

    [Fact]
    public void RealizarManutencao_SemParametro_RegistraRevisaoGeral()
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        veiculo.RealizarManutencao();

        Assert.Single(veiculo.HistoricoManutencoes);
        Assert.Equal("Revisão geral", veiculo.HistoricoManutencoes[0]);
        Assert.Equal(Veiculo.MotivoManutencaoPadrao, veiculo.HistoricoManutencoes[0]);
    }

    // ---- RealizarManutencao(string) com motivo ----

    [Fact]
    public void RealizarManutencao_ComMotivo_RegistraOMotivo()
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        veiculo.RealizarManutencao("Troca de óleo");

        Assert.Single(veiculo.HistoricoManutencoes);
        Assert.Equal("Troca de óleo", veiculo.HistoricoManutencoes[0]);
    }

    [Fact]
    public void RealizarManutencao_ComMotivo_RemoveEspacosDasPontas()
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        veiculo.RealizarManutencao("  Troca de pneus  ");

        Assert.Equal("Troca de pneus", veiculo.HistoricoManutencoes[0]);
    }

    [Fact]
    public void RealizarManutencao_VariasVezes_MantemAOrdem()
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        veiculo.RealizarManutencao("Troca de óleo");
        veiculo.RealizarManutencao();
        veiculo.RealizarManutencao("Alinhamento");

        Assert.Equal(3, veiculo.HistoricoManutencoes.Count);
        Assert.Equal("Troca de óleo", veiculo.HistoricoManutencoes[0]);
        Assert.Equal("Revisão geral", veiculo.HistoricoManutencoes[1]);
        Assert.Equal("Alinhamento", veiculo.HistoricoManutencoes[2]);
    }

    // ---- Motivo inválido ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void RealizarManutencao_ComMotivoInvalido_LancaArgumentException(string? motivo)
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        Assert.Throws<ArgumentException>(() => veiculo.RealizarManutencao(motivo!));
    }

    [Fact]
    public void RealizarManutencao_ComMotivoInvalido_NaoRegistraNada()
    {
        var veiculo = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");

        Assert.Throws<ArgumentException>(() => veiculo.RealizarManutencao(""));

        Assert.Empty(veiculo.HistoricoManutencoes);
    }

    // ---- Cada veículo tem o seu histórico ----

    [Fact]
    public void Historico_EhIndependenteEntreVeiculos()
    {
        var veiculo1 = new VeiculoDeTeste(1, "ABC1D23", "Fiat Mobi");
        var veiculo2 = new VeiculoDeTeste(2, "QWE4R56", "Chevrolet Onix");

        veiculo1.RealizarManutencao("Troca de óleo");

        Assert.Single(veiculo1.HistoricoManutencoes);
        Assert.Empty(veiculo2.HistoricoManutencoes);
    }

    // ---- Herança: Carro e Patinete também fazem manutenção ----

    [Fact]
    public void Carro_HerdaRealizarManutencao()
    {
        var carro = new Carro(1, "ABC1D23", "Fiat Mobi", 120m, 4);

        carro.RealizarManutencao();
        carro.RealizarManutencao("Troca de pastilhas");

        Assert.Equal(2, carro.HistoricoManutencoes.Count);
        Assert.Equal("Troca de pastilhas", carro.HistoricoManutencoes[1]);
    }

    [Fact]
    public void Patinete_HerdaRealizarManutencao()
    {
        var patinete = new Patinete(2, "PAT-001", "Xiaomi M365", 30m, 25);

        patinete.RealizarManutencao("Troca da bateria");

        Assert.Single(patinete.HistoricoManutencoes);
        Assert.Equal("Troca da bateria", patinete.HistoricoManutencoes[0]);
    }

    [Fact]
    public void ListaDeVeiculos_TodosPodemFazerManutencao()
    {
        var veiculos = new List<Veiculo>
        {
            new Carro(1, "ABC1D23", "Fiat Mobi", 120m, 4),
            new Patinete(2, "PAT-001", "Xiaomi M365", 30m, 25)
        };

        foreach (var veiculo in veiculos)
            veiculo.RealizarManutencao();

        Assert.All(veiculos, v => Assert.Equal("Revisão geral", Assert.Single(v.HistoricoManutencoes)));
    }
}
