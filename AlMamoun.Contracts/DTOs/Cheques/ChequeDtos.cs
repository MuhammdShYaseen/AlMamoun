using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Cheques;

public sealed record ChequeRequest
{
    /// <summary>درجة السرية من 1 إلى 3. في الإضافة: 1 إذا لم تُرسل، وفي التعديل تبقى كما هي.</summary>
    [Range(1, 3)] public int? Security { get; init; }
    public required Guid TypeId { get; init; }
    public required ChequeDirection Direction { get; init; }
    public required DateTime Date { get; init; }
    public required DateTime DueDate { get; init; }
    /// <summary>القيمة بعملة الشيك.</summary>
    public required decimal Value { get; init; }
    /// <summary>حساب صاحب الشيك: الزبون للمقبوض والمورد للمدفوع.</summary>
    public required Guid AccountId { get; init; }
    public string? ChequeNumber { get; init; }
    /// <summary>إذا لم يُرسل يؤخذ من النمط، وكذلك مركزا الكلفة.</summary>
    public Guid? BankId { get; init; }
    public string? IssuerName { get; init; }
    public string? Notes { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public Guid? CostCenterId { get; init; }
    /// <summary>مركز كلفة طرف المحفظة.</summary>
    public Guid? PortfolioCostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>نسب توزيع خاصة بهذه الورقة، إذا كان حسابها أو مركز كلفتها توزيعياً ويسمح بتغيير نسبه.</summary>
    public IReadOnlyList<DocumentDistribution>? Distributions { get; init; }
    /// <summary>إذا لم يُرسل فالرقم التالي في النمط.</summary>
    public int? Number { get; init; }
    /// <summary>محفظة يُؤخذ منها حساب أوراق القبض أو الدفع بدل حساب النمط.</summary>
    public Guid? PortfolioId { get; init; }
    /// <summary>حساب أوراق القبض أو الدفع. يتقدم على حساب المحفظة.</summary>
    public Guid? PortfolioAccountId { get; init; }
    /// <summary>الفاتورة التي دُفعت بهذه الورقة. تُحذف الورقة معها إذا لم تجر عليها عمليات.</summary>
    public Guid? BillId { get; init; }
    public ChequeFile? File { get; init; }
}

/// <summary>بيانات الإضبارة. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record ChequeFile
{
    public string? InternalNumber { get; init; }
    public string? InternalFile { get; init; }
    public string? ExternalFile { get; init; }
    public DateTime? Date { get; init; }
}

/// <summary>
/// تعديل الورقة: الحقل الذي لا يُرسل يبقى كما هو. بعد أول عملية لا يُعدَّل إلا الرقم المكتوب عليها والاستحقاق والمصرف والاسم والبيان والإضبارة والفاتورة.
/// </summary>
public sealed record ChequeUpdateRequest
{
    /// <summary>درجة السرية من 1 إلى 3. في الإضافة: 1 إذا لم تُرسل، وفي التعديل تبقى كما هي.</summary>
    [Range(1, 3)] public int? Security { get; init; }
    public DateTime? Date { get; init; }
    public DateTime? DueDate { get; init; }
    /// <summary>بعملة الورقة.</summary>
    public decimal? Value { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public Guid? AccountId { get; init; }
    public Guid? PortfolioId { get; init; }
    public Guid? PortfolioAccountId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? PortfolioCostCenterId { get; init; }
    public IReadOnlyList<DocumentDistribution>? Distributions { get; init; }
    public string? ChequeNumber { get; init; }
    public Guid? BankId { get; init; }
    public string? IssuerName { get; init; }
    /// <summary>إذا كان النمط يكتب البيان آلياً فإرساله يعيد كتابته كله، ولو كان فارغاً.</summary>
    public string? Notes { get; init; }
    public ChequeFile? File { get; init; }
    /// <summary>Guid.Empty يفك ربطها بالفاتورة.</summary>
    public Guid? BillId { get; init; }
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
    /// <summary>سعر العملة يوم القبض أو التحصيل أو الموافقة على الخصم. الفرق عن سعر الورقة يُسجّل على حساب فروقات الصرف في النمط. إذا لم يُرسل فسعر الورقة.</summary>
    public decimal? CurrencyRate { get; init; }
    /// <summary>محفظة تُؤخذ منها حسابات العملية بدل حسابات النمط.</summary>
    public Guid? PortfolioId { get; init; }
    /// <summary>البنك أو الصندوق. يتقدم على حساب المحفظة.</summary>
    public Guid? CashAccountId { get; init; }
    /// <summary>توليد القيد الآن أو تركه. إذا لم يُرسل فحسب خيار القيد اليدوي في النمط.</summary>
    public bool? GenerateEntry { get; init; }
}

/// <summary>قيد عملية سابقة لم يولّد معها.</summary>
public sealed record ChequeOperationEntryRequest
{
    /// <summary>عمولة البنك بعملة الشيك.</summary>
    public decimal Commission { get; init; }
    public Guid? CommissionAccountId { get; init; }
}

/// <summary>تغيير سرية أوراق نمط في مدة.</summary>
public sealed record ChequeSecurityRequest
{
    public required Guid TypeId { get; init; }
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    /// <summary>من 1 إلى 3.</summary>
    [Range(1, 3)] public required int Security { get; init; }
    public bool IncludesEntries { get; init; } = true;
}

/// <param name="EntryNumber">0 إذا لم يكن للعملية قيد، أو كانت من البرنامج الأصلي ولم يسجّله.</param>
/// <param name="ExchangeDifference">فرق سعر الصرف: موجب للربح.</param>
/// <param name="CanGenerateEntry">لا قيد لها، والنمط يولّد قيداً لمثلها.</param>
public sealed record ChequeHistoryResponse(
    int Number, ChequeEvent Operation, string OperationName, DateTime Date, decimal Value, Guid EntryId, int EntryNumber, Guid DebitAccountId,
    Guid CreditAccountId, decimal CurrencyRate, decimal ExchangeDifference, bool CanGenerateEntry);

public sealed record ChequeOperationOption(ChequeEvent Operation, string Name);

/// <summary>المبالغ بالعملة الأساسية.</summary>
/// <param name="AvailableOperations">العمليات الممكنة الآن حسب حالة الشيك ونمطه.</param>
public sealed record ChequeResponse(
    Guid Id, int Number, string ChequeNumber, Guid TypeId, string TypeName, ChequeDirection Direction,
    ChequeState State, string StateName, bool IsClosed, DateTime Date, DateTime DueDate, decimal Value, decimal Remaining,
    Guid AccountId, Guid EndorseAccountId, Guid CurrencyId, decimal CurrencyRate, string IssuerName, string Notes,
    IReadOnlyList<ChequeHistoryResponse> History, IReadOnlyList<ChequeOperationOption> AvailableOperations,
    IReadOnlyList<DocumentDistribution> Distributions, Guid BankId, Guid CostCenterId, Guid PortfolioCostCenterId, Guid BranchId,
    Guid PortfolioAccountId, Guid BillId, ChequeFile File, int Security);

/// <param name="CollectedValue">ما قُبض أو دُفع حتى الآن بالعملة الأساسية: كامل القيمة إذا انتهت الورقة، ومجموع الدفعات إذا كانت جزئية.</param>
public sealed record ChequeSummary(
    Guid Id, int Number, string ChequeNumber, ChequeDirection Direction, ChequeState State, DateTime Date, DateTime DueDate,
    decimal Value, decimal CollectedValue, Guid AccountId, Guid BranchId);
