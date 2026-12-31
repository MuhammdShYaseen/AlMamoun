namespace AlMamoun.Domain.Inventory.Costing;

/// <summary>حركة مادة من قلم فاتورة مرحّلة. الكميات بالوحدة الأولى والأسعار بالعملة الأساسية.</summary>
public sealed record StockMovement
{
    public required Guid MaterialId { get; init; }
    public required Guid StoreId { get; init; }
    public required Guid CostCenterId { get; init; }
    public required Guid BillId { get; init; }
    public required Guid BillTypeId { get; init; }
    public required Guid ItemId { get; init; }
    public required DateTime Date { get; init; }
    public required int SortFlag { get; init; }
    public required int BillNumber { get; init; }
    public required int ItemNumber { get; init; }
    public required bool IsInput { get; init; }

    /// <summary>من فاتورة مشتريات، لا مرتجع ولا إدخال.</summary>
    public required bool IsPurchase { get; init; }

    public required bool IsPosted { get; init; }

    /// <summary>Entity.NoDate إذا لم يُسجّل تاريخ.</summary>
    public required DateTime ExpireDate { get; init; }

    public required decimal Quantity { get; init; }
    public required decimal Bonus { get; init; }
    public required decimal UnitPrice { get; init; }

    /// <summary>حسم الوحدة: حسم القلم وحصته من حسم الفاتورة.</summary>
    public required decimal UnitDiscount { get; init; }

    public required decimal UnitExtra { get; init; }

    /// <summary>حسم القلم كله دون حصته من حسم الفاتورة.</summary>
    public required decimal ItemDiscount { get; init; }

    public required decimal ItemExtra { get; init; }
    public required bool AffectsCost { get; init; }
    public required bool AffectsLastPrice { get; init; }
    public required bool DiscountAffectsCost { get; init; }
    public required bool ExtraAffectsCost { get; init; }
    public required bool DiscountAffectsProfit { get; init; }
    public required bool ExtraAffectsProfit { get; init; }

    /// <summary>من فاتورة مناقلة بين مستودعين.</summary>
    public required bool IsTransfer { get; init; }

    /// <summary>قلم الإخراج المقابل، إذا كانت الحركة دخولاً من مناقلة. فارغ في غيرها.</summary>
    public Guid TransferredFrom { get; init; }

    public Guid BranchId { get; init; }

    /// <summary>سرية الفاتورة.</summary>
    public int Security { get; init; }

    /// <summary>الكمية بالوحدتين الثانية والثالثة إذا كان معاملهما متغيراً.</summary>
    public decimal Quantity2 { get; init; }
    public decimal Quantity3 { get; init; }

    public int Direction => IsInput ? 1 : -1;
    public decimal Moved => Quantity + Bonus;

    /// <summary>صافي سعر القطعة الواحدة: بعد الحسم والإضافة، والهدايا تخفّضه.</summary>
    public decimal NetPrice => Moved == 0 ? 0 : Quantity * (UnitPrice - UnitDiscount + UnitExtra) / Moved;

    /// <summary>كلفة الوحدة، مع الحسم والإضافة المؤثرين على الكلفة.</summary>
    public decimal UnitCost => UnitPrice - (DiscountAffectsCost ? UnitDiscount : 0) + (ExtraAffectsCost ? UnitExtra : 0);

    public Guid CurrencyId { get; init; }
    public decimal CurrencyRate { get; init; }

    /// <summary>المصدر: fnGetProfit.</summary>
    public decimal ProfitAt(decimal averagePrice) =>
        Quantity * (UnitPrice - averagePrice + (ExtraAffectsProfit ? UnitExtra : 0) - (DiscountAffectsProfit ? UnitDiscount : 0)) - averagePrice * Bonus;

    /// <summary>لمن لا يرى أسعار الفاتورة.</summary>
    public StockMovement WithoutPrices() => this with { UnitPrice = 0, UnitDiscount = 0, UnitExtra = 0, ItemDiscount = 0, ItemExtra = 0 };

    /// <summary>في حساب مستودع أو فرع وحده، ما يصله بمناقلة هو مصدر كلفته.</summary>
    public StockMovement AsReceived() => IsTransfer ? this with { IsTransfer = false, AffectsCost = AffectsCost || IsInput } : this;

    /// <summary>
    /// ترتيب الحساب: التاريخ، ثم ما يؤثر على الكلفة، ثم أولوية النمط ورقم الفاتورة. دخول المناقلة بعد خروجها. المصدر: prcBill_rePost.
    /// </summary>
    public static IEnumerable<StockMovement> InOrder(IEnumerable<StockMovement> movements) =>
        movements.OrderBy(m => m.Date).ThenByDescending(m => m.AffectsCost).ThenBy(m => m.SortFlag).ThenBy(m => m.BillNumber)
            .ThenBy(m => m.TransferredFrom != Guid.Empty).ThenBy(m => m.ItemNumber);
}
