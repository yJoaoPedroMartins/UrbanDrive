# Instalação e execução — UrbanDrive

Este guia leva o projeto do zero até os testes, a demonstração automática e o menu de console rodando, em Windows, macOS ou Linux. A seção 4 é o passo a passo para **apresentar a aplicação funcionando**.

## 1. Pré-requisitos

| Ferramenta | Versão | Para quê |
|------------|--------|----------|
| [.NET SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | 8.0 (qualquer 8.0.x) | Compilar, testar e executar |
| [Git](https://git-scm.com/downloads) | qualquer versão recente | Baixar o código |
| Editor (opcional) | Visual Studio 2022, VS Code com C# Dev Kit ou Rider | Ler e editar o código |

Atenção: instale o **SDK**, não só o *Runtime*. O Runtime executa programas prontos, mas não compila nem roda testes.

### Conferir a instalação

Abra um terminal **novo** (para ele enxergar o `dotnet` recém-instalado) e rode:

```bash
dotnet --version      # deve mostrar 8.0.x
git --version
```

## 2. Baixar o código

```bash
git clone https://github.com/yJoaoPedroMartins/UrbanDrive.git
cd UrbanDrive
```

A branch padrão é a `main`, com a última versão fechada de uma sprint. O trabalho em andamento fica na `validacao`:

```bash
git checkout validacao
```

## 3. Compilar, testar e executar

Sempre a partir da pasta raiz do repositório (onde está o `UrbanDrive.sln`):

```bash
dotnet build                                      # compila os três projetos
dotnet test                                       # roda todos os testes xUnit
dotnet run --project src/UrbanDrive.App           # abre o menu de console
dotnet run --project src/UrbanDrive.App -- --demo # executa a demonstração automática
```

Repare no `--` antes do `--demo`: ele separa as opções do `dotnet` das opções do nosso programa.

O que esperar:

- `dotnet build` termina com **"Compilação com êxito"** / **"Build succeeded"** e 0 erros.
- `dotnet test` mostra o total de testes e **0 com falha**.
- Sem argumentos, o programa abre o **menu de console** (seção 4) e fica esperando você digitar.
- Com `--demo`, imprime as verificações da demonstração e termina com **"Resultado: N/N verificações aprovadas"** e código de saída **0**. Se alguma verificação falhar, retorna **1** (é assim que o CI detecta o problema).

## 4. Apresentando a aplicação funcionando

### 4.1. Antes da apresentação (faça na máquina que vai ser usada)

1. Instale o .NET SDK 8 e confira com `dotnet --version`.
2. **Com internet**, rode uma vez `dotnet restore` e `dotnet build`. Isso baixa os pacotes (por exemplo, o xUnit). Depois disso, a demonstração funciona sem internet.
3. Rode `dotnet test` e anote o total de testes e que nenhum falhou. Esse número vai para o slide de qualidade.
4. Rode `dotnet run --project src/UrbanDrive.App -- --demo` e anote o resultado **"N/N verificações aprovadas"** e os valores calculados.
5. Teste o menu inteiro uma vez (seção 4.3).
6. Deixe **dois terminais** abertos na pasta do projeto, com fonte grande (aumente o zoom do terminal), um para o menu e outro para a demonstração.
7. Tenha prints de cada passo como plano B, caso a máquina falhe.

### 4.2. Dois modos de execução

| Modo | Comando | Para que serve na apresentação |
|------|---------|--------------------------------|
| **Menu de console** | `dotnet run --project src/UrbanDrive.App` | Mostrar o cadastro de veículos, os erros de validação e os relatórios, de forma interativa |
| **Demonstração automática** | `dotnet run --project src/UrbanDrive.App -- --demo` | Mostrar, de uma vez, locação, CNH vencida, preços diferentes por tipo de veículo e o resultado de todas as verificações |

O menu cuida do **cadastro e da consulta da frota**. As regras de **motorista, CNH e locação** aparecem na demonstração automática.

### 4.3. Roteiro do menu (cerca de 1 minuto)

Ao abrir, o menu mostra:

```text
=== UrbanDrive ===
1 - Cadastrar carro
2 - Cadastrar patinete
3 - Listar veículos
4 - Buscar veículo pela placa
5 - Relatório da frota
0 - Sair
```

Digite o número da opção e aperte **Enter**. Use **vírgula** nos valores com centavos (por exemplo, `120,50`).

| Passo | O que digitar | O que mostrar |
|-------|---------------|---------------|
| 1 | Opção `1`; placa `ABC1D23`; modelo `Fiat Mobi`; diária `100,00`; portas `4` | "Carro cadastrado: …" com o id 1 |
| 2 | Opção `2`; código `PAT-001`; modelo `Xiaomi M365`; diária `30,00`; autonomia `25` | "Patinete cadastrado: …" com o id 2 |
| 3 | Opção `1` e deixe a **placa em branco** (só Enter) | Mensagem `Erro: …` e volta ao menu, sem travar e sem cadastrar nada |
| 4 | Opção `1` com a mesma placa `ABC1D23` | Erro de placa duplicada: a frota continua com 2 veículos |
| 5 | Opção `3` | Lista com o carro e o patinete |
| 6 | Opção `4` e placa `PAT-001` | Relatório do patinete |
| 7 | Opção `5` | Relatório da frota: quantidade, soma das diárias-base e o relatório de cada veículo |
| 8 | Opção `0` | "Até logo!" |

Ideia para a fala: o menu só lê o que foi digitado e chama o `CadastroService`; as validações estão nas próprias classes. Por isso um erro mostra a mensagem e o programa continua funcionando.

### 4.4. Roteiro da demonstração automática (cerca de 30 segundos)

```bash
dotnet run --project src/UrbanDrive.App -- --demo
```

Ela imprime, de cima para baixo, cada verificação (herança, polimorfismo, locação, CNH vencida, relatórios) e termina com a linha **"=== Resultado: N/N verificações aprovadas ==="**. Mostre essa última linha, que é a prova de que tudo passou. Valores para conferir na saída: um `Carro` de diária R$ 100,00 por 7 diárias custa **R$ 693,00** (taxa de 10% e depois 10% de desconto de longo prazo), e um `Patinete` de diária R$ 30,00 por 3 diárias custa **R$ 90,00** (isento da taxa de serviço).

### 4.5. Se algo der errado na hora

| Situação | O que fazer |
|----------|-------------|
| O menu não responde | Aperte `Ctrl + C`, rode o comando de novo |
| Acentos ou `R$` aparecem estranhos (Windows) | Rode `chcp 65001` no terminal e abra o programa de novo |
| `dotnet` não é reconhecido | Feche e abra o terminal; confira com `dotnet --version` |
| Falha de rede ao compilar | Os pacotes já foram baixados no passo 2 da seção 4.1; rode com `--no-restore` |
| Qualquer outro problema | Mostre os prints de reserva e siga com a apresentação |

## 5. Estrutura da solução

| Projeto | Tipo | Conteúdo |
|---------|------|----------|
| `src/UrbanDrive.Models` | Biblioteca de classes | Entidades, interfaces e o `CadastroService` (veículos, motorista, frota, locação) |
| `src/UrbanDrive.App` | Aplicação de console | `Menu` interativo e `Demonstracao` automática (`--demo`) |
| `tests/UrbanDrive.Tests` | Testes xUnit | Um arquivo de testes por grupo de classes |

## 6. Integração contínua (CI)

Todo `push` e todo Pull Request para a `main` ou a `validacao` dispara o workflow `.github/workflows/ci.yml` no GitHub Actions, que:

1. instala o .NET 8;
2. compila em modo `Release`;
3. roda todos os testes;
4. executa a demonstração automática, com `--demo`.

O resultado aparece na aba **Actions** do repositório e na lista de verificações de cada Pull Request. Um PR só deve ser mergeado com o CI verde.

Para repetir localmente exatamente o que o CI faz:

```bash
dotnet restore UrbanDrive.sln
dotnet build UrbanDrive.sln --no-restore --configuration Release
dotnet test UrbanDrive.sln --no-build --configuration Release
dotnet run --project src/UrbanDrive.App --no-build --configuration Release -- --demo
```

## 7. Problemas comuns

| Sintoma | Causa provável | Solução |
|---------|----------------|---------|
| `'dotnet' não é reconhecido como um comando` | Terminal aberto antes da instalação, ou SDK não instalado | Feche e abra o terminal; confira com `dotnet --version` |
| `NETSDK1045: o SDK do .NET atual não oferece suporte ao .NET 8.0` | SDK mais antigo que o 8 | Instale o SDK 8.0 |
| `Não foi possível encontrar um projeto para executar` | Comando rodado fora da raiz | Entre na pasta que tem o `UrbanDrive.sln` |
| `dotnet test` não encontra testes | Comando rodado dentro de `src/` | Rode na raiz, ou `dotnet test tests/UrbanDrive.Tests` |
| Erro de restauração de pacotes (NuGet) | Sem internet ou proxy da rede bloqueando | Conecte-se a outra rede ou configure o proxy e rode `dotnet restore` de novo |
| O programa abre o menu em vez da demonstração | Faltou o `--demo` | Use `dotnet run --project src/UrbanDrive.App -- --demo` (com o `--` antes) |

## 8. Fluxo de contribuição

`feature/*` (commits de quem fez o trabalho) → Pull Request para a `validacao`, revisado por **outro** integrante e com CI verde → ao fim de cada sprint, PR `validacao` → `main`. Commits no padrão Conventional Commits, sem acentos (`feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`).
