namespace ArquiteturaClean.Domain.Taxes;

public sealed class TaxTable
{
    public TaxTable(string name, IEnumerable<TaxBracket> brackets)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(brackets);

        var items = brackets.ToArray();
        if (items.Length == 0 || items[^1].UpperLimit is not null)
        {
            throw new ArgumentException("A tabela deve terminar com uma faixa sem limite superior.", nameof(brackets));
        }

        for (var index = 0; index < items.Length - 1; index++)
        {
            if (items[index].UpperLimit is null ||
                (index > 0 && items[index - 1].UpperLimit >= items[index].UpperLimit))
            {
                throw new ArgumentException("Os limites das faixas devem ser crescentes.", nameof(brackets));
            }
        }

        Name = name;
        Brackets = Array.AsReadOnly(items);
    }

    public string Name { get; }
    public IReadOnlyList<TaxBracket> Brackets { get; }

    public TaxBracket FindBracket(decimal taxableBase)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(taxableBase);

        return Brackets.First(bracket => bracket.UpperLimit is null || taxableBase <= bracket.UpperLimit.Value);
    }
}
