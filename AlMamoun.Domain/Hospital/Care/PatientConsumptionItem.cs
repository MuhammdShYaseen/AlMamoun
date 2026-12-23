namespace AlMamoun.Domain.Hospital.Care;

/// <summary>مادة مستهلكة. الجدول: hosConsumed000</summary>
public class PatientConsumptionItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public decimal Price { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public decimal Discount { get; private set; }
    public Guid StoreId { get; private set; }  // StoreGUID
    public int Unit { get; private set; }  // Unity (float)
    public Guid ParentId { get; private set; }  // ParentGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? fileId = null, Guid? materialId = null, string? notes = null, int? security = null,
        decimal? price = null, decimal? quantity = null, decimal? discount = null, Guid? storeId = null,
        int? unit = null)
    {
        FileId = fileId ?? FileId;
        MaterialId = materialId ?? MaterialId;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        Price = price ?? Price;
        Quantity = quantity ?? Quantity;
        Discount = discount ?? Discount;
        StoreId = storeId ?? StoreId;
        Unit = unit ?? Unit;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
