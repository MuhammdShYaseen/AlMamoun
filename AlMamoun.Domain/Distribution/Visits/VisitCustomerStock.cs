namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>كمية مادة لدى الزبون وقت الزيارة. الجدول: DistCm000</summary>
public class VisitCustomerStock : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public int Type { get; private set; }
    public Guid CustomerId { get; private set; }  // CustomerGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public DateTime Date { get; private set; } = NoDate;
    public decimal Quantity { get; private set; }  // Qty
    public decimal Target { get; private set; }
    public Guid VisitId { get; private set; }  // VisitGUID
    public string Notes { get; private set; } = string.Empty;
    public int Unit { get; private set; }  // Unity

    private VisitCustomerStock() { }

    public VisitCustomerStock(Guid visitId, Guid customerId, Guid materialId)
    {
        VisitId = NotEmpty(visitId);
        CustomerId = NotEmpty(customerId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? type = null, DateTime? date = null, decimal? quantity = null, decimal? target = null,
        string? notes = null, int? unit = null)
    {
        Number = number ?? Number;
        Type = type ?? Type;
        Date = date ?? Date;
        Quantity = quantity ?? Quantity;
        Target = target ?? Target;
        Notes = Limit(notes, Notes, 100);
        Unit = unit ?? Unit;
    }
}
