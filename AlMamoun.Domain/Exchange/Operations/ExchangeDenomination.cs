namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>فئات نقدية في العملية. الجدول: TrnExchangeCurrClass000</summary>
public class ExchangeDenomination : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid ClassId { get; private set; }  // ClassGUID
    public int Type { get; private set; }
    public decimal Value { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurGUID
    public int PayValue { get; private set; }
    public DateTime Date { get; private set; } = NoDate;

    private ExchangeDenomination() { }

    public ExchangeDenomination(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? classId = null, int? type = null, decimal? value = null, Guid? currencyId = null, int? payValue = null,
        DateTime? date = null)
    {
        ClassId = classId ?? ClassId;
        Type = type ?? Type;
        Value = value ?? Value;
        CurrencyId = currencyId ?? CurrencyId;
        PayValue = payValue ?? PayValue;
        Date = date ?? Date;
    }
}
