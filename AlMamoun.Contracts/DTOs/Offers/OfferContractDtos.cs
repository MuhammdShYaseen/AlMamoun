namespace AlMamoun.Contracts.DTOs.Offers;

public sealed record OfferPeriodRequest
{
    public required DateTime From { get; init; }
    /// <summary>آخر يوم، وهو ضمن الفترة. يأخذ القيد تاريخه.</summary>
    public required DateTime To { get; init; }
    /// <summary>لفواتير هذا الفرع وحدها.</summary>
    public Guid? BranchId { get; init; }
}

/// <param name="EntryId">فارغ إذا لم يكن في الفترة حسم.</param>
public sealed record OfferPeriodResponse(
    Guid Id, DateTime From, DateTime To, OfferPeriodKind Kind, Guid BranchId, Guid EntryId, int? EntryNumber, decimal Total);

/// <summary>مشتريات زبون من مادة عليها حسم مشروط. المبالغ بالعملة الأساسية، والمرتجعات مطروحة.</summary>
/// <param name="ItemName">المادة أو المجموعة أو الشرط.</param>
/// <param name="Quantity">بوحدة الحسم.</param>
/// <param name="Value">الصافي بعد الحسم والإضافة.</param>
/// <param name="Discount">الحسم المستحق إذا تحقق الشرط.</param>
/// <param name="Recorded">الحسم المسجّل في قيود الفترات.</param>
/// <param name="IsAchieved">بلغت مشتريات المدة المطلوبة كلها الحد.</param>
/// <param name="ElapsedPercent">ما تغطيه المدة المطلوبة من مدة العقد.</param>
public sealed record ConditionalDiscountRow(
    Guid CustomerId, string CustomerName, Guid OfferId, string OfferName, Guid DiscountId, string ItemName, DateTime From, DateTime To, decimal Quantity,
    decimal Value, decimal DiscountRatio, decimal Discount, decimal Recorded, OfferThresholdKind ThresholdKind, decimal Threshold, bool IsAchieved,
    decimal ElapsedPercent);
