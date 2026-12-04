using UrbanDrive.Models.Interfaces;

namespace UrbanDrive.Models.Entities;

/// <summary>
/// Frota de veículos administrada pelo sistema.
/// Sprint 2: AGREGAÇÃO com Veiculo. A frota guarda referências para veículos
/// criados fora dela. Remover um veículo da frota NÃO destrói o veículo,
/// e o mesmo veículo pode ser colocado em outra frota.
/// </summary>
public class Frota : IImprimivel
{
    private string _nome = string.Empty;
    private readonly List<Veiculo> _veiculos = new();

    /// <summary>Nome da frota. Não pode ser nulo, vazio ou só espaços.</summary>
    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("O nome da frota não pode ser nulo ou vazio.", nameof(Nome));
            _nome = value.Trim();
        }
    }

    /// <summary>Veículos da frota (somente leitura: para alterar, use Adicionar e Remover).</summary>
    public IReadOnlyList<Veiculo> Veiculos => _veiculos.AsReadOnly();

    /// <summary>Quantidade de veículos na frota.</summary>
    public int Quantidade => _veiculos.Count;

    public Frota(string nome)
    {
        Nome = nome;
    }

    /// <summary>Adiciona um veículo. Não aceita nulo, id repetido nem placa repetida.</summary>
    public void Adicionar(Veiculo veiculo)
    {
        if (veiculo is null)
            throw new ArgumentNullException(nameof(veiculo));

        if (_veiculos.Any(v => v.Id == veiculo.Id))
            throw new InvalidOperationException($"Já existe um veículo com o id {veiculo.Id} na frota.");

        if (_veiculos.Any(v => v.Placa == veiculo.Placa))
            throw new InvalidOperationException($"Já existe um veículo com a placa {veiculo.Placa} na frota.");

        _veiculos.Add(veiculo);
    }

    /// <summary>Remove o veículo com o id informado. Retorna false se ele não estiver na frota.</summary>
    public bool Remover(int id)
    {
        var veiculo = _veiculos.FirstOrDefault(v => v.Id == id);
        if (veiculo is null)
            return false;

        return _veiculos.Remove(veiculo);
    }

    /// <summary>Busca um veículo pela placa (ignora maiúsculas e espaços). Retorna null se não achar.</summary>
    public Veiculo? BuscarPorPlaca(string placa)
    {
        if (string.IsNullOrWhiteSpace(placa))
            return null;

        var placaNormalizada = placa.Trim().ToUpperInvariant();
        return _veiculos.FirstOrDefault(v => v.Placa == placaNormalizada);
    }

    /// <summary>Soma das diárias-base de todos os veículos da frota.</summary>
    public decimal ValorTotalDiarias() => _veiculos.Sum(v => v.ValorBaseDiaria);

    /// <summary>
    /// Relatório da frota (Sprint 4 - PB14): nome, quantidade, soma das diárias-base
    /// e o relatório de cada veículo (cada um pelo seu <c>GerarRelatorio</c>).
    /// </summary>
    public string GerarRelatorio()
    {
        var linhas = new List<string>
        {
            $"=== Relatório da frota: {Nome} ===",
            $"Veículos: {Quantidade}",
            $"Soma das diárias-base: {ValorTotalDiarias():C2}"
        };

        if (_veiculos.Count == 0)
            linhas.Add("Nenhum veículo na frota.");

        foreach (var veiculo in _veiculos)
        {
            linhas.Add(string.Empty);
            linhas.Add(veiculo.GerarRelatorio());
        }

        return string.Join(Environment.NewLine, linhas);
    }

    public override string ToString() => $"Frota {Nome} ({Quantidade} veículo(s))";
}
