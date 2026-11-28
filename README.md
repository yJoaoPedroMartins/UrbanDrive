# UrbanDrive

Sistema de gestão de mobilidade urbana (aluguel de veículos, patinetes e frotas) em C#, aplicação de console. Trabalho prático de POO — PUC Minas.

## Integrantes

- Gabriel Henrique Duarte Ferraz
- João Pedro dos Santos Martins
- Victor Bryan Ferreira Lopes

## Requisitos

- .NET SDK 8.0

## Como executar

Na pasta raiz do repositório:

```bash
dotnet build                                 # compila a solução
dotnet run --project src/UrbanDrive.App      # demonstração da Sprint 1
dotnet test                                  # testes xUnit
```

## Estrutura do projeto

```text
UrbanDrive/
├── src/
│   ├── UrbanDrive.Models/        # entidades (Entities/Veiculo.cs)
│   └── UrbanDrive.App/           # aplicação de console (Program.cs)
├── tests/
│   └── UrbanDrive.Tests/         # testes automatizados (xUnit)
├── docs/
│   ├── product-backlog.md        # Product Backlog (atualizado a cada sprint)
│   ├── sprints/                  # planejamento e resultado de cada sprint
│   ├── diagramas/                # diagramas de classes
│   └── evidencias/               # saídas da demonstração e dos testes
├── .gitignore
└── README.md
```

## Andamento das sprints

| Sprint | Tema | Situação |
|--------|------|----------|
| 1 | Modelagem inicial e encapsulamento | Concluída (ver [planejamento](docs/sprints/sprint-1.md)) |
| 2 | Relacionamentos e membros estáticos | Em andamento |
| 3 | Herança, polimorfismo e especialização | Pendente |
| 4 | Abstração, interfaces e consolidação | Pendente |

## Convenções do grupo

- Commits no padrão Conventional Commits (`feat:`, `fix:`, `docs:`, `refactor:`, `test:`, `chore:`).
- A `main` mantém sempre uma versão que compila; o trabalho é feito em branches (`feature/...`, `fix/...`, `docs/...`) e integrado por Pull Request com revisão de outro integrante.
