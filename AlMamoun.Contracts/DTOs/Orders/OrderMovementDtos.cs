namespace AlMamoun.Contracts.DTOs.Orders;

/// <summary>نقل كميات من حالة إلى أخرى. إذا كانت الحالة الجديدة تولّد فاتورة أو مناقلة وُلّدت معه، وحذفها يعيد الكميات.</summary>
public sealed record OrderMoveRequest
{
    /// <summary>إذا لم تُرسل فهي الحالة الأولى.</summary>
    public Guid? FromStateId { get; init; }
    public required Guid ToStateId { get; init; }
    /// <summary>إذا لم يُرسل فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    public string? Notes { get; init; }
    /// <summary>إذا لم تُرسل: كل ما في الحالة، مع الهدايا الباقية إذا وُلّدت فاتورة.</summary>
    public IReadOnlyList<OrderMoveItem>? Items { get; init; }

    // ── ما يُولّد ─────────────────────────────────────────────────────────
    /// <summary>نمط الفاتورة، أو نمط إخراج المناقلة. إذا لم يُرسل فهو المقترح في الحالة.</summary>
    public Guid? GeneratedTypeId { get; init; }
    /// <summary>مستودع الفاتورة، أو المستودع الذي تخرج منه المناقلة. إذا لم يُرسل فهو مستودع كل قلم في الطلبية.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>للمناقلة: المستودع الذي تدخل إليه. إذا لم يُرسل فهو مستودع نمط الإدخال.</summary>
    public Guid? ToStoreId { get; init; }
}

/// <summary>كمية من قلم، بوحدته.</summary>
public sealed record OrderMoveItem
{
    /// <summary>رقم القلم في الطلبية.</summary>
    public required int Number { get; init; }
    public required decimal Quantity { get; init; }
    /// <summary>تُقبل فقط إذا وُلّدت فاتورة.</summary>
    public decimal BonusQuantity { get; init; }
    public IReadOnlyList<string> SerialNumbers { get; init; } = [];
    /// <summary>صلاحية ما سُلّم. إذا لم تُرسل فهي ما في الطلبية.</summary>
    public DateTime? ExpireDate { get; init; }
}

/// <param name="BillId">الفاتورة المولّدة.</param>
/// <param name="TransferId">المناقلة المولّدة.</param>
/// <param name="GeneratedNumber">رقم الفاتورة أو المناقلة.</param>
/// <param name="Status">Completed إذا وصلت كل الكميات إلى الحالة الأخيرة.</param>
public sealed record OrderMoveResult(
    Guid? BillId, Guid? TransferId, int? GeneratedNumber, OrderStatus Status, IReadOnlyList<DomainWarning> Warnings);

/// <summary>نقل واحد لقلم واحد. الكميات بوحدة القلم.</summary>
/// <param name="BillId">الفاتورة المولّدة، أو فاتورة إخراج المناقلة.</param>
public sealed record OrderMovementResponse(
    DateTime Date, int ItemNumber, Guid MaterialId, decimal Quantity, decimal BonusQuantity, Guid FromStateId, Guid ToStateId,
    Guid? BillId, int? BillNumber, string Notes);

/// <summary>طلبيات مادة في مستودع، ورصيدها بعد تسليمها واستلامها كلها.</summary>
public sealed record OrderedMaterialRow(
    Guid StoreId, string StoreName, decimal Stock, decimal PurchaseOrdered, decimal PurchaseReceived, decimal PurchaseRemaining,
    decimal SalesOrdered, decimal SalesDelivered, decimal SalesRemaining, decimal StockAfter);

/// <param name="RemovedMovements">سطور حركات فُقدت فاتورتها أو نصفها الآخر.</param>
/// <param name="ReopenedOrders">طلبيات منتهية آلياً لم تصل كمياتها إلى الحالة الأخيرة.</param>
public sealed record OrderRepairResult(int RemovedMovements, int ReopenedOrders);
