namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>مستودع أمانة لدى زبون. الجدول: DistCuSt000</summary>
public class CustomerConsignmentStore : AggregateRoot
{
    public Guid CustomerAccountId { get; private set; }  // CustAccGuid
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid BillTypeId { get; private set; }  // BtGuid
    public Guid CostCenterId { get; private set; }  // CoGuid
    public int Number { get; private set; }  // Number (float)
    public DateTime PriceFromDate { get; private set; } = NoDate;
    public DateTime PriceToDate { get; private set; } = NoDate;
    public decimal Commission { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? customerAccountId = null, Guid? storeId = null, Guid? billTypeId = null, Guid? costCenterId = null,
        int? number = null, DateTime? priceFromDate = null, DateTime? priceToDate = null, decimal? commission = null)
    {
        CustomerAccountId = customerAccountId ?? CustomerAccountId;
        StoreId = storeId ?? StoreId;
        BillTypeId = billTypeId ?? BillTypeId;
        CostCenterId = costCenterId ?? CostCenterId;
        Number = number ?? Number;
        PriceFromDate = priceFromDate ?? PriceFromDate;
        PriceToDate = priceToDate ?? PriceToDate;
        Commission = commission ?? Commission;
    }
}
