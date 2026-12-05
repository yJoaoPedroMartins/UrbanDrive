# UrbanDrive

Sistema de gestão de mobilidade urbana (aluguel de veículos, patinetes e frotas) em C#, aplicação de console. Trabalho prático de POO — PUC Minas.

Cadastra carros, carros elétricos e patinetes numa frota, valida motoristas pela CNH, calcula o aluguel de cada tipo de veículo pela regra própria dele e gera relatórios de qualquer item da frota pela mesma interface.

## Integrantes

- Gabriel Henrique Duarte Ferraz
- João Pedro dos Santos Martins
- Victor Bryan Ferreira Lopes

## Requisitos

- .NET SDK 8.0 (guia completo em [docs/instalacao.md](docs/instalacao.md))

## Como executar

Na pasta raiz do repositório:

```bash
dotnet build                                       # compila a solução
dotnet test                                        # roda os testes xUnit
dotnet run --project src/UrbanDrive.App            # abre o menu de console
dotnet run --project src/UrbanDrive.App -- --demo  # executa a demonstração automática
```

O menu permite cadastrar carros e patinetes, listar, buscar pela placa e gerar o relatório da frota. A demonstração automática mostra todas as regras do sistema (herança, polimorfismo, locação, CNH vencida, interfaces) e termina com o resultado das verificações.

## Estrutura do projeto

```text
UrbanDrive/
├── src/
│   ├── UrbanDrive.Models/        # entidades, interfaces e serviços do domínio
│   └── UrbanDrive.App/           # menu de console e demonstração automática
├── tests/
│   └── UrbanDrive.Tests/         # testes automatizados (xUnit)
├── docs/
│   ├── product-backlog.md        # Product Backlog
│   ├── sprints/                  # planejamento, resultado e retrospectiva de cada sprint
│   ├── diagramas/                # diagramas de classes
│   ├── evidencias/               # saídas da demonstração e dos testes
│   ├── apresentacao/             # roteiro do pitch final
│   ├── instalacao.md             # instalação, execução e roteiro de apresentação
│   └── relatorio-final.md        # requisitos → classes → testes e conceitos de POO
├── .github/workflows/ci.yml      # integração contínua (build, testes e demonstração)
├── .gitignore
└── README.md
```

## Andamento das sprints

| Sprint | Tema | Situação |
|--------|------|----------|
| 1 | Modelagem inicial e encapsulamento | Concluída ([resultado](docs/sprints/sprint-1.md)) |
| 2 | Relacionamentos e membros estáticos | Concluída ([resultado](docs/sprints/sprint-2.md)) |
| 3 | Herança, polimorfismo e locação | Concluída ([resultado](docs/sprints/sprint-3.md)) |
| 4 | Abstração, interfaces e menu | Concluída ([resultado](docs/sprints/sprint-4.md)) |

Ao fim da Sprint 4: **209 testes** automatizados sem falhas e demonstração com **122 de 122** verificações aprovadas. O relatório final está em [docs/relatorio-final.md](docs/relatorio-final.md).

## Convenções do grupo

- Commits no padrão Conventional Commits (`feat:`, `fix:`, `docs:`, `refactor:`, `test:`, `chore:`).
- A `main` mantém sempre uma versão que compila; o trabalho é feito em branches (`feature/...`, `fix/...`, `docs/...`), integrado na `validacao` por Pull Request com revisão de outro integrante e CI verde, e levado para a `main` ao fim de cada sprint.
