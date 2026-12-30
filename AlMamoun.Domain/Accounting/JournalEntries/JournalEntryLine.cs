namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>قلم في سند القيد. الجدول: en000</summary>
public class JournalEntryLine : Entity
{
    public int Number { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Class { get; private set; } = string.Empty;
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public int VendorNumber { get; private set; }  // Vendor (float)
    public int SalesmanNumber { get; private set; }  // SalesMan (float)
    public Guid JournalEntryId { get; private set; }  // ParentGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid ContraAccountId { get; private set; }  // ContraAccGUID
    public decimal AddedValue { get; private set; }
    public Guid ParentVatLineId { get; private set; }  // ParentVATGuid
    public Guid BillItemId { get; private set; }  // BiGUID

    private JournalEntryLine() { }

    public JournalEntryLine(
        Guid accountId, DateTime? date = null, decimal? debit = null, decimal? credit = null, string? notes = null,
        decimal? currencyRate = null, string? @class = null, decimal? number1 = null, decimal? number2 = null,
        int? vendorNumber = null, int? salesmanNumber = null, Guid? currencyId = null, Guid? costCenterId = null,
        Guid? contraAccountId = null, decimal? addedValue = null, Guid? parentVatLineId = null,
        Guid? billItemId = null)
    {
        AccountId = NotEmpty(accountId);
        Date = date ?? Date;
        Debit = debit ?? Debit;
        Credit = credit ?? Credit;
        Notes = Limit(notes, Notes, 1000);
        CurrencyRate = currencyRate ?? CurrencyRate;
        Class = Limit(@class, Class, 250);
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        VendorNumber = vendorNumber ?? VendorNumber;
        SalesmanNumber = salesmanNumber ?? SalesmanNumber;
        CurrencyId = currencyId ?? CurrencyId;
        CostCenterId = costCenterId ?? CostCenterId;
        ContraAccountId = contraAccountId ?? ContraAccountId;
        AddedValue = addedValue ?? AddedValue;
        ParentVatLineId = parentVatLineId ?? ParentVatLineId;
        BillItemId = billItemId ?? BillItemId;
    }

    internal void AttachTo(Guid entryId, int number, DateTime entryDate)
    {
        JournalEntryId = entryId;
        Number = number;
        if (Date == NoDate)
            Date = entryDate;
    }

    /// <summary>يبقى المبلغ بعملة السطر نفسه، ويتغير بالعملة الأساسية.</summary>
    internal void ChangeRate(decimal rate)
    {
        var factor = rate / (CurrencyRate == 0 ? 1 : CurrencyRate);
        (Debit, Credit, CurrencyRate) = (Debit * factor, Credit * factor, rate);
    }

    internal void UseCostCenter(Guid costCenterId) => CostCenterId = costCenterId;

    internal void ChangeNotes(string notes) => Notes = Limit(notes, Notes, 1000);

    internal void ReplaceAccount(Guid from, Guid to) =>
        (AccountId, ContraAccountId) = (AccountId == from ? to : AccountId, ContraAccountId == from ? to : ContraAccountId);

    internal void SetContraAccount(Guid accountId) => ContraAccountId = accountId;
}
