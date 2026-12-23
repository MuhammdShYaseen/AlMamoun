namespace AlMamoun.Domain.Manufacturing.Operations;

/// <summary>مادة جاهزة أو أولية في عملية التصنيع. الجدول: MI000</summary>
public class ManufacturingItem : Entity
{
    public ManufacturingItemType Type { get; private set; }
    public int Number { get; private set; }  // Number (float)
    public int Unit { get; private set; }  // Unity (float)
    public decimal Quantity { get; private set; }  // Qty
    public string Notes { get; private set; } = string.Empty;
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public decimal Price { get; private set; }
    public string Class { get; private set; } = string.Empty;
    public decimal Quantity2 { get; private set; }  // Qty2
    public decimal Quantity3 { get; private set; }  // Qty3
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public Guid StoreId { get; private set; }  // StoreGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public DateTime ExpireDate { get; private set; } = NoDate;
    public DateTime ProductionDate { get; private set; } = NoDate;
    public decimal Length { get; private set; }
    public decimal Width { get; private set; }
    public decimal Height { get; private set; }
    public Guid CostCenterId { get; private set; }  // CostGUID
    public decimal Percentage { get; private set; }
    public Guid ReadyMaterialId { get; private set; }  // ReadyMatGUID
    public Guid AltMainId { get; private set; }  // AltMainGuid

    private ManufacturingItem() { }

    public ManufacturingItem(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        ManufacturingItemType? type = null, int? unit = null, decimal? quantity = null, string? notes = null,
        decimal? currencyRate = null, decimal? price = null, string? @class = null, decimal? quantity2 = null,
        decimal? quantity3 = null, Guid? storeId = null, Guid? currencyId = null, DateTime? expireDate = null,
        DateTime? productionDate = null, decimal? length = null, decimal? width = null, decimal? height = null,
        Guid? costCenterId = null, decimal? percentage = null, Guid? readyMaterialId = null, Guid? altMainId = null)
    {
        Type = type ?? Type;
        Unit = unit ?? Unit;
        Quantity = quantity ?? Quantity;
        Notes = Limit(notes, Notes, 250);
        CurrencyRate = currencyRate ?? CurrencyRate;
        Price = price ?? Price;
        Class = Limit(@class, Class, 250);
        Quantity2 = quantity2 ?? Quantity2;
        Quantity3 = quantity3 ?? Quantity3;
        StoreId = storeId ?? StoreId;
        CurrencyId = currencyId ?? CurrencyId;
        ExpireDate = expireDate ?? ExpireDate;
        ProductionDate = productionDate ?? ProductionDate;
        Length = length ?? Length;
        Width = width ?? Width;
        Height = height ?? Height;
        CostCenterId = costCenterId ?? CostCenterId;
        Percentage = percentage ?? Percentage;
        ReadyMaterialId = readyMaterialId ?? ReadyMaterialId;
        AltMainId = altMainId ?? AltMainId;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
