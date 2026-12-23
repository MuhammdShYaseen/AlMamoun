namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>سعر وسطي للمادة في فترة. الجدول: oap000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class MaterialOutBalanceAveragePrice : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // MaterialGuid
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public decimal Price { get; private set; }

    private MaterialOutBalanceAveragePrice() { }

    public MaterialOutBalanceAveragePrice(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        DateTime? startDate = null, DateTime? endDate = null, decimal? price = null)
    {
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Price = price ?? Price;
    }
}
