namespace AlMamoun.Domain.Manufacturing.Operations;

/// <summary>رقم تسلسلي في عملية التصنيع. الجدول: MISN000</summary>
public class ManufacturingSerialNumber : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ManufacturingItemId { get; private set; }  // miGUID
    public string Value { get; private set; } = string.Empty;  // SN
    public string Notes { get; private set; } = string.Empty;

    private ManufacturingSerialNumber() { }

    public ManufacturingSerialNumber(Guid manufacturingItemId, string value)
    {
        ManufacturingItemId = NotEmpty(manufacturingItemId);
        Value = NotBlank(value, Value, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? value = null, string? notes = null)
    {
        Number = number ?? Number;
        Value = NotBlank(value, Value, 250);
        Notes = Limit(notes, Notes, 250);
    }
}
