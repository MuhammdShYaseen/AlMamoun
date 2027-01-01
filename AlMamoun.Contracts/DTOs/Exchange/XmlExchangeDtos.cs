namespace AlMamoun.Contracts.DTOs.Exchange;

/// <summary>
/// ما يُكتب في الملف. المستندات حسب النمط والمدة أو الأرقام، ومعها كل البطاقات التي تحتاجها. والبطاقات الأخرى تُطلب وحدها.
/// </summary>
public sealed record XmlExportRequest
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>أنماط الفواتير والسندات والأوراق، وأرقام كل منها. النمط الذي لا يُذكر لا يُصدَّر.</summary>
    public IReadOnlyList<XmlExportType> Types { get; init; } = [];
    public bool ManualEntries { get; init; }
    public int? EntryFrom { get; init; }
    public int? EntryTo { get; init; }
    /// <summary>فواتير هذا المستودع وحده.</summary>
    public Guid? StoreId { get; init; }

    public CodeRange? Accounts { get; init; }
    public CodeRange? Stores { get; init; }
    public CodeRange? Groups { get; init; }
    public CodeRange? Materials { get; init; }
    public CodeRange? CostCenters { get; init; }
    /// <summary>كل الزبائن، لا زبائن المستندات وحدهم.</summary>
    public bool AllCustomers { get; init; }

    /// <summary>حسابات المواد والمجموعات الخاصة بكل نمط فاتورة.</summary>
    public bool WithMaterialAccounts { get; init; }
    public bool CreditBillsAsCash { get; init; }
    /// <summary>الملف مضغوط.</summary>
    public bool Zip { get; init; } = true;
}

/// <summary>دون أرقام كل مستندات النمط.</summary>
public sealed record XmlExportType
{
    public Guid TypeId { get; init; }
    public int? FromNumber { get; init; }
    public int? ToNumber { get; init; }
}

/// <summary>دون رموز كل البطاقات.</summary>
public sealed record CodeRange
{
    public string? From { get; init; }
    public string? To { get; init; }
}

public sealed record XmlExportFile(string FileName, Stream Content);

/// <summary>الموجود يُتجاهل إذا لم يُطلب تعديله أو تكراره.</summary>
public sealed record XmlImportRequest
{
    /// <summary>يعرض ما سيحدث ولا يحفظ شيئاً.</summary>
    public bool Preview { get; init; }
    /// <summary>يقبل آخر ملف استُورد مرة ثانية.</summary>
    public bool AllowSameFile { get; init; }
    /// <summary>ترحيل الفواتير التي نمطها يُرحّل آلياً.</summary>
    public bool PostBills { get; init; }
    /// <summary>توليد قيود الفواتير التي نمطها يولّدها آلياً.</summary>
    public bool GenerateEntries { get; init; }
    public bool SkipVouchers { get; init; }
    public bool SkipEntries { get; init; }

    /// <summary>يُعرف الموجود برمزه وحده، لا بمعرّفه أولاً.</summary>
    public bool MatchByCode { get; init; }
    public bool UpdateMaterials { get; init; }
    public bool UpdateCustomers { get; init; }
    public bool UpdateAccounts { get; init; }
    public bool UpdateCostCenters { get; init; }
    /// <summary>عند تعديل المواد تبقى أسعار هذا الملف.</summary>
    public bool KeepPrices { get; init; }
    public bool UpdateBills { get; init; }
    public bool UpdateVouchers { get; init; }
    public bool UpdateCheques { get; init; }
    /// <summary>الفاتورة الموجودة، أو التي رقمها مستعمل، تُضاف برقم جديد. لا يجتمع مع UpdateBills.</summary>
    public bool RepeatBills { get; init; }
    /// <summary>مثله للسندات والقيود. لا يجتمع مع UpdateVouchers.</summary>
    public bool RepeatVouchers { get; init; }

    /// <summary>كل المستندات إلى هذا الفرع.</summary>
    public Guid? BranchId { get; init; }
    /// <summary>مركز كلفة يحل محل ما في الملف.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>أنماط الملف التي لا نمط هنا باسمها.</summary>
    public IReadOnlyList<XmlTypeMap>? Types { get; init; }
}

public sealed record XmlTypeMap
{
    public Guid FileTypeId { get; init; }
    public Guid TypeId { get; init; }
}

/// <param name="Id">هوية الملف. كل تصدير له هوية.</param>
/// <param name="Counts">عدد السجلات من كل نوع.</param>
/// <param name="WasImported">هو آخر ملف استُورد.</param>
public sealed record XmlFileInfo(string Version, Guid Id, bool WasImported, IReadOnlyList<XmlKindCount> Counts, IReadOnlyList<XmlFileType> Types);

public sealed record XmlKindCount(ExchangeKind Kind, string KindName, int Count);

/// <param name="MatchId">النمط المقابل هنا بمعرّفه أو اسمه. null يعني أنه يلزم اختياره.</param>
public sealed record XmlFileType(ExchangeKind Kind, Guid FileTypeId, string Name, Guid? MatchId, string MatchName);

public sealed record XmlImportRow(ExchangeKind Kind, string KindName, string Code, string Name, ImportAction Action, string ActionName, string Note, Guid? Id);

public sealed record XmlImportReport(Guid FileId, int Added, int Modified, int Ignored, IReadOnlyList<XmlImportRow> Rows);
