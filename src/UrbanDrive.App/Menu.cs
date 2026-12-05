using System.Globalization;
using UrbanDrive.Models.Services;

namespace UrbanDrive.App;

/// <summary>
/// Menu de console do UrbanDrive (Sprint 4 - PB16, T08).
/// Só cuida de ler o que a pessoa digita e de mostrar resultados; as regras ficam no
/// <see cref="CadastroService"/> e nas entidades. Entrada inválida mostra a mensagem do erro
/// e volta ao menu, sem encerrar o programa.
/// </summary>
internal sealed class Menu
{
    private readonly CadastroService _cadastro;

    public Menu(CadastroService cadastro)
    {
        ArgumentNullException.ThrowIfNull(cadastro);
        _cadastro = cadastro;
    }

    /// <summary>Repete o menu até a pessoa escolher sair (ou até acabar a entrada).</summary>
    public void Executar()
    {
        while (true)
        {
            MostrarOpcoes();
            string? opcao = Console.ReadLine()?.Trim();

            // null = a entrada acabou (ex.: o programa foi executado sem teclado): sai sem travar.
            if (opcao is null || opcao == "0")
            {
                Console.WriteLine("Até logo!");
                return;
            }

            try
            {
                ExecutarOpcao(opcao);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or FormatException)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }
    }

    private static void MostrarOpcoes()
    {
        Console.WriteLine();
        Console.WriteLine("=== UrbanDrive ===");
        Console.WriteLine("1 - Cadastrar carro");
        Console.WriteLine("2 - Cadastrar patinete");
        Console.WriteLine("3 - Listar veículos");
        Console.WriteLine("4 - Buscar veículo pela placa");
        Console.WriteLine("5 - Relatório da frota");
        Console.WriteLine("0 - Sair");
        Console.Write("Escolha uma opção: ");
    }

    private void ExecutarOpcao(string opcao)
    {
        switch (opcao)
        {
            case "1":
                CadastrarCarro();
                break;
            case "2":
                CadastrarPatinete();
                break;
            case "3":
                ListarVeiculos();
                break;
            case "4":
                BuscarPorPlaca();
                break;
            case "5":
                Console.WriteLine(_cadastro.Frota.GerarRelatorio());
                break;
            default:
                Console.WriteLine("Opção inválida. Escolha um número do menu.");
                break;
        }
    }

    private void CadastrarCarro()
    {
        string placa = LerTexto("Placa");
        string modelo = LerTexto("Modelo");
        decimal diaria = LerDecimal("Valor da diária (ex.: 120,50)");
        int portas = LerInteiro("Quantidade de portas (2 a 5)");

        var carro = _cadastro.CadastrarCarro(placa, modelo, diaria, portas);
        Console.WriteLine($"Carro cadastrado: {carro}");
    }

    private void CadastrarPatinete()
    {
        string codigo = LerTexto("Código do patinete (ex.: PAT-001)");
        string modelo = LerTexto("Modelo");
        decimal diaria = LerDecimal("Valor da diária (ex.: 30,00)");
        int autonomia = LerInteiro("Autonomia em km");

        var patinete = _cadastro.CadastrarPatinete(codigo, modelo, diaria, autonomia);
        Console.WriteLine($"Patinete cadastrado: {patinete}");
    }

    private void ListarVeiculos()
    {
        var veiculos = _cadastro.Listar();
        if (veiculos.Count == 0)
        {
            Console.WriteLine("Nenhum veículo cadastrado.");
            return;
        }

        foreach (var veiculo in veiculos)
            Console.WriteLine(veiculo);
    }

    private void BuscarPorPlaca()
    {
        string placa = LerTexto("Placa");
        var veiculo = _cadastro.BuscarPorPlaca(placa);

        if (veiculo is null)
            Console.WriteLine("Veículo não encontrado.");
        else
            Console.WriteLine(veiculo.GerarRelatorio());
    }

    // ---- Leitura de dados ----

    private static string LerTexto(string pergunta)
    {
        Console.Write($"{pergunta}: ");
        return Console.ReadLine() ?? string.Empty;
    }

    private static int LerInteiro(string pergunta)
    {
        string texto = LerTexto(pergunta);
        if (!int.TryParse(texto, NumberStyles.Integer, CultureInfo.CurrentCulture, out int valor))
            throw new FormatException($"\"{texto}\" não é um número inteiro válido.");
        return valor;
    }

    private static decimal LerDecimal(string pergunta)
    {
        string texto = LerTexto(pergunta);
        if (!decimal.TryParse(texto, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal valor))
            throw new FormatException($"\"{texto}\" não é um valor numérico válido.");
        return valor;
    }
}
