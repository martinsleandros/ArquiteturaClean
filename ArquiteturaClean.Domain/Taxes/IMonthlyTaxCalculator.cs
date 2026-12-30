namespace ArquiteturaClean.Domain.Taxes;

public interface IMonthlyTaxCalculator
{
    TaxCalculation Calculate(decimal taxableBase, TaxTable table);
}
