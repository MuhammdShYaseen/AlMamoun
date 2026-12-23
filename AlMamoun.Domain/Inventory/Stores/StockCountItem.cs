namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>مادة في محضر الجرد. الجدول: InvReconcileItem000</summary>
public class StockCountItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public decimal Quantity { get; private set; }  // Qty
    public decimal StockQuantity { get; private set; }  // StkQty
    public int Flag { get; private set; }
    public int Unit { get; private set; }
    public decimal Unit2Factor { get; private set; }  // Unit2Fact
    public decimal Unit3Factor { get; private set; }  // Unit3Fact
    public DateTime ExpireDate { get; private set; } = NoDate;
    public int Number { get; private set; }  // Num
    public decimal Quantity2 { get; private set; }  // Qty2
    public decimal StockQuantity2 { get; private set; }  // StkQty2
    public decimal Quantity3 { get; private set; }  // Qty3
    public decimal StockQuantity3 { get; private set; }  // StkQty3
    public string StockSerialNumber { get; private set; } = string.Empty;  // StkSN

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialId = null, decimal? quantity = null, decimal? stockQuantity = null, int? flag = null,
        int? unit = null, decimal? unit2Factor = null, decimal? unit3Factor = null, DateTime? expireDate = null,
        decimal? quantity2 = null, decimal? stockQuantity2 = null, decimal? quantity3 = null,
        decimal? stockQuantity3 = null, string? stockSerialNumber = null)
    {
        MaterialId = materialId ?? MaterialId;
        Quantity = quantity ?? Quantity;
        StockQuantity = stockQuantity ?? StockQuantity;
        Flag = flag ?? Flag;
        Unit = unit ?? Unit;
        Unit2Factor = unit2Factor ?? Unit2Factor;
        Unit3Factor = unit3Factor ?? Unit3Factor;
        ExpireDate = expireDate ?? ExpireDate;
        Quantity2 = quantity2 ?? Quantity2;
        StockQuantity2 = stockQuantity2 ?? StockQuantity2;
        Quantity3 = quantity3 ?? Quantity3;
        StockQuantity3 = stockQuantity3 ?? StockQuantity3;
        StockSerialNumber = Limit(stockSerialNumber, StockSerialNumber, 250);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
