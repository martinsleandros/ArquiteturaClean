using ArquiteturaClean.Domain.Taxes;
using Xunit;

namespace ArquiteturaClean.Tests.Taxes;

public sealed class MonthlyProgressiveTaxCalculatorTests
{
    private static readonly TaxTable Table = new(
        "Tabela de teste",
        [
            new TaxBracket(2_428.80m, 0m, 0m),
            new TaxBracket(2_826.65m, 0.075m, 182.16m),
            new TaxBracket(3_751.05m, 0.15m, 394.16m),
            new TaxBracket(4_664.68m, 0.225m, 675.49m),
            new TaxBracket(null, 0.275m, 908.73m)
        ]);

    private readonly MonthlyProgressiveTaxCalculator _calculator = new();

    [Theory]
    [InlineData(2_428.80, 0, 0)]
    [InlineData(2_500, 0.075, 5.34)]
    [InlineData(3_000, 0.15, 55.84)]
    [InlineData(4_000, 0.225, 224.51)]
    [InlineData(5_000, 0.275, 466.27)]
    public void Calculate_UsesConfiguredBracketAndDeduction(decimal taxableBase, decimal rate, decimal expectedTax)
    {
        var result = _calculator.Calculate(taxableBase, Table);

        Assert.Equal(rate, result.Rate);
        Assert.Equal(expectedTax, result.TaxAmount);
        Assert.Equal(taxableBase - expectedTax, result.NetAmount);
        Assert.Equal("Tabela de teste", result.TaxTableName);
    }

    [Fact]
    public void Calculate_RejectsNegativeTaxableBase()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _calculator.Calculate(-0.01m, Table));
    }
}
