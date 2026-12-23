namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>إعداد فاتورتي تسوية الجرد. الجدول: ReconcileInOutBill000</summary>
public class InventoryAdjustmentSettings : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid StoreId { get; private set; }  // stGUID
    public Guid InBillTypeId { get; private set; }  // inBillTypeGUID
    public Guid OutBillTypeId { get; private set; }  // outBillTypeGUID
    public Guid InBillCostId { get; private set; }  // inBillCostGUID
    public Guid OutBillCostId { get; private set; }  // outBillCostGUID
    public int InVendor { get; private set; }  // inVendor (float)
    public int OutVendor { get; private set; }  // outVendor (float)
    public int InSalesman { get; private set; }  // inSalaesMan (float)
    public int OutSalesman { get; private set; }  // outSalaesMan (float)
    public int InPrice { get; private set; }
    public int OutPrice { get; private set; }  // outPrice
    public Guid InCustomerId { get; private set; }  // InCustGUID
    public Guid OutCustomerId { get; private set; }  // OutCustGUID
    public int OutPayType { get; private set; }
    public int InPayType { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? storeId = null, Guid? inBillTypeId = null, Guid? outBillTypeId = null,
        Guid? inBillCostId = null, Guid? outBillCostId = null, int? inVendor = null, int? outVendor = null,
        int? inSalesman = null, int? outSalesman = null, int? inPrice = null, int? outPrice = null,
        Guid? inCustomerId = null, Guid? outCustomerId = null, int? outPayType = null, int? inPayType = null)
    {
        Number = number ?? Number;
        StoreId = storeId ?? StoreId;
        InBillTypeId = inBillTypeId ?? InBillTypeId;
        OutBillTypeId = outBillTypeId ?? OutBillTypeId;
        InBillCostId = inBillCostId ?? InBillCostId;
        OutBillCostId = outBillCostId ?? OutBillCostId;
        InVendor = inVendor ?? InVendor;
        OutVendor = outVendor ?? OutVendor;
        InSalesman = inSalesman ?? InSalesman;
        OutSalesman = outSalesman ?? OutSalesman;
        InPrice = inPrice ?? InPrice;
        OutPrice = outPrice ?? OutPrice;
        InCustomerId = inCustomerId ?? InCustomerId;
        OutCustomerId = outCustomerId ?? OutCustomerId;
        OutPayType = outPayType ?? OutPayType;
        InPayType = inPayType ?? InPayType;
    }
}
