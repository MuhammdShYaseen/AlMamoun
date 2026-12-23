namespace AlMamoun.Domain.Distribution.Orders;

/// <summary>إعداد طلبية موزع. الجدول: DistOrders000</summary>
public class DistributorOrderSettings : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid DistributorId { get; private set; }  // DistGuid
    public Guid BillTypeId { get; private set; }  // BillTypeGuid
    public Guid TransferTypeId { get; private set; }  // TransferTypeGuid
    public Guid StoreTransferId { get; private set; }  // StoreTransferGuid
    public decimal MaxStoreBalance { get; private set; }
    public int PriceType { get; private set; }
    public bool AutoGenerateOrder { get; private set; }  // AutoGenOrder
    public bool CanUpdateOrder { get; private set; }
    public bool AutoGenerateTransfer { get; private set; }  // AutoGenTransfer
    public bool OutNegative { get; private set; }
    public bool ExportTransfer { get; private set; }
    public bool AutoPostTransfer { get; private set; }

    private DistributorOrderSettings() { }

    public DistributorOrderSettings(Guid distributorId)
    {
        DistributorId = NotEmpty(distributorId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? billTypeId = null, Guid? transferTypeId = null, Guid? storeTransferId = null,
        decimal? maxStoreBalance = null, int? priceType = null, bool? autoGenerateOrder = null,
        bool? canUpdateOrder = null, bool? autoGenerateTransfer = null, bool? outNegative = null,
        bool? exportTransfer = null, bool? autoPostTransfer = null)
    {
        Number = number ?? Number;
        BillTypeId = billTypeId ?? BillTypeId;
        TransferTypeId = transferTypeId ?? TransferTypeId;
        StoreTransferId = storeTransferId ?? StoreTransferId;
        MaxStoreBalance = maxStoreBalance ?? MaxStoreBalance;
        PriceType = priceType ?? PriceType;
        AutoGenerateOrder = autoGenerateOrder ?? AutoGenerateOrder;
        CanUpdateOrder = canUpdateOrder ?? CanUpdateOrder;
        AutoGenerateTransfer = autoGenerateTransfer ?? AutoGenerateTransfer;
        OutNegative = outNegative ?? OutNegative;
        ExportTransfer = exportTransfer ?? ExportTransfer;
        AutoPostTransfer = autoPostTransfer ?? AutoPostTransfer;
    }
}
