namespace ArquiteturaClean.Domain.Taxes;

public sealed record TaxCalculation(
    decimal TaxableBase,
    decimal Rate,
    decimal Deduction,
    decimal TaxAmount,
    decimal NetAmount,
    string TaxTableName);
