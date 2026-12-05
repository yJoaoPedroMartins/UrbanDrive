# Pitch final — UrbanDrive

> Modelo de apresentação imaginando o projeto **concluído** (sprints 1 a 4 entregues).
> Duração-alvo: **7 minutos**, 12 slides, com as falas divididas entre os três integrantes.
> Itens entre colchetes, como `[__]`, são números que só existirão no fim do projeto. Preencha com os valores reais, **nunca com estimativas**.
> **Estado em 04/12/2026:** as sprints 1 a 3 estão na `main`; o código e os documentos da Sprint 4 estão na `validacao` (209 testes sem falhas e demonstração com 122 de 122 verificações). Todos os números do deck foram preenchidos com valores reais; falta só o ensaio.

## Identidade visual sugerida

| Elemento | Valor |
|----------|-------|
| Fundo escuro / claro | `#0F1F2E` (asfalto) / `#F5F3EE` (papel) |
| Destaque | `#F2B134` (âmbar, cor de sinalização); em texto sobre fundo claro, `#9A5B00` |
| Títulos | Space Grotesk, 700 |
| Texto | Inter, 400/600 |
| Código | JetBrains Mono |
| Escala de tamanhos | 120 / 72 / 44 / 32 / 24 px (em 1920×1080) |

Regras:
- uma ideia por slide;
- no máximo um bloco de código na apresentação inteira;
- a demonstração ao vivo é o momento mais importante: ensaie e tenha prints de reserva.

## Divisão das falas

| Bloco | Slides | Quem | Tempo |
|-------|--------|------|-------|
| Abertura e problema | 1–3 | Gabriel | 1 min 15 s |
| Demonstração | 4 | João | 1 min 30 s |
| Arquitetura e POO | 5–7 | Victor (5–6) e Gabriel (7) | 1 min 45 s |
| Qualidade e processo | 8–10 | Victor (8) e João (9–10) | 1 min 30 s |
| Equipe e fechamento | 11–12 | Todos / Gabriel | 1 min |

---

## Slide 1 — Capa (fundo escuro)

- **Sobretítulo:** TRABALHO PRÁTICO DE POO · PUC MINAS
- **Marca:** Urban**Drive** ("Drive" em âmbar)
- **Frase:** Carros, elétricos e patinetes numa só frota, com cada regra de negócio no lugar certo.
- **Rodapé:** os três nomes completos

**Gabriel (~20 s):** "Boa tarde. Somos o grupo UrbanDrive. Em sete minutos vamos mostrar um sistema de gestão de mobilidade urbana feito em C# e como cada conceito de orientação a objetos virou uma peça real dele."

## Slide 2 — O problema (fundo claro)

- **Título:** Uma frota urbana não é uma frota só de carros
- **Três cartões:**
  - **Cada veículo, um preço:** carro, carro elétrico e patinete têm regras de cobrança diferentes.
  - **Quem pode dirigir?** Alugar para um motorista com CNH vencida é um risco para a empresa.
  - **Manutenção esquecida:** sem histórico, ninguém sabe quando o veículo foi revisado.

**Gabriel (~30 s):** "Uma empresa de mobilidade hoje mistura tipos de veículo muito diferentes. Se tudo for tratado como 'um veículo genérico', as regras viram uma sequência de *ifs* espalhada pelo código, e é aí que nascem os erros de cobrança e de segurança."

## Slide 3 — A solução (fundo escuro)

- **Título:** UrbanDrive organiza a frota, os motoristas e as locações
- **Quatro cartões com ícone:**
  - **Frota:** cadastro e consulta de carros, elétricos e patinetes.
  - **Motoristas:** CNH validada, com checagem de vencimento na data da locação.
  - **Locação:** o preço é calculado pelo próprio veículo, conforme o tipo.
  - **Relatórios:** qualquer item da frota se imprime da mesma forma.

**Gabriel (~25 s):** "O UrbanDrive resolve isso dando a cada objeto a responsabilidade pela própria regra. O veículo sabe calcular o seu aluguel, o motorista sabe se pode dirigir e a frota sabe o que contém."

## Slide 4 — Demonstração: a jornada de uma locação (fundo claro)

- **Título:** Do cadastro ao relatório em cinco passos
- **Fluxo com setas:**
  1. **Cadastrar veículo:** placa e diária validadas.
  2. **Adicionar à frota:** sem duplicados.
  3. **Cadastrar motorista:** a CNH nasce junto com ele.
  4. **Realizar locação:** CNH conferida e preço calculado.
  5. **Gerar relatório:** uma interface, qualquer objeto.

**João (~1 min 30 s): demonstração ao vivo em dois momentos.**

*Parte 1, no menu de console (~1 min):* `dotnet run --project src/UrbanDrive.App`
1. opção 1: cadastrar um `Carro` (placa `ABC1D23`, modelo `Fiat Mobi`, diária `100,00`, `4` portas);
2. opção 2: cadastrar um `Patinete` (código `PAT-001`, modelo `Xiaomi M365`, diária `30,00`, autonomia `25`);
3. opção 1 com a placa em branco: mostrar a mensagem de erro e que o menu continua funcionando;
4. opção 3 (listar) e opção 5 (relatório da frota).

*Parte 2, demonstração automática (~30 s):* `dotnet run --project src/UrbanDrive.App -- --demo`. Mostrar a locação do carro por 7 dias, a recusa do motorista com CNH vencida e a linha final **"Resultado: 122/122 verificações aprovadas"**.

O menu cobre o cadastro e a consulta de veículos; motorista, CNH e locação aparecem na demonstração automática. Passo a passo completo em `docs/instalacao.md`, seção 4.

*Plano B:* prints de cada passo no slide seguinte oculto.

## Slide 5 — Arquitetura (fundo escuro)

- **Título:** Três famílias de classes, cada uma com seu papel
- **Três colunas:**
  - **Hierarquia**
    `Veiculo` «abstract»
    ├─ `Carro` → `CarroEletrico` «sealed»
    └─ `Patinete` «sealed»
  - **Relacionamentos**
    `Motorista` ◆— `CNH` (composição)
    `Frota` ◇— `Veiculo` (agregação)
    `Locacao` → `Motorista`, `Veiculo` (associação)
  - **Contratos e configuração**
    `IImprimivel` → `GerarRelatorio()`
    `IEletrico` → `Recarregar()`
    `ConfiguradorSistema` «static» → taxas

**Victor (~40 s):** "A estrutura tem três partes: uma hierarquia de veículos com uma classe abstrata na raiz, os relacionamentos entre entidades, onde mostramos composição, agregação e associação, e os contratos, que são as interfaces e as configurações compartilhadas."

> Use aqui o diagrama final de `docs/diagramas/`.

## Slide 6 — Os conceitos de POO no sistema (fundo claro)

| Conceito | Onde aparece no UrbanDrive |
|----------|---------------------------|
| Encapsulamento | Campos privados e propriedades com validação em todas as entidades |
| Composição, agregação e associação | `Motorista`◆`CNH` · `Frota`◇`Veiculo` · `Locacao`→`Motorista` |
| Membros estáticos | `ConfiguradorSistema` com as taxas do sistema |
| Herança e `sealed` | `Carro`, `Patinete`, `CarroEletrico` |
| Sobrescrita e sobrecarga | `CalcularAluguel(dias)` · `RealizarManutencao()` / `(string)` |
| Abstração e interfaces | `Veiculo` abstrata · `IImprimivel` · `IEletrico` |
| Polimorfismo | Uma lista de `Veiculo` calculando preços diferentes |

**Victor (~35 s):** "Todos os conceitos da disciplina aparecem em pelo menos um lugar concreto. Não criamos exemplos artificiais: cada conceito resolve um problema do domínio."

## Slide 7 — Polimorfismo em ação (fundo escuro, com código)

- **Título:** Uma chamada, três preços

```csharp
foreach (Veiculo v in frota.Veiculos)
{
    // O código não sabe o tipo: cada veículo calcula o próprio aluguel
    Console.WriteLine($"{v.Modelo}: {v.CalcularAluguel(7):C}");
}
```

- **Saída** (7 diárias; valores da seção 13 da demonstração, confirmados na execução final com 122 de 122 verificações):
  - Fiat Argo (carro, diária R$ 100,00): R$ 693,00
  - BYD Dolphin (carro elétrico, diária R$ 150,00): R$ 1.039,50
  - Xiaomi M365 (patinete, diária R$ 30,00): R$ 210,00
- **Como cada valor nasce:** o `Carro` cobra diária × dias × (1 + taxa de 10%) e dá 10% de desconto a partir de 7 diárias; o `CarroEletrico` herda essa mesma regra do `Carro` (ele se diferencia pela bateria e por `Recarregar()`, não pelo preço); o `Patinete` é isento da taxa de serviço.

**Gabriel (~30 s):** "Este é o coração do projeto. O laço não tem nenhum *if* de tipo. Se amanhã entrar uma moto, criamos a classe `Moto`, sobrescrevemos `CalcularAluguel` e este código não muda."

## Slide 8 — Qualidade (fundo escuro, números grandes)

- **Título:** Cada regra de negócio tem um teste
- **Três números:**
  - **209** testes automatizados (xUnit), sem falhas (eram 158 ao fim da Sprint 3)
  - **100%** dos PRs com CI verde antes do merge (conferido no GitHub em 04/12/2026: nenhum PR mergeado com CI vermelho)
  - **34** de **48** Pull Requests aprovados por outro integrante (conferido no GitHub em 04/12/2026; o PR #18 e alguns de planejamento entraram sem aprovação formal)
- **Faixa do CI:** push → build → testes → demonstração ✓

**Victor (~30 s):** "Cada push dispara o GitHub Actions, que compila, roda os testes e executa a demonstração. Se algo quebra, o PR fica vermelho e o grupo combinou não mergear até corrigir. Os testes também documentam as regras: CNH vencida, placa vazia, diária negativa."

## Slide 9 — Processo (fundo claro)

- **Título:** Quatro sprints, um incremento por sprint
- **Quatro cartões:**
  - **Sprint 1:** modelagem e encapsulamento (`Veiculo`).
  - **Sprint 2:** relacionamentos e membros estáticos.
  - **Sprint 3:** herança, polimorfismo e locação.
  - **Sprint 4:** abstração, interfaces e menu.
- **Fluxo:** `feature/*` → PR revisado → `validacao` (CI) → `main`

**João (~30 s):** "Trabalhamos com backlog priorizado e sprints. Cada tarefa nasce numa branch própria, passa por revisão de outro integrante e pelo CI na branch de validação, e só então vai para a `main`."

## Slide 10 — O que aprendemos (fundo âmbar, slide de destaque)

- **Título:** O processo também precisou de refatoração
- **Texto:** Na Sprint 1, entregamos tudo de uma vez, sem branches nem revisão. A partir daí, adotamos PRs revisados, CI e planejamento por sprint, e as entregas seguintes ficaram rastreáveis. Na Sprint 3 veio mais uma regra: nada vai direto para a `validacao`; tudo passa por PR.

**João (~30 s):** "Falar disso com honestidade mostra maturidade. A primeira sprint ensinou que código bom sem processo não se sustenta, e corrigimos isso nas seguintes."

## Slide 11 — Equipe (fundo escuro, três colunas)

> Preencher com o que **cada um realmente entregou**: o `git log` e os PRs são a fonte. Abaixo está a divisão planejada.

- **Gabriel Henrique Duarte Ferraz:** CI e fluxo de validação; `Motorista`–`CNH`; `Carro`/`Patinete`; `CalcularAluguel`; `Locacao` e `ValorTotal`; evidências das sprints 1 a 3. *Sprint 4:* `IEletrico`, `CarroEletrico` e `Patinete` elétrico (#26); rascunho do guia de instalação.
- **João Pedro dos Santos Martins:** estrutura da solução; `Veiculo`; demonstração da Sprint 1; `ConfiguradorSistema`; product backlog. *Sprint 4:* `IImprimivel` (#38); `CadastroService` e seus testes (#40); demonstração atrás de `--demo` (#41); menu de console (#42).
- **Victor Bryan Ferreira Lopes:** testes da Sprint 1; `Frota`; `RealizarManutencao`; diagramas das sprints 1 a 3; demonstrações das sprints 2 e 3. *Sprint 4:* `Veiculo` abstrata (#36); testes de `IImprimivel` (#39); diagrama final (#43); guia de instalação final; demonstração e evidências finais (#44).

**Cada um (~10 s):** uma frase sobre a parte que mais gostou de construir.

## Slide 12 — Fechamento (fundo escuro)

- **Título:** UrbanDrive: cada regra no lugar certo
- **Próximos passos possíveis** (fora do escopo da disciplina):
  - persistência em banco de dados;
  - API web para um app de locação;
  - histórico de locações por motorista.
- **Rodapé:** Obrigado! Perguntas? · github.com/yJoaoPedroMartins/UrbanDrive

**Gabriel (~20 s):** "O UrbanDrive mostra que orientação a objetos não é teoria: é a forma de deixar um sistema fácil de mudar. Obrigado, ficamos abertos a perguntas."

---

## Perguntas prováveis da banca (preparar respostas)

| Pergunta | Quem responde | Pontos da resposta |
|----------|---------------|--------------------|
| Por que `Veiculo` só virou abstrata na Sprint 4? | Victor | O enunciado pedia instanciar `Veiculo` na Sprint 1 (decisão D2); os testes migraram para uma subclasse de teste. |
| Qual a diferença entre composição e agregação no código de vocês? | Gabriel | A `CNH` só é criada dentro do `Motorista` (construtor `internal`); a `Frota` recebe veículos que já existem e podem sair dela. |
| Por que `Carro` não é `sealed`? | Gabriel | `CarroEletrico` herda de `Carro`; o `sealed` está nas folhas da hierarquia. |
| Como vocês testam membros estáticos? | João | O paralelismo do xUnit fica desligado na assembly inteira (`DisableTestParallelization`) e cada teste começa e termina com `ConfiguradorSistema.Reiniciar()`. |
| Por que `decimal` e não `double`? | João | Dinheiro exige precisão decimal exata. |
| Como garantem que cada um fez a sua parte? | Todos | Commits individuais, PRs com revisão cruzada e o histórico no GitHub. |
| O `CarroEletrico` não tem preço diferente? | Gabriel | Não: ele herda a regra de aluguel do `Carro`. O que o diferencia é a bateria (`NivelBateria` e `Recarregar()`), que vem da interface `IEletrico`, compartilhada também com o `Patinete`. |
| Por que o menu não cadastra motorista nem faz locação? | João | O escopo do menu (RF10) é cadastrar e consultar veículos. Motorista, CNH e locação têm testes próprios e aparecem na demonstração automática (`--demo`). |
| Como testaram o menu? | João | A lógica foi separada no `CadastroService` e tem 18 testes; o menu só lê e mostra, e foi verificado manualmente pelo roteiro do guia de instalação. |

## Checklist do ensaio

- [ ] Cronometrar: no máximo 7 min sem as perguntas
- [ ] Rodar a demonstração do zero na máquina da apresentação (com .NET 8 instalado)
- [ ] Ter prints de reserva da demonstração
- [ ] Preencher todos os `[__]` com valores reais
- [ ] Conferir se o slide da equipe bate com o `git log`
