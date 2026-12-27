namespace AlMamoun.Domain.Cheques;

/// <summary>دفعة محصّلة من شيك. الجدول: ColCh000</summary>
public class ChequeCollection : Entity
{
    public int Number { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid ChequeId { get; private set; }  // ChGUID
    public Guid EntryId { get; private set; }  // EntryGUID
    public decimal Value { get; private set; }  // Val
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid UserId { get; private set; }  // UserGUID
    public decimal CurrentCurrencyRate { get; private set; }  // CurrentCurVal

    private ChequeCollection() { }

    public ChequeCollection(
        decimal value, DateTime date, string? notes = null, decimal? currencyRate = null, Guid? entryId = null,
        Guid? currencyId = null, Guid? userId = null, decimal? currentCurrencyRate = null)
    {
        Value = value;
        Date = date;
        Notes = Limit(notes, Notes, 250);
        CurrencyRate = currencyRate ?? CurrencyRate;
        EntryId = entryId ?? EntryId;
        CurrencyId = currencyId ?? CurrencyId;
        UserId = userId ?? UserId;
        CurrentCurrencyRate = currentCurrencyRate ?? CurrentCurrencyRate;
    }

    internal void SetEntry(Guid entryId) => EntryId = entryId;

    internal void AttachTo(Guid parentId, int number)
    {
        ChequeId = parentId;
        Number = number;
    }
}
