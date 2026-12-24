namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>ضريبة مبيعات على نمط الفاتورة. الجدول: SalesTax000</summary>
public class BillTypeSalesTax : AggregateRoot
{
    public int Number { get; private set; }
    public Guid BillTypeId { get; private set; }  // BillTypeGuid
    public string Name { get; private set; } = string.Empty;
    /// <summary>القيمة نسبة مئوية من قيمة القلم، وإلا فهي مبلغ ثابت على الفاتورة.</summary>
    public bool IsPercent { get; private set; }  // ValueType
    public decimal Value { get; private set; }
    public Guid AccountId { get; private set; }  // AccountGuid
    /// <summary>ضريبة يقتطعها الزبون من قيمة الفاتورة بدل أن تضاف عليه.</summary>
    public bool IsWithheld { get; private set; }  // TaxType

    private BillTypeSalesTax() { }

    public BillTypeSalesTax(
        Guid billTypeId, int number, string name, bool isPercent, decimal value, Guid accountId, bool isWithheld = false)
    {
        Ensure(value >= 0 && (!isPercent || value <= 100), "SalesTax", Messages.SalesTaxValueInvalid, name);
        BillTypeId = NotEmpty(billTypeId);
        Number = number;
        Name = NotBlank(name, Name, 100);
        IsPercent = isPercent;
        Value = value;
        AccountId = NotEmpty(accountId);
        IsWithheld = isWithheld;
    }
}
