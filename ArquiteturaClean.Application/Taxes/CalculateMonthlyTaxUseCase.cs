using ArquiteturaClean.Domain.Taxes;

namespace ArquiteturaClean.Application.Taxes;

public sealed class CalculateMonthlyTaxUseCase(
    IMonthlyTaxTableProvider taxTableProvider,
    IMonthlyTaxCalculator calculator)
{
    public CalculateMonthlyTaxResult Execute(CalculateMonthlyTaxRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentOutOfRangeException.ThrowIfNegative(request.TaxableBase);

        var calculation = calculator.Calculate(
            request.TaxableBase,
            taxTableProvider.GetMonthlyTaxTable());

        return new CalculateMonthlyTaxResult(
            calculation.TaxableBase,
            calculation.Rate,
            calculation.Deduction,
            calculation.TaxAmount,
            calculation.NetAmount,
            calculation.TaxTableName);
    }
}
