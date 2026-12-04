namespace UrbanDrive.Models.Entities;

/// <summary>
/// Motorista cadastrado no UrbanDrive.
/// Sprint 2: composição Motorista–CNH. O motorista recebe apenas os dados da
/// habilitação e cria a própria <see cref="CNH"/>; nenhuma CNH é recebida
/// pronta de fora nem compartilhada entre motoristas.
/// </summary>
public class Motorista
{
    private int _id;
    private string _nome = string.Empty;
    private readonly CNH _cnh;

    /// <summary>Identificador único do motorista. Deve ser maior que zero.</summary>
    public int Id
    {
        get => _id;
        set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(Id), value, "O identificador deve ser maior que zero.");
            _id = value;
        }
    }

    /// <summary>Nome do motorista. Não pode ser nulo, vazio ou só espaços.</summary>
    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("O nome não pode ser nulo ou vazio.", nameof(Nome));
            _nome = value.Trim();
        }
    }

    /// <summary>Habilitação do motorista (somente leitura; criada pelo próprio motorista).</summary>
    public CNH Cnh => _cnh;

    /// <summary>
    /// Cria o motorista e, junto com ele, a sua CNH.
    /// Se qualquer dado for inválido, nem o motorista nem a CNH são criados.
    /// </summary>
    public Motorista(int id, string nome, string numeroCnh, CategoriaCNH categoriaCnh, DateOnly validadeCnh)
    {
        Id = id;
        Nome = nome;
        _cnh = new CNH(numeroCnh, categoriaCnh, validadeCnh);
    }

    /// <summary>Indica se o motorista pode dirigir na data informada (CNH não vencida).</summary>
    public bool PodeDirigir(DateOnly dataReferencia) => !Cnh.EstaVencida(dataReferencia);

    public override string ToString() => $"Motorista #{Id} | Nome: {Nome} | {Cnh}";
}
