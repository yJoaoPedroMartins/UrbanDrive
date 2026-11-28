# Guia de Git — regularização da Sprint 1

Situação inicial: o repositório tem apenas `.gitignore`, `README.md`, `UrbanDrive.sln` e um `.zip` na raiz. Este guia coloca o conteúdo do pacote na estrutura de pastas correta, com cada integrante commitando a própria parte (conforme o planejamento: T01–T03 e T09 com João; T05–T07 com Gabriel; T04, T08 e T10 com Victor).

Regras gerais:

- Use o terminal **Git Bash** (ou outro terminal com `cp`, `mkdir` e `tee`).
- Commits no padrão Conventional Commits, sem acento nas mensagens.
- Nada vai direto para a `main`, exceto o passo 1. Cada branch vira um Pull Request revisado por **outro** integrante.
- Só commite o que você realmente fez e consegue explicar. Se você construir a classe ou os testes por etapas, faça um commit por etapa. Não invente commits que não correspondam ao trabalho.
- Antes de cada commit rode `dotnet build` (e `dotnet test`, quando houver testes).
- Nos comandos abaixo, `PACOTE` é a pasta `UrbanDrive` extraída do arquivo `UrbanDrive-Sprint1-corrigido.zip`. Ajuste o caminho.

## Passo 0 — todos

O dono do repositório (João) adiciona Gabriel e Victor em **Settings → Collaborators**. Depois, cada um:

```bash
git clone https://github.com/yJoaoPedroMartins/UrbanDrive.git
cd UrbanDrive
git config user.name "Seu Nome Completo"
git config user.email "email-da-sua-conta-do-github"
PACOTE="/caminho/para/UrbanDrive"
```

O e-mail precisa ser o da conta do GitHub de cada um, senão os commits não aparecem como contribuição individual.

## Passo 1 — João: estrutura da solução (direto na `main`)

```bash
git rm "UrbanDrive-Sprint1 (1).zip"
git commit -m "chore: remove zip enviado por engano"

mkdir -p src/UrbanDrive.Models src/UrbanDrive.App tests/UrbanDrive.Tests
cp "$PACOTE/src/UrbanDrive.Models/UrbanDrive.Models.csproj" src/UrbanDrive.Models/
cp "$PACOTE/src/UrbanDrive.App/UrbanDrive.App.csproj" src/UrbanDrive.App/
cp "$PACOTE/tests/UrbanDrive.Tests/UrbanDrive.Tests.csproj" tests/UrbanDrive.Tests/
cp "$PACOTE/tests/UrbanDrive.Tests/GlobalUsings.cs" tests/UrbanDrive.Tests/
printf 'Console.WriteLine("UrbanDrive");\n' > src/UrbanDrive.App/Program.cs   # provisório, para a main compilar

dotnet build
git add .
git commit -m "chore: cria solucao e estrutura de pastas"
git push origin main
```

O `Program.cs` provisório será substituído pela demonstração real no passo 4.

## Passo 2 — Gabriel: classe `Veiculo`

```bash
git pull
git checkout -b feature/classe-veiculo

mkdir -p src/UrbanDrive.Models/Entities
cp "$PACOTE/src/UrbanDrive.Models/Entities/Veiculo.cs" src/UrbanDrive.Models/Entities/

dotnet build
git add src/UrbanDrive.Models/Entities/Veiculo.cs
git commit -m "feat: cria classe Veiculo com encapsulamento, construtores e validacoes"
git push -u origin feature/classe-veiculo
```

No GitHub: abrir o Pull Request para `main`. **Victor** revisa e faz o merge.

## Passo 3 — Victor: diagrama e testes (depois do merge do passo 2)

```bash
git checkout main
git pull
git checkout -b feature/testes-veiculo

mkdir -p docs/diagramas docs/evidencias
cp "$PACOTE/docs/diagramas/classes-sprint1.md" docs/diagramas/
git add docs/diagramas/classes-sprint1.md
git commit -m "docs: adiciona diagrama de classes inicial"

cp "$PACOTE/tests/UrbanDrive.Tests/VeiculoTests.cs" tests/UrbanDrive.Tests/
dotnet test
git add tests/UrbanDrive.Tests/VeiculoTests.cs
git commit -m "test: adiciona testes de validacao de Veiculo"

dotnet test 2>&1 | tee docs/evidencias/saida-testes-sprint1.txt
git add docs/evidencias/saida-testes-sprint1.txt
git commit -m "docs: registra evidencias de testes da sprint 1"

git push -u origin feature/testes-veiculo
```

Se algum teste falhar, **não esconda**: anote a falha na seção G do planejamento e corrija com `fix:` em outro commit. Pull Request revisado por **Gabriel**.

## Passo 4 — João: demonstração em console (depois do merge do passo 2)

```bash
git checkout main
git pull
git checkout -b feature/demo-console

cp "$PACOTE/src/UrbanDrive.App/Program.cs" src/UrbanDrive.App/Program.cs
dotnet run --project src/UrbanDrive.App
git add src/UrbanDrive.App/Program.cs
git commit -m "feat: adiciona demonstracao em console"

mkdir -p docs/evidencias
dotnet run --project src/UrbanDrive.App | tee docs/evidencias/saida-demonstracao-sprint1.txt
git add docs/evidencias/saida-demonstracao-sprint1.txt
git commit -m "docs: registra saida da demonstracao da sprint 1"

git push -u origin feature/demo-console
```

Pull Request revisado por **Gabriel**.

## Passo 5 — João: documentação (depois dos merges dos passos 3 e 4)

Antes de commitar, abra `docs/sprints/sprint-1.md` e substitua todos os `[PREENCHER ...]` e `[CONFIRMAR]` pelos dados reais: datas, resultado do `dotnet test`, resultado da demonstração, horas gastas e se os Pull Requests foram revisados.

```bash
git checkout main
git pull
git checkout -b docs/planejamento-sprint-1

mkdir -p docs/sprints
cp "$PACOTE/docs/product-backlog.md" docs/
git add docs/product-backlog.md
git commit -m "docs: adiciona product backlog inicial"

cp "$PACOTE/docs/sprints/sprint-1.md" docs/sprints/
# (edite o arquivo e preencha os campos pendentes antes do add)
git add docs/sprints/sprint-1.md
git commit -m "docs: registra planejamento e resultado da sprint 1"

cp "$PACOTE/README.md" .
cp "$PACOTE/docs/README.md" docs/
cp "$PACOTE/docs/guia-git-sprint1.md" docs/
git add README.md docs/README.md docs/guia-git-sprint1.md
git commit -m "docs: atualiza README e indice da documentacao"

git push -u origin docs/planejamento-sprint-1
```

Pull Request revisado por **Victor**.

## Passo 6 — todos: conferência final

```bash
git checkout main
git pull
dotnet build
dotnet test
git log --oneline --format="%h %an %s"
```

O `git log` deve mostrar os três integrantes com commits no padrão. Esse histórico, junto com os Pull Requests, é a evidência de participação individual.

## Para as próximas sprints

Repetir o fluxo: `git checkout -b feature/nome-da-tarefa` → commits pequenos → Pull Request → revisão de outro integrante → merge na `main` com `dotnet test` passando.
