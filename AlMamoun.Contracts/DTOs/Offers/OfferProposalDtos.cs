namespace AlMamoun.Contracts.DTOs.Offers;

/// <param name="Quantity">بوحدة القلم.</param>
/// <param name="Price">سعر وحدة القلم بالعملة الأساسية.</param>
public sealed record OfferProposalItem(Guid MaterialId, decimal Quantity, decimal Price)
{
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>كم وحدة أولى في وحدة القلم، إذا كان المعامل متغيراً.</summary>
    public decimal? UnitFactor { get; init; }
    /// <summary>العرض الذي أخذه القلم، فلا يُقترح له عرض آخر.</summary>
    public Guid? SpecialOfferLineId { get; init; }
    /// <summary>العقد الذي أخذه القلم.</summary>
    public Guid? ContractItemId { get; init; }
}

/// <summary>فاتورة لم تُحفظ بعد.</summary>
public sealed record OfferProposalRequest
{
    public required Guid BillTypeId { get; init; }
    public required DateTime Date { get; init; }
    public Guid? CustomerId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public required IReadOnlyList<OfferProposalItem> Items { get; init; }
}

/// <summary>ما يتغير في قلم موجود. قد يرد القلم أكثر من مرة إذا قُسم على أكثر من بند.</summary>
/// <param name="ItemIndex">ترتيب القلم في الطلب، بدءاً من 0.</param>
/// <param name="LineId">يُرسل مع الفاتورة في SpecialOfferLineId، أو في ContractItemId إذا كان العرض عقداً.</param>
/// <param name="Group">يُرسل في SpecialOfferGroup.</param>
/// <param name="Quantity">ما يدخل في العرض، بوحدة القلم. إذا كان أقل من كمية القلم فاقسمه قلمين.</param>
/// <param name="Price">السعر الجديد لوحدة القلم، أو null إذا لم يتغير.</param>
/// <param name="BonusQuantity">هدايا تُضاف إلى القلم، بوحدته.</param>
/// <param name="Discount">حسم هذا الجزء كله. في العقد يُرسل في ContractDiscount أيضاً، لأنه جزء من حسم القلم.</param>
/// <param name="IsBonus">انقل كمية القلم إلى كمية الهدايا.</param>
public sealed record OfferProposalChange(
    int ItemIndex, Guid LineId, int Group, decimal Quantity, decimal? Price, decimal BonusQuantity, decimal Discount, bool IsGift, bool IsBonus);

/// <summary>قلم هدايا يُضاف إلى الفاتورة.</summary>
/// <param name="ForItemIndex">القلم الذي أعطى الهدية.</param>
/// <param name="Price">null إذا لم يكن للمادة سعر افتراضي في نمط الفاتورة.</param>
/// <param name="IsBonus">تُكتب الكمية في كمية الهدايا.</param>
public sealed record OfferProposalGift(
    int ForItemIndex, Guid LineId, Guid MaterialId, string MaterialCode, string MaterialName, MaterialUnit Unit, decimal Quantity, decimal? Price,
    decimal Discount, bool IsBonus);

/// <summary>ميزانية يمكن الحسم منها. الحسم يكتبه المستخدم على أي قلم.</summary>
public sealed record OfferProposalBudget(Guid LineId, Guid PeriodId, decimal Budget, decimal Applied)
{
    public decimal Remaining => Budget - Applied;
}

/// <summary>عرض يمكن تطبيقه. المبالغ بالعملة الأساسية، ولا يُحفظ شيء: يختار المستخدم ثم تُرسل النتيجة مع الفاتورة.</summary>
/// <param name="Count">كم مرة يتحقق.</param>
/// <param name="Budget">لعرض الميزانية وحده.</param>
public sealed record OfferProposal(
    Guid OfferId, string Code, string Name, SpecialOfferKind Kind, int Count, IReadOnlyList<OfferProposalChange> Changes,
    IReadOnlyList<OfferProposalGift> NewItems, OfferProposalBudget? Budget);
