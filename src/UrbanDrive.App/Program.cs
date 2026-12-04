using System.Globalization;
using UrbanDrive.App;
using UrbanDrive.Models.Services;

// Garante saída em pt-BR (R$) independentemente da cultura da máquina.
CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
Console.OutputEncoding = System.Text.Encoding.UTF8;

// O CI roda a demonstração automática com: dotnet run -- --demo
if (args.Contains("--demo"))
    return Demonstracao.Executar();

new Menu(new CadastroService()).Executar();
return 0;
