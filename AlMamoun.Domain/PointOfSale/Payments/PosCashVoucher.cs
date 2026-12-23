namespace AlMamoun.Domain.PointOfSale.Payments;

/// <summary>سند قبض أو دفع من نقطة البيع. الجدول: POSPayRecieveTable000</summary>
public class PosCashVoucher : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public int Type { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyValue
    public Guid FromAccountId { get; private set; }  // FromAccGUID
    public Guid ToAccountId { get; private set; }  // ToAccGUID
    public decimal Total { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public int Security { get; private set; }
    public int BillNumber { get; private set; }  // BillNumber (float)
    public string BillName { get; private set; } = string.Empty;
    public Guid PayId { get; private set; }  // PayGUID
    public string CheckNumber { get; private set; } = string.Empty;
    public Guid CostCenterId { get; private set; }  // CostGUID
    public DateTime InsertTime { get; private set; } = NoDate;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? type = null, DateTime? date = null, string? notes = null, Guid? currencyId = null,
        decimal? currencyRate = null, Guid? fromAccountId = null, Guid? toAccountId = null, decimal? total = null,
        Guid? branchId = null, int? security = null, int? billNumber = null, string? billName = null,
        Guid? payId = null, string? checkNumber = null, Guid? costCenterId = null, DateTime? insertTime = null)
    {
        Number = number ?? Number;
        Type = type ?? Type;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        FromAccountId = fromAccountId ?? FromAccountId;
        ToAccountId = toAccountId ?? ToAccountId;
        Total = total ?? Total;
        BranchId = branchId ?? BranchId;
        Security = security ?? Security;
        BillNumber = billNumber ?? BillNumber;
        BillName = Limit(billName, BillName, 250);
        PayId = payId ?? PayId;
        CheckNumber = Limit(checkNumber, CheckNumber, 100);
        CostCenterId = costCenterId ?? CostCenterId;
        InsertTime = insertTime ?? InsertTime;
    }
}
