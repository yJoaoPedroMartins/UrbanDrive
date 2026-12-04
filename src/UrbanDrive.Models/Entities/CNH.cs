namespace UrbanDrive.Models.Entities;

/// <summary>
/// Carteira Nacional de Habilitação de um motorista.
/// Sprint 2: parte da composição Motorista–CNH. O construtor é interno,
/// então só o <see cref="Motorista"/> consegue criar uma CNH; ela nasce
/// e deixa de existir junto com o motorista e não é compartilhada.
/// </summary>
public class CNH
{
    /// <summary>Quantidade de dígitos do número de registro da CNH.</summary>
    public const int QuantidadeDigitosNumero = 11;

    private readonly string _numero;
    private readonly CategoriaCNH _categoria;
    private readonly DateOnly _validade;

    /// <summary>Número de registro: exatamente 11 dígitos.</summary>
    public string Numero => _numero;

    /// <summary>Categoria da habilitação.</summary>
    public CategoriaCNH Categoria => _categoria;

    /// <summary>Data de validade (último dia em que a CNH é válida).</summary>
    public DateOnly Validade => _validade;

    internal CNH(string numero, CategoriaCNH categoria, DateOnly validade)
    {
        _numero = ValidarNumero(numero);
        _categoria = ValidarCategoria(categoria);
        _validade = validade;
    }

    /// <summary>Indica se a CNH está vencida na data informada.</summary>
    public bool EstaVencida(DateOnly dataReferencia) => dataReferencia > Validade;

    /// <summary>Indica se a CNH está vencida hoje.</summary>
    public bool EstaVencida() => EstaVencida(DateOnly.FromDateTime(DateTime.Today));

    public override string ToString() =>
        $"CNH {Numero} | Categoria: {Categoria} | Validade: {Validade:dd'/'MM'/'yyyy}";

    private static string ValidarNumero(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentException("O número da CNH não pode ser nulo ou vazio.", nameof(numero));

        var limpo = numero.Trim();
        if (limpo.Length != QuantidadeDigitosNumero || !limpo.All(char.IsAsciiDigit))
            throw new ArgumentException($"O número da CNH deve ter exatamente {QuantidadeDigitosNumero} dígitos.", nameof(numero));

        return limpo;
    }

    private static CategoriaCNH ValidarCategoria(CategoriaCNH categoria)
    {
        if (!Enum.IsDefined(categoria))
            throw new ArgumentOutOfRangeException(nameof(categoria), categoria, "Categoria de CNH inválida.");
        return categoria;
    }
}
