using UrbanDrive.Models.Entities;
using UrbanDrive.Models.Interfaces;
using Xunit;

namespace UrbanDrive.Tests;

// Testes da interface IImprimivel (Sprint 4 - PB14, T03).
// Os testes de dinheiro comparam com o próprio valor formatado, para não depender da cultura da máquina.
public class ImprimivelTests
{
    private static readonly DateOnly Inicio = new(2026, 12, 10);

    private static Motorista CriarMotorista() =>
        new(1, "Ana Souza", "12345678901", CategoriaCNH.B, new DateOnly(2030, 6, 30));

    private static Carro CriarCarro() => new(2, "QWE4R56", "Chevrolet Onix", 120m, 4);

    private static Patinete CriarPatinete() => new(3, "PAT-001", "Xiaomi M365", 30m, 25);

    private static Locacao CriarLocacao() => new(1, CriarMotorista(), CriarCarro(), Inicio, 3);

    // ---- Quem implementa a interface ----

    [Fact]
    public void Veiculo_Frota_E_Locacao_ImplementamIImprimivel()
    {
        Assert.True(typeof(IImprimivel).IsAssignableFrom(typeof(Veiculo)));
        Assert.True(typeof(IImprimivel).IsAssignableFrom(typeof(Frota)));
        Assert.True(typeof(IImprimivel).IsAssignableFrom(typeof(Locacao)));
    }

    [Fact]
    public void Carro_E_Patinete_HerdamIImprimivelDeVeiculo()
    {
        Assert.IsAssignableFrom<IImprimivel>(CriarCarro());
        Assert.IsAssignableFrom<IImprimivel>(CriarPatinete());
    }

    // ---- Relatório do veículo ----

    [Fact]
    public void Veiculo_Relatorio_MostraDadosDoVeiculo()
    {
        var veiculo = new VeiculoDeTeste(7, "abc1d23", "Fiat Mobi", 120m);

        string relatorio = veiculo.GerarRelatorio();

        Assert.Contains("#7", relatorio);
        Assert.Contains("ABC1D23", relatorio);
        Assert.Contains("Fiat Mobi", relatorio);
        Assert.Contains($"{120m:C2}", relatorio);
    }

    [Fact]
    public void Veiculo_Relatorio_MostraOTipoRealDoObjeto()
    {
        Assert.Contains("Tipo: Carro", CriarCarro().GerarRelatorio());
        Assert.Contains("Tipo: Patinete", CriarPatinete().GerarRelatorio());
    }

    [Fact]
    public void Veiculo_Relatorio_ContaAsManutencoes()
    {
        var carro = CriarCarro();
        Assert.Contains("Manutenções realizadas: 0", carro.GerarRelatorio());

        carro.RealizarManutencao();
        carro.RealizarManutencao("Troca de óleo");

        Assert.Contains("Manutenções realizadas: 2", carro.GerarRelatorio());
    }

    // ---- Relatório da frota ----

    [Fact]
    public void Frota_Relatorio_Vazia_AvisaQueNaoTemVeiculos()
    {
        var frota = new Frota("Frota Centro");

        string relatorio = frota.GerarRelatorio();

        Assert.Contains("Frota Centro", relatorio);
        Assert.Contains("Veículos: 0", relatorio);
        Assert.Contains("Nenhum veículo na frota.", relatorio);
    }

    [Fact]
    public void Frota_Relatorio_IncluiORelatorioDeCadaVeiculo()
    {
        var frota = new Frota("Frota Centro");
        var carro = CriarCarro();
        var patinete = CriarPatinete();
        frota.Adicionar(carro);
        frota.Adicionar(patinete);

        string relatorio = frota.GerarRelatorio();

        Assert.Contains("Veículos: 2", relatorio);
        Assert.Contains(carro.GerarRelatorio(), relatorio);
        Assert.Contains(patinete.GerarRelatorio(), relatorio);
        Assert.DoesNotContain("Nenhum veículo na frota.", relatorio);
    }

    [Fact]
    public void Frota_Relatorio_MostraASomaDasDiarias()
    {
        var frota = new Frota("Frota Centro");
        frota.Adicionar(CriarCarro());
        frota.Adicionar(CriarPatinete());

        Assert.Contains($"{frota.ValorTotalDiarias():C2}", frota.GerarRelatorio());
    }

    // ---- Relatório da locação ----

    [Fact]
    public void Locacao_Relatorio_MostraMotoristaVeiculoPeriodoEValor()
    {
        var locacao = CriarLocacao();

        string relatorio = locacao.GerarRelatorio();

        Assert.Contains("#1", relatorio);
        Assert.Contains("Ana Souza", relatorio);
        Assert.Contains("Chevrolet Onix", relatorio);
        Assert.Contains("QWE4R56", relatorio);
        Assert.Contains("Início: 10/12/2026", relatorio);
        Assert.Contains("Fim: 13/12/2026", relatorio);
        Assert.Contains("Diárias: 3", relatorio);
        Assert.Contains($"{locacao.ValorTotal:C2}", relatorio);
    }

    // ---- Polimorfismo pela interface ----

    [Fact]
    public void ListaDeIImprimivel_GeraRelatorioSemSaberOTipo()
    {
        var frota = new Frota("Frota Centro");
        frota.Adicionar(CriarPatinete());

        var itens = new List<IImprimivel>
        {
            CriarCarro(),
            frota,
            CriarLocacao()
        };

        foreach (IImprimivel item in itens)
        {
            string relatorio = item.GerarRelatorio();
            Assert.False(string.IsNullOrWhiteSpace(relatorio));
            Assert.StartsWith("=== Relatório", relatorio);
        }
    }

    [Fact]
    public void ListaDeIImprimivel_CadaTipoGeraORelatorioDoProprioTipo()
    {
        var frota = new Frota("Frota Centro");

        IImprimivel veiculo = CriarCarro();
        IImprimivel frotaComoInterface = frota;
        IImprimivel locacao = CriarLocacao();

        Assert.Contains("veículo", veiculo.GerarRelatorio());
        Assert.Contains("frota", frotaComoInterface.GerarRelatorio());
        Assert.Contains("locação", locacao.GerarRelatorio());
    }
}
