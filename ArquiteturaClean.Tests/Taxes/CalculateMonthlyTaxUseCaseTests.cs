using ArquiteturaClean.Application.Taxes;
using ArquiteturaClean.Domain.Taxes;
using Xunit;

namespace ArquiteturaClean.Tests.Taxes;

public sealed class CalculateMonthlyTaxUseCaseTests
{
    [Fact]
    public void Execute_UsesProviderAndReturnsCalculation()
    {
        var table = new TaxTable("Tabela de teste", [new TaxBracket(null, 0.1m, 0m)]);
        var useCase = new CalculateMonthlyTaxUseCase(
            new StubTaxTableProvider(table),
            new MonthlyProgressiveTaxCalculator());

        var result = useCase.Execute(new CalculateMonthlyTaxRequest(1_000m));

        Assert.Equal(100m, result.TaxAmount);
        Assert.Equal(900m, result.NetAmount);
        Assert.Equal("Tabela de teste", result.TaxTableName);
    }

    [Fact]
    public void Execute_RejectsNegativeTaxableBase()
    {
        var useCase = new CalculateMonthlyTaxUseCase(
            new StubTaxTableProvider(new TaxTable("Tabela", [new TaxBracket(null, 0m, 0m)])),
            new MonthlyProgressiveTaxCalculator());

        Assert.Throws<ArgumentOutOfRangeException>(
            () => useCase.Execute(new CalculateMonthlyTaxRequest(-1m)));
    }

    private sealed class StubTaxTableProvider(TaxTable table) : IMonthlyTaxTableProvider
    {
        public TaxTable GetMonthlyTaxTable() => table;
    }
}
