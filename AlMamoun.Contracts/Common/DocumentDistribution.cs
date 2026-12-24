namespace AlMamoun.Contracts.Common;

/// <summary>نسب توزيع خاصة بمستند واحد، تحل محل نسب بطاقة الحساب أو مركز الكلفة التوزيعي.</summary>
public sealed record DocumentDistribution
{
    public required DistributionField Field { get; init; }
    /// <summary>رقم سطر الحسميات والإضافات، ويبدأ من 0. لحقل BillAdjustmentAccount فقط.</summary>
    public int AdjustmentNumber { get; init; }
    /// <summary>الحساب أو مركز الكلفة التوزيعي الذي توزَّع قيمته.</summary>
    public required Guid DistributiveId { get; init; }
    public required IReadOnlyList<CompositeItemRequest> Items { get; init; }
}
