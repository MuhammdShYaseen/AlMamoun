using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>سطر في محضر الجرد: مادة، أو مادة بتاريخ صلاحية، أو رقم تسلسلي واحد. الجدول: InvReconcileItem000</summary>
public class StockCountItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid MaterialId { get; private set; }  // MatGuid

    /// <summary>الكمية المعدودة. كل الكميات بالوحدة الأولى.</summary>
    public decimal Quantity { get; private set; }  // Qty

    /// <summary>الكمية في البرنامج عند الجرد.</summary>
    public decimal StockQuantity { get; private set; }  // StkQty

    public int Flag { get; private set; }

    /// <summary>الوحدة التي عُدّت بها المادة.</summary>
    public MaterialUnit Unit { get; private set; } = MaterialUnit.First;

    public decimal Unit2Factor { get; private set; }  // Unit2Fact
    public decimal Unit3Factor { get; private set; }  // Unit3Fact
    public DateTime ExpireDate { get; private set; } = NoDate;
    public int Number { get; private set; }  // Num

    /// <summary>الكمية بالوحدة الثانية، للمواد التي معاملها متغير.</summary>
    public decimal Quantity2 { get; private set; }  // Qty2

    public decimal StockQuantity2 { get; private set; }  // StkQty2
    public decimal Quantity3 { get; private set; }  // Qty3
    public decimal StockQuantity3 { get; private set; }  // StkQty3
    public string SerialNumber { get; private set; } = string.Empty;  // StkSN

    /// <summary>موجب إذا زاد المعدود عمّا في البرنامج.</summary>
    public decimal Difference => Quantity - StockQuantity;

    public decimal UnitFactor => (Unit switch { MaterialUnit.Second => Unit2Factor, MaterialUnit.Third => Unit3Factor, _ => 1 }) is var f && f != 0 ? f : 1;

    private StockCountItem() { }

    /// <param name="quantity">بالوحدة المرسلة.</param>
    /// <param name="unitFactor">يُقبل فقط إذا كان معامل الوحدة متغيراً.</param>
    public StockCountItem(Material material, decimal quantity, MaterialUnit unit, decimal? unitFactor, DateTime? expireDate, string? serialNumber)
    {
        Ensure(!material.IsService, "StockCountItem", Messages.StockCountService, material);
        Ensure(quantity >= 0, "Negative", Messages.ValueNegative, nameof(quantity));
        if (quantity > 0)
            material.EnsureQuantity(quantity);
        material.EnsureHasUnit(unit);
        material.EnsureFactorAllowed(unit, unitFactor);

        MaterialId = material.Id;
        Unit = unit;
        Unit2Factor = unit == MaterialUnit.Second && unitFactor is { } second ? second : material.Unit2Factor;
        Unit3Factor = unit == MaterialUnit.Third && unitFactor is { } third ? third : material.Unit3Factor;
        Quantity = quantity * UnitFactor;
        ExpireDate = material.HasExpireDate ? expireDate?.Date ?? NoDate : NoDate;
        SerialNumber = Limit(serialNumber?.Trim(), SerialNumber, 100);
        Ensure(SerialNumber.Length == 0 || (material.HasSerialNumbers && Quantity <= 1), "StockCountItem", Messages.StockCountSerial, material);
    }

    /// <summary>الكميتان بالوحدة الثانية والثالثة، للمواد التي معاملها متغير. ما لم يُعدّ منهما يُعدّ مطابقاً لما في البرنامج.</summary>
    public void SetStock(decimal stock, decimal stock2, decimal stock3, decimal? counted2, decimal? counted3)
    {
        StockQuantity = stock;
        (StockQuantity2, StockQuantity3) = (stock2, stock3);
        (Quantity2, Quantity3) = (counted2 ?? stock2, counted3 ?? stock3);
    }

    /// <summary>يحدّث كميات البرنامج دون المعدود، إذا أُدخلت فواتير بعد حفظ المحضر.</summary>
    public void RefreshStock(decimal stock, decimal stock2, decimal stock3) => SetStock(stock, stock2, stock3, Quantity2, Quantity3);

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
