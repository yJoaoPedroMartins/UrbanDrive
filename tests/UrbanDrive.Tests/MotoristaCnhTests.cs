using UrbanDrive.Models.Entities;

namespace UrbanDrive.Tests;

public class MotoristaCnhTests
{
    private const string NumeroValido = "12345678901";
    private static readonly DateOnly Validade = new(2030, 6, 30);

    private static Motorista CriarMotorista(
        int id = 1,
        string nome = "Ana Souza",
        string numeroCnh = NumeroValido,
        CategoriaCNH categoria = CategoriaCNH.B,
        DateOnly? validade = null) =>
        new(id, nome, numeroCnh, categoria, validade ?? Validade);

    // ---- Criação ----

    [Fact]
    public void Construtor_DadosValidos_CriaMotoristaComCnh()
    {
        var m = CriarMotorista();

        Assert.Equal(1, m.Id);
        Assert.Equal("Ana Souza", m.Nome);
        Assert.NotNull(m.Cnh);
        Assert.Equal(NumeroValido, m.Cnh.Numero);
        Assert.Equal(CategoriaCNH.B, m.Cnh.Categoria);
        Assert.Equal(Validade, m.Cnh.Validade);
    }

    [Fact]
    public void Nome_TemEspacosRemovidosNasPontas()
    {
        var m = CriarMotorista(nome: "  Ana Souza  ");
        Assert.Equal("Ana Souza", m.Nome);
    }

    [Fact]
    public void NumeroCnh_TemEspacosRemovidosNasPontas()
    {
        var m = CriarMotorista(numeroCnh: " 12345678901 ");
        Assert.Equal(NumeroValido, m.Cnh.Numero);
    }

    // ---- Composição ----

    [Fact]
    public void Cnh_NaoTemConstrutorPublico()
    {
        // Só o Motorista consegue criar uma CNH.
        Assert.Empty(typeof(CNH).GetConstructors());
    }

    [Fact]
    public void Cnh_NaoPodeSerSubstituidaDeFora()
    {
        var propriedade = typeof(Motorista).GetProperty(nameof(Motorista.Cnh))!;
        Assert.False(propriedade.CanWrite);
    }

    [Fact]
    public void MotoristasComMesmosDados_TemCnhsDiferentes()
    {
        var m1 = CriarMotorista(id: 1);
        var m2 = CriarMotorista(id: 2);

        Assert.NotSame(m1.Cnh, m2.Cnh);
    }

    // ---- Validações do Motorista ----

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Construtor_IdInvalido_LancaArgumentOutOfRangeException(int id)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CriarMotorista(id: id));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Construtor_NomeInvalido_LancaArgumentException(string? nome)
    {
        Assert.Throws<ArgumentException>(() => CriarMotorista(nome: nome!));
    }

    [Fact]
    public void SetNome_Vazio_LancaExcecaoEMantemValorAnterior()
    {
        var m = CriarMotorista();

        Assert.Throws<ArgumentException>(() => m.Nome = "");
        Assert.Equal("Ana Souza", m.Nome);
    }

    [Fact]
    public void SetId_Invalido_LancaExcecaoEMantemValorAnterior()
    {
        var m = CriarMotorista(id: 7);

        Assert.Throws<ArgumentOutOfRangeException>(() => m.Id = 0);
        Assert.Equal(7, m.Id);
    }

    // ---- Validações da CNH ----

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("1234567890")]     // 10 dígitos
    [InlineData("123456789012")]   // 12 dígitos
    [InlineData("1234567890A")]    // letra
    [InlineData("123.456.789-0")]  // formatação
    public void Construtor_NumeroCnhInvalido_LancaArgumentException(string? numero)
    {
        Assert.Throws<ArgumentException>(() => CriarMotorista(numeroCnh: numero!));
    }

    [Fact]
    public void Construtor_CategoriaInvalida_LancaArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CriarMotorista(categoria: (CategoriaCNH)99));
    }

    // ---- Validade ----

    [Fact]
    public void Cnh_NoDiaDaValidade_NaoEstaVencida()
    {
        var m = CriarMotorista();
        Assert.False(m.Cnh.EstaVencida(Validade));
        Assert.True(m.PodeDirigir(Validade));
    }

    [Fact]
    public void Cnh_DiaSeguinteAValidade_EstaVencida()
    {
        var m = CriarMotorista();
        var diaSeguinte = Validade.AddDays(1);

        Assert.True(m.Cnh.EstaVencida(diaSeguinte));
        Assert.False(m.PodeDirigir(diaSeguinte));
    }

    [Fact]
    public void Cnh_VencidaNoCadastro_AindaPermiteCriarMotorista()
    {
        // O cadastro aceita CNH vencida; quem decide se pode dirigir é PodeDirigir.
        var m = CriarMotorista(validade: new DateOnly(2020, 1, 1));
        Assert.True(m.Cnh.EstaVencida(new DateOnly(2026, 12, 1)));
    }

    // ---- ToString ----

    [Fact]
    public void ToString_ContemDadosDoMotoristaEDaCnh()
    {
        var texto = CriarMotorista(id: 5).ToString();

        Assert.Contains("#5", texto);
        Assert.Contains("Ana Souza", texto);
        Assert.Contains(NumeroValido, texto);
        Assert.Contains("30/06/2030", texto);
    }
}
