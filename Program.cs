using System.Globalization;
using ArquiteturaClean.Application.Taxes;
using ArquiteturaClean.Domain.Taxes;
using ArquiteturaClean.Infrastructure.Taxes;

var taxTableProvider = new JsonMonthlyTaxTableProvider(
    Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
var calculator = new MonthlyProgressiveTaxCalculator();
var calculateMonthlyTax = new CalculateMonthlyTaxUseCase(taxTableProvider, calculator);

Console.WriteLine("Calculadora de impostos — demonstração educacional");
Console.WriteLine("Exemplo de IRPF mensal usando a tabela configurada.");
Console.Write("Informe a base tributável mensal (R$): ");

var input = Console.ReadLine();
if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.GetCultureInfo("pt-BR"), out var taxableBase) || taxableBase < 0)
{
    Console.Error.WriteLine("Entrada inválida. Informe um valor numérico igual ou maior que zero, por exemplo 3500,00.");
    return 1;
}

var result = calculateMonthlyTax.Execute(new CalculateMonthlyTaxRequest(taxableBase));
var brazilianCulture = CultureInfo.GetCultureInfo("pt-BR");

Console.WriteLine();
Console.WriteLine($"Tabela: {result.TaxTableName}");
Console.WriteLine($"Base tributável: {result.TaxableBase.ToString("C", brazilianCulture)}");
Console.WriteLine($"Alíquota marginal: {result.Rate.ToString("P1", brazilianCulture)}");
Console.WriteLine($"Parcela a deduzir: {result.Deduction.ToString("C", brazilianCulture)}");
Console.WriteLine($"Imposto estimado: {result.TaxAmount.ToString("C", brazilianCulture)}");
Console.WriteLine($"Valor líquido estimado: {result.NetAmount.ToString("C", brazilianCulture)}");
Console.WriteLine();
Console.WriteLine("POC educativa: não considera INSS, deduções, dependentes ou situações individuais. Não substitui orientação profissional.");

return 0;
