using System.Globalization;
using UrbanDrive.App;

// Garante saída em pt-BR (R$) independentemente da cultura da máquina.
CultureInfo.CurrentCulture = new CultureInfo("pt-BR");
Console.OutputEncoding = System.Text.Encoding.UTF8;

// O CI roda a demonstração automática com: dotnet run -- --demo
if (args.Contains("--demo"))
    return Demonstracao.Executar();

Console.WriteLine("Menu em construção. Use: dotnet run --project src/UrbanDrive.App -- --demo");
return 0;
