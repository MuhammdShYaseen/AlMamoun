using AlMamoun.Domain.Inventory.Materials;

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

    /// <summary>يغيّر الرصيد، ويعيد التنبيهات عند النقصان فقط. المصدر: trg_ms000_CheckBalance.</summary>
    internal List<DomainWarning> Apply(decimal change, Material material)
    {
        Quantity += change;

        var warnings = new List<DomainWarning>();
        if (change >= 0 || material.IsService)
            return warnings;

        if (Quantity < -Tolerance.Quantity)
            warnings.Add(new("MamW0062", material.Id, Messages.StockNegative, material, Quantity));
        if (Quantity < material.LowLimit)
            warnings.Add(new("MamW0063", material.Id, Messages.StockBelowLowLimit, material, material.LowLimit));
        if (Quantity < material.OrderLimit)
            warnings.Add(new("MamW0064", material.Id, Messages.StockBelowOrderLimit, material, material.OrderLimit));
        return warnings;
    }
}
