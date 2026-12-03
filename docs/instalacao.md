# Instalação e execução — UrbanDrive

> **Rascunho (PB17, T12 da Sprint 4).** As seções marcadas com _(Sprint 4)_ serão completadas quando o menu de console (PB16) estiver pronto.

Este guia leva o projeto do zero até os testes e a demonstração rodando, em Windows, macOS ou Linux.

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
dotnet build                               # compila os três projetos
dotnet test                                # roda todos os testes xUnit
dotnet run --project src/UrbanDrive.App    # executa a demonstração em console
```

O que esperar:

- `dotnet build` termina com **"Compilação com êxito"** / **"Build succeeded"** e 0 erros.
- `dotnet test` mostra o total de testes e **0 com falha**.
- A demonstração imprime as verificações de cada sprint e termina com código de saída **0**. Se alguma verificação falhar, ela retorna **1** (é assim que o CI detecta o problema).

### Menu de console _(Sprint 4)_

A completar com a PB16: como abrir o menu interativo e como rodar a demonstração automática (`dotnet run --project src/UrbanDrive.App -- --demo`).

## 4. Estrutura da solução

| Projeto | Tipo | Conteúdo |
|---------|------|----------|
| `src/UrbanDrive.Models` | Biblioteca de classes | Entidades e interfaces do domínio (veículos, motorista, frota, locação) |
| `src/UrbanDrive.App` | Aplicação de console | Demonstração (e, na Sprint 4, o menu) |
| `tests/UrbanDrive.Tests` | Testes xUnit | Um arquivo de testes por grupo de classes |

## 5. Integração contínua (CI)

Todo `push` e todo Pull Request para a `main` ou a `validacao` dispara o workflow `.github/workflows/ci.yml` no GitHub Actions, que:

1. instala o .NET 8;
2. compila em modo `Release`;
3. roda todos os testes;
4. executa a demonstração em console.

O resultado aparece na aba **Actions** do repositório e na lista de verificações de cada Pull Request. Um PR só deve ser mergeado com o CI verde.

Para repetir localmente exatamente o que o CI faz:

```bash
dotnet restore UrbanDrive.sln
dotnet build UrbanDrive.sln --no-restore --configuration Release
dotnet test UrbanDrive.sln --no-build --configuration Release
dotnet run --project src/UrbanDrive.App --no-build --configuration Release
```

## 6. Problemas comuns

| Sintoma | Causa provável | Solução |
|---------|----------------|---------|
| `'dotnet' não é reconhecido como um comando` | Terminal aberto antes da instalação, ou SDK não instalado | Feche e abra o terminal; confira com `dotnet --version` |
| `NETSDK1045: o SDK do .NET atual não oferece suporte ao .NET 8.0` | SDK mais antigo que o 8 | Instale o SDK 8.0 |
| `Não foi possível encontrar um projeto para executar` | Comando rodado fora da raiz | Entre na pasta que tem o `UrbanDrive.sln` |
| `dotnet test` não encontra testes | Comando rodado dentro de `src/` | Rode na raiz, ou `dotnet test tests/UrbanDrive.Tests` |
| Erro de restauração de pacotes (NuGet) | Sem internet ou proxy da rede bloqueando | Conecte-se a outra rede ou configure o proxy e rode `dotnet restore` de novo |

## 7. Fluxo de contribuição

`feature/*` (commits de quem fez o trabalho) → Pull Request para a `validacao`, revisado por **outro** integrante e com CI verde → ao fim de cada sprint, PR `validacao` → `main`. Commits no padrão Conventional Commits, sem acentos (`feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`).
