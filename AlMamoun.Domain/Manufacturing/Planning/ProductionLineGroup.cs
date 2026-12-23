namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>مجموعة مواد على خط إنتاج. الجدول: ProductionLineGroup000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class ProductionLineGroup : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ProductionLine { get; private set; }
    public Guid GroupId { get; private set; }  // GroupGuid
    public decimal ProductionCapacity { get; private set; }
    public decimal ConversionFactor { get; private set; }

    private ProductionLineGroup() { }

    public ProductionLineGroup(Guid productionLine, Guid groupId)
    {
        ProductionLine = NotEmpty(productionLine);
        GroupId = NotEmpty(groupId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? productionCapacity = null, decimal? conversionFactor = null)
    {
        Number = number ?? Number;
        ProductionCapacity = productionCapacity ?? ProductionCapacity;
        ConversionFactor = conversionFactor ?? ConversionFactor;
    }
}
