using UrbanDrive.Models.Entities;

namespace UrbanDrive.Models.Services;

/// <summary>
/// Regras de cadastro e consulta de veículos, separadas do console (Sprint 4 - PB16).
/// O menu só lê o que a pessoa digitou e chama esta classe; as validações continuam
/// nas próprias entidades (<see cref="Carro"/>, <see cref="Patinete"/>, <see cref="Frota"/>).
/// </summary>
public class CadastroService
{
    private readonly Frota _frota;

    /// <summary>Cria o serviço com uma frota nova e vazia.</summary>
    public CadastroService() : this(new Frota("Frota UrbanDrive"))
    {
    }

    /// <summary>Cria o serviço usando uma frota que já existe.</summary>
    public CadastroService(Frota frota)
    {
        ArgumentNullException.ThrowIfNull(frota);
        _frota = frota;
    }

    /// <summary>Frota usada pelo serviço.</summary>
    public Frota Frota => _frota;

    /// <summary>Quantidade de veículos cadastrados.</summary>
    public int Quantidade => _frota.Quantidade;

    /// <summary>Próximo id livre: o maior id da frota mais um (ou 1 se a frota estiver vazia).</summary>
    public int ProximoId => _frota.Veiculos.Count == 0 ? 1 : _frota.Veiculos.Max(v => v.Id) + 1;

    /// <summary>Cadastra um carro. Dados inválidos ou placa repetida lançam exceção e nada é adicionado.</summary>
    public Carro CadastrarCarro(string placa, string modelo, decimal valorBaseDiaria, int quantidadePortas)
    {
        var carro = new Carro(ProximoId, placa, modelo, valorBaseDiaria, quantidadePortas);
        _frota.Adicionar(carro);
        return carro;
    }

    /// <summary>Cadastra um patinete. Dados inválidos ou código repetido lançam exceção e nada é adicionado.</summary>
    public Patinete CadastrarPatinete(string codigo, string modelo, decimal valorBaseDiaria, int autonomiaKm)
    {
        var patinete = new Patinete(ProximoId, codigo, modelo, valorBaseDiaria, autonomiaKm);
        _frota.Adicionar(patinete);
        return patinete;
    }

    /// <summary>Todos os veículos cadastrados (somente leitura).</summary>
    public IReadOnlyList<Veiculo> Listar() => _frota.Veiculos;

    /// <summary>Busca pela placa (ignora maiúsculas e espaços). Retorna null se não achar.</summary>
    public Veiculo? BuscarPorPlaca(string placa) => _frota.BuscarPorPlaca(placa);
}
