namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>خط فعال (مادة لدى زبون). الجدول: DistActiveLines000</summary>
public class ActiveLine : AggregateRoot
{
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public decimal Price { get; private set; }
    public decimal AddPrice { get; private set; }
    public DateTime ActiveDate { get; private set; } = NoDate;
    public int PaidState { get; private set; }
    public int ContractState { get; private set; }

    private ActiveLine() { }

    public ActiveLine(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? costCenterId = null, Guid? storeId = null, decimal? price = null, decimal? addPrice = null,
        DateTime? activeDate = null, int? paidState = null, int? contractState = null)
    {
        CostCenterId = costCenterId ?? CostCenterId;
        StoreId = storeId ?? StoreId;
        Price = price ?? Price;
        AddPrice = addPrice ?? AddPrice;
        ActiveDate = activeDate ?? ActiveDate;
        PaidState = paidState ?? PaidState;
        ContractState = contractState ?? ContractState;
    }
}
