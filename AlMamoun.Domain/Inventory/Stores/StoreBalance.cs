namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>رصيد مادة في مستودع. الجدول: ms000</summary>
public class StoreBalance : AggregateRoot
{
    public decimal Quantity { get; private set; }  // Qty
    public decimal Booked { get; private set; }  // Book
    public Guid StoreId { get; private set; }  // StoreGUID
    public Guid MaterialId { get; private set; }  // MatGUID

    private StoreBalance() { }

    public StoreBalance(Guid storeId, Guid materialId)
    {
        StoreId = NotEmpty(storeId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? booked = null)
    {
        Booked = booked ?? Booked;
    }

    /// <summary>الكمية بعد إعادة ترحيل كل الفواتير.</summary>
    public void Correct(decimal quantity) => Quantity = quantity;

    internal void Apply(decimal change) => Quantity += change;
}
