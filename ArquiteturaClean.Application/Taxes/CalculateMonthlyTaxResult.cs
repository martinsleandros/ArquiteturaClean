namespace ArquiteturaClean.Application.Taxes;

public sealed record CalculateMonthlyTaxResult(
    decimal TaxableBase,
    decimal Rate,
    decimal Deduction,
    decimal TaxAmount,
    decimal NetAmount,
    string TaxTableName);
