using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>إعداد فاتورتي تسوية الجرد لمستودع. الجدول: ReconcileInOutBill000</summary>
public class InventoryAdjustmentSettings : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)

    /// <summary>Guid.Empty للإعداد العام: يُطبّق على كل مستودع بلا إعداد خاص.</summary>
    public Guid StoreId { get; private set; }  // stGUID

    public Guid InBillTypeId { get; private set; }  // inBillTypeGUID
    public Guid OutBillTypeId { get; private set; }  // outBillTypeGUID
    public Guid InCostCenterId { get; private set; }  // inBillCostGUID
    public Guid OutCostCenterId { get; private set; }  // outBillCostGUID
    public int InVendor { get; private set; }  // inVendor (float)
    public int OutVendor { get; private set; }  // outVendor (float)
    public int InSalesman { get; private set; }  // inSalaesMan (float)
    public int OutSalesman { get; private set; }  // outSalaesMan (float)
    public EntryPriceSource InPrice { get; private set; } = EntryPriceSource.None;
    public EntryPriceSource OutPrice { get; private set; } = EntryPriceSource.None;  // outPrice
    public Guid InCustomerId { get; private set; }  // InCustGUID
    public Guid OutCustomerId { get; private set; }  // OutCustGUID
    public PaymentMethod OutPaymentMethod { get; private set; }  // OutPayType
    public PaymentMethod InPaymentMethod { get; private set; }  // InPayType

    private InventoryAdjustmentSettings() { }

    public InventoryAdjustmentSettings(Guid storeId, int number)
    {
        StoreId = storeId;
        Number = number;
    }

    /// <summary>null تُبقي النمط الحالي.</summary>
    public void SetBillTypes(BillType? input, BillType? output)
    {
        EnsureSuitable(input, isInput: true);
        EnsureSuitable(output, isInput: false);
        InBillTypeId = input?.Id ?? InBillTypeId;
        OutBillTypeId = output?.Id ?? OutBillTypeId;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void UpdateInput(
        Guid? costCenterId = null, int? vendor = null, int? salesman = null, EntryPriceSource? price = null, Guid? customerId = null,
        PaymentMethod? paymentMethod = null)
    {
        InCostCenterId = costCenterId ?? InCostCenterId;
        InVendor = vendor ?? InVendor;
        InSalesman = salesman ?? InSalesman;
        InPrice = price ?? InPrice;
        InCustomerId = customerId ?? InCustomerId;
        InPaymentMethod = paymentMethod ?? InPaymentMethod;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void UpdateOutput(
        Guid? costCenterId = null, int? vendor = null, int? salesman = null, EntryPriceSource? price = null, Guid? customerId = null,
        PaymentMethod? paymentMethod = null)
    {
        OutCostCenterId = costCenterId ?? OutCostCenterId;
        OutVendor = vendor ?? OutVendor;
        OutSalesman = salesman ?? OutSalesman;
        OutPrice = price ?? OutPrice;
        OutCustomerId = customerId ?? OutCustomerId;
        OutPaymentMethod = paymentMethod ?? OutPaymentMethod;
    }

    private static void EnsureSuitable(BillType? type, bool isInput) =>
        Ensure(type is null || (type.IsInput == isInput && type is { IsTransfer: false, IsOrder: false }),
            "StockCountType", Messages.StockCountTypeNotSuitable, type?.Name ?? "");
}
