using UrbanDrive.Models.Configuracao;
using UrbanDrive.Models.Entities;
using UrbanDrive.Models.Interfaces;
using UrbanDrive.Models.Services;

namespace UrbanDrive.App;

/// <summary>
/// Demonstração automática do UrbanDrive (Sprints 1 a 4). Roda com <c>dotnet run -- --demo</c>
/// e devolve código 1 se alguma verificação falhar (é o que o CI usa).
/// </summary>
internal static class Demonstracao
{
    public static int Executar()
    {
        int aprovados = 0, total = 0;

        Console.WriteLine("=== UrbanDrive — Sprint 4: demonstração ===\n");

        // ---------------------------------------------------------------------------
        // Parte da Sprint 1 (mantida): criação e validação de Veiculo
        // ---------------------------------------------------------------------------
        Console.WriteLine("--- 1. Criação de objetos válidos (Veiculo) ---");
        var v1 = new VeiculoDeDemonstracao(1, "abc1d23", "Fiat Mobi", 120.50m);
        var v2 = new VeiculoDeDemonstracao(2, "  qwe4r56 ", "  Chevrolet Onix  ");
        Console.WriteLine(v1);
        Console.WriteLine(v2);
        Verificar("Placa normalizada (trim + maiúsculas)", v2.Placa == "QWE4R56");
        Verificar("Modelo com espaços removidos", v2.Modelo == "Chevrolet Onix");
        Verificar("Construtor reduzido aplica diária padrão", v2.ValorBaseDiaria == Veiculo.ValorDiariaPadrao);

        Console.WriteLine("\n--- 2. Validações no construtor (Veiculo) ---");
        ExigirErro<ArgumentException>("Placa nula", () => new VeiculoDeDemonstracao(3, null!, "Gol", 90m));
        ExigirErro<ArgumentException>("Placa vazia", () => new VeiculoDeDemonstracao(3, "", "Gol", 90m));
        ExigirErro<ArgumentException>("Placa só com espaços", () => new VeiculoDeDemonstracao(3, "   ", "Gol", 90m));
        ExigirErro<ArgumentException>("Modelo vazio", () => new VeiculoDeDemonstracao(3, "AAA1A11", "", 90m));
        ExigirErro<ArgumentOutOfRangeException>("Id zero", () => new VeiculoDeDemonstracao(0, "AAA1A11", "Gol", 90m));
        ExigirErro<ArgumentOutOfRangeException>("Id negativo", () => new VeiculoDeDemonstracao(-5, "AAA1A11", "Gol", 90m));
        ExigirErro<ArgumentOutOfRangeException>("Diária zero", () => new VeiculoDeDemonstracao(3, "AAA1A11", "Gol", 0m));
        ExigirErro<ArgumentOutOfRangeException>("Diária negativa", () => new VeiculoDeDemonstracao(3, "AAA1A11", "Gol", -10m));

        Console.WriteLine("\n--- 3. Validações nas propriedades (setters) (Veiculo) ---");
        ExigirErro<ArgumentException>("Alterar placa para vazia", () => v1.Placa = "");
        Verificar("Placa original preservada após falha", v1.Placa == "ABC1D23");
        v1.ValorBaseDiaria = 150m;
        Verificar("Alterar diária para valor válido", v1.ValorBaseDiaria == 150m);
        ExigirErro<ArgumentOutOfRangeException>("Alterar diária para negativa", () => v1.ValorBaseDiaria = -1m);
        Verificar("Diária original preservada após falha", v1.ValorBaseDiaria == 150m);

        // ---------------------------------------------------------------------------
        // Novo na Sprint 2 (PB06): composição Motorista–CNH
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 4. Composição Motorista–CNH ---");
        var validadeMaria = new DateOnly(2030, 12, 31);
        var maria = new Motorista(1, "  Maria Souza  ", "12345678901", CategoriaCNH.B, validadeMaria);
        Console.WriteLine(maria);
        Verificar("Nome do motorista com espaços removidos", maria.Nome == "Maria Souza");
        Verificar("A CNH guarda a validade informada", maria.Cnh.Validade == validadeMaria);
        Verificar("A CNH guarda a categoria informada", maria.Cnh.Categoria == CategoriaCNH.B);
        Verificar("A CNH guarda o número informado", maria.Cnh.Numero == "12345678901");
        Verificar("CNH não tem construtor público (só o Motorista cria)", typeof(CNH).GetConstructors().Length == 0);

        var joao = new Motorista(2, "João Lima", "10987654321", CategoriaCNH.AB, new DateOnly(2020, 1, 1));
        var dataReferencia = new DateOnly(2026, 12, 4);
        Verificar("CNH vigente: pode dirigir", maria.PodeDirigir(dataReferencia));
        Verificar("No último dia de validade ainda pode dirigir", maria.PodeDirigir(validadeMaria));
        Verificar("Um dia depois da validade não pode dirigir", !maria.PodeDirigir(validadeMaria.AddDays(1)));
        Verificar("CNH vencida: não pode dirigir", !joao.PodeDirigir(dataReferencia));
        Verificar("Cada motorista tem a sua própria CNH", !ReferenceEquals(maria.Cnh, joao.Cnh));

        ExigirErro<ArgumentOutOfRangeException>("Motorista com id zero", () => new Motorista(0, "Ana", "12345678901", CategoriaCNH.B, validadeMaria));
        ExigirErro<ArgumentException>("Motorista com nome vazio", () => new Motorista(3, "", "12345678901", CategoriaCNH.B, validadeMaria));
        ExigirErro<ArgumentException>("CNH com 10 dígitos", () => new Motorista(3, "Ana", "1234567890", CategoriaCNH.B, validadeMaria));
        ExigirErro<ArgumentException>("CNH com letras no número", () => new Motorista(3, "Ana", "1234567890A", CategoriaCNH.B, validadeMaria));
        ExigirErro<ArgumentOutOfRangeException>("Categoria de CNH inválida", () => new Motorista(3, "Ana", "12345678901", (CategoriaCNH)99, validadeMaria));

        // ---------------------------------------------------------------------------
        // Novo na Sprint 2 (PB07): agregação Frota–Veiculo
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 5. Agregação Frota–Veiculo ---");
        var v3 = new VeiculoDeDemonstracao(3, "FRO1A01", "Volkswagen Gol", 110m);
        var frota = new Frota("  Frota Centro  ");
        frota.Adicionar(v1);
        frota.Adicionar(v2);
        frota.Adicionar(v3);
        Console.WriteLine(frota);
        foreach (var veiculo in frota.Veiculos)
            Console.WriteLine("  " + veiculo);

        Verificar("Nome da frota com espaços removidos", frota.Nome == "Frota Centro");
        Verificar("A frota tem 3 veículos", frota.Quantidade == 3);
        Verificar("Soma das diárias da frota (150 + 100 + 110)", frota.ValorTotalDiarias() == 360m);
        Verificar("Buscar por placa ignora maiúsculas e espaços", ReferenceEquals(frota.BuscarPorPlaca("  abc1d23 "), v1));
        Verificar("Buscar placa inexistente retorna null", frota.BuscarPorPlaca("ZZZ9Z99") is null);

        ExigirErro<ArgumentNullException>("Adicionar veículo nulo", () => frota.Adicionar(null!));
        ExigirErro<InvalidOperationException>("Adicionar o mesmo veículo duas vezes", () => frota.Adicionar(v1));
        ExigirErro<InvalidOperationException>("Adicionar outro veículo com placa repetida", () => frota.Adicionar(new VeiculoDeDemonstracao(50, "ABC1D23", "Outro modelo")));
        ExigirErro<NotSupportedException>("Alterar a lista exposta (somente leitura)", () => ((ICollection<Veiculo>)frota.Veiculos).Add(v1));
        Verificar("A frota continua com 3 veículos após as falhas", frota.Quantidade == 3);

        Verificar("Remover veículo existente retorna true", frota.Remover(2));
        Verificar("Remover veículo inexistente retorna false", !frota.Remover(99));
        Verificar("A frota ficou com 2 veículos", frota.Quantidade == 2);
        Verificar("O veículo removido continua válido (agregação)", v2.Placa == "QWE4R56" && v2.Modelo == "Chevrolet Onix");
        Verificar("Soma das diárias depois de remover (150 + 110)", frota.ValorTotalDiarias() == 260m);

        // ---------------------------------------------------------------------------
        // Novo na Sprint 2 (PB08): membros estáticos (ConfiguradorSistema)
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 6. Membros estáticos (ConfiguradorSistema) ---");
        ConfiguradorSistema.Reiniciar();
        Verificar("Depois de reiniciar, nenhum veículo foi contado", ConfiguradorSistema.TotalVeiculosCriados == 0);
        Verificar("A taxa de serviço começa em 10%", ConfiguradorSistema.TaxaServico == ConfiguradorSistema.TaxaServicoPadrao);

        _ = new VeiculoDeDemonstracao(60, "CFG1A01", "Fiat Argo");
        _ = new VeiculoDeDemonstracao(61, "CFG2B02", "Jeep Renegade", 180m);
        Console.WriteLine($"Veículos criados: {ConfiguradorSistema.TotalVeiculosCriados}");
        Verificar("Cada veículo criado é contado", ConfiguradorSistema.TotalVeiculosCriados == 2);

        ExigirErro<ArgumentOutOfRangeException>("Criar veículo inválido", () => new VeiculoDeDemonstracao(0, "CFG3C03", "Fiat Uno"));
        Verificar("Veículo inválido não é contado", ConfiguradorSistema.TotalVeiculosCriados == 2);

        ConfiguradorSistema.TaxaServico = 0.15m;
        Verificar("Alterar a taxa para um valor válido (15%)", ConfiguradorSistema.TaxaServico == 0.15m);
        ExigirErro<ArgumentOutOfRangeException>("Taxa maior que 1", () => ConfiguradorSistema.TaxaServico = 1.5m);
        ExigirErro<ArgumentOutOfRangeException>("Taxa negativa", () => ConfiguradorSistema.TaxaServico = -0.1m);
        Verificar("Taxa anterior preservada após falha", ConfiguradorSistema.TaxaServico == 0.15m);

        ConfiguradorSistema.Reiniciar();
        Verificar("Reiniciar volta a taxa ao padrão", ConfiguradorSistema.TaxaServico == ConfiguradorSistema.TaxaServicoPadrao);
        Verificar("Reiniciar zera o contador de veículos", ConfiguradorSistema.TotalVeiculosCriados == 0);

        // ---------------------------------------------------------------------------
        // Novo na Sprint 3 (PB10): herança (Carro e Patinete herdam de Veiculo)
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 7. Herança: Carro e Patinete ---");
        var carro = new Carro(10, "car1a01", "Fiat Argo", 100m, 4);
        var patinete = new Patinete(11, "PAT-001", "Xiaomi M365", 30m, 25);
        var carroSimples = new Carro(12, "CAR2B02", "Chevrolet Onix");
        Console.WriteLine(carro);
        Console.WriteLine(patinete);
        Verificar("Carro herda de Veiculo", typeof(Veiculo).IsAssignableFrom(typeof(Carro)));
        Verificar("Patinete herda de Veiculo", typeof(Veiculo).IsAssignableFrom(typeof(Patinete)));
        Verificar("Patinete é sealed (ninguém herda dele)", typeof(Patinete).IsSealed);
        Verificar("Carro não é sealed (o CarroEletrico herda dele)", !typeof(Carro).IsSealed);
        Verificar("A placa do Carro usa a validação da classe base", carro.Placa == "CAR1A01");
        Verificar("Construtor reduzido do Carro: 4 portas e diária padrão", carroSimples.QuantidadePortas == 4 && carroSimples.ValorBaseDiaria == Veiculo.ValorDiariaPadrao);
        ExigirErro<ArgumentOutOfRangeException>("Carro com 1 porta", () => new Carro(13, "CAR3C03", "Fiat Uno", 100m, 1));
        ExigirErro<ArgumentOutOfRangeException>("Carro com 6 portas", () => new Carro(13, "CAR3C03", "Fiat Uno", 100m, 6));
        ExigirErro<ArgumentOutOfRangeException>("Patinete sem autonomia", () => new Patinete(14, "PAT-009", "Segway", 30m, 0));
        ExigirErro<ArgumentOutOfRangeException>("Carro com diária inválida (validação da base)", () => new Carro(13, "CAR3C03", "Fiat Uno", 0m, 4));

        // ---------------------------------------------------------------------------
        // Novo na Sprint 3 (PB11): sobrescrita de CalcularAluguel
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 8. Sobrescrita: CalcularAluguel ---");
        ConfiguradorSistema.Reiniciar();
        var veiculoComum = new VeiculoDeDemonstracao(15, "VEI1A01", "Volkswagen Gol", 100m);
        Verificar("Veiculo comum, 3 diárias: 100 × 3 × 1,10 = R$ 330,00", veiculoComum.CalcularAluguel(3) == 330m);
        Verificar("Carro, 3 diárias (abaixo de 7): sem desconto, R$ 330,00", carro.CalcularAluguel(3) == 330m);
        Verificar("Carro, 6 diárias: ainda sem desconto, R$ 660,00", carro.CalcularAluguel(6) == 660m);
        Verificar("Carro, 7 diárias: 10% de desconto, R$ 693,00", carro.CalcularAluguel(7) == 693m);
        Verificar("Patinete, 3 diárias: isento da taxa, R$ 90,00", patinete.CalcularAluguel(3) == 90m);

        Veiculo[] todos = { veiculoComum, carro, patinete };
        decimal soma = 0m;
        foreach (var item in todos)
        {
            soma += item.CalcularAluguel(3);
            Console.WriteLine($"  {item.Modelo}: {item.CalcularAluguel(3):C2} por 3 diárias");
        }
        Verificar("Polimorfismo: cada objeto usa a sua regra (330 + 330 + 90)", soma == 750m);

        ConfiguradorSistema.TaxaServico = 0.20m;
        Verificar("Com a taxa em 20%, o Carro de 3 diárias passa a R$ 360,00", carro.CalcularAluguel(3) == 360m);
        Verificar("O Patinete não muda com a taxa", patinete.CalcularAluguel(3) == 90m);
        ConfiguradorSistema.Reiniciar();

        ExigirErro<ArgumentOutOfRangeException>("Veiculo com 0 diárias", () => veiculoComum.CalcularAluguel(0));
        ExigirErro<ArgumentOutOfRangeException>("Carro com diárias negativas", () => carro.CalcularAluguel(-2));
        ExigirErro<ArgumentOutOfRangeException>("Patinete com 0 diárias", () => patinete.CalcularAluguel(0));

        // ---------------------------------------------------------------------------
        // Novo na Sprint 3 (PB12): sobrecarga de RealizarManutencao
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 9. Sobrecarga: RealizarManutencao ---");
        Verificar("Histórico de manutenção começa vazio", carro.HistoricoManutencoes.Count == 0);
        carro.RealizarManutencao();
        carro.RealizarManutencao("  Troca de óleo  ");
        Console.WriteLine($"Manutenções do carro: {string.Join(" | ", carro.HistoricoManutencoes)}");
        Verificar("Sem parâmetro registra o motivo padrão", carro.HistoricoManutencoes[0] == "Revisão geral");
        Verificar("Com motivo registra a descrição (sem espaços nas pontas)", carro.HistoricoManutencoes[1] == "Troca de óleo");
        ExigirErro<ArgumentException>("Manutenção com motivo em branco", () => patinete.RealizarManutencao("   "));
        Verificar("Manutenção inválida não entra no histórico", patinete.HistoricoManutencoes.Count == 0);
        patinete.RealizarManutencao("Troca da bateria");
        Verificar("O Patinete também herda a manutenção", patinete.HistoricoManutencoes.Count == 1);
        Verificar("Cada veículo tem o seu histórico", carro.HistoricoManutencoes.Count == 2);
        ExigirErro<NotSupportedException>("Alterar o histórico por fora (somente leitura)", () => ((ICollection<string>)carro.HistoricoManutencoes).Add("fraude"));

        // ---------------------------------------------------------------------------
        // Novo na Sprint 3 (PB13): Locacao liga Motorista a Veiculo
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 10. Locacao ---");
        var inicioLocacao = new DateOnly(2026, 12, 10);
        var locacaoCarro = new Locacao(1, maria, carro, inicioLocacao, 7);
        var locacaoPatinete = new Locacao(2, maria, patinete, inicioLocacao, 3);
        Console.WriteLine(locacaoCarro);
        Console.WriteLine(locacaoPatinete);
        Verificar("A locação guarda o motorista e o veículo", ReferenceEquals(locacaoCarro.Motorista, maria) && ReferenceEquals(locacaoCarro.Veiculo, carro));
        Verificar("Data de fim = início + diárias", locacaoCarro.DataFim == new DateOnly(2026, 12, 17));
        Verificar("A locação está ativa no primeiro dia", locacaoCarro.EstaAtivaEm(inicioLocacao));
        Verificar("A locação não está ativa no dia da devolução", !locacaoCarro.EstaAtivaEm(locacaoCarro.DataFim));
        Verificar("ValorTotal do Carro, 7 diárias (usa a sobrescrita): R$ 693,00", locacaoCarro.ValorTotal == 693m);
        Verificar("ValorTotal do Patinete, 3 diárias: R$ 90,00", locacaoPatinete.ValorTotal == 90m);
        Verificar("ValorTotal é igual ao CalcularAluguel do veículo", locacaoCarro.ValorTotal == carro.CalcularAluguel(7));
        Verificar("O veículo continua existindo fora da locação (associação)", carro.Placa == "CAR1A01");

        ExigirErro<ArgumentOutOfRangeException>("Locação com id zero", () => new Locacao(0, maria, carro, inicioLocacao, 3));
        ExigirErro<ArgumentNullException>("Locação sem motorista", () => new Locacao(3, null!, carro, inicioLocacao, 3));
        ExigirErro<ArgumentNullException>("Locação sem veículo", () => new Locacao(3, maria, null!, inicioLocacao, 3));
        ExigirErro<ArgumentOutOfRangeException>("Locação com 0 diárias", () => new Locacao(3, maria, carro, inicioLocacao, 0));
        ExigirErro<ArgumentException>("Locação com motorista de CNH vencida", () => new Locacao(3, joao, carro, inicioLocacao, 3));

        // ---------------------------------------------------------------------------
        // Novo na Sprint 4 (PB14): Veiculo abstrata e interface IImprimivel
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 11. Abstração e interface: IImprimivel ---");
        Verificar("Veiculo é abstrata (não pode ser instanciada)", typeof(Veiculo).IsAbstract);
        Verificar("Veiculo, Frota e Locacao implementam IImprimivel",
            typeof(IImprimivel).IsAssignableFrom(typeof(Veiculo))
            && typeof(IImprimivel).IsAssignableFrom(typeof(Frota))
            && typeof(IImprimivel).IsAssignableFrom(typeof(Locacao)));
        Verificar("Carro e Patinete também são IImprimivel (por herança)", carro is IImprimivel && patinete is IImprimivel);

        var imprimiveis = new List<IImprimivel> { carro, patinete, frota, locacaoCarro };
        foreach (IImprimivel item in imprimiveis)
        {
            Console.WriteLine(item.GerarRelatorio());
            Console.WriteLine();
        }
        Verificar("Cada IImprimivel gera o seu relatório pela interface", imprimiveis.All(i => i.GerarRelatorio().StartsWith("=== Relatório")));

        // ---------------------------------------------------------------------------
        // Novo na Sprint 4 (PB15): interface IEletrico e CarroEletrico
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 12. Interface IEletrico: CarroEletrico e Patinete ---");
        var dolphin = new CarroEletrico(20, "ele1c01", "BYD Dolphin", 150m, 5, 40);
        var scooter = new Patinete(21, "PAT-002", "Ninebot Max", 35m, 30, 20);
        Console.WriteLine(dolphin);
        Console.WriteLine(scooter);
        Verificar("CarroEletrico herda de Carro e implementa IEletrico",
            typeof(Carro).IsAssignableFrom(typeof(CarroEletrico)) && typeof(IEletrico).IsAssignableFrom(typeof(CarroEletrico)));
        Verificar("Patinete implementa IEletrico sem herdar de Carro",
            typeof(IEletrico).IsAssignableFrom(typeof(Patinete)) && !typeof(Carro).IsAssignableFrom(typeof(Patinete)));
        Verificar("CarroEletrico é sealed (folha da hierarquia)", typeof(CarroEletrico).IsSealed);
        Verificar("A placa do CarroEletrico usa a validação da classe base", dolphin.Placa == "ELE1C01");
        Verificar("Bateria informada no construtor: 40% e 20%", dolphin.NivelBateria == 40 && scooter.NivelBateria == 20);
        Verificar("Construtor sem bateria começa com 100%", new CarroEletrico(22, "ELE2C02", "Chevrolet Bolt", 120m, 4).NivelBateria == 100);

        var eletricos = new List<IEletrico> { dolphin, scooter };
        foreach (IEletrico eletrico in eletricos)
            eletrico.Recarregar();
        Console.WriteLine($"Depois de recarregar pela interface: {dolphin.NivelBateria}% e {scooter.NivelBateria}%");
        Verificar("Recarregar pela interface leva os dois a 100%", eletricos.All(e => e.NivelBateria == IEletrico.NivelMaximo));
        ExigirErro<ArgumentOutOfRangeException>("CarroEletrico com bateria acima de 100", () => new CarroEletrico(23, "ELE3C03", "Chevrolet Bolt", 120m, 4, 101));
        ExigirErro<ArgumentOutOfRangeException>("Patinete com bateria negativa", () => new Patinete(24, "PAT-003", "Ninebot Max", 35m, 30, -1));

        // ---------------------------------------------------------------------------
        // Novo na Sprint 4: polimorfismo com toda a hierarquia (CarroEletrico usa a regra do Carro)
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 13. Polimorfismo: uma chamada, três preços (7 diárias) ---");
        Veiculo[] todosOsTipos = { carro, dolphin, patinete };
        foreach (Veiculo item in todosOsTipos)
            Console.WriteLine($"  {item.Modelo}: {item.CalcularAluguel(7):C2}");
        Verificar("CarroEletrico usa a regra do Carro: 150 × 7 × 1,10 com 10% de desconto = R$ 1.039,50", dolphin.CalcularAluguel(7) == 1039.50m);
        Verificar("Patinete, 7 diárias: isento da taxa, R$ 210,00", patinete.CalcularAluguel(7) == 210m);
        Verificar("Soma dos três tipos (693 + 1.039,50 + 210)", todosOsTipos.Sum(v => v.CalcularAluguel(7)) == 1942.50m);

        // ---------------------------------------------------------------------------
        // Novo na Sprint 4 (PB16): CadastroService, usado pelo menu de console
        // ---------------------------------------------------------------------------
        Console.WriteLine("\n--- 14. CadastroService (usado pelo menu) ---");
        var cadastro = new CadastroService();
        var carroCadastrado = cadastro.CadastrarCarro("cad1a01", "Fiat Mobi", 100m, 4);
        var patineteCadastrado = cadastro.CadastrarPatinete("PAT-100", "Xiaomi M365", 30m, 25);
        Console.WriteLine(carroCadastrado);
        Console.WriteLine(patineteCadastrado);
        Verificar("Os ids são sequenciais: 1 e 2", carroCadastrado.Id == 1 && patineteCadastrado.Id == 2);
        Verificar("O serviço lista os 2 veículos cadastrados", cadastro.Listar().Count == 2);
        Verificar("Buscar pela placa ignora maiúsculas", ReferenceEquals(cadastro.BuscarPorPlaca("CAD1A01"), carroCadastrado));
        Verificar("Buscar placa inexistente retorna null", cadastro.BuscarPorPlaca("ZZZ9Z99") is null);
        ExigirErro<ArgumentException>("Cadastrar carro com placa vazia", () => cadastro.CadastrarCarro("", "Fiat Mobi", 100m, 4));
        ExigirErro<InvalidOperationException>("Cadastrar carro com placa repetida", () => cadastro.CadastrarCarro("CAD1A01", "Fiat Uno", 90m, 4));
        Verificar("Os erros não adicionaram nada: continuam 2 veículos", cadastro.Quantidade == 2);

        Console.WriteLine($"\n=== Resultado: {aprovados}/{total} verificações aprovadas ===");
        return aprovados == total ? 0 : 1;

        void Verificar(string descricao, bool condicao)
        {
            total++;
            if (condicao) aprovados++;
            Console.WriteLine($"[{(condicao ? "OK" : "FALHA")}] {descricao}");
        }

        void ExigirErro<TEx>(string descricao, Action acao) where TEx : Exception
        {
            total++;
            try
            {
                acao();
                Console.WriteLine($"[FALHA] {descricao}: nenhuma exceção lançada");
            }
            catch (TEx ex)
            {
                aprovados++;
                Console.WriteLine($"[OK] {descricao}: {typeof(TEx).Name} -> {ex.Message.Split('\n')[0]}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FALHA] {descricao}: exceção inesperada {ex.GetType().Name}");
            }
        }
    }
}

// Veiculo agora é abstrata (Sprint 4). Esta classe mínima só existe para a demonstração
// conseguir criar um veículo "genérico", sem regra própria de aluguel.
internal sealed class VeiculoDeDemonstracao : Veiculo
{
    public VeiculoDeDemonstracao(int id, string placa, string modelo, decimal valorBaseDiaria)
        : base(id, placa, modelo, valorBaseDiaria)
    {
    }

    public VeiculoDeDemonstracao(int id, string placa, string modelo)
        : base(id, placa, modelo)
    {
    }
}
