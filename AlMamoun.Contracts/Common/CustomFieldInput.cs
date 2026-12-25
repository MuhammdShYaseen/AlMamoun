namespace AlMamoun.Contracts.Common;

/// <summary>قيمة حقل إضافي في بطاقة أو مستند.</summary>
public sealed record CustomFieldInput
{
    public required Guid FieldId { get; init; }
    /// <summary>الرقم بالصيغة 1234.5، والتاريخ yyyy-MM-dd، ونعم أو لا true أو false. القيمة الفارغة تمسح الحقل.</summary>
    public string? Value { get; init; }
}

/// <param name="Name">بلغة المستخدم.</param>
/// <param name="Value">بالصيغة نفسها التي تُرسل بها، أو null إذا كان الحقل فارغاً.</param>
public sealed record CustomFieldValueResponse(Guid FieldId, string Name, CustomFieldType Type, string? Value);
