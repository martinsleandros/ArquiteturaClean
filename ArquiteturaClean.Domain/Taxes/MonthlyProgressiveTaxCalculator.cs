namespace ArquiteturaClean.Domain.Taxes;

public sealed class MonthlyProgressiveTaxCalculator : IMonthlyTaxCalculator
{
    public TaxCalculation Calculate(decimal taxableBase, TaxTable table)
    {
        ArgumentNullException.ThrowIfNull(table);

        var bracket = table.FindBracket(taxableBase);
        var tax = Math.Max(0m, decimal.Round(
            taxableBase * bracket.Rate - bracket.Deduction,
            2,
            MidpointRounding.AwayFromZero));

        return new TaxCalculation(
            taxableBase,
            bracket.Rate,
            bracket.Deduction,
            tax,
            taxableBase - tax,
            table.Name);
    }
}
