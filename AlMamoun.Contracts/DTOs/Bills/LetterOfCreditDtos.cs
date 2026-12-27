namespace AlMamoun.Contracts.DTOs.Bills;

/// <summary>بند كلفة، مثل الشحن أو الجمارك.</summary>
public sealed record LetterOfCreditFieldLine
{
    /// <summary>معرّف البند الموجود. ما لا معرّف له بند جديد.</summary>
    public Guid? Id { get; init; }
    /// <summary>لا يتكرر في النمط.</summary>
    public required string Name { get; init; }
    public string LatinName { get; init; } = "";
    /// <summary>كيف يُوزَّع على الأقلام. لا يتغير بعد أن تصير للبند قيمة في فاتورة.</summary>
    public CostApportionment Method { get; init; } = CostApportionment.Value;
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record LetterOfCreditTypeRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public int? SortNumber { get; init; }
    /// <summary>نمط الفواتير التي تُوزَّع عليها الكلف. لكل نمط فواتير نمط اعتماد واحد. لتدخل الكلف في كلفة المواد، يلزم أن تؤثر الإضافات فيه على الكلفة.</summary>
    public Guid? BillTypeId { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها، بترتيبها.</summary>
    public IReadOnlyList<LetterOfCreditFieldLine>? Fields { get; init; }
}

/// <param name="IsUsed">له قيمة في فاتورة، فلا يُحذف ولا تتغير طريقته.</param>
public sealed record LetterOfCreditFieldResponse(Guid Id, int Number, string Name, string LatinName, CostApportionment Method, bool IsUsed);

/// <param name="IsUsed">له فواتير مرتبطة، فلا يُحذف ولا يتغير نمط فواتيره.</param>
public sealed record LetterOfCreditTypeResponse(
    Guid Id, string Name, string LatinName, int SortNumber, Guid BillTypeId, string BillTypeName, bool IsUsed,
    IReadOnlyList<LetterOfCreditFieldResponse> Fields);

/// <summary>قيمة بند كلفة لفاتورة.</summary>
public sealed record LetterOfCreditCostInput
{
    public required Guid FieldId { get; init; }
    /// <summary>بعملة CurrencyId.</summary>
    public required decimal Value { get; init; }
    /// <summary>إذا لم تُرسل فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>إذا لم يُرسل فسعر العملة بتاريخ الفاتورة.</summary>
    public decimal? CurrencyRate { get; init; }
}

/// <param name="Value">بالعملة الأساسية. اقسمه على CurrencyRate لتحصل عليه بعملته.</param>
public sealed record LetterOfCreditCostResponse(Guid FieldId, string FieldName, CostApportionment Method, decimal Value, Guid CurrencyId, decimal CurrencyRate);

/// <param name="Amount">حصة القلم من البند.</param>
/// <param name="Ratio">نسبتها المئوية من قيمة القلم.</param>
public sealed record LetterOfCreditShare(Guid FieldId, decimal Amount, decimal Ratio);

/// <param name="Price">سعر وحدة القلم.</param>
/// <param name="Extra">إضافة القلم نفسه، دون كلف الاعتماد.</param>
/// <param name="Costs">مجموع حصصه من الكلف.</param>
/// <param name="UnitCost">سعر وحدة القلم مع حصتها من الإضافة والكلف.</param>
public sealed record LetterOfCreditItemRow(
    int Number, Guid MaterialId, string MaterialCode, string MaterialName, MaterialUnit Unit, decimal Quantity, decimal Price, decimal Value, decimal Extra,
    decimal Costs, decimal UnitCost, IReadOnlyList<LetterOfCreditShare> Shares);

/// <summary>كلف اعتماد فاتورة، وتوزيعها على أقلامها. المبالغ بالعملة الأساسية.</summary>
/// <param name="IsLinked">هل الفاتورة مرتبطة بالاعتماد؟ المرتبطة لا تُحذف قبل فك ربطها.</param>
public sealed record LetterOfCreditBillDetails(
    Guid BillId, int BillNumber, Guid LetterOfCreditTypeId, string LetterOfCreditTypeName, bool IsLinked, decimal TotalCosts,
    IReadOnlyList<LetterOfCreditCostResponse> Costs, IReadOnlyList<LetterOfCreditItemRow> Items);
