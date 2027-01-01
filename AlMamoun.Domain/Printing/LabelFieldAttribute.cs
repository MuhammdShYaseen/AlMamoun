namespace AlMamoun.Domain.Printing;

/// <summary>خاصية إضافية لحقل، مثل نوع الباركود ومصدر البيانات. الجدول: fa000</summary>
public class LabelFieldAttribute : Entity
{
    public Guid FieldId { get; private set; }  // ParentGUID
    public int Type { get; private set; }
    public decimal Value { get; private set; }
    public string Text { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, decimal? value = null, string? text = null)
    {
        Type = type ?? Type;
        Value = value ?? Value;
        Text = Limit(text, Text, 250);
    }

    internal void AttachTo(Guid parentId) => FieldId = parentId;
}
