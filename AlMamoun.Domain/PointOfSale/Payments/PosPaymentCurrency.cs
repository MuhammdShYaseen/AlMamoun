namespace AlMamoun.Domain.PointOfSale.Payments;

/// <summary>مبلغ بعملة ضمن الدفعة. الجدول: POSPaymentsPackageCurrency000</summary>
public class PosPaymentCurrency : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentID
    public Guid CurrencyId { get; private set; }  // CurrencyID
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal Equal { get; private set; }
    public decimal Value { get; private set; }
    public decimal Paid { get; private set; }
    public decimal Remainder { get; private set; }
    public decimal Returned { get; private set; }

    private PosPaymentCurrency() { }

    public PosPaymentCurrency(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? parentId = null, Guid? currencyId = null, string? code = null, string? name = null,
        decimal? equal = null, decimal? value = null, decimal? paid = null, decimal? remainder = null,
        decimal? returned = null)
    {
        ParentId = parentId ?? ParentId;
        CurrencyId = currencyId ?? CurrencyId;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        Equal = equal ?? Equal;
        Value = value ?? Value;
        Paid = paid ?? Paid;
        Remainder = remainder ?? Remainder;
        Returned = returned ?? Returned;
    }
}
