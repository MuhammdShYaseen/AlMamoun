namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>سجل أسعار المادة. الجدول: MaterialPriceHistory000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class MaterialPriceHistory : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // MatGuid
    public DateTime Date { get; private set; } = NoDate;
    public decimal Whole { get; private set; }
    public decimal Half { get; private set; }
    public decimal Retail { get; private set; }
    public decimal EndUser { get; private set; }
    public decimal Export { get; private set; }
    public decimal Vendor { get; private set; }
    public decimal Whole2 { get; private set; }
    public decimal Half2 { get; private set; }
    public decimal Retail2 { get; private set; }
    public decimal EndUser2 { get; private set; }
    public decimal Export2 { get; private set; }
    public decimal Vendor2 { get; private set; }
    public decimal Whole3 { get; private set; }
    public decimal Half3 { get; private set; }
    public decimal Retail3 { get; private set; }
    public decimal EndUser3 { get; private set; }
    public decimal Export3 { get; private set; }
    public decimal Vendor3 { get; private set; }

    private MaterialPriceHistory() { }

    private MaterialPriceHistory(Guid materialId, DateTime date)
    {
        MaterialId = NotEmpty(materialId);
        Date = date;
    }

    /// <summary>سعر بيع الوحدة الأولى في ذلك اليوم، أو null لسعر لا يُحفظ في السجل.</summary>
    public decimal? PriceOf(MaterialPriceType type) => type switch
    {
        MaterialPriceType.Whole => Whole,
        MaterialPriceType.Half => Half,
        MaterialPriceType.Export => Export,
        MaterialPriceType.Vendor => Vendor,
        MaterialPriceType.Retail => Retail,
        MaterialPriceType.EndUser => EndUser,
        _ => null
    };

    /// <summary>ينسخ أسعار بطاقة المادة كما هي الآن.</summary>
    public MaterialPriceHistory(Material m, DateTime date) : this(m.Id, date)
    {
        (Whole, Half, Retail, EndUser, Export, Vendor) = (m.Whole, m.Half, m.Retail, m.EndUser, m.Export, m.Vendor);
        (Whole2, Half2, Retail2, EndUser2, Export2, Vendor2) = (m.Whole2, m.Half2, m.Retail2, m.EndUser2, m.Export2, m.Vendor2);
        (Whole3, Half3, Retail3, EndUser3, Export3, Vendor3) = (m.Whole3, m.Half3, m.Retail3, m.EndUser3, m.Export3, m.Vendor3);
    }
}
