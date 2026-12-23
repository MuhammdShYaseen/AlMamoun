namespace AlMamoun.Domain.ProfitCenters;

/// <summary>شحنة إلى مركز ربحية أو منه. الجدول: PFCShipmentBill000</summary>
public class ProfitCenterShipment : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public Guid ProfitCenterId { get; private set; }  // ProfitCenterGUID
    public Guid ShipmentStoreId { get; private set; }  // ShipmentStoreGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid GoodsOfSaleAccountId { get; private set; }  // GoodsOfSaleAccGuid
    public Guid CurrentAccountId { get; private set; }  // CurrentAccGuid
    public Guid CenterStoreId { get; private set; }  // CenterStoreGUID
    public int Type { get; private set; }
    public Guid TransId { get; private set; }  // TransGuid
    public Guid EntryId { get; private set; }  // EntryGuid
    public Guid GoodsOnRoadStoreId { get; private set; }  // GORStoreGuid
    public DateTime DeliveryDate { get; private set; } = NoDate;
    public Guid DeliveryTransId { get; private set; }  // DeliveryTransGuid
    public Guid AssociatedBillId { get; private set; }  // AssociatedBillGuid

    private ProfitCenterShipment() { }

    public ProfitCenterShipment(Guid profitCenterId)
    {
        ProfitCenterId = NotEmpty(profitCenterId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, Guid? shipmentStoreId = null, Guid? currencyId = null,
        decimal? currencyRate = null, DateTime? date = null, string? notes = null, Guid? goodsOfSaleAccountId = null,
        Guid? currentAccountId = null, Guid? centerStoreId = null, int? type = null, Guid? transId = null,
        Guid? entryId = null, Guid? goodsOnRoadStoreId = null, DateTime? deliveryDate = null,
        Guid? deliveryTransId = null, Guid? associatedBillId = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        ShipmentStoreId = shipmentStoreId ?? ShipmentStoreId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        GoodsOfSaleAccountId = goodsOfSaleAccountId ?? GoodsOfSaleAccountId;
        CurrentAccountId = currentAccountId ?? CurrentAccountId;
        CenterStoreId = centerStoreId ?? CenterStoreId;
        Type = type ?? Type;
        TransId = transId ?? TransId;
        EntryId = entryId ?? EntryId;
        GoodsOnRoadStoreId = goodsOnRoadStoreId ?? GoodsOnRoadStoreId;
        DeliveryDate = deliveryDate ?? DeliveryDate;
        DeliveryTransId = deliveryTransId ?? DeliveryTransId;
        AssociatedBillId = associatedBillId ?? AssociatedBillId;
    }
}
