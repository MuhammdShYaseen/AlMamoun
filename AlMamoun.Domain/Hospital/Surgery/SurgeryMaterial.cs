namespace AlMamoun.Domain.Hospital.Surgery;

/// <summary>مادة مستخدمة في الجراحة. الجدول: HosSurgeryMat000</summary>
public class SurgeryMaterial : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Price { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public decimal Discount { get; private set; }
    public string Description { get; private set; } = string.Empty;  // Desc
    public int Type { get; private set; }
    public int Unit { get; private set; }  // Unity (float)
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid StoreId { get; private set; }  // StoreGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialId = null, decimal? price = null, decimal? quantity = null, decimal? discount = null,
        string? description = null, int? type = null, int? unit = null, Guid? currencyId = null,
        decimal? currencyRate = null, Guid? storeId = null)
    {
        MaterialId = materialId ?? MaterialId;
        Price = price ?? Price;
        Quantity = quantity ?? Quantity;
        Discount = discount ?? Discount;
        Description = Limit(description, Description, 250);
        Type = type ?? Type;
        Unit = unit ?? Unit;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        StoreId = storeId ?? StoreId;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
