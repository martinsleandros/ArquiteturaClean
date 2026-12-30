# Calculadora de impostos — Clean Architecture POC

Prova de conceito de console em .NET 10. O exemplo estima o IRPF mensal a partir da base tributável informada, com uma tabela progressiva configurável. A intenção principal é demonstrar a separação de responsabilidades e a direção das dependências da Clean Architecture.

## Projetos

- **ArquiteturaClean.Domain** — modelo e regras centrais: tabela, faixas e cálculo progressivo. Não depende dos outros projetos.
- **ArquiteturaClean.Application** — caso de uso, contratos de entrada/saída e porta para a tabela tributária. Depende apenas do Domain.
- **ArquiteturaClean.Infrastructure** — adaptador que carrega a tabela configurada em JSON e implementa a porta da Application.
- **ArquiteturaClean** — aplicativo de console e composition root, que conecta as implementações às abstrações.
- **ArquiteturaClean.Tests** — testes unitários de domínio e aplicação.

Direção das dependências: `Application → Domain`, `Infrastructure → Application/Domain`, `Console → Application/Domain/Infrastructure`.

## Executar

Abra `ArquiteturaClean.slnx` no Visual Studio ou execute:

```powershell
dotnet run --project ArquiteturaClean.csproj
dotnet test ArquiteturaClean.Tests\ArquiteturaClean.Tests.csproj
```

Informe a base tributável mensal quando solicitada (por exemplo, `3500,00`). A tabela didática de IRPF mensal 2025 pode ser alterada em `appsettings.json`. O cálculo aplica `máximo(0, base × alíquota − parcela a deduzir)` e arredonda o imposto para centavos.

> A tabela é um exemplo de POC e não deve ser considerada legislação atual ou cálculo fiscal oficial. O programa não calcula INSS, dependentes, deduções, isenções ou ajustes anuais. Valide regras e valores com fonte oficial e profissional qualificado antes de uso real.

## Princípios e padrões demonstrados

- **Responsabilidade única (SRP):** domínio calcula, aplicação coordena, infraestrutura obtém dados e console lida com interação.
- **Inversão de dependência (DIP):** o caso de uso depende das interfaces do domínio/aplicação, não do adaptador JSON.
- **Strategy:** `IMonthlyTaxCalculator` permite trocar o algoritmo tributário sem alterar o caso de uso.
- **Repository/Provider (porta e adaptador):** `IMonthlyTaxTableProvider` abstrai a origem da tabela, implementada pela infraestrutura JSON.
- **Composition root:** `Program.cs` conecta implementações concretas às abstrações.
