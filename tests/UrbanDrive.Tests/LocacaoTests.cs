using UrbanDrive.Models.Entities;

namespace UrbanDrive.Tests;

public class LocacaoTests
{
    private static readonly DateOnly Inicio = new(2026, 12, 10);

    private static Motorista CriarMotorista(DateOnly? validadeCnh = null) =>
        new(1, "Ana Souza", "12345678901", CategoriaCNH.B, validadeCnh ?? new DateOnly(2030, 6, 30));

    private static Veiculo CriarVeiculo() => new VeiculoDeTeste(1, "ABC1D23", "Onix", 120m);

    private static Locacao CriarLocacao(int id = 1, int dias = 3, Motorista? motorista = null, Veiculo? veiculo = null) =>
        new(id, motorista ?? CriarMotorista(), veiculo ?? CriarVeiculo(), Inicio, dias);

    // ---- Criação ----

    [Fact]
    public void Construtor_DadosValidos_CriaLocacao()
    {
        var motorista = CriarMotorista();
        var veiculo = CriarVeiculo();

        var l = new Locacao(7, motorista, veiculo, Inicio, 3);

        Assert.Equal(7, l.Id);
        Assert.Same(motorista, l.Motorista);
        Assert.Same(veiculo, l.Veiculo);
        Assert.Equal(Inicio, l.DataInicio);
        Assert.Equal(3, l.Dias);
    }

    [Theory]
    [InlineData(1, 2026, 12, 11)]
    [InlineData(3, 2026, 12, 13)]
    [InlineData(30, 2027, 1, 9)]
    public void DataFim_EhInicioMaisDias(int dias, int ano, int mes, int dia)
    {
        var l = CriarLocacao(dias: dias);
        Assert.Equal(new DateOnly(ano, mes, dia), l.DataFim);
    }

    // ---- Validações ----

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Construtor_IdInvalido_LancaExcecao(int id)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => CriarLocacao(id: id));
        Assert.Equal("id", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Construtor_DiasInvalidos_LancaExcecao(int dias)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => CriarLocacao(dias: dias));
        Assert.Equal("dias", ex.ParamName);
    }

    [Fact]
    public void Construtor_MotoristaNulo_LancaExcecao()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => new Locacao(1, null!, CriarVeiculo(), Inicio, 3));
        Assert.Equal("motorista", ex.ParamName);
    }

    [Fact]
    public void Construtor_VeiculoNulo_LancaExcecao()
    {
        var ex = Assert.Throws<ArgumentNullException>(() => new Locacao(1, CriarMotorista(), null!, Inicio, 3));
        Assert.Equal("veiculo", ex.ParamName);
    }

    [Fact]
    public void Construtor_CnhVencidaNoInicio_LancaExcecao()
    {
        var motorista = CriarMotorista(validadeCnh: Inicio.AddDays(-1));

        var ex = Assert.Throws<ArgumentException>(() => CriarLocacao(motorista: motorista));
        Assert.Equal("motorista", ex.ParamName);
    }

    [Fact]
    public void Construtor_CnhVenceNoProprioDiaDoInicio_Permite()
    {
        var motorista = CriarMotorista(validadeCnh: Inicio);
        var l = CriarLocacao(motorista: motorista);
        Assert.Equal(Inicio, l.DataInicio);
    }

    // ---- Associação ----

    [Fact]
    public void MesmoVeiculo_PodeEstarEmLocacoesDiferentes_SemSerCopiado()
    {
        var veiculo = CriarVeiculo();

        var l1 = CriarLocacao(id: 1, veiculo: veiculo);
        var l2 = CriarLocacao(id: 2, veiculo: veiculo);

        Assert.Same(l1.Veiculo, l2.Veiculo);
    }

    [Fact]
    public void Propriedades_SaoSomenteLeitura()
    {
        foreach (var nome in new[] { nameof(Locacao.Id), nameof(Locacao.Motorista), nameof(Locacao.Veiculo),
                                     nameof(Locacao.DataInicio), nameof(Locacao.Dias), nameof(Locacao.DataFim) })
        {
            var prop = typeof(Locacao).GetProperty(nome)!;
            Assert.False(prop.CanWrite, $"{nome} não deveria ter set.");
        }
    }

    // ---- Período ----

    [Fact]
    public void EstaAtivaEm_DentroEForaDoPeriodo()
    {
        var l = CriarLocacao(dias: 3); // 10/12 a 13/12

        Assert.False(l.EstaAtivaEm(Inicio.AddDays(-1)));
        Assert.True(l.EstaAtivaEm(Inicio));
        Assert.True(l.EstaAtivaEm(Inicio.AddDays(2)));
        Assert.False(l.EstaAtivaEm(l.DataFim));
    }

    [Fact]
    public void ToString_MostraMotoristaVeiculoEPeriodo()
    {
        var texto = CriarLocacao(dias: 1).ToString();

        Assert.Contains("Ana Souza", texto);
        Assert.Contains("ABC1D23", texto);
        Assert.Contains("10/12/2026 a 11/12/2026", texto);
        Assert.Contains("1 diária", texto);
    }
}
