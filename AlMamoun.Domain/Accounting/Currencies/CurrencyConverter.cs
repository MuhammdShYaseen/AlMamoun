namespace AlMamoun.Domain.Accounting.Currencies;

/// <summary>التحويل بين العملات. المبالغ مخزّنة دائماً بالعملة الأساسية. المصدر: fnGetCurVal و fnCurrency_Fix.</summary>
public static class CurrencyConverter
{
    /// <summary>آخر سعر بتاريخ لا يتجاوز التاريخ المطلوب، وإلا فالسعر المسجّل في بطاقة العملة.</summary>
    public static decimal RateAt(Currency currency, DateTime date, IEnumerable<CurrencyRate> rates) =>
        rates.Where(r => r.CurrencyId == currency.Id && r.Date <= date)
             .OrderByDescending(r => r.Date)
             .Select(r => (decimal?)r.Rate)
             .FirstOrDefault() ?? currency.Rate;

    /// <summary>يحوّل مبلغاً بالعملة الأساسية إلى العملة المطلوبة. إذا كان السطر بالعملة نفسها يُعتمد سعر السطر.</summary>
    public static decimal FromBase(
        decimal baseAmount, Guid lineCurrencyId, decimal lineRate, Currency target, DateTime date, IEnumerable<CurrencyRate> rates)
    {
        var rate = lineCurrencyId == target.Id ? lineRate : RateAt(target, date, rates);
        return baseAmount / (rate == 0 ? 1 : rate);
    }
}
