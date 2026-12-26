namespace AlMamoun.Contracts.DTOs.Stores;

public sealed record SerialNumberFilter
{
    /// <summary>الرقم كاملاً.</summary>
    public string? Value { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
    /// <summary>المستودع وكل ما تحته.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>للحركات والأرباح والنواقص فقط.</summary>
    public Guid? CustomerId { get; init; }
    public IReadOnlyList<Guid>? BillTypeIds { get; init; }
    /// <summary>لا أثر له في قائمة الموجود.</summary>
    public DateTime? From { get; init; }
    /// <summary>إذا لم يُرسل فحتى اليوم.</summary>
    public DateTime? To { get; init; }
}

/// <summary>رقم تسلسلي موجود في مستودع، وآخر فاتورة أدخلته.</summary>
/// <param name="Count">أكثر من 1 إذا أُدخل الرقم مرتين دون إخراج.</param>
/// <param name="Price">صافي سعر القطعة في فاتورة الإدخال، بالعملة الأساسية.</param>
public sealed record SerialNumberRow(
    Guid Id, string Value, Guid MaterialId, string Code, string Name, Guid StoreId, string StoreName, int Count, DateTime Date, Guid BillId,
    string BillTypeName, int BillNumber, string CustomerName, decimal Price);

/// <param name="Price">صافي سعر القطعة، بالعملة الأساسية.</param>
public sealed record SerialMovementRow(
    Guid SerialNumberId, string Value, Guid MaterialId, string Code, string Name, Guid StoreId, string StoreName, DateTime Date, bool IsInput,
    bool IsPosted, Guid BillId, Guid BillTypeId, string BillTypeName, int BillNumber, Guid CustomerId, string CustomerName, decimal Price,
    string Notes);

/// <summary>رقم في فاتورة، والحركة المعاكسة له في المستودع نفسه: من أين دخل ما خرج، أو إلى أين خرج ما دخل.</summary>
/// <param name="Counterpart">null إذا لم توجد.</param>
public sealed record SerialCounterpart(SerialMovementRow Movement, SerialMovementRow? Counterpart);

/// <param name="Id">null إذا لم يُدخل الرقم من قبل.</param>
/// <param name="StoreId">المستودع الموجود فيه، أو null إذا لم يكن في أي مستودع.</param>
public sealed record SerialNumberStatus(string Value, Guid? Id, bool IsInStock, Guid? StoreId, string? StoreName);

/// <summary>قلم فاتورة لمادة إلزامية الأرقام، وعدد أرقامه لا يساوي كميته.</summary>
public sealed record MissingSerialsRow(
    Guid BillId, Guid BillTypeId, string BillTypeName, int BillNumber, DateTime Date, bool IsInput, bool IsPosted, string CustomerName,
    Guid MaterialId, string Code, string Name, decimal Quantity, IReadOnlyList<string> SerialNumbers);

/// <param name="InBillId">null إذا لم تُعرف فاتورة الإدخال.</param>
public sealed record SerialProfitRow(
    string Value, Guid MaterialId, string Code, string Name, Guid StoreId, Guid? InBillId, DateTime? InDate, decimal InPrice,
    Guid OutBillId, string OutBillTypeName, int OutBillNumber, DateTime OutDate, decimal OutPrice, string CustomerName)
{
    public decimal Profit => OutPrice - InPrice;
}

public sealed record RenameSerialRequest
{
    public required string Value { get; init; }
}

/// <param name="Movements">حركات كانت مربوطة بفاتورة أو مستودع غير مستودع قلمها.</param>
/// <param name="Quantities">أرقام كانت كميتها لا تطابق الفواتير المرحّلة.</param>
public sealed record SerialCheckResult(int Movements, IReadOnlyList<string> Quantities);
