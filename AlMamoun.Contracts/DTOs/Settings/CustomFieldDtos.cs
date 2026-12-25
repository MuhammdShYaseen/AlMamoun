namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CustomFieldGroupRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>أين تظهر حقول المجموعة. القائمة المرسلة تحل محل السابقة كلها. فك الربط لا يحذف القيم المحفوظة.</summary>
    public IReadOnlyList<CustomFieldTarget>? Targets { get; init; }
    /// <summary>للتعديل فقط: ترتيب الحقول. تُرسل كل حقول المجموعة.</summary>
    public IReadOnlyList<Guid>? FieldOrder { get; init; }
}

/// <param name="Fields">حقول المجموعة بترتيبها.</param>
public sealed record CustomFieldGroupResponse(
    Guid Id, string Name, string LatinName, IReadOnlyList<CustomFieldTarget> Targets, IReadOnlyList<CustomFieldResponse> Fields);

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CustomFieldRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لا يتغير النوع بعدها.</summary>
    public CustomFieldType Type { get; init; }
    /// <summary>رقم تنسيق العرض كما يحفظه البرنامج الأصلي.</summary>
    public int? Format { get; init; }
    public bool? IsMandatory { get; init; }
    /// <summary>قيمته لا تتكرر بين المواد مثلاً. لا تُستعمل معه القيمة الافتراضية.</summary>
    public bool? IsUnique { get; init; }
    /// <summary>قيمة البطاقات والمستندات الجديدة. إذا كان الحقل الجديد إلزامياً توضع أيضاً في السجلات التي لها حقول إضافية محفوظة.</summary>
    public string? DefaultValue { get; init; }
    /// <summary>لنوع List: القيم التي يُختار منها. القائمة المرسلة تحل محل السابقة كلها، ولا تغيّر ما حُفظ في البطاقات.</summary>
    public IReadOnlyList<string>? ListValues { get; init; }
}

public sealed record CustomFieldResponse(
    Guid Id, string Name, string LatinName, CustomFieldType Type, int Format, bool IsMandatory, bool IsUnique, string? DefaultValue,
    IReadOnlyList<string> ListValues);
