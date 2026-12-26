namespace AlMamoun.Contracts.DTOs.Costing;

public sealed record InventoryValuationFilter
{
    /// <summary>إذا لم يُرسل فمن أول فاتورة. إرساله يهمل ما قبله تماماً، كأن المستودع كان فارغاً.</summary>
    public DateTime? From { get; init; }
    /// <summary>إذا لم يُرسل فحتى اليوم.</summary>
    public DateTime? To { get; init; }
    /// <summary>المستودع وكل ما تحته. الأسعار تبقى محسوبة من كل المستودعات ما لم يُطلب CostPerStore.</summary>
    public Guid? StoreId { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
    /// <summary>حركات هذا المركز وما تحته فقط.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>حركات هذه الأنماط فقط.</summary>
    public IReadOnlyList<Guid>? BillTypeIds { get; init; }
    /// <summary>إذا لم يُرسل فالعملة الأساسية. التحويل بسعر يوم To، إلا آخر سعر شراء فبسعر يوم شرائه.</summary>
    public Guid? CurrencyId { get; init; }
    public InventoryPriceMethod Method { get; init; }
    /// <summary>سطر لكل مستودع.</summary>
    public bool ByStore { get; init; }
    /// <summary>مع ByStore: أسعار كل مستودع من حركاته وحده.</summary>
    public bool CostPerStore { get; init; }
    /// <summary>إظهار المواد التي كميتها صفر.</summary>
    public bool IncludeEmpty { get; init; }
}

/// <param name="StoreId">null إذا لم يُطلب التفصيل حسب المستودع.</param>
/// <param name="Price">السعر حسب الطريقة المطلوبة، ومنه القيمة.</param>
public sealed record InventoryValuationRow(
    Guid MaterialId, string Code, string Name, string Unit, Guid? StoreId, string? StoreName, decimal Quantity, decimal AveragePrice,
    decimal FifoPrice, decimal LastPrice, decimal LastPriceNet, DateTime? LastPriceDate, decimal MaxPrice, decimal Price)
{
    public decimal Value => Quantity * Price;
}

public sealed record InventoryValuation(Guid CurrencyId, decimal CurrencyRate, IReadOnlyList<InventoryValuationRow> Rows)
{
    public decimal TotalValue => Rows.Sum(r => r.Value);
}

/// <param name="IsOutOfRange">لا شراء في المدة المطلوبة، فالكلفة مما قبلها.</param>
public sealed record HistoricalCost(decimal Price, bool IsOutOfRange);

public sealed record StockIssueFilter
{
    /// <summary>إذا لم يُرسل فمن أول فاتورة.</summary>
    public DateTime? From { get; init; }
    /// <summary>إذا لم يُرسل فحتى اليوم.</summary>
    public DateTime? To { get; init; }
    public IReadOnlyList<Guid>? BillTypeIds { get; init; }
    public Guid? StoreId { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
}

/// <param name="Quantity">مع الهدايا، بالوحدة الأولى.</param>
/// <param name="Shortage">كمية خرجت قبل أن تدخل، وقُدّرت بآخر كلفة معروفة.</param>
public sealed record StockIssueRow(
    Guid BillId, int BillNumber, Guid BillTypeId, string BillTypeName, DateTime Date, Guid MaterialId, string Code, string Name, Guid StoreId,
    decimal Quantity, decimal UnitCost, decimal TotalCost, decimal Shortage);

public sealed record RepriceIssuesRequest
{
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    /// <summary>أنماط إخراج أو مناقلة لا تؤثر على السعر الوسطي.</summary>
    public required IReadOnlyList<Guid> BillTypeIds { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
    /// <summary>يُضرب بالكلفة، مثل 1.1 لزيادة 10%.</summary>
    public decimal Factor { get; init; } = 1;
}

/// <param name="Bills">عدد الفواتير التي تغيّرت، ومنها فواتير الإدخال المقابلة في المناقلات.</param>
public sealed record RepriceIssuesResult(int Bills, int Items, IReadOnlyList<DomainWarning> Warnings);
