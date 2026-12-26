using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Inventory.PackingLists;

/// <summary>سطر في قائمة التعبئة: مادة في كرتونة أو في عدة كراتين متتالية متماثلة. الجدول: ki000</summary>
public class PackingListItem : Entity
{
    public int Number { get; private set; }

    /// <summary>رقم أول كرتونة.</summary>
    public decimal FromNumber { get; private set; }  // FromNum

    /// <summary>رقم آخر كرتونة.</summary>
    public decimal ToNumber { get; private set; }  // ToNum
    public MaterialUnit Unit { get; private set; } = MaterialUnit.First;  // Unity

    /// <summary>الكمية في الكرتونة الواحدة بوحدة السطر.</summary>
    public decimal Quantity { get; private set; }  // Qty
    public string Notes { get; private set; } = string.Empty;

    /// <summary>وزن الكرتونة الواحدة.</summary>
    public decimal Weight { get; private set; }
    public decimal XDim { get; private set; }
    public decimal YDim { get; private set; }
    public decimal ZDim { get; private set; }

    // حقول حرة يسميها المستخدم في الواجهة
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public decimal Number3 { get; private set; }  // Num3
    public decimal Number4 { get; private set; }  // Num4
    public decimal Number5 { get; private set; }  // Num5
    public decimal Number6 { get; private set; }  // Num6
    public string Str1 { get; private set; } = string.Empty;
    public string Str2 { get; private set; } = string.Empty;
    public string Str3 { get; private set; } = string.Empty;
    public string Str4 { get; private set; } = string.Empty;
    public DateTime Date1 { get; private set; } = NoDate;
    public DateTime Date2 { get; private set; } = NoDate;
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID

    /// <summary>صفر إذا لم تُرقّم الكراتين، كما قد يأتي من البرنامج الأصلي.</summary>
    public decimal CartonCount => FromNumber > 0 && ToNumber >= FromNumber ? ToNumber - FromNumber + 1 : 0;

    /// <summary>الكمية في كل كراتين السطر بوحدته. السطر بلا أرقام كراتين يُعدّ كرتونة واحدة.</summary>
    public decimal TotalQuantity => Quantity * Math.Max(CartonCount, 1);

    public decimal TotalWeight => Weight * Math.Max(CartonCount, 1);

    private PackingListItem() { }

    public PackingListItem(
        Material material, MaterialUnit unit, decimal quantity, int fromCarton, int toCarton, decimal weight, decimal length, decimal width,
        decimal height, string? notes)
    {
        material.EnsureHasUnit(unit);
        material.EnsureQuantity(quantity);
        Ensure(fromCarton >= 1 && toCarton >= fromCarton, "PackingCartons", Messages.PackingCartonsInvalid, fromCarton, toCarton);
        Ensure(weight >= 0 && length >= 0 && width >= 0 && height >= 0, "PackingSize", Messages.PackingSizeNegative, material);
        MaterialId = material.Id;
        Unit = unit;
        Quantity = quantity;
        FromNumber = fromCarton;
        ToNumber = toCarton;
        Weight = weight;
        (XDim, YDim, ZDim) = (length, width, height);
        Notes = Limit(notes, Notes, 250);
    }

    public void SetFreeFields(IReadOnlyList<decimal> numbers, IReadOnlyList<string> texts, IReadOnlyList<DateTime?> dates)
    {
        PackingList.EnsureCount(numbers.Count, 6);
        PackingList.EnsureCount(texts.Count, 4);
        PackingList.EnsureCount(dates.Count, 2);
        (Number1, Number2, Number3, Number4, Number5, Number6) = (numbers.ElementAtOrDefault(0), numbers.ElementAtOrDefault(1),
            numbers.ElementAtOrDefault(2), numbers.ElementAtOrDefault(3), numbers.ElementAtOrDefault(4), numbers.ElementAtOrDefault(5));
        Str1 = Limit(texts.ElementAtOrDefault(0), Str1, 100);
        Str2 = Limit(texts.ElementAtOrDefault(1), Str2, 100);
        Str3 = Limit(texts.ElementAtOrDefault(2), Str3, 100);
        Str4 = Limit(texts.ElementAtOrDefault(3), Str4, 100);
        (Date1, Date2) = (dates.ElementAtOrDefault(0) ?? NoDate, dates.ElementAtOrDefault(1) ?? NoDate);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
