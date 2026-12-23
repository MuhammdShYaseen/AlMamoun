namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>جزء من صيغة رقم الحوالة. الجدول: TrnAutoNumber000</summary>
public class TransferNumberFormat : AggregateRoot
{
    public int Type { get; private set; }
    public string FieldName { get; private set; } = string.Empty;  // FldName
    public int FieldOrder { get; private set; }  // FldOrder
    public string CustomValue { get; private set; } = string.Empty;
    public string Separator { get; private set; } = string.Empty;
    public int DigitsCount { get; private set; }  // DigitsCnt
    public string StartNumber { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, string? fieldName = null, int? fieldOrder = null, string? customValue = null,
        string? separator = null, int? digitsCount = null, string? startNumber = null)
    {
        Type = type ?? Type;
        FieldName = Limit(fieldName, FieldName, 100);
        FieldOrder = fieldOrder ?? FieldOrder;
        CustomValue = Limit(customValue, CustomValue, 100);
        Separator = Limit(separator, Separator, 100);
        DigitsCount = digitsCount ?? DigitsCount;
        StartNumber = Limit(startNumber, StartNumber, 100);
    }
}
