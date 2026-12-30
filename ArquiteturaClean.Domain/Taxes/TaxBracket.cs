namespace ArquiteturaClean.Domain.Taxes;

public sealed record TaxBracket
{
    public TaxBracket(decimal? upperLimit, decimal rate, decimal deduction)
    {
        if (upperLimit is < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(upperLimit));
        }

        if (rate is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(rate), "A alíquota deve estar entre 0 e 1.");
        }

        if (deduction < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(deduction));
        }

        UpperLimit = upperLimit;
        Rate = rate;
        Deduction = deduction;
    }

    public decimal? UpperLimit { get; }
    public decimal Rate { get; }
    public decimal Deduction { get; }
}
