namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>ضريبة مبيعات على نمط الفاتورة. الجدول: SalesTax000</summary>
public class BillTypeSalesTax : AggregateRoot
{
    public int Number { get; private set; }
    public Guid BillTypeId { get; private set; }  // BillTypeGuid
    public string Name { get; private set; } = string.Empty;
    public bool ValueType { get; private set; }
    public decimal Value { get; private set; }
    public Guid AccountId { get; private set; }  // AccountGuid
    public bool TaxType { get; private set; }

    private BillTypeSalesTax() { }

    public BillTypeSalesTax(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? billTypeId = null, string? name = null, bool? valueType = null,
        decimal? value = null, Guid? accountId = null, bool? taxType = null)
    {
        Number = number ?? Number;
        BillTypeId = billTypeId ?? BillTypeId;
        Name = NotBlank(name, Name, 100);
        ValueType = valueType ?? ValueType;
        Value = value ?? Value;
        AccountId = accountId ?? AccountId;
        TaxType = taxType ?? TaxType;
    }
}
