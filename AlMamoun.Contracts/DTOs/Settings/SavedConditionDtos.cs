namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record SavedConditionRequest
{
    /// <summary>للإضافة فقط: شرط مواد أو زبائن أو فواتير أو طلبيات أو سندات.</summary>
    public SavedConditionKind? Kind { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    /// <summary>البنود بترتيبها. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<SavedConditionLine>? Items { get; init; }
}

/// <summary>
/// بند في الشرط: مقارنة حقل بقيمة، أو قوس. يُرسل MaterialField في شرط المواد، و CustomerField في شرط الزبائن، و BillField في شرط الفواتير، و OrderField في شرط الطلبيات، و VoucherField في شرط السندات،
/// أو CustomFieldId في أي منها.
/// "و" تُحسب قبل "أو" إلا إذا وُجدت أقواس.
/// </summary>
public sealed record SavedConditionLine
{
    public MaterialConditionField? MaterialField { get; init; }
    public CustomerConditionField? CustomerField { get; init; }
    public BillConditionField? BillField { get; init; }
    public OrderConditionField? OrderField { get; init; }
    public VoucherConditionField? VoucherField { get; init; }
    /// <summary>حقل إضافي بدل الحقول السابقة.</summary>
    public Guid? CustomFieldId { get; init; }
    public ConditionOperator Operator { get; init; }
    /// <summary>في حقول التاريخ: yyyy-MM-dd أو dd-MM-yyyy، ويُحفظ بالصيغة الثانية.</summary>
    public string Value { get; init; } = "";
    /// <summary>الربط بالبند التالي.</summary>
    public ConditionLink Link { get; init; }
}

public sealed record SavedConditionResponse(Guid Id, SavedConditionKind Kind, string Name, string Description, DateTime Date);

public sealed record SavedConditionDetails(
    Guid Id, SavedConditionKind Kind, string Name, string Description, DateTime Date, IReadOnlyList<SavedConditionLine> Items);
