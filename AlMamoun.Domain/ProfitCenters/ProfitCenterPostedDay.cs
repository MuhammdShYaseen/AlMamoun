namespace AlMamoun.Domain.ProfitCenters;

/// <summary>يوم مرحّل من مركز الربحية. الجدول: PFCPostedDays000</summary>
public class ProfitCenterPostedDay : AggregateRoot
{
    public Guid ProfitCenterId { get; private set; }  // PFCGuid
    public DateTime Date { get; private set; } = NoDate;
    public Guid EntryId { get; private set; }  // EntryGUID
    public Guid SalesBillId { get; private set; }  // SalesBillGUID
    public Guid ReturnBillId { get; private set; }  // ReturnBillGUID
    public decimal CurrentBalance { get; private set; }  // CurrentBal
    public decimal CashBalance { get; private set; }  // CashBal
    public decimal DebitorsBalance { get; private set; }  // DebitorsBal
    public decimal SaleGoodsBalance { get; private set; }  // SaleGoodsBal
    public decimal CreditorsBalance { get; private set; }  // CreditorsBal

    private ProfitCenterPostedDay() { }

    public ProfitCenterPostedDay(Guid profitCenterId)
    {
        ProfitCenterId = NotEmpty(profitCenterId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        DateTime? date = null, Guid? entryId = null, Guid? salesBillId = null, Guid? returnBillId = null,
        decimal? currentBalance = null, decimal? cashBalance = null, decimal? debitorsBalance = null,
        decimal? saleGoodsBalance = null, decimal? creditorsBalance = null)
    {
        Date = date ?? Date;
        EntryId = entryId ?? EntryId;
        SalesBillId = salesBillId ?? SalesBillId;
        ReturnBillId = returnBillId ?? ReturnBillId;
        CurrentBalance = currentBalance ?? CurrentBalance;
        CashBalance = cashBalance ?? CashBalance;
        DebitorsBalance = debitorsBalance ?? DebitorsBalance;
        SaleGoodsBalance = saleGoodsBalance ?? SaleGoodsBalance;
        CreditorsBalance = creditorsBalance ?? CreditorsBalance;
    }
}
