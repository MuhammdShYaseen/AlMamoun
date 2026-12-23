namespace AlMamoun.Domain.Inventory.SerialNumbers;

/// <summary>رقم تسلسلي بصيغة الإصدارات القديمة. الجدول: sn000</summary>
public class LegacySerialNumber : AggregateRoot
{
    public int Item { get; private set; }
    public string Value { get; private set; } = string.Empty;  // SN
    public Guid InId { get; private set; }  // InGUID
    public Guid OutId { get; private set; }  // OutGUID
    public string Notes { get; private set; } = string.Empty;
    public Guid MaterialId { get; private set; }  // MatGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? item = null, string? value = null, Guid? inId = null, Guid? outId = null, string? notes = null,
        Guid? materialId = null)
    {
        Item = item ?? Item;
        Value = Limit(value, Value, 100);
        InId = inId ?? InId;
        OutId = outId ?? OutId;
        Notes = Limit(notes, Notes, 250);
        MaterialId = materialId ?? MaterialId;
    }
}
