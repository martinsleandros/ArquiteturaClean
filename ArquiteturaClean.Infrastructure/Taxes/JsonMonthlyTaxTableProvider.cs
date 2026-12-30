using System.Text.Json;
using ArquiteturaClean.Application.Taxes;
using ArquiteturaClean.Domain.Taxes;

namespace ArquiteturaClean.Infrastructure.Taxes;

public sealed class JsonMonthlyTaxTableProvider(string settingsPath) : IMonthlyTaxTableProvider
{
    public TaxTable GetMonthlyTaxTable()
    {
        using var stream = File.OpenRead(settingsPath);
        var applicationSettings = JsonSerializer.Deserialize<ApplicationSettings>(
            stream,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidOperationException("Não foi possível ler a configuração de impostos.");
        var settings = applicationSettings.IncomeTax?.Monthly2025
            ?? throw new InvalidOperationException("A tabela mensal do imposto não foi configurada.");

        if (string.IsNullOrWhiteSpace(settings.Name) || settings.Brackets is null || settings.Brackets.Count == 0)
        {
            throw new InvalidOperationException("A tabela mensal do imposto não foi configurada corretamente.");
        }

        return new TaxTable(
            settings.Name,
            settings.Brackets.Select(bracket => new TaxBracket(
                bracket.UpperLimit,
                bracket.Rate,
                bracket.Deduction)));
    }

    public sealed class ApplicationSettings
    {
        public IncomeTaxSettings? IncomeTax { get; set; }
    }

    public sealed class IncomeTaxSettings
    {
        public MonthlyTaxTableSettings? Monthly2025 { get; set; }
    }

    public sealed class MonthlyTaxTableSettings
    {
        public string? Name { get; set; }
        public List<BracketSettings>? Brackets { get; set; }
    }

    public sealed class BracketSettings
    {
        public decimal? UpperLimit { get; set; }
        public decimal Rate { get; set; }
        public decimal Deduction { get; set; }
    }
}
