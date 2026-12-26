namespace AlMamoun.Contracts.DTOs.Stores;

/// <param name="Quantity">ما يؤخذ من هذا التاريخ.</param>
/// <param name="ExpireDate">null لما في المستودع بلا تاريخ.</param>
public sealed record ExpirySuggestion(DateTime? ExpireDate, decimal Available, decimal Quantity);

public sealed record ExpiryFilter
{
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
    /// <summary>المستودع وكل ما تحته.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>الموجود في نهاية هذا اليوم، ومنه تُعدّ الأيام الباقية. إذا لم يُرسل فاليوم.</summary>
    public DateTime? Date { get; init; }
    /// <summary>أقل عدد من الأيام الباقية. السالب يشمل المنتهي.</summary>
    public int? MinDays { get; init; }
    public int? MaxDays { get; init; }
    /// <summary>سطر لكل فاتورة إدخال بدل سطر لكل تاريخ.</summary>
    public bool ByBill { get; init; }
}

/// <param name="Received">ما دخل أصلاً في الدفعات التي بقي منها شيء.</param>
/// <param name="Remaining">سالب إذا خرجت كمية بتاريخ لم يدخل منه ما يكفي.</param>
/// <param name="DaysLeft">سالب بعد الانتهاء، و null إذا كان بلا تاريخ.</param>
/// <param name="Price">صافي سعر الوحدة في فاتورة الإدخال، مع ByBill فقط.</param>
public sealed record ExpiryRow(
    Guid MaterialId, string Code, string Name, string Unit, Guid StoreId, string StoreName, DateTime? ExpireDate, int? DaysLeft,
    decimal Received, decimal Remaining, Guid? BillId, string? BillTypeName, int? BillNumber, DateTime? BillDate, string? CustomerName, decimal? Price);

public sealed record ExpiryPeriodQuantity(DateTime Start, decimal Quantity);

public sealed record ExpiryPeriodRow(Guid MaterialId, string Code, string Name, string Unit, IReadOnlyList<ExpiryPeriodQuantity> Periods);

public sealed record AssignExpiryRequest
{
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
    public Guid? StoreId { get; init; }
}

/// <param name="Items">أقلام إخراج كُتب تاريخها.</param>
/// <param name="AddedItems">أقلام أُضيفت لأن كميتها جاءت من أكثر من تاريخ.</param>
/// <param name="Unassigned">كمية بقيت بلا تاريخ، لأن المستودع لا يحوي ما يكفي مما له تاريخ.</param>
public sealed record AssignExpiryResult(int Bills, int Items, int AddedItems, decimal Unassigned);
