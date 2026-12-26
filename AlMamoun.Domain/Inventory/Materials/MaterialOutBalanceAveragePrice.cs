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

    public MaterialOutBalanceAveragePrice(Guid materialId, DateTime startDate, DateTime endDate, decimal price)
    {
        MaterialId = NotEmpty(materialId);
        StartDate = startDate;
        SetPrice(endDate, price);
    }

    public void SetPrice(DateTime endDate, decimal price)
    {
        EndDate = endDate;
        Price = price;
    }
}
