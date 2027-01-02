using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Import;

/// <summary>
/// وصف ملف نصي: سطر لكل سجل وأعمدته بينها فاصل. الترميز Unicode أو UTF-8، أو العربي القديم (1256).
/// </summary>
public abstract record ImportRequest
{
    /// <summary>الفاصل بين الأعمدة: حرف واحد. دونه Tab.</summary>
    // المسافة والـ Tab فاصلان، فلا تُعدّ قيمة فارغة عند قراءة النموذج
    [DisplayFormat(ConvertEmptyStringToNull = false)]
    public string? Separator { get; init; }
    /// <summary>أول سطر يُقرأ، لتجاوز سطر العناوين.</summary>
    public int StartLine { get; init; } = 1;
    /// <summary>معنى كل عمود في الملف بترتيبه. None لما لا يُستورد.</summary>
    public IReadOnlyList<ImportColumn>? Columns { get; init; }
    /// <summary>يعرض ما سيحدث لكل سطر ولا يحفظ شيئاً.</summary>
    public bool Preview { get; init; }
}

public abstract record CardImportRequest : ImportRequest
{
    /// <summary>أعمدة فيها حقول إضافية.</summary>
    public IReadOnlyList<ImportCustomField>? CustomFields { get; init; }
    /// <summary>يحفظ بقية السطور إذا فشل بعضها. دونه لا يُحفظ شيء.</summary>
    public bool SkipFailed { get; init; }
}

/// <summary>عمود في الملف لحقل إضافي.</summary>
public sealed record ImportCustomField
{
    /// <summary>رقم العمود في الملف، من 1.</summary>
    public int Column { get; init; }
    public Guid FieldId { get; init; }
}

/// <summary>المطابقة باسم الزبون. الاسم الموجود يُتجاوز إذا لم يُطلب تعديله.</summary>
public sealed record CustomerImportRequest : CardImportRequest
{
    public CustomerImportAccounts Accounts { get; init; }
    /// <summary>الحساب الرئيسي: مطلوب مع UnderParent، واختياري مع ParentInFile.</summary>
    public Guid? ParentAccountId { get; init; }
    /// <summary>مع CodeInFile: رمز الحساب الرئيسي يبدأ من هذا الحرف في رمز الحساب.</summary>
    public int ParentCodeStart { get; init; } = 1;
    public int ParentCodeLength { get; init; } = 1;
    public bool UpdateSameName { get; init; }
    /// <summary>مع CodeInFile وحده، ولا يجتمع مع UpdateSameName.</summary>
    public bool UpdateSameAccount { get; init; }
}

/// <summary>الحسابات الموجودة لا تُعدّل. الحسابات الختامية في الملف تُضاف أولاً.</summary>
public sealed record AccountImportRequest : CardImportRequest;

/// <summary>المطابقة برمز المادة.</summary>
public sealed record MaterialImportRequest : CardImportRequest
{
    public bool UpdateExisting { get; init; }
    /// <summary>عند التعديل تبقى المجموعة.</summary>
    public bool KeepGroups { get; init; }
    /// <summary>عند التعديل يبقى الاسم.</summary>
    public bool KeepNames { get; init; }
    /// <summary>لا تُضاف مواد جديدة.</summary>
    public bool OnlyExisting { get; init; }
}

/// <summary>السطور المتتالية التي لها الرقم والتاريخ والفرع نفسها فاتورة واحدة.</summary>
public sealed record BillImportRequest : ImportRequest
{
    public Guid BillTypeId { get; init; }
}

/// <param name="Line">رقم السطر في الملف.</param>
/// <param name="Note">سبب التجاوز أو الفشل، أو تنبيه.</param>
/// <param name="Id">ما أُضيف أو عُدّل.</param>
public sealed record ImportRow(int Line, string Code, string Name, ImportAction Action, string ActionName, string Note, Guid? Id);

public sealed record ImportReport(int Added, int Modified, int Ignored, int Failed, IReadOnlyList<ImportRow> Rows);

/// <param name="IsRequired">لازم دائماً. وما يلزم أحدُه من عمودين (رمز أو اسم) له Group نفسه.</param>
public sealed record ImportColumnInfo(ImportColumn Column, string Name, bool IsRequired, int? Group);
