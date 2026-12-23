namespace AlMamoun.Domain.Hospital.Surgery;

/// <summary>نوع عملية جراحية. الجدول: hosOperation000</summary>
public class SurgeryType : CardEntity
{
    public decimal Cost { get; private set; }
    public int Type { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public DateTime Date { get; private set; } = NoDate;
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid AccountId { get; private set; }  // AccGuid

    protected override int NameLength => 100;

    private SurgeryType() { }

    public SurgeryType(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        decimal? cost = null, int? type = null, string? notes = null, DateTime? date = null, Guid? currencyId = null,
        decimal? currencyRate = null, Guid? accountId = null)
    {
        SetCard(code, name, latinName, number, security);
        Cost = cost ?? Cost;
        Type = type ?? Type;
        Notes = Limit(notes, Notes, 250);
        Date = date ?? Date;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        AccountId = accountId ?? AccountId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0501", Messages.SurgeryTypeInUse);
}
