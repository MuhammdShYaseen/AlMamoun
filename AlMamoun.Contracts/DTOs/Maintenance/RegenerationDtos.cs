namespace AlMamoun.Contracts.DTOs.Maintenance;

/// <summary>مستندات حسب أنماطها وتاريخها. ما لم يُرسل لا يُقيّد.</summary>
public record DocumentSelection
{
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
}

/// <summary>مستند لم يتغير، وسببه.</summary>
public sealed record SkippedDocument(Guid Id, Guid TypeId, string TypeName, int Number, DateTime Date, string Reason);

/// <param name="Count">المستندات التي أُعيد توليد قيودها.</param>
public sealed record RegenerationResult(int Count, IReadOnlyList<SkippedDocument> Skipped, IReadOnlyList<DomainWarning> Warnings);

/// <summary>مادة تخالف قيمها المخزّنة ما تعطيه الفواتير المرحّلة.</summary>
public sealed record StockDifference(
    Guid MaterialId, string Code, string Name, decimal StoredQuantity, decimal Quantity, decimal StoredAveragePrice, decimal AveragePrice,
    decimal StoredLastPrice, decimal LastPrice, decimal StoredMaxPrice, decimal MaxPrice);

public sealed record StoreStockDifference(Guid StoreId, string StoreName, Guid MaterialId, string MaterialName, decimal StoredQuantity, decimal Quantity);

/// <summary>إخراج جعل كمية المادة سالبة.</summary>
public sealed record StockShortage(
    Guid BillId, Guid TypeId, string TypeName, int Number, DateTime Date, Guid MaterialId, string MaterialName, decimal Quantity);

/// <param name="Bills">الفواتير التي تغيّرت أرباحها.</param>
/// <param name="CustomerPrices">آخر أسعار الزبائن التي تغيّرت.</param>
/// <param name="Shortages">لا تُصحّح: يلزمها فاتورة إدخال أو تصحيح تاريخ.</param>
public sealed record StockRebuildResult(
    IReadOnlyList<StockDifference> Materials, IReadOnlyList<StoreStockDifference> Stores, int Bills, int CustomerPrices, IReadOnlyList<StockShortage> Shortages)
{
    public bool IsCorrect => Materials.Count == 0 && Stores.Count == 0 && Bills == 0 && CustomerPrices == 0;
}

/// <summary>إعادة تسعير أقلام فواتير موجودة. يجب تحديد الأنماط.</summary>
public sealed record BillRepricingRequest : DocumentSelection
{
    /// <summary>الكلفة هي الوسطي في وقت الفاتورة.</summary>
    public required MaterialPriceType PriceType { get; init; }
    /// <summary>الوسطي المرجح الثابت لفترة الفاتورة، بدل PriceType.</summary>
    public bool UsesPeriodAverage { get; init; }
    /// <summary>نسبة تُضرب بالسعر، مثل 110 لزيادة 10%.</summary>
    public decimal Percent { get; init; } = 100;
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? StoreId { get; init; }
    /// <summary>مركز كلفة الفاتورة.</summary>
    public Guid? CostCenterId { get; init; }
    public long? SalesmanNumber { get; init; }
    public long? VendorNumber { get; init; }
    /// <summary>تبقى مبالغ الحسميات والإضافات، وإلا تتغير بنسبة تغيّر السعر.</summary>
    public bool KeepsDiscountAmounts { get; init; }
    public bool ClearsDiscounts { get; init; }
    public bool ClearsExtras { get; init; }
    /// <summary>القلم الذي لا سعر لمادته من هذا النوع يصير سعره صفراً، وإلا يبقى سعره.</summary>
    public bool AllowsZeroPrices { get; init; }
}

/// <param name="Bills">الفواتير التي تغيّرت أسعارها.</param>
public sealed record BillRepricingResult(int Bills, int Items, StockRebuildResult Stock, IReadOnlyList<SkippedDocument> Skipped, IReadOnlyList<DomainWarning> Warnings);

/// <summary>نقل حركات بطاقة إلى بطاقة أخرى من نوعها.</summary>
public sealed record CardMovementsRequest : DocumentSelection
{
    public required Guid SourceId { get; init; }
    public required Guid TargetId { get; init; }
    /// <summary>المرحّل وحده أو غير المرحّل وحده، للمواد والمستودعات. إذا لم يُرسل فالكل.</summary>
    public bool? IsPosted { get; init; }
    /// <summary>للحسابات: يحل الحساب الجديد محل القديم في الحسابات التجميعية والتوزيعية أيضاً.</summary>
    public bool ReplacesInCompositeAccounts { get; init; } = true;
}

/// <param name="Documents">المستندات التي تغيّرت.</param>
/// <param name="Entries">القيود التي تغيّرت.</param>
/// <param name="Stock">ما تغيّر في المخزون. null عند نقل الحسابات.</param>
public sealed record CardMovementsResult(
    int Documents, int Entries, StockRebuildResult? Stock, IReadOnlyList<SkippedDocument> Skipped, IReadOnlyList<DomainWarning> Warnings);
