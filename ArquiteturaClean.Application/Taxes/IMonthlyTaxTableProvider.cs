using ArquiteturaClean.Domain.Taxes;

namespace ArquiteturaClean.Application.Taxes;

public interface IMonthlyTaxTableProvider
{
    TaxTable GetMonthlyTaxTable();
}
