namespace AlMamoun.Contracts.DTOs.Orders;

// ── الموردون ─────────────────────────────────────────────────────────────────

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record EvaluationCriterionRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>وزنه بين المعايير. 1 في المعيار الجديد.</summary>
    public int? Importance { get; init; }
    /// <summary>أقل درجة مقبولة.</summary>
    public int? LowDegree { get; init; }
    /// <summary>يظهر في التقييمات الجديدة.</summary>
    public bool? IsSelected { get; init; }
}

public sealed record EvaluationCriterionResponse(Guid Id, int Number, string Name, string LatinName, int Importance, int LowDegree, bool IsSelected);

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record SupplierEvaluationRequest
{
    /// <summary>من بطاقات الزبائن. إذا أُرسلت طلبية فهو موردها.</summary>
    public Guid? SupplierId { get; init; }
    /// <summary>طلبية الشراء التي يخصها التقييم. Guid.Empty يجعله عاماً.</summary>
    public Guid? OrderId { get; init; }
    /// <summary>إذا لم يُرسل في الإضافة فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    public string? Remarks { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<SupplierDegree>? Degrees { get; init; }
}

public sealed record SupplierDegree
{
    public required Guid CriterionId { get; init; }
    public required int Degree { get; init; }
    public string? Remarks { get; init; }
}

public sealed record SupplierEvaluationFilter
{
    public Guid? SupplierId { get; init; }
    public Guid? OrderTypeId { get; init; }
    public int? OrderNumber { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>آخر عدد من التقييمات.</summary>
    public int? Last { get; init; }
}

/// <param name="Score">متوسط الدرجات مرجّحاً بأهمية المعايير.</param>
public sealed record SupplierEvaluationResponse(
    Guid Id, int Number, Guid SupplierId, string SupplierName, Guid OrderTypeId, string OrderTypeName, int OrderNumber, DateTime Date, string Remarks,
    decimal Score, IReadOnlyList<SupplierDegreeResponse> Degrees);

/// <param name="IsLow">أقل من الدرجة المقبولة.</param>
public sealed record SupplierDegreeResponse(Guid CriterionId, string CriterionName, int Importance, int Degree, bool IsLow, string Remarks);

// ── العينات ──────────────────────────────────────────────────────────────────

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record MaterialEvaluationRequest
{
    public Guid? SupplierId { get; init; }
    public Guid? MaterialId { get; init; }
    public string? SampleType { get; init; }
    /// <summary>القسم الذي طلب العينة.</summary>
    public string? Department { get; init; }
    /// <summary>إذا لم يُرسل في الإضافة فهو اليوم.</summary>
    public DateTime? DeliveryDate { get; init; }
    public DateTime? EvaluationDate { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<SampleTest>? Tests { get; init; }
}

public sealed record SampleTest
{
    public string? SampleNumber { get; init; }
    public required string TestType { get; init; }
    public string? Result { get; init; }
    /// <summary>هل قُبلت العينة.</summary>
    public string? AcceptedState { get; init; }
    public string? Remarks { get; init; }
}

/// <summary>شروط التقييم، وشروط الاختبار داخله. مع شروط الاختبار تظهر الاختبارات المطابقة وحدها.</summary>
public sealed record MaterialEvaluationFilter
{
    public Guid? SupplierId { get; init; }
    public Guid? MaterialId { get; init; }
    public string? Department { get; init; }
    public string? SampleType { get; init; }
    /// <summary>تاريخ التقييم.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public string? TestType { get; init; }
    /// <summary>مقارنة نتيجة الاختبار بقيمة. النتائج الرقمية تُقارن كأرقام.</summary>
    public ConditionOperator? ResultOperator { get; init; }
    public string? ResultValue { get; init; }
    /// <summary>شرط ثانٍ على النتيجة، للمجال بين قيمتين.</summary>
    public ConditionOperator? AndOperator { get; init; }
    public string? AndValue { get; init; }
}

/// <param name="Days">الأيام بين تسليم العينة وتقييمها.</param>
public sealed record MaterialEvaluationResponse(
    Guid Id, int Number, Guid SupplierId, string SupplierName, Guid MaterialId, string MaterialName, string SampleType, string Department,
    DateTime DeliveryDate, DateTime EvaluationDate, int Days, IReadOnlyList<SampleTest> Tests);
