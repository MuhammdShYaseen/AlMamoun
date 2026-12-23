namespace AlMamoun.Domain.PointOfSale.Payments;

/// <summary>عملية دفع أو قبض بين حسابين. الجدول: ppr000</summary>
public class PosPayReceive : AggregateRoot
{
    public int Number { get; private set; }
    public int Type { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid FromAccountId { get; private set; }  // FromAccGUID
    public Guid ToAccountId { get; private set; }  // ToAccGUID
    public decimal Total { get; private set; }
    public int Security { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? type = null, DateTime? date = null, string? notes = null, Guid? currencyId = null,
        decimal? currencyRate = null, Guid? fromAccountId = null, Guid? toAccountId = null, decimal? total = null,
        int? security = null, Guid? branchId = null)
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
        Security = security ?? Security;
        BranchId = branchId ?? BranchId;
    }
}
