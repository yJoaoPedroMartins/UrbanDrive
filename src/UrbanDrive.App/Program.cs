using System.Globalization;
using UrbanDrive.Models.Configuracao;
using UrbanDrive.Models.Entities;

// Garante saída em pt-BR (R$) independentemente da cultura da máquina.
CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
Console.OutputEncoding = System.Text.Encoding.UTF8;

int aprovados = 0, total = 0;

Console.WriteLine("=== UrbanDrive — Sprint 2: demonstração ===\n");

// ---------------------------------------------------------------------------
// Parte da Sprint 1 (mantida): criação e validação de Veiculo
// ---------------------------------------------------------------------------
Console.WriteLine("--- 1. Criação de objetos válidos (Veiculo) ---");
var v1 = new Veiculo(1, "abc1d23", "Fiat Mobi", 120.50m);
var v2 = new Veiculo(2, "  qwe4r56 ", "  Chevrolet Onix  ");
Console.WriteLine(v1);
Console.WriteLine(v2);
Verificar("Placa normalizada (trim + maiúsculas)", v2.Placa == "QWE4R56");
Verificar("Modelo com espaços removidos", v2.Modelo == "Chevrolet Onix");
Verificar("Construtor reduzido aplica diária padrão", v2.ValorBaseDiaria == Veiculo.ValorDiariaPadrao);

Console.WriteLine("\n--- 2. Validações no construtor (Veiculo) ---");
ExigirErro<ArgumentException>("Placa nula", () => new Veiculo(3, null!, "Gol", 90m));
ExigirErro<ArgumentException>("Placa vazia", () => new Veiculo(3, "", "Gol", 90m));
ExigirErro<ArgumentException>("Placa só com espaços", () => new Veiculo(3, "   ", "Gol", 90m));
ExigirErro<ArgumentException>("Modelo vazio", () => new Veiculo(3, "AAA1A11", "", 90m));
ExigirErro<ArgumentOutOfRangeException>("Id zero", () => new Veiculo(0, "AAA1A11", "Gol", 90m));
ExigirErro<ArgumentOutOfRangeException>("Id negativo", () => new Veiculo(-5, "AAA1A11", "Gol", 90m));
ExigirErro<ArgumentOutOfRangeException>("Diária zero", () => new Veiculo(3, "AAA1A11", "Gol", 0m));
ExigirErro<ArgumentOutOfRangeException>("Diária negativa", () => new Veiculo(3, "AAA1A11", "Gol", -10m));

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
Verificar("A CNH foi criada junto com o motorista", maria.Cnh is not null);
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
var v3 = new Veiculo(3, "FRO1A01", "Volkswagen Gol", 110m);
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
ExigirErro<InvalidOperationException>("Adicionar outro veículo com placa repetida", () => frota.Adicionar(new Veiculo(50, "ABC1D23", "Outro modelo")));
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

_ = new Veiculo(60, "CFG1A01", "Fiat Argo");
_ = new Veiculo(61, "CFG2B02", "Jeep Renegade", 180m);
Console.WriteLine($"Veículos criados: {ConfiguradorSistema.TotalVeiculosCriados}");
Verificar("Cada veículo criado é contado", ConfiguradorSistema.TotalVeiculosCriados == 2);

ExigirErro<ArgumentOutOfRangeException>("Criar veículo inválido", () => new Veiculo(0, "CFG3C03", "Fiat Uno"));
Verificar("Veículo inválido não é contado", ConfiguradorSistema.TotalVeiculosCriados == 2);

ConfiguradorSistema.TaxaServico = 0.15m;
Verificar("Alterar a taxa para um valor válido (15%)", ConfiguradorSistema.TaxaServico == 0.15m);
ExigirErro<ArgumentOutOfRangeException>("Taxa maior que 1", () => ConfiguradorSistema.TaxaServico = 1.5m);
ExigirErro<ArgumentOutOfRangeException>("Taxa negativa", () => ConfiguradorSistema.TaxaServico = -0.1m);
Verificar("Taxa anterior preservada após falha", ConfiguradorSistema.TaxaServico == 0.15m);

ConfiguradorSistema.Reiniciar();
Verificar("Reiniciar volta a taxa ao padrão", ConfiguradorSistema.TaxaServico == ConfiguradorSistema.TaxaServicoPadrao);
Verificar("Reiniciar zera o contador de veículos", ConfiguradorSistema.TotalVeiculosCriados == 0);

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
