namespace AlMamoun.Contracts.DTOs.Cheques;

public sealed record ChequeRequest
{
    public required Guid TypeId { get; init; }
    public required ChequeDirection Direction { get; init; }
    public required DateTime Date { get; init; }
    public required DateTime DueDate { get; init; }
    /// <summary>القيمة بعملة الشيك.</summary>
    public required decimal Value { get; init; }
    /// <summary>حساب صاحب الشيك: الزبون للمقبوض والمورد للمدفوع.</summary>
    public required Guid AccountId { get; init; }
    public string? ChequeNumber { get; init; }
    public Guid? BankId { get; init; }
    public string? IssuerName { get; init; }
    public string? Notes { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>نسب توزيع خاصة بهذه الورقة، إذا كان حسابها أو مركز كلفتها توزيعياً ويسمح بتغيير نسبه.</summary>
    public IReadOnlyList<DocumentDistribution>? Distributions { get; init; }
}

/// <summary>عملية على الشيك، مثل التحصيل أو التظهير أو الخصم.</summary>
public sealed record ChequeOperationRequest
{
    public required ChequeEvent Operation { get; init; }
    public required DateTime Date { get; init; }
    /// <summary>للقبض أو الدفع الجزئي فقط، بعملة الشيك.</summary>
    public decimal? Amount { get; init; }
    /// <summary>للتظهير فقط: حساب من ظُهّر له الشيك.</summary>
    public Guid? EndorseAccountId { get; init; }
    /// <summary>عمولة البنك بعملة الشيك.</summary>
    public decimal Commission { get; init; }
    /// <summary>إذا لم يُرسل يؤخذ حساب العمولات من النمط.</summary>
    public Guid? CommissionAccountId { get; init; }
}

public sealed record ChequeHistoryResponse(int Number, ChequeEvent Operation, string OperationName, DateTime Date, decimal Value, Guid EntryId);

public sealed record ChequeOperationOption(ChequeEvent Operation, string Name);

/// <summary>المبالغ بالعملة الأساسية.</summary>
/// <param name="AvailableOperations">العمليات الممكنة الآن حسب حالة الشيك ونمطه.</param>
public sealed record ChequeResponse(
    Guid Id, int Number, string ChequeNumber, Guid TypeId, string TypeName, ChequeDirection Direction,
    ChequeState State, string StateName, bool IsClosed, DateTime Date, DateTime DueDate, decimal Value, decimal Remaining,
    Guid AccountId, Guid EndorseAccountId, Guid CurrencyId, decimal CurrencyRate, string IssuerName, string Notes,
    IReadOnlyList<ChequeHistoryResponse> History, IReadOnlyList<ChequeOperationOption> AvailableOperations,
    IReadOnlyList<DocumentDistribution> Distributions);

/// <param name="CollectedValue">ما قُبض أو دُفع حتى الآن بالعملة الأساسية: كامل القيمة إذا انتهت الورقة، ومجموع الدفعات إذا كانت جزئية.</param>
public sealed record ChequeSummary(
    Guid Id, int Number, string ChequeNumber, ChequeDirection Direction, ChequeState State, DateTime Date, DateTime DueDate,
    decimal Value, decimal CollectedValue, Guid AccountId);

/// <summary>نمط الأوراق المالية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record ChequeTypeRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public bool? IsReceivable { get; init; }
    public bool? IsPayable { get; init; }
    public bool? CanCollect { get; init; }
    public bool? CanEndorse { get; init; }
    public bool? CanDiscount { get; init; }
    /// <summary>هل تولّد العمليات قيوداً؟ القيمة الافتراضية نعم.</summary>
    public bool? GeneratesEntries { get; init; }
    public bool? AutoPost { get; init; }
    /// <summary>ورقة الدفع يولّد قيدها عند تسليمها لا عند إصدارها.</summary>
    public bool? GenerateEntryOnDelivery { get; init; }

    /// <summary>أوراق القبض</summary>
    public Guid? ReceivableAccountId { get; init; }
    /// <summary>أوراق الدفع</summary>
    public Guid? PayableAccountId { get; init; }
    /// <summary>البنك أو الصندوق الذي يقبض أو يدفع</summary>
    public Guid? CashAccountId { get; init; }
    /// <summary>أوراق برسم التحصيل</summary>
    public Guid? CollectionAccountId { get; init; }
    /// <summary>أوراق مظهّرة</summary>
    public Guid? EndorsementAccountId { get; init; }
    /// <summary>أوراق مرسلة للخصم</summary>
    public Guid? UnderDiscountAccountId { get; init; }
    /// <summary>أوراق مخصومة</summary>
    public Guid? DiscountAccountId { get; init; }
    public Guid? CommissionAccountId { get; init; }
}

public sealed record ChequeTypeResponse(
    Guid Id, string Name, string LatinName, bool IsReceivable, bool IsPayable, bool CanCollect, bool CanEndorse, bool CanDiscount, bool AutoPost);
